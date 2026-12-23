using System;

namespace mrSpyCC.Core.Effects;

// AI Lite preparation: fast, deterministic scene-feature extractor.
// This is NOT an AI classifier. Its output can later feed an ONNX model.
public readonly record struct SceneFeatures(
    double MeanRed, double MeanGreen, double MeanBlue,
    double MeanBrightness, double Saturation, double Motion,
    double DarkPixelRatio, double BrightPixelRatio);

public sealed class AiLiteSceneAnalyzer
{
    private byte[]? _previous;

    // Input: BGRA32 pixels in row-major order, e.g. 160 x 90.
    public SceneFeatures Analyze(ReadOnlySpan<byte> bgra, int width, int height)
    {
        if (width <= 0 || height <= 0 || (long)width * height * 4 > bgra.Length)
            throw new ArgumentException("Invalid BGRA image dimensions.");

        int length = checked(width * height * 4);
        int count = 0, dark = 0, bright = 0;
        double sr = 0, sg = 0, sb = 0, lum = 0, sat = 0, motion = 0;
        // Subsample for low CPU cost.
        for (int i = 0; i < length; i += 16)
        {
            double b = bgra[i] / 255.0;
            double g = bgra[i + 1] / 255.0;
            double r = bgra[i + 2] / 255.0;
            double hi = Math.Max(r, Math.Max(g, b));
            double lo = Math.Min(r, Math.Min(g, b));
            double l = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            sr += r; sg += g; sb += b; lum += l;
            sat += hi <= 0 ? 0 : (hi - lo) / hi;
            if (l < 0.16) dark++;
            if (l > 0.78) bright++;
            if (_previous is { Length: var n } && n == length)
            {
                motion += (Math.Abs(bgra[i] - _previous[i]) +
                           Math.Abs(bgra[i + 1] - _previous[i + 1]) +
                           Math.Abs(bgra[i + 2] - _previous[i + 2])) / (3.0 * 255.0);
            }
            count++;
        }
        _previous ??= new byte[length];
        if (_previous.Length != length) _previous = new byte[length];
        bgra[..length].CopyTo(_previous);
        return new SceneFeatures(sr/count, sg/count, sb/count,
            lum/count, sat/count, motion/count,
            (double)dark/count, (double)bright/count);
    }

    public void Reset() => _previous = null;
}
