using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 通知卡片。由 VNotification 创建，一般无需直接实例化。
/// </summary>
public class VNotificationCard : ContentControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(VNotificationCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
        nameof(Type), typeof(VToastType), typeof(VNotificationCard), new PropertyMetadata(VToastType.Info));

    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose), typeof(bool), typeof(VNotificationCard), new PropertyMetadata(true));

    private Button? _closeButton;

    static VNotificationCard()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VNotificationCard),
            new FrameworkPropertyMetadata(typeof(VNotificationCard)));
    }

    /// <summary>
    /// 关闭按钮被点击。
    /// </summary>
    public event EventHandler? Closed;

    /// <summary>
    /// 点击通知正文。
    /// </summary>
    public event EventHandler? Clicked;

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public VToastType Type
    {
        get => (VToastType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, value);
    }

    public VNotificationCard()
    {
        // 关闭按钮会自己吃掉点击事件，所以这里不会误触发
        MouseLeftButtonUp += (_, _) => RequestClick();
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClick;

        _closeButton = GetTemplateChild("PART_Close") as Button;
        if (_closeButton is not null)
            _closeButton.Click += OnCloseClick;
    }

    internal void RequestClose() => Closed?.Invoke(this, EventArgs.Empty);

    internal void RequestClick() => Clicked?.Invoke(this, EventArgs.Empty);

    private void OnCloseClick(object sender, RoutedEventArgs e) => RequestClose();
}

/// <summary>
/// 全局通知，从屏幕四角之一弹出。
/// </summary>
public static class VNotification
{
    private const double HostWidth = 330;

    /// <summary>
    /// 显示一条通知。
    /// </summary>
    public static VNotificationCard Show(string title, string message, VToastType type = VToastType.Info,
        int duration = 4500, VNotificationPosition position = VNotificationPosition.TopRight,
        double offset = 0, bool showClose = true)
    {
        var card = new VNotificationCard
        {
            Title = title,
            Content = message,
            Type = type,
            ShowClose = showClose
        };

        card.Closed += (sender, _) =>
        {
            if (sender is VNotificationCard source && source.Tag is VToastHost host)
                host.Remove(source);
        };

        var placement = position switch
        {
            VNotificationPosition.TopLeft => ToastPlacement.TopLeft,
            VNotificationPosition.BottomRight => ToastPlacement.BottomRight,
            VNotificationPosition.BottomLeft => ToastPlacement.BottomLeft,
            _ => ToastPlacement.TopRight
        };

        var target = VToastHost.Get(placement, HostWidth);
        card.Tag = target;
        target.Add(card, duration, offset);
        return card;
    }

    public static VNotificationCard Success(string title, string message, int duration = 4500,
        VNotificationPosition position = VNotificationPosition.TopRight)
        => Show(title, message, VToastType.Success, duration, position);

    public static VNotificationCard Warning(string title, string message, int duration = 4500,
        VNotificationPosition position = VNotificationPosition.TopRight)
        => Show(title, message, VToastType.Warning, duration, position);

    public static VNotificationCard Error(string title, string message, int duration = 4500,
        VNotificationPosition position = VNotificationPosition.TopRight)
        => Show(title, message, VToastType.Error, duration, position);

    public static VNotificationCard Info(string title, string message, int duration = 4500,
        VNotificationPosition position = VNotificationPosition.TopRight)
        => Show(title, message, VToastType.Info, duration, position);

    /// <summary>
    /// 关闭指定通知。
    /// </summary>
    public static void Close(VNotificationCard card) => card.RequestClose();

    /// <summary>
    /// 关闭全部通知。
    /// </summary>
    public static void CloseAll()
    {
        VToastHost.Clear(ToastPlacement.TopRight);
        VToastHost.Clear(ToastPlacement.TopLeft);
        VToastHost.Clear(ToastPlacement.BottomRight);
        VToastHost.Clear(ToastPlacement.BottomLeft);
    }
}
