using System.Windows;
using System.Windows.Controls;
using System.Windows.Shell;

namespace Vicoway.Wpf.Controls;

public class VWindow : Window
{
    public static readonly DependencyProperty CaptionIconProperty = DependencyProperty.Register(
        nameof(CaptionIcon), typeof(object), typeof(VWindow),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure));

    public static readonly DependencyProperty CaptionHeightProperty = DependencyProperty.Register(
        nameof(CaptionHeight), typeof(double), typeof(VWindow),
        new FrameworkPropertyMetadata(44d, FrameworkPropertyMetadataOptions.AffectsMeasure, OnCaptionHeightChanged));

    private Button? _minimizeButton;
    private Button? _maximizeButton;
    private Button? _closeButton;

    public object? CaptionIcon
    {
        get => GetValue(CaptionIconProperty);
        set => SetValue(CaptionIconProperty, value);
    }

    public double CaptionHeight
    {
        get => (double)GetValue(CaptionHeightProperty);
        set => SetValue(CaptionHeightProperty, value);
    }

    /// <summary>
    /// 为 true 时改用系统自带的标题栏，自绘标题栏隐藏。可在窗口显示之后切换。
    /// </summary>
    public static readonly DependencyProperty UseSystemCaptionProperty = DependencyProperty.Register(
        nameof(UseSystemCaption), typeof(bool), typeof(VWindow),
        new FrameworkPropertyMetadata(false, OnUseSystemCaptionChanged));

    public bool UseSystemCaption
    {
        get => (bool)GetValue(UseSystemCaptionProperty);
        set => SetValue(UseSystemCaptionProperty, value);
    }

    public VWindow()
    {
        UseLayoutRounding = true;
        SnapsToDevicePixels = true;
        ApplyCaptionMode();
    }

    private static void OnUseSystemCaptionChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VWindow)sender).ApplyCaptionMode();

    private void ApplyCaptionMode()
    {
        if (UseSystemCaption)
        {
            WindowStyle = WindowStyle.SingleBorderWindow;
            WindowChrome.SetWindowChrome(this, null);
            return;
        }

        WindowStyle = WindowStyle.None;
        WindowChrome.SetWindowChrome(this, new WindowChrome
        {
            CaptionHeight = CaptionHeight,
            ResizeBorderThickness = new Thickness(6),
            GlassFrameThickness = new Thickness(0),
            UseAeroCaptionButtons = false,
            CornerRadius = new CornerRadius(0)
        });
    }

    static VWindow()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VWindow),
            new FrameworkPropertyMetadata(typeof(VWindow)));
    }

    public override void OnApplyTemplate()
    {
        if (_minimizeButton is not null)
            _minimizeButton.Click -= MinimizeWindow;
        if (_maximizeButton is not null)
            _maximizeButton.Click -= MaximizeWindow;
        if (_closeButton is not null)
            _closeButton.Click -= CloseWindow;

        base.OnApplyTemplate();

        _minimizeButton = GetTemplateChild("PART_MinimizeButton") as Button;
        _maximizeButton = GetTemplateChild("PART_MaximizeButton") as Button;
        _closeButton = GetTemplateChild("PART_CloseButton") as Button;

        if (_minimizeButton is not null)
            _minimizeButton.Click += MinimizeWindow;
        if (_maximizeButton is not null)
            _maximizeButton.Click += MaximizeWindow;
        if (_closeButton is not null)
            _closeButton.Click += CloseWindow;
    }

    private void MinimizeWindow(object sender, RoutedEventArgs e)
        => SystemCommands.MinimizeWindow(this);

    private void MaximizeWindow(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
            SystemCommands.RestoreWindow(this);
        else
            SystemCommands.MaximizeWindow(this);
    }

    private void CloseWindow(object sender, RoutedEventArgs e)
        => SystemCommands.CloseWindow(this);

    private static void OnCaptionHeightChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var window = (VWindow)sender;
        if (WindowChrome.GetWindowChrome(window) is { } chrome)
            chrome.CaptionHeight = (double)e.NewValue;
    }
}
