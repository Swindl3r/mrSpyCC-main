using System;
using System.IO;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
namespace mrSpyCC.Core.Effects;
// Model-independent inference infrastructure; not yet connected to the screen pipeline.
internal sealed class LocalOnnxSceneEngine : IDisposable
{
    private readonly InferenceSession? session;
    public bool IsReady => session != null;
    public LocalOnnxSceneEngine(string modelPath)
    {
        if (!File.Exists(modelPath)) return;
        var options = new SessionOptions { IntraOpNumThreads = 2, InterOpNumThreads = 1,
            GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL };
        try { session = new InferenceSession(modelPath, options); }
        finally { options.Dispose(); }
    }
    // Caller must supply the model's exact tensor shape and preprocessing.
    public float[]? Run(float[] input, int[] shape)
    {
        if (session == null) return null;
        if (session.InputMetadata.Count != 1) throw new InvalidOperationException("Expected one input tensor");
        var name = System.Linq.Enumerable.First(session.InputMetadata.Keys);
        var tensor = new DenseTensor<float>(input, shape);
        using var results = session.Run(new[] { NamedOnnxValue.CreateFromTensor(name, tensor) });
        return System.Linq.Enumerable.First(results).AsTensor<float>().ToArray();
    }
    public void Dispose() => session?.Dispose();
}