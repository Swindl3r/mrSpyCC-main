using System;

namespace mrSpyCC.Core.Effects;

public readonly record struct SceneSignal(int Top, int Bottom, double Flash, double WarmRatio, double CoolRatio, bool PossibleExplosion, bool PossibleRain);

// Lightweight visual heuristics. These signals are not semantic AI labels.
public sealed class SceneSignalDetector
{
    private double _previousBrightness;
    private bool _initialized;
    private int _top, _bottom;

    public SceneSignal Analyze(ReadOnlySpan<byte> bgra, int width, int height)
    {
        if (width < 4 || height < 4 || (long)width * height * 4 > bgra.Length)
            throw new ArgumentException("Invalid frame");
        byte[] frameForRows = bgra.ToArray();
        bool IsBlackRow(int y)
        {
            int dark = 0, count = 0;
            for (int x = 0; x < width; x += 3)
            {
                int i = (y * width + x) * 4;
                int r = frameForRows[i + 2], g = frameForRows[i + 1], b = frameForRows[i];
                if (Math.Max(r, Math.Max(g, b)) < 22) dark++;
                count++;
            }
            return dark >= count * 0.96;
        }
        int top = 0, bottom = height;
        while (top < height / 3 && IsBlackRow(top)) top++;
        while (bottom > height * 2 / 3 && IsBlackRow(bottom - 1)) bottom--;
        // Reject tiny borders and unrealistic crop regions.
        if (top < 3) top = 0;
        if (height - bottom < 3) bottom = height;
        if (bottom - top < height / 2) { top = 0; bottom = height; }
        // Avoid rapid crop jitter by allowing small differences only.
        if (_initialized && Math.Abs(top - _top) <= 2) top = _top;
        if (_initialized && Math.Abs(bottom - _bottom) <= 2) bottom = _bottom;
        _top = top; _bottom = bottom;
        int warm = 0, cool = 0, samples = 0;
        double light = 0;
        for (int y = top; y < bottom; y += 3)
        for (int x = 0; x < width; x += 3)
        {
            int i = (y * width + x) * 4;
            double r = bgra[i + 2] / 255.0, g = bgra[i + 1] / 255.0, b = bgra[i] / 255.0;
            light += (r + g + b) / 3.0;
            if (r > .62 && r > g * 1.25 && g > b * 1.3) warm++;
            if (b > r * 1.2 && b > g * 1.04 && b > .28) cool++;
            samples++;
        }
        double brightness = samples > 0 ? light / samples : 0;
        double flash = _initialized ? Math.Max(0, brightness - _previousBrightness) : 0;
        _previousBrightness = brightness;
        _initialized = true;
        double wr = (double)warm / Math.Max(1, samples);
        double cr = (double)cool / Math.Max(1, samples);
        return new SceneSignal(top, bottom, flash, wr, cr,
            flash > .12 && wr > .12,
            cr > .22 && brightness < .48);
    }
}
