using System.Windows;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Demo.Views;

public partial class NotificationPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["不同状态"] = @"VNotification.Success(""成功"", ""这是一条成功的提示消息"");
VNotification.Warning(""警告"", ""这是一条警告的提示消息"");
VNotification.Info(""消息"", ""这是一条消息的提示消息"");
VNotification.Error(""错误"", ""这是一条错误的提示消息"");",
        ["弹出位置"] = @"// position: TopRight(默认) / TopLeft / BottomRight / BottomLeft
VNotification.Show(""自定义位置"", ""右上角弹出的消息"");
VNotification.Show(""自定义位置"", ""右下角弹出的消息"",
    position: VNotificationPosition.BottomRight);
VNotification.Show(""自定义位置"", ""左下角弹出的消息"",
    position: VNotificationPosition.BottomLeft);",
        ["不自动关闭与偏移"] = @"// duration = 0 不自动关闭；offset 为距屏幕边缘的偏移
VNotification.Show(""提示"", ""这条不会自动关闭"", duration: 0);
VNotification.Show(""偏移"", ""距顶部 120"", offset: 120);

VNotification.CloseAll();"
    };

    public NotificationPage() => InitializeComponent();

    private void Success_Click(object sender, RoutedEventArgs e)
        => VNotification.Success("成功", "这是一条成功的提示消息");

    private void Warning_Click(object sender, RoutedEventArgs e)
        => VNotification.Warning("警告", "这是一条警告的提示消息");

    private void Info_Click(object sender, RoutedEventArgs e)
        => VNotification.Info("消息", "这是一条消息的提示消息");

    private void Error_Click(object sender, RoutedEventArgs e)
        => VNotification.Error("错误", "这是一条错误的提示消息");

    private void TopRight_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("自定义位置", "右上角弹出的消息");

    private void TopLeft_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("自定义位置", "左上角弹出的消息", position: VNotificationPosition.TopLeft);

    private void BottomRight_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("自定义位置", "右下角弹出的消息", position: VNotificationPosition.BottomRight);

    private void BottomLeft_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("自定义位置", "左下角弹出的消息", position: VNotificationPosition.BottomLeft);

    private void Persistent_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("提示", "这是一条不会自动关闭的通知，可以点 × 关闭", duration: 0);

    private void Offset_Click(object sender, RoutedEventArgs e)
        => VNotification.Show("偏移", "距屏幕顶部 120 像素", offset: 120);

    private void CloseAll_Click(object sender, RoutedEventArgs e) => VNotification.CloseAll();
}
