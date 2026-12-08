using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 文字提示。Content 是被包裹的触发元素，Text / TipContent 是提示内容。
/// </summary>
public class VTooltip : VPopupBase
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(VTooltip), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty TipContentProperty = DependencyProperty.Register(
        nameof(TipContent), typeof(object), typeof(VTooltip), new PropertyMetadata(null));

    static VTooltip()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTooltip),
            new FrameworkPropertyMetadata(typeof(VPopupBase)));
    }

    public VTooltip()
    {
        Trigger = VPopupTrigger.Hover;
    }

    /// <summary>
    /// 纯文字提示。
    /// </summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// 富内容提示，设置后覆盖 Text。
    /// </summary>
    public object? TipContent
    {
        get => GetValue(TipContentProperty);
        set => SetValue(TipContentProperty, value);
    }

    protected override object? BuildPopupContent()
    {
        if (TipContent is not null)
            return TipContent;

        var text = new TextBlock
        {
            Text = Text,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 260
        };

        text.SetResourceReference(TextBlock.ForegroundProperty, ForegroundResourceKey);
        return text;
    }

    private string ForegroundResourceKey => PopupEffect == VPopupEffect.Dark ? "VicowayOnPrimaryBrush" : "VicowayRegularTextBrush";
}

/// <summary>
/// 弹出框。Content 是被包裹的触发元素，Title + Body 是弹出内容。
/// </summary>
public class VPopover : VPopupBase
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(VPopover), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty BodyProperty = DependencyProperty.Register(
        nameof(Body), typeof(object), typeof(VPopover), new PropertyMetadata(null));

    public static readonly DependencyProperty BoxWidthProperty = DependencyProperty.Register(
        nameof(BoxWidth), typeof(double), typeof(VPopover), new PropertyMetadata(200d));

    static VPopover()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VPopover),
            new FrameworkPropertyMetadata(typeof(VPopupBase)));
    }

    public VPopover()
    {
        Trigger = VPopupTrigger.Click;
        PopupEffect = VPopupEffect.Light;
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// 弹出内容，可以是文字或任意 UI。
    /// </summary>
    public object? Body
    {
        get => GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public double BoxWidth
    {
        get => (double)GetValue(BoxWidthProperty);
        set => SetValue(BoxWidthProperty, value);
    }

    protected override object? BuildPopupContent()
    {
        var panel = new StackPanel { Width = BoxWidth };

        if (!string.IsNullOrEmpty(Title))
        {
            var title = new TextBlock
            {
                Text = Title,
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 8)
            };
            title.SetResourceReference(TextBlock.ForegroundProperty, "VicowayTextBrush");
            panel.Children.Add(title);
        }

        panel.Children.Add(CreateBodyPresenter());
        return panel;
    }

    private UIElement CreateBodyPresenter()
    {
        if (Body is null)
        {
            return new TextBlock { Text = string.Empty };
        }

        if (Body is string text)
        {
            var block = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap };
            block.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
            return block;
        }

        return new ContentPresenter { Content = Body };
    }
}

/// <summary>
/// 气泡确认框。Content 是被包裹的触发元素，Message 是确认文案。
/// </summary>
public class VPopconfirm : VPopover
{
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message), typeof(string), typeof(VPopconfirm), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ConfirmTextProperty = DependencyProperty.Register(
        nameof(ConfirmText), typeof(string), typeof(VPopconfirm), new PropertyMetadata("确定"));

    public static readonly DependencyProperty CancelTextProperty = DependencyProperty.Register(
        nameof(CancelText), typeof(string), typeof(VPopconfirm), new PropertyMetadata("取消"));

    private bool _answered;

    static VPopconfirm()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VPopconfirm),
            new FrameworkPropertyMetadata(typeof(VPopupBase)));
    }

    public VPopconfirm()
    {
        Trigger = VPopupTrigger.Click;
        PopupEffect = VPopupEffect.Light;
        BoxWidth = 220;
    }

    /// <summary>
    /// 确认后触发，参数为是否点了确定。
    /// </summary>
    public event EventHandler<bool>? Confirmed;

    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public string ConfirmText
    {
        get => (string)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    public string CancelText
    {
        get => (string)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    protected override object? BuildPopupContent()
    {
        _answered = false;
        var panel = new StackPanel { Width = BoxWidth };

        var message = new TextBlock
        {
            Text = Message,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 12)
        };
        message.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        panel.Children.Add(message);

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        var cancel = new VButton
        {
            Content = CancelText,
            Size = VSize.Small,
            Margin = new Thickness(0, 0, 8, 0)
        };

        var confirm = new VButton
        {
            Content = ConfirmText,
            Type = VButtonType.Primary,
            Size = VSize.Small
        };

        cancel.Click += (_, _) => Answer(false);
        confirm.Click += (_, _) => Answer(true);

        buttons.Children.Add(cancel);
        buttons.Children.Add(confirm);
        panel.Children.Add(buttons);
        return panel;
    }

    private void Answer(bool confirmed)
    {
        if (_answered)
            return;

        _answered = true;
        Close();
        Confirmed?.Invoke(this, confirmed);
    }
}
