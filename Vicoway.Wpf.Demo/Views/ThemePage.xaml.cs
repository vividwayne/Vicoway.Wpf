using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

/// <summary>
/// 主题页：配色、玻璃质感、背景氛围三个维度自由搭配。改动直接作用在整个应用上。
/// </summary>
public partial class ThemePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["配色"] = @"// 7 套配色，都只覆盖颜色令牌
ThemeManager.ApplyTheme(ThemeMode.Light);
ThemeManager.ApplyTheme(ThemeMode.Dark);
ThemeManager.ApplyTheme(ThemeMode.HighContrast);
ThemeManager.ApplyTheme(ThemeMode.Warm);      // 暖色
ThemeManager.ApplyTheme(ThemeMode.Forest);    // 护眼绿
ThemeManager.ApplyTheme(ThemeMode.Nord);      // 冷蓝灰
ThemeManager.ApplyTheme(ThemeMode.Mono);      // 极简灰",
        ["玻璃质感"] = @"// 玻璃和配色是正交的：深色配色 + 玻璃 = 深色玻璃
ThemeManager.ApplyGlass(GlassOptions.Standard, GlassBackdrop.Aurora);
ThemeManager.ApplyGlass(GlassOptions.Clear);     // 通透
ThemeManager.ApplyGlass(GlassOptions.Heavy);     // 厚重
ThemeManager.ApplyGlass(null);                   // 关掉玻璃

// 五个维度都能单独调，再调一次就是替换画刷，控件立即生效
ThemeManager.ApplyGlass(new GlassOptions
{
    Opacity = 0.35,        // 表面不透明度
    InputOpacity = 0.55,   // 输入框不透明度（要更实，保证文字可读）
    Frost = 0.5,           // 磨砂颗粒
    Edge = 0.6,            // 描边高光
    Shadow = 0.5           // 投影
}, GlassBackdrop.Sunset);",
        ["背景氛围"] = @"// 窗口用背景画刷铺上，玻璃表面才能透出来
<Window Background=""{DynamicResource VicowayGlassBackdropBrush}"" />"
    };

    private bool _syncing;

    public ThemePage()
    {
        InitializeComponent();
        SyncFromManager();
    }

    private void SyncFromManager()
    {
        _syncing = true;
        try
        {
            var options = ThemeManager.CurrentGlass ?? GlassOptions.Standard;
            GlassSwitch.IsChecked = ThemeManager.CurrentGlass is not null;
            OpacityKnob.Value = options.Opacity;
            InputOpacityKnob.Value = options.InputOpacity;
            FrostKnob.Value = options.Frost;
            EdgeKnob.Value = options.Edge;
            ShadowKnob.Value = options.Shadow;
        }
        finally
        {
            _syncing = false;
        }
    }

    private void Palette_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string tag } && Enum.TryParse(tag, out ThemeMode mode))
            ThemeManager.ApplyTheme(mode);

        ApplyBackdrop();
    }

    private void Preset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string tag })
            return;

        var options = tag switch
        {
            "Clear" => GlassOptions.Clear,
            "Heavy" => GlassOptions.Heavy,
            _ => GlassOptions.Standard
        };

        _syncing = true;
        try
        {
            OpacityKnob.Value = options.Opacity;
            InputOpacityKnob.Value = options.InputOpacity;
            FrostKnob.Value = options.Frost;
            EdgeKnob.Value = options.Edge;
            ShadowKnob.Value = options.Shadow;
            GlassSwitch.IsChecked = true;
        }
        finally
        {
            _syncing = false;
        }

        Apply();
    }

    private void GlassSwitch_Changed(object sender, RoutedEventArgs e) => Apply();

    private void Knob_Changed(object sender, RoutedPropertyChangedEventArgs<double> e) => Apply();

    private void Backdrop_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string tag } && Enum.TryParse(tag, out GlassBackdrop backdrop))
        {
            ThemeManager.ApplyGlass(ThemeManager.CurrentGlass ?? GlassOptions.Standard, backdrop);
            ApplyBackdrop();
        }
    }

    private void Apply()
    {
        if (_syncing)
            return;

        if (GlassSwitch.IsChecked != true)
        {
            ThemeManager.ApplyGlass(null);
            ApplyBackdrop();
            return;
        }

        ThemeManager.ApplyGlass(new GlassOptions
        {
            Opacity = OpacityKnob.Value,
            InputOpacity = InputOpacityKnob.Value,
            Frost = FrostKnob.Value,
            Edge = EdgeKnob.Value,
            Shadow = ShadowKnob.Value
        }, ThemeManager.CurrentBackdrop);

        ApplyBackdrop();
    }

    /// <summary>把窗口背景换成玻璃背景画刷；没开玻璃时交还给主题。</summary>
    private void ApplyBackdrop()
    {
        if (Window.GetWindow(this) is not MainWindow window)
            return;

        if (ThemeManager.CurrentGlass is null)
        {
            window.ClearValue(BackgroundProperty);
            return;
        }

        if (Application.Current.TryFindResource("VicowayGlassBackdropBrush") is Brush backdrop)
            window.Background = backdrop;

    }
}
