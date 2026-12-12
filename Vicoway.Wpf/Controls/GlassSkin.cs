using System.Windows;
using System.Windows.Media;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 玻璃质感参数。四个维度都能单独调；配合任意配色主题使用（深色配色 + 玻璃 = 深色玻璃）。
/// </summary>
public sealed record GlassOptions
{
    /// <summary>表面叠加层的不透明度：0 全透，1 实色。</summary>
    public double Opacity { get; init; } = 0.35;

    /// <summary>输入类控件的表面不透明度。要比卡片实一点，保证输入的文字可读。</summary>
    public double InputOpacity { get; init; } = 0.55;

    /// <summary>磨砂颗粒强度：0 无颗粒，1 颗粒明显。</summary>
    public double Frost { get; init; } = 0.5;

    /// <summary>描边高光强度：0 几乎没有描边，1 描边很亮。</summary>
    public double Edge { get; init; } = 0.6;

    /// <summary>投影强度：0 无投影，1 投影很重。</summary>
    public double Shadow { get; init; } = 0.5;

    /// <summary>通透：表面很薄、颗粒很轻。</summary>
    public static GlassOptions Clear { get; } = new()
    {
        Opacity = 0.18, InputOpacity = 0.4, Frost = 0.25, Edge = 0.4, Shadow = 0.3
    };

    /// <summary>标准磨砂。</summary>
    public static GlassOptions Standard { get; } = new();

    /// <summary>厚重：表面更实、颗粒和描边更明显。</summary>
    public static GlassOptions Heavy { get; } = new()
    {
        Opacity = 0.55, InputOpacity = 0.75, Frost = 0.8, Edge = 0.85, Shadow = 0.7
    };
}

/// <summary>窗口背景氛围。玻璃表面靠它透出来。</summary>
public enum GlassBackdrop
{
    /// <summary>不铺背景（由应用自己决定）。</summary>
    None,
    /// <summary>极光：紫 / 粉 / 青。</summary>
    Aurora,
    /// <summary>落日：橙 / 黄 / 玫红。</summary>
    Sunset,
    /// <summary>海洋：蓝 / 青 / 紫。</summary>
    Ocean
}

/// <summary>
/// 按当前配色和参数算出玻璃用到的画刷，交给 <see cref="ThemeManager.ApplyGlass"/> 合并。
/// 表面色取自当前配色的 <c>VicowaySurfaceBrush</c>，所以换配色会自动重算。
/// </summary>
internal static class GlassTuner
{
    /// <summary>磨砂颗粒的落点（8×8 格子里的 1×1 小点，坐标 + 相对强度）。</summary>
    private static readonly (double X, double Y, double Weight)[] GrainPoints =
    {
        (1, 1, 1.0), (4, 2, 0.8), (6, 5, 1.15), (2, 6, 0.75),
        (7, 0, 0.9), (0, 4, 0.7), (3, 4, 0.95), (5, 7, 0.8)
    };

