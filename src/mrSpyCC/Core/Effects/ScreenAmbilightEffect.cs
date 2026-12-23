using System;
using System.Runtime.InteropServices;
using mrSpyCC.Core.Engine;
using mrSpyCC.Core.KeyMatrix;

namespace mrSpyCC.Core.Effects;

// Experimental Windows-only ambient effect. Screen capture is limited to 160x90
// and refreshed at most 20 times/second to reduce CPU usage.
public sealed class ScreenAmbilightEffect : EffectBase
{
    public override string Id => "screen_ambilight";
    public override string DisplayName => "Screen Ambilight";

    private const int SampleWidth = 160;
    private const int SampleHeight = 90;
    private const double Interval = 1.0 / 20.0;
    private readonly byte[] _pixels = new byte[SampleWidth * SampleHeight * 4];
    private readonly ColorRgb[] _colors = new ColorRgb[KeyMapTable.AllKeys.Count];
    private double _elapsed;
    private bool _hasFrame;

    public override void Reset()
    {
        _elapsed = Interval;
        _hasFrame = false;
    }

    public override void Update(double dt)
    {
        _elapsed += Math.Clamp(dt, 0, 0.25);
        if (_elapsed < Interval) return;
        _elapsed = 0;
        if (!Capture()) return;
        _hasFrame = true;

        for (int i = 0; i < _colors.Length; i++)
        {
            var key = KeyMapTable.AllKeys[i];
            // Map the keyboard's physical x/y coordinates onto the screen.
            double nx = Math.Clamp((key.X + key.Width * 0.5) / 20.35, 0, 1);
            double ny = Math.Clamp((key.Y + key.Height * 0.5) / 6.0, 0, 1);
            int cx = Math.Clamp((int)(nx * (SampleWidth - 1)), 0, SampleWidth - 1);
            int cy = Math.Clamp((int)(ny * (SampleHeight - 1)), 0, SampleHeight - 1);
            int r = 0, g = 0, b = 0, count = 0;
            for (int y = Math.Max(0, cy - 5); y <= Math.Min(SampleHeight - 1, cy + 5); y += 2)
            for (int x = Math.Max(0, cx - 5); x <= Math.Min(SampleWidth - 1, cx + 5); x += 2)
            {
                int pos = (y * SampleWidth + x) * 4;
                b += _pixels[pos]; g += _pixels[pos + 1]; r += _pixels[pos + 2];
                count++;
            }
            if (count == 0) continue;
            int nr = r / count, ng = g / count, nb = b / count;
            // Simple smoothing to avoid flicker.
            var old = _colors[i];
            _colors[i] = new ColorRgb(
                (byte)(old.R * 0.20 + nr * 0.80),
                (byte)(old.G * 0.20 + ng * 0.80),
                (byte)(old.B * 0.20 + nb * 0.80));
        }
    }

    public override void Render(FrameBuffer buffer)
    {
        if (!_hasFrame) return;
        for (int i = 0; i < _colors.Length; i++)
            buffer.SetKey(KeyMapTable.AllKeys[i].Offset, _colors[i]);
        // The physical ISO Enter key uses two hardware LED offsets.
        buffer.SetKey(KeyMapTable.IsoEnterSecondaryOffset,
            _colors[FindPrimaryEnterIndex()]);
    }

    private static int FindPrimaryEnterIndex()
    {
        for (int i = 0; i < KeyMapTable.AllKeys.Count; i++)
            if (KeyMapTable.AllKeys[i].Offset == KeyMapTable.IsoEnterPrimaryOffset) return i;
        return 0;
    }

    private bool Capture()
    {
        int sw = GetSystemMetrics(0), sh = GetSystemMetrics(1);
        if (sw <= 0 || sh <= 0) return false;
        IntPtr screen = GetDC(IntPtr.Zero);
        if (screen == IntPtr.Zero) return false;
        IntPtr mem = IntPtr.Zero, bmp = IntPtr.Zero, old = IntPtr.Zero;
        try
        {
            mem = CreateCompatibleDC(screen);
            if (mem == IntPtr.Zero) return false;
            bmp = CreateCompatibleBitmap(screen, SampleWidth, SampleHeight);
            if (bmp == IntPtr.Zero) return false;
            old = SelectObject(mem, bmp);
            if (old == IntPtr.Zero) return false;
            SetStretchBltMode(mem, 3); // COLORONCOLOR
            if (!StretchBlt(mem, 0, 0, SampleWidth, SampleHeight,
                            screen, 0, 0, sw, sh, 0x00CC0020)) return false;
            var header = new BitmapInfo();
            header.bmiHeader.biSize = (uint)Marshal.SizeOf<BitmapInfoHeader>();
            header.bmiHeader.biWidth = SampleWidth;
            header.bmiHeader.biHeight = -SampleHeight; // top-down
            header.bmiHeader.biPlanes = 1;
            header.bmiHeader.biBitCount = 32;
            header.bmiHeader.biCompression = 0;
            return GetDIBits(mem, bmp, 0, SampleHeight, _pixels, ref header, 0) == SampleHeight;
        }
        finally
        {
            if (old != IntPtr.Zero && mem != IntPtr.Zero) SelectObject(mem, old);
            if (bmp != IntPtr.Zero) DeleteObject(bmp);
            if (mem != IntPtr.Zero) DeleteDC(mem);
            ReleaseDC(IntPtr.Zero, screen);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfoHeader
    {
        public uint biSize;
        public int biWidth, biHeight;
        public ushort biPlanes, biBitCount;
        public uint biCompression, biSizeImage;
        public int biXPelsPerMeter, biYPelsPerMeter;
        public uint biClrUsed, biClrImportant;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct BitmapInfo
    {
        public BitmapInfoHeader bmiHeader;
        public uint bmiColors;
    }
    [DllImport("user32.dll")] private static extern int GetSystemMetrics(int nIndex);
    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int w, int h);
    [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
    [DllImport("gdi32.dll")] private static extern int SetStretchBltMode(IntPtr hdc, int mode);
    [DllImport("gdi32.dll")] private static extern bool StretchBlt(IntPtr dst, int dx, int dy, int dw, int dh,
        IntPtr src, int sx, int sy, int sw, int sh, uint rop);
    [DllImport("gdi32.dll")] private static extern int GetDIBits(IntPtr hdc, IntPtr bmp,
        uint start, int lines, [Out] byte[] pixels, ref BitmapInfo info, uint usage);
}
