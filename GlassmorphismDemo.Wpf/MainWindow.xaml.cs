using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace GlassmorphismDemo.Wpf;

public partial class MainWindow : VWindow
{
    private readonly DispatcherTimer _sceneTimer;
    private GlassPalette _palette = GlassPalettes.Aurora;
    private bool _isReady;

    public MainWindow()
    {
        InitializeComponent();

        _sceneTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(120)
        };
        _sceneTimer.Tick += (_, _) =>
        {
            _sceneTimer.Stop();
            UpdateScene();
        };
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // XAML 里写的 SelectedIndex 会在子项解析之前生效，选不中，这里补一次。
        PaletteSelect.SelectedIndex = 0;
        _isReady = true;
        ApplyPalette();
        UpdateScene();
    }

    private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!_isReady)
        {
            return;
        }

        _sceneTimer.Stop();
        _sceneTimer.Start();
    }

    private void PaletteSelect_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (!_isReady || PaletteSelect.SelectedItem is not VSelectItem { Value: string value })
        {
            return;
        }

        _palette = value switch
        {
            "Sunset" => GlassPalettes.Sunset,
            "Ocean" => GlassPalettes.Ocean,
            _ => GlassPalettes.Aurora
        };

        ApplyPalette();
        UpdateScene();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        _isReady = false;
        _palette = GlassPalettes.Aurora;
        PaletteSelect.SelectedIndex = 0;
        _isReady = true;
        ApplyPalette();
        UpdateScene();
    }

    /// <summary>
    /// 强调色令牌跟着场景配色换，控件模板本身不动。
    /// </summary>
    private void ApplyPalette()
    {
        string name = _palette == GlassPalettes.Sunset
            ? "落日"
            : _palette == GlassPalettes.Ocean
                ? "海洋"
                : "极光";

        PaletteTag.Content = name;
        PaletteTag.Type = _palette == GlassPalettes.Aurora
            ? VTagType.Primary
            : VTagType.Info;

        var glass = Application.Current.Resources.MergedDictionaries.FirstOrDefault(dictionary =>
            dictionary.Source?.OriginalString.EndsWith("/Themes/Theme.Glass.xaml", StringComparison.OrdinalIgnoreCase) == true);
        if (glass is null)
        {
            return;
        }

        Color accent = _palette.Accent;
        glass["VicowayPrimaryBrush"] = new SolidColorBrush(accent);
        glass["VicowayPrimaryHoverBrush"] = new SolidColorBrush(Mix(accent, Colors.White, 0.16));
        glass["VicowayPrimaryPressedBrush"] = new SolidColorBrush(Mix(accent, Colors.Black, 0.14));
        glass["VicowayPrimaryLightBrush"] = new SolidColorBrush(WithAlpha(accent, 0.14));
        glass["VicowayPrimaryBorderBrush"] = new SolidColorBrush(WithAlpha(accent, 0.34));
    }

    private void UpdateScene()
    {
        if (ActualWidth < 2 || ActualHeight < 2)
        {
            return;
        }

        double dpiScale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        Background = GlassScene.Create(ActualWidth, ActualHeight, _palette, dpiScale);
        StatusText.Text = $"窗口内合成场景 · {PaletteTag.Content} · 卡片 16% 白 + 渐变描边";
    }

    private static Color Mix(Color color, Color target, double amount) => Color.FromRgb(
        (byte)(color.R + (target.R - color.R) * amount),
        (byte)(color.G + (target.G - color.G) * amount),
        (byte)(color.B + (target.B - color.B) * amount));

    private static Color WithAlpha(Color color, double alpha) => Color.FromArgb(
        (byte)(color.A * alpha),
        color.R,
        color.G,
        color.B);
}
