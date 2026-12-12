using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GlassmorphismDemo.Wpf;

/// <summary>
/// 场景配色：三个色球 + 底色 + 强调色。
/// </summary>
public sealed record GlassPalette(
    Color OrbOne,
    Color OrbTwo,
    Color OrbThree,
    Color SceneBase,
    Color Accent);

public static class GlassPalettes
{
    public static GlassPalette Aurora { get; } = new(
        Color.FromRgb(0x7C, 0x6C, 0xFF),
        Color.FromRgb(0xFF, 0x8E, 0xC7),
        Color.FromRgb(0x63, 0xE6, 0xBE),
        Color.FromRgb(0xD9, 0xE4, 0xFF),
        Color.FromRgb(0x6D, 0x5D, 0xFC));

    public static GlassPalette Sunset { get; } = new(
        Color.FromRgb(0xFF, 0x7A, 0x59),
        Color.FromRgb(0xFF, 0xC8, 0x57),
        Color.FromRgb(0xFF, 0x5F, 0xA2),
        Color.FromRgb(0xFF, 0xE1, 0xCF),
        Color.FromRgb(0xF2, 0x5F, 0x4B));

    public static GlassPalette Ocean { get; } = new(
        Color.FromRgb(0x28, 0x78, 0xFF),
        Color.FromRgb(0x28, 0xD7, 0xD0),
        Color.FromRgb(0x77, 0x5C, 0xFF),
        Color.FromRgb(0xC9, 0xE9, 0xFF),
        Color.FromRgb(0x14, 0x79, 0xE8));
}

/// <summary>
/// 合成一张高饱和的模糊背景：底色渐变 + 三个色球 + 网格 + 噪点。
/// 背景在这里已经糊过，卡片只需要叠一层很淡的白，不再自己模糊。
/// </summary>
public static class GlassScene
{
    private const double OrbBlurRadius = 58;
    private const double GridSize = 56;

    /// <summary>
    /// 网页版靠 backdrop-filter: saturate(150%) 把卡片背后的颜色提亮，WPF 没有这个能力，
    /// 所以在合成背景时就把饱和度一起烤进去。
    /// </summary>
    private const double Saturation = 1.5;

    public static Brush Create(double width, double height, GlassPalette palette, double dpiScale)
    {
        if (width < 2 || height < 2)
        {
            return CreateFallback(palette);
        }

        var canvas = new Canvas
        {
            Width = width,
            Height = height,
            ClipToBounds = true
        };

        canvas.Children.Add(CreateBase(width, height, palette));
        canvas.Children.Add(CreateOrb(palette.OrbOne, 0.82, -0.06 * width, -0.10 * height, Math.Max(360, 0.44 * width)));
        canvas.Children.Add(CreateOrb(palette.OrbTwo, 0.82, 1.10 * width - Math.Max(340, 0.40 * width), 0.08 * height, Math.Max(340, 0.40 * width)));
        canvas.Children.Add(CreateOrb(palette.OrbThree, 0.56, 0.28 * width, 1.24 * height - Math.Max(400, 0.46 * width), Math.Max(400, 0.46 * width)));
        canvas.Children.Add(CreateGridLayer(width, height));
        canvas.Children.Add(CreateNoiseLayer(width, height));

        canvas.Measure(new Size(width, height));
        canvas.Arrange(new Rect(0, 0, width, height));
        canvas.UpdateLayout();

        var target = new RenderTargetBitmap(
            (int)Math.Ceiling(width * dpiScale),
            (int)Math.Ceiling(height * dpiScale),
            96 * dpiScale,
            96 * dpiScale,
            PixelFormats.Pbgra32);
        target.Render(canvas);
        target.Freeze();

        var brush = new ImageBrush(Saturate(target, Saturation))
        {
            Stretch = Stretch.Fill,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top
        };
        brush.Freeze();
        return brush;
    }

    private static ImageSource Saturate(RenderTargetBitmap source, double saturation)
    {
        int width = source.PixelWidth;
        int height = source.PixelHeight;
        int stride = width * 4;

        var pixels = new byte[stride * height];
        source.CopyPixels(pixels, stride, 0);

        // 场景全程画在不透明底色上，alpha 恒为 255，预乘不会带来误差。
        for (int index = 0; index < pixels.Length; index += 4)
        {
            double blue = pixels[index];
            double green = pixels[index + 1];
            double red = pixels[index + 2];
            double luma = 0.2126 * red + 0.7152 * green + 0.0722 * blue;

            pixels[index] = Clamp(luma + (blue - luma) * saturation);
            pixels[index + 1] = Clamp(luma + (green - luma) * saturation);
            pixels[index + 2] = Clamp(luma + (red - luma) * saturation);
        }

        var target = new WriteableBitmap(width, height, source.DpiX, source.DpiY, PixelFormats.Pbgra32, null);
        target.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
        target.Freeze();
        return target;
    }

