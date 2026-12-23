using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace mrSpyCC.Core.Effects;

// Real local neural-network inference; use at a low cadence on a worker thread.
// Returns ImageNet class index, not a gameplay-event classification.
public sealed class AiLiteOnnxClassifier : IDisposable
{
    private readonly InferenceSession _session;
    private readonly string _inputName;
    private readonly string _outputName;
    public AiLiteOnnxClassifier(string modelPath)
    {
        if (!File.Exists(modelPath)) throw new FileNotFoundException("ONNX model missing", modelPath);
        var options = new SessionOptions { IntraOpNumThreads = 2, InterOpNumThreads = 1 };
        _session = new InferenceSession(modelPath, options);
        _inputName = _session.InputMetadata.Keys.First();
        _outputName = _session.OutputMetadata.Keys.First();
    }

    public (int ClassIndex, float Score) Predict(ReadOnlySpan<byte> bgra, int width, int height)
    {
        if (width <= 0 || height <= 0 || (long)width * height * 4 > bgra.Length)
            throw new ArgumentException("Invalid BGRA image.");
        var tensor = new DenseTensor<float>(new[] { 1, 3, 224, 224 });
        float[] mean = { 0.485f, 0.456f, 0.406f };
        float[] std = { 0.229f, 0.224f, 0.225f };
        for (int y = 0; y < 224; y++)
        for (int x = 0; x < 224; x++)
        {
            int sx = Math.Min(width - 1, x * width / 224);
            int sy = Math.Min(height - 1, y * height / 224);
            int i = (sy * width + sx) * 4;
            tensor[0, 0, y, x] = (bgra[i + 2] / 255f - mean[0]) / std[0];
            tensor[0, 1, y, x] = (bgra[i + 1] / 255f - mean[1]) / std[1];
            tensor[0, 2, y, x] = (bgra[i] / 255f - mean[2]) / std[2];
        }
        using var results = _session.Run(new[] { NamedOnnxValue.CreateFromTensor(_inputName, tensor) });
        var output = results.First(r => r.Name == _outputName).AsEnumerable<float>().ToArray();
        if (output.Length == 0) throw new InvalidDataException("Empty ONNX output.");
        int best = 0;
        for (int i = 1; i < output.Length; i++) if (output[i] > output[best]) best = i;
        return (best, output[best]);
    }
    public void Dispose() => _session.Dispose();
}
