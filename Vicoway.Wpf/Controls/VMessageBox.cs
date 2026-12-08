using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 消息框，基于 VDialog 组合出 alert / confirm / prompt 三种形态。
/// 回调式 API：关闭后通过回调拿到结果，不做阻塞式等待。
/// </summary>
public static class VMessageBox
{
    private const string InfoIcon = "M 8,0 A 8,8 0 1 1 7.99,0 Z M 8,7.2 L 8,11.6 M 8,4.2 L 8,4.4";
    private const string SuccessIcon = "M 8,0 A 8,8 0 1 1 7.99,0 Z M 4.6,8.2 L 6.9,10.5 L 11.4,5.6";
    private const string WarningIcon = "M 8,1.4 L 15.4,14 L 0.6,14 Z M 8,5.8 L 8,9.8 M 8,11.4 L 8,11.6";
    private const string ErrorIcon = "M 8,0 A 8,8 0 1 1 7.99,0 Z M 5.3,5.3 L 10.7,10.7 M 10.7,5.3 L 5.3,10.7";

    /// <summary>
    /// 只有一个「确定」按钮的提示框。
    /// </summary>
    public static VDialog Alert(string message, string title = "提示", VToastType type = VToastType.Info,
        Action? closed = null, string confirmText = "确定")
    {
        var dialog = Create(message, title, type, 420);

        var confirm = new VButton { Content = confirmText, Type = VButtonType.Primary };
        confirm.Click += (_, _) => dialog.Close(true);

        dialog.Footer = CreateFooter(confirm);
        dialog.Closed += (_, _) => closed?.Invoke();
        dialog.Show();
        return dialog;
    }

    /// <summary>
    /// 确认框，回调参数为是否点了「确定」。
    /// </summary>
    public static VDialog Confirm(string message, string title = "提示", Action<bool>? closed = null,
        string confirmText = "确定", string cancelText = "取消", VToastType type = VToastType.Warning)
    {
        var dialog = Create(message, title, type, 420);

        var cancel = new VButton { Content = cancelText, Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = confirmText, Type = VButtonType.Primary };
        cancel.Click += (_, _) => dialog.Close(false);
        confirm.Click += (_, _) => dialog.Close(true);

        dialog.Footer = CreateFooter(cancel, confirm);
        dialog.Closed += (_, _) => closed?.Invoke(dialog.Result is true);
        dialog.Show();
        return dialog;
    }

    /// <summary>
    /// 输入框，回调参数为输入内容；取消时为 null。
    /// </summary>
    public static VDialog Prompt(string message, string title = "提示", Action<string?>? closed = null,
        string initialText = "", string confirmText = "确定", string cancelText = "取消")
    {
        var dialog = Create(message, title, VToastType.Info, 420);

        var input = new VInput { Text = initialText, Margin = new Thickness(0, 12, 0, 0) };
        if (dialog.Content is Grid panel)
        {
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Grid.SetRow(input, 1);
            Grid.SetColumnSpan(input, 2);
            panel.Children.Add(input);
        }

        var cancel = new VButton { Content = cancelText, Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = confirmText, Type = VButtonType.Primary };
        cancel.Click += (_, _) => dialog.Close(null);
        confirm.Click += (_, _) => dialog.Close(input.Text);

        dialog.Footer = CreateFooter(cancel, confirm);
        dialog.Closed += (_, _) => closed?.Invoke(dialog.Result as string);
        dialog.Show();
        return dialog;
    }

    private static VDialog Create(string message, string title, VToastType type, double width)
    {
        return new VDialog
        {
            Title = title,
            DialogWidth = width,
            Content = CreateContent(message, type)
        };
    }

    private static Grid CreateContent(string message, VToastType type)
    {
        var icon = new Path
        {
            Data = Geometry.Parse(type switch
            {
                VToastType.Success => SuccessIcon,
                VToastType.Warning => WarningIcon,
                VToastType.Error => ErrorIcon,
                _ => InfoIcon
            }),
            StrokeThickness = 1.4,
            StrokeLineJoin = PenLineJoin.Round,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Width = 20,
            Height = 20,
            Stretch = Stretch.Uniform,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 2, 12, 0)
        };

        icon.SetResourceReference(Shape.StrokeProperty, type switch
        {
            VToastType.Success => "VicowaySuccessBrush",
            VToastType.Warning => "VicowayWarningBrush",
            VToastType.Error => "VicowayDangerBrush",
            _ => "VicowayInfoBrush"
        });

        var text = new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 14
        };
        text.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");

        // 用 Grid 的星号列约束文字宽度：横排 StackPanel 会给文字无限宽，
        // 长文本不会换行，直接溢出对话框的固定宽度
        var panel = new Grid();
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        panel.Children.Add(icon);
        Grid.SetColumn(text, 1);
        panel.Children.Add(text);
        return panel;
    }

    private static StackPanel CreateFooter(params UIElement[] buttons)
    {
        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        foreach (var button in buttons)
            footer.Children.Add(button);

        return footer;
    }
}