    public static ResourceDictionary Create(GlassOptions options, GlassBackdrop backdrop)
    {
        var application = Application.Current;
        var surface = ReadColor(application, "VicowaySurfaceBrush", Colors.White);
        var fill = ReadColor(application, "VicowayFillBrush", surface);

        var dictionary = new ResourceDictionary
        {
            ["VicowayShadowColor"] = Color.FromRgb(0x1F, 0x23, 0x4A),

            // 表面：沿用配色的表面色，只把不透明度降下来
            ["VicowaySurfaceBrush"] = Solid(surface, options.Opacity),
            ["VicowayFillBrush"] = Solid(fill, Clamp(options.Opacity * 1.15)),
            ["VicowayFillLightBrush"] = Solid(fill, Clamp(options.Opacity * 0.9)),
            ["VicowaySubtleFillBrush"] = Solid(fill, Clamp(options.Opacity * 0.6)),
            ["VicowayAlternatingRowBrush"] = Solid(fill, Clamp(options.Opacity * 0.4)),
            ["VicowayPopupBrush"] = Solid(surface, 0.95),
            ["VicowayLoadingOverlayBrush"] = Solid(surface, 0.7),
            ["VicowayThumbBrush"] = new SolidColorBrush(Colors.White),

            // 描边：统一用白，玻璃的切面高光在浅色和深色玻璃上都成立
            ["VicowayBorderBrush"] = Solid(Colors.White, 0.3 + options.Edge * 0.4),
            ["VicowayBorderLightBrush"] = Solid(Colors.White, 0.24 + options.Edge * 0.34),
            ["VicowayBorderLighterBrush"] = Solid(Colors.White, 0.16 + options.Edge * 0.24),
            ["VicowayBorderHoverBrush"] = Solid(Colors.White, 0.55 + options.Edge * 0.4),

            ["VicowayCardBorderBrush"] = VerticalGradient(
                (0, 0.45 + options.Edge * 0.45),
                (1, 0.2 + options.Edge * 0.25)),
            ["VicowayCardShadowBrush"] = Solid(Color.FromRgb(0x1F, 0x23, 0x4A), Clamp(options.Shadow * 0.4)),
            ["VicowayCardShadowMargin"] = ShadowMargin(options.Shadow),
            ["VicowayCardShadowBlur"] = 16 + options.Shadow * 30,

            // 消息 / 通知卡片的描边
            ["VicowayToastSuccessBorderBrush"] = Solid(Colors.White, 0.3),
            ["VicowayToastWarningBorderBrush"] = Solid(Colors.White, 0.3),
            ["VicowayToastDangerBorderBrush"] = Solid(Colors.White, 0.3),
            ["VicowayToastInfoBorderBrush"] = Solid(Colors.White, 0.3),

            // 磨砂表面：半透明打底 + 颗粒
            ["VicowayGlassSurfaceBrush"] = Frost(surface, options.Opacity, options.Frost),
            ["VicowayGlassInputBrush"] = Frost(surface, options.InputOpacity, options.Frost * 0.85),
            ["VicowayGlassEdgeBrush"] = VerticalGradient(
                (0, 0.25 + options.Edge * 0.6),
                (0.5, 0.15 + options.Edge * 0.4),
                (1, 0.08 + options.Edge * 0.25)),
            ["VicowayGlassEdgeStrongBrush"] = VerticalGradient(
                (0, 0.6 + options.Edge * 0.4),
                (1, 0.35 + options.Edge * 0.4)),
            ["VicowayGlassWindowBrush"] = Solid(surface, 0.9),
            ["VicowayGlassBackdropBrush"] = CreateBackdrop(backdrop, surface)
        };

        return dictionary;
    }

    private static Color ReadColor(Application? application, string key, Color fallback)
        => application?.TryFindResource(key) as SolidColorBrush is { } brush ? brush.Color : fallback;

    private static double Clamp(double value) => Math.Clamp(value, 0, 1);

    private static SolidColorBrush Solid(Color color, double alpha)
    {
        var brush = new SolidColorBrush(Color.FromArgb((byte)Math.Round(Clamp(alpha) * 255), color.R, color.G, color.B));
        brush.Freeze();
        return brush;
    }

    private static LinearGradientBrush VerticalGradient(params (double Offset, double Alpha)[] stops)
    {
        var brush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
        foreach (var (offset, alpha) in stops)
            brush.GradientStops.Add(new GradientStop(Color.FromArgb((byte)Math.Round(Clamp(alpha) * 255), 255, 255, 255), offset));

        brush.Freeze();
        return brush;
    }

    private static Thickness ShadowMargin(double strength)
    {
        var offset = Math.Round(2 + Clamp(strength) * 18, 1);
        return new Thickness(0, offset, 0, -offset);
    }

    /// <summary>磨砂：半透明底 + 8×8 平铺的白色小颗粒。画在 DrawingBrush 里，一次生成到处复用。</summary>
    private static DrawingBrush Frost(Color surface, double alpha, double frost)
    {
        var group = new DrawingGroup();
        group.Children.Add(new GeometryDrawing(
            new SolidColorBrush(Color.FromArgb((byte)Math.Round(Clamp(alpha) * 255), surface.R, surface.G, surface.B)),
            null,
            new RectangleGeometry(new Rect(0, 0, 8, 8))));

        foreach (var (x, y, weight) in GrainPoints)
        {
            var grainAlpha = Clamp(frost * 0.2 * weight);
            if (grainAlpha <= 0)
                continue;

            group.Children.Add(new GeometryDrawing(
                new SolidColorBrush(Color.FromArgb((byte)Math.Round(grainAlpha * 255), 255, 255, 255)),
                null,
                new RectangleGeometry(new Rect(x, y, 1, 1))));
        }

        var brush = new DrawingBrush
        {
            Drawing = group,
            TileMode = TileMode.Tile,
            Viewport = new Rect(0, 0, 8, 8),
            ViewportUnits = BrushMappingMode.Absolute,
            Viewbox = new Rect(0, 0, 8, 8),
            ViewboxUnits = BrushMappingMode.Absolute,
            Stretch = Stretch.None
        };
        brush.Freeze();
        return brush;
    }

