using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 消息提示卡片。由 VMessage 创建，一般无需直接实例化。
/// </summary>
public class VMessageCard : ContentControl
{
    public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
        nameof(Type), typeof(VToastType), typeof(VMessageCard), new PropertyMetadata(VToastType.Info));

    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose), typeof(bool), typeof(VMessageCard), new PropertyMetadata(false));

    public static readonly DependencyProperty IsCenteredProperty = DependencyProperty.Register(
        nameof(IsCentered), typeof(bool), typeof(VMessageCard), new PropertyMetadata(false));

    private Button? _closeButton;

    static VMessageCard()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VMessageCard),
            new FrameworkPropertyMetadata(typeof(VMessageCard)));
    }

    /// <summary>
    /// 关闭按钮被点击。VMessage 通过它把卡片从宿主里移除。
    /// </summary>
    public event EventHandler? Closed;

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

    /// <summary>
    /// 文字是否居中。
    /// </summary>
    public bool IsCentered
    {
        get => (bool)GetValue(IsCenteredProperty);
        set => SetValue(IsCenteredProperty, value);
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

    private void OnCloseClick(object sender, RoutedEventArgs e) => RequestClose();
}

/// <summary>
/// 全局消息提示，从顶部中央出现并按时自动消失。
/// </summary>
public static class VMessage
{
    private const double HostWidth = 380;

    /// <summary>
    /// 显示一条消息。
    /// </summary>
    public static VMessageCard Show(string message, VToastType type = VToastType.Info, int duration = 3000,
        bool showClose = false, bool center = false, double offset = 0)
    {
        var card = new VMessageCard
        {
            Content = message,
            Type = type,
            ShowClose = showClose,
            IsCentered = center
        };

        card.Closed += (sender, _) =>
        {
            if (sender is VMessageCard source && source.Tag is VToastHost host)
                host.Remove(source);
        };

        var target = VToastHost.Get(ToastPlacement.TopCenter, HostWidth);
        card.Tag = target;
        target.Add(card, duration, offset);
        return card;
    }

    public static VMessageCard Success(string message, int duration = 3000, bool showClose = false)
        => Show(message, VToastType.Success, duration, showClose);

    public static VMessageCard Warning(string message, int duration = 3000, bool showClose = false)
        => Show(message, VToastType.Warning, duration, showClose);

    public static VMessageCard Error(string message, int duration = 3000, bool showClose = false)
        => Show(message, VToastType.Error, duration, showClose);

    public static VMessageCard Info(string message, int duration = 3000, bool showClose = false)
        => Show(message, VToastType.Info, duration, showClose);

    /// <summary>
    /// 关闭指定消息。
    /// </summary>
    public static void Close(VMessageCard card) => card.RequestClose();

    /// <summary>
    /// 关闭全部消息。
    /// </summary>
    public static void CloseAll() => VToastHost.Clear(ToastPlacement.TopCenter);
}
