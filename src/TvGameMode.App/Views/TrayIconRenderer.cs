using System.Drawing;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TvGameMode.App.ViewModels.Common;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Pen = System.Windows.Media.Pen;
using Point = System.Windows.Point;

namespace TvGameMode.App.Views;

public static class TrayIconRenderer
{
    private const int PixelSize = 32;
    private const double Dpi = 96;
    private const double BackgroundRadius = 8;
    private const double GlyphScale = 0.75;
    private const double GlyphOffset = 7;
    private const double GlyphThickness = 2.4;
    private const double DimmedOpacity = 0.45;

    public static Icon Render(DeviceIcon icon, bool isDimmed)
    {
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
            Draw(context, icon, isDimmed);

        var bitmap = new RenderTargetBitmap(PixelSize, PixelSize, Dpi, Dpi, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        return IconFile.FromPng(Encode(bitmap), PixelSize);
    }

    private static byte[] Encode(BitmapSource bitmap)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    private static void Draw(DrawingContext context, DeviceIcon icon, bool isDimmed)
    {
        if (isDimmed)
            context.PushOpacity(DimmedOpacity);

        var background = (Brush)Application.Current.FindResource("LogoBrush");
        context.DrawRoundedRectangle(background, null, new Rect(new Point(0, 0), new System.Windows.Size(PixelSize, PixelSize)), BackgroundRadius, BackgroundRadius);
        context.PushTransform(new TranslateTransform(GlyphOffset, GlyphOffset));
        context.PushTransform(new ScaleTransform(GlyphScale, GlyphScale));
        var geometry = (Geometry)Application.Current.FindResource("Icon" + icon);
        var pen = new Pen(Brushes.White, GlyphThickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        context.DrawGeometry(null, pen, geometry);
    }
}
