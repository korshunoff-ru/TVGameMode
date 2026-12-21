using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace TvGameMode.IconGen;

internal static class AppIconRenderer
{
    private const double Dpi = 96;
    private const double GlyphSpan = 24;
    private const double GlyphFill = 0.62;
    private const double CornerRatio = 0.24;
    private const double StrokeRatio = 0.085;
    private const string GradientStart = "#1A9FFF";
    private const string GradientEnd = "#0B66B2";
    private const string TvGeometry = "M4,4 H20 A2,2 0 0 1 22,6 V16 A2,2 0 0 1 20,18 H4 A2,2 0 0 1 2,16 V6 A2,2 0 0 1 4,4 Z M8,20 H16";

    public static byte[] RenderPng(int pixelSize)
    {
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
            Draw(context, pixelSize);

        var bitmap = new RenderTargetBitmap(pixelSize, pixelSize, Dpi, Dpi, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        return Encode(bitmap);
    }

    private static void Draw(DrawingContext context, int pixelSize)
    {
        var corner = pixelSize * CornerRatio;
        context.DrawRoundedRectangle(Background(), null, new Rect(0, 0, pixelSize, pixelSize), corner, corner);
        var scale = pixelSize * GlyphFill / GlyphSpan;
        var offset = pixelSize * (1 - GlyphFill) / 2;
        context.PushTransform(new TranslateTransform(offset, offset));
        context.PushTransform(new ScaleTransform(scale, scale));
        context.DrawGeometry(null, GlyphPen(pixelSize / scale), Geometry.Parse(TvGeometry));
    }

    private static LinearGradientBrush Background() =>
        new(
            (Color)ColorConverter.ConvertFromString(GradientStart),
            (Color)ColorConverter.ConvertFromString(GradientEnd),
            new Point(0, 0),
            new Point(1, 1));

    private static Pen GlyphPen(double unitsPerPixel) =>
        new(Brushes.White, StrokeRatio * unitsPerPixel)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round,
        };

    private static byte[] Encode(BitmapSource bitmap)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }
}