    private static byte Clamp(double value) => value switch
    {
        <= 0 => 0,
        >= 255 => 255,
        _ => (byte)Math.Round(value)
    };

    private static UIElement CreateBase(double width, double height, GlassPalette palette)
    {
        var gradient = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1)
        };
        gradient.GradientStops.Add(new GradientStop(palette.SceneBase, 0));
        gradient.GradientStops.Add(new GradientStop(Color.FromRgb(0xF5, 0xF3, 0xFF), 0.52));
        gradient.GradientStops.Add(new GradientStop(Color.FromRgb(0xE6, 0xF7, 0xFF), 1));

        var glow = new RadialGradientBrush
        {
            Center = new Point(0.18, 0.16),
            GradientOrigin = new Point(0.18, 0.16),
            RadiusX = 0.28,
            RadiusY = 0.28
        };
        glow.GradientStops.Add(new GradientStop(Color.FromArgb(0xE6, 0xFF, 0xFF, 0xFF), 0));
        glow.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF), 1));

        var layer = new Grid { Width = width, Height = height };
        layer.Children.Add(new Rectangle { Fill = gradient });
        layer.Children.Add(new Rectangle { Fill = glow });
        return layer;
    }

    private static UIElement CreateOrb(Color color, double opacity, double left, double top, double diameter)
    {
        var orb = new Ellipse
        {
            Width = diameter,
            Height = diameter,
            Fill = new SolidColorBrush(color),
            Opacity = opacity,
            Effect = new BlurEffect
            {
                Radius = OrbBlurRadius,
                KernelType = KernelType.Gaussian
            }
        };

        Canvas.SetLeft(orb, left);
        Canvas.SetTop(orb, top);
        return orb;
    }

    private static UIElement CreateGridLayer(double width, double height)
    {
        var line = new SolidColorBrush(Color.FromArgb(0xB3, 0xFF, 0xFF, 0xFF));

        var drawing = new DrawingGroup();
        using (var context = drawing.Open())
        {
            context.DrawRectangle(line, null, new Rect(0, 0, GridSize, 1));
            context.DrawRectangle(line, null, new Rect(0, 0, 1, GridSize));
        }

        var brush = new DrawingBrush
        {
            Drawing = drawing,
            TileMode = TileMode.Tile,
            ViewportUnits = BrushMappingMode.Absolute,
            Viewport = new Rect(0, 0, GridSize, GridSize),
            Stretch = Stretch.None,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top
        };

        return new Rectangle
        {
            Width = width,
            Height = height,
            Fill = brush,
            Opacity = 0.10,
            OpacityMask = new LinearGradientBrush(
                Colors.Black,
                Colors.Transparent,
                new Point(0, 0),
                new Point(0, 0.82))
        };
    }

    private static UIElement CreateNoiseLayer(double width, double height)
    {
        const int size = 180;

        var bitmap = new WriteableBitmap(size, size, 96, 96, PixelFormats.Bgra32, null);
        var pixels = new byte[size * size * 4];
        // 固定种子：窗口缩放重绘时噪点不跟着跳。
        var random = new Random(20261209);
        for (int index = 0; index < pixels.Length; index += 4)
        {
            byte value = (byte)random.Next(256);
            pixels[index] = value;
            pixels[index + 1] = value;
            pixels[index + 2] = value;
            pixels[index + 3] = 0xBF;
        }

        bitmap.WritePixels(new Int32Rect(0, 0, size, size), pixels, size * 4, 0);
        bitmap.Freeze();

        var brush = new ImageBrush(bitmap)
        {
            TileMode = TileMode.Tile,
            ViewportUnits = BrushMappingMode.Absolute,
            Viewport = new Rect(0, 0, size, size),
            Stretch = Stretch.None,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top
        };

        return new Rectangle
        {
            Width = width,
            Height = height,
            Fill = brush,
            Opacity = 0.05
        };
    }

    private static Brush CreateFallback(GlassPalette palette)
    {
        var brush = new LinearGradientBrush(
            palette.SceneBase,
            Colors.White,
            new Point(0, 0),
            new Point(1, 1));
        brush.Freeze();
        return brush;
    }
}
