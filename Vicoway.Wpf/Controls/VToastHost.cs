using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 消息 / 通知的承载窗口。每种停靠位置复用一个透明窗口，位置跟随主窗口，卡片按顺序堆叠。
/// </summary>
internal sealed class VToastHost
{
    private static readonly Dictionary<ToastPlacement, VToastHost> Hosts = new();
    private static readonly HashSet<Window> HostWindows = new();
    private static Window? _anchor;

    private readonly ToastPlacement _placement;
    private readonly Window _window;
    private readonly StackPanel _panel;
    private readonly double _width;
    private readonly Dictionary<FrameworkElement, DispatcherTimer> _timers = new();
    private double _offset;

    private VToastHost(ToastPlacement placement, double width)
    {
        _placement = placement;
        _width = width;
        _panel = new StackPanel();

        _window = new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ShowInTaskbar = false,
            ShowActivated = false,
            ResizeMode = ResizeMode.NoResize,
            SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Width = width,
            Content = _panel
        };
        _window.Closed += OnWindowClosed;
        HostWindows.Add(_window);

        // 挂在主窗口下：跟随主窗口层级、最小化时一并隐藏，也不会飘到别的程序上面
        var anchor = Anchor;
        if (anchor is not null)
            _window.Owner = anchor;

        _window.Show();
        Position();
    }

    /// <summary>判断窗口是否是提示宿主窗口（给对话框找宿主窗口时排除用）。</summary>
    internal static bool IsHostWindow(Window window) => HostWindows.Contains(window);

    private static Window? Anchor
    {
        get
        {
            HookAnchor();
            return _anchor;
        }
    }

    public static VToastHost Get(ToastPlacement placement, double width)
    {
        if (!Hosts.TryGetValue(placement, out var host) || !host._window.IsVisible)
        {
            host = new VToastHost(placement, width);
            Hosts[placement] = host;
        }

        return host;
    }

    public void Add(FrameworkElement card, int duration, double offset)
    {
        _offset = offset;
        _panel.Children.Add(card);
        PlayEnter(card);
        Position(offset);

        if (duration <= 0)
            return;

        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(duration) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Remove(card);
        };
        timer.Start();
        _timers[card] = timer;
    }

    public void Remove(FrameworkElement card)
    {
        // 手动关闭时必须把自动关闭定时器停掉，否则它会一直持有卡片和宿主的引用
        if (_timers.Remove(card, out var timer))
            timer.Stop();

        if (!_panel.Children.Contains(card))
            return;

        _panel.Children.Remove(card);

        if (_panel.Children.Count == 0)
        {
            _window.Close();
        }
        else
        {
            Position();
        }
    }

    public void Clear()
    {
        Cleanup();
        _window.Close();
    }

    private void OnWindowClosed(object? sender, EventArgs e) => Cleanup();

    private void Cleanup()
    {
        // 宿主被外部关闭时也要停掉定时器并摘除静态引用
        foreach (var timer in _timers.Values)
            timer.Stop();

        _timers.Clear();
        _panel.Children.Clear();
        HostWindows.Remove(_window);
        if (Hosts.TryGetValue(_placement, out var registered) && ReferenceEquals(registered, this))
            Hosts.Remove(_placement);
    }

    /// <summary>
    /// 关闭指定停靠位置上的全部提示卡。
    /// </summary>
    public static void Clear(ToastPlacement placement)
    {
        if (Hosts.TryGetValue(placement, out var host))
        {
            host.Clear();
            Hosts.Remove(placement);
        }
    }

    /// <summary>
    /// 入场动效：淡入 + 从停靠方向滑入一小段。
    /// </summary>
    private void PlayEnter(FrameworkElement card)
    {
        var duration = TimeSpan.FromMilliseconds(240);
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        var fromY = _placement is ToastPlacement.BottomLeft or ToastPlacement.BottomRight ? 16d : -16d;

        var translate = new TranslateTransform(0, fromY);
        card.RenderTransform = translate;
        card.Opacity = 0;

        card.BeginAnimation(UIElement.OpacityProperty,
            new DoubleAnimation(0, 1, duration) { EasingFunction = ease });

        translate.BeginAnimation(TranslateTransform.YProperty,
            new DoubleAnimation(fromY, 0, duration) { EasingFunction = ease });
    }

    private void Position(double? offset = null)
    {
        if (!_window.IsVisible)
            return;

        _offset = offset ?? _offset;

        // 内容变化后先强制布局，才能拿到新的实际高度
        _window.UpdateLayout();

        var (originX, originY, areaWidth, areaHeight) = GetAnchorRect();
        var height = _window.ActualHeight;

        _window.Left = _placement switch
        {
            ToastPlacement.TopLeft or ToastPlacement.BottomLeft => originX + 16,
            ToastPlacement.TopRight or ToastPlacement.BottomRight => originX + areaWidth - _width - 16,
            _ => originX + (areaWidth - _width) / 2
        };

        _window.Top = _placement is ToastPlacement.BottomLeft or ToastPlacement.BottomRight
            ? originY + areaHeight - height - 16 - _offset
            : originY + 16 + _offset;
    }

    /// <summary>
    /// 主窗口客户区的左上角与尺寸（DIP）。拿不到主窗口时退回屏幕工作区。
    /// </summary>
    private static (double X, double Y, double Width, double Height) GetAnchorRect()
    {
        var owner = Anchor;
        if (owner is not null && owner.IsVisible && owner.ActualWidth > 0)
        {
            var device = owner.PointToScreen(new Point(0, 0));

            // PointToScreen 返回设备像素，高 DPI 下需要换算回 DIP
            var source = PresentationSource.FromVisual(owner);
            var matrix = source?.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;
            var dip = matrix.Transform(device);

            return (dip.X, dip.Y, owner.ActualWidth, owner.ActualHeight);
        }

        var work = SystemParameters.WorkArea;
        return (work.Left, work.Top, work.Width, work.Height);
    }

    /// <summary>
    /// 主窗口移动或改变大小时，提示跟着走。
    /// </summary>
    private static Window? ResolveAnchorWindow()
    {
        var application = Application.Current;
        if (application is null)
            return null;

        if (application.MainWindow is { } main && main.IsVisible && !HostWindows.Contains(main))
            return main;

        // 首个窗口关闭后 MainWindow 会变成 null，不会自动指向后来显示的窗口；
        // 应用里常见的登录页关掉、主界面再显示的流程就靠这里找当前可见的窗口
        return application.Windows.OfType<Window>()
            .LastOrDefault(window => window.IsVisible && window.IsLoaded && !HostWindows.Contains(window));
    }

    private static void HookAnchor()
    {
        var window = ResolveAnchorWindow();
        if (window is null || ReferenceEquals(window, _anchor))
            return;

        if (_anchor is not null)
        {
            _anchor.LocationChanged -= OnAnchorChanged;
            _anchor.SizeChanged -= OnAnchorChanged;
            _anchor.Closed -= OnAnchorClosed;
        }

        _anchor = window;
        _anchor.LocationChanged += OnAnchorChanged;
        _anchor.SizeChanged += OnAnchorChanged;
        _anchor.Closed += OnAnchorClosed;
    }

    private static void OnAnchorClosed(object? sender, EventArgs e)
    {
        if (!ReferenceEquals(sender, _anchor))
            return;

        if (_anchor is not null)
        {
            _anchor.LocationChanged -= OnAnchorChanged;
            _anchor.SizeChanged -= OnAnchorChanged;
            _anchor.Closed -= OnAnchorClosed;
        }
        _anchor = null;
    }

    private static void OnAnchorChanged(object? sender, EventArgs e) => RepositionAll();

    private static void RepositionAll()
    {
        foreach (var host in Hosts.Values)
            host.Position();
    }
}

/// <summary>
/// 提示卡的停靠位置。
/// </summary>
internal enum ToastPlacement
{
    TopCenter,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}