    /// <summary>
    /// 窗口背景：底色渐变 + 三个柔边色球。色球用径向渐变直接画，不需要模糊滤镜，
    /// 也不需要像参考项目那样先合成一张位图。
    /// </summary>
    private static Brush CreateBackdrop(GlassBackdrop backdrop, Color surface)
    {
        if (backdrop == GlassBackdrop.None)
            return new SolidColorBrush(surface);

        var (baseStart, baseEnd, orbs) = backdrop switch
        {
            GlassBackdrop.Sunset => (
                Color.FromRgb(0xFF, 0xE1, 0xCF), Color.FromRgb(0xFF, 0xC8, 0x57),
                new[]
                {
                    (Color.FromRgb(0xFF, 0x7A, 0x59), 0.18, 0.22, 0.42),
                    (Color.FromRgb(0xFF, 0x5F, 0xA2), 0.82, 0.28, 0.38),
                    (Color.FromRgb(0xFF, 0xC8, 0x57), 0.55, 0.78, 0.4)
                }),
            GlassBackdrop.Ocean => (
                Color.FromRgb(0xC9, 0xE9, 0xFF), Color.FromRgb(0x28, 0x78, 0xFF),
                new[]
                {
                    (Color.FromRgb(0x28, 0x78, 0xFF), 0.2, 0.25, 0.42),
                    (Color.FromRgb(0x28, 0xD7, 0xD0), 0.8, 0.3, 0.36),
                    (Color.FromRgb(0x77, 0x5C, 0xFF), 0.5, 0.8, 0.4)
                }),
            _ => (
                Color.FromRgb(0xD9, 0xE4, 0xFF), Color.FromRgb(0x63, 0xE6, 0xBE),
                new[]
                {
                    (Color.FromRgb(0x7C, 0x6C, 0xFF), 0.18, 0.22, 0.42),
                    (Color.FromRgb(0xFF, 0x8E, 0xC7), 0.82, 0.26, 0.38),
                    (Color.FromRgb(0x63, 0xE6, 0xBE), 0.55, 0.8, 0.4)
                })
        };

        var group = new DrawingGroup();

        var baseBrush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
        baseBrush.GradientStops.Add(new GradientStop(baseStart, 0));
        baseBrush.GradientStops.Add(new GradientStop(baseEnd, 1));
        group.Children.Add(new GeometryDrawing(baseBrush, null, new RectangleGeometry(new Rect(0, 0, 100, 100))));

        foreach (var (color, x, y, radius) in orbs)
        {
            var orb = new RadialGradientBrush
            {
                Center = new Point(0.5, 0.5),
                GradientOrigin = new Point(0.5, 0.5),
                RadiusX = 0.5,
                RadiusY = 0.5
            };
            orb.GradientStops.Add(new GradientStop(Color.FromArgb(0xE6, color.R, color.G, color.B), 0));
            orb.GradientStops.Add(new GradientStop(Color.FromArgb(0x66, color.R, color.G, color.B), 0.55));
            orb.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, color.R, color.G, color.B), 1));

            group.Children.Add(new GeometryDrawing(
                orb,
                null,
                new EllipseGeometry(new Point(x * 100, y * 100), radius * 100, radius * 100)));
        }

        // 必须显式给 Viewbox：色球会溢出 0~100 的范围（半径 42 的球从 -24 开始），
        // 不指定的话 DrawingBrush 按「画出来的包围盒」映射，底色矩形只铺到窗口中间一块，
        // 外面是透明的，会直接透出桌面
        var brush = new DrawingBrush
        {
            Drawing = group,
            Stretch = Stretch.Fill,
            Viewbox = new Rect(0, 0, 100, 100),
            ViewboxUnits = BrushMappingMode.Absolute,
            Viewport = new Rect(0, 0, 1, 1),
            ViewportUnits = BrushMappingMode.RelativeToBoundingBox
        };
        brush.Freeze();
        return brush;
    }
}
