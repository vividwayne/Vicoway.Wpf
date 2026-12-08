using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Views;

public partial class ComponentsFeedbackPage : UserControl
{
    public ComponentsFeedbackPage() => InitializeComponent();

    private void Success_Click(object sender, RoutedEventArgs e) => VMessage.Success("保存成功");

    private void Warning_Click(object sender, RoutedEventArgs e) => VMessage.Warning("请注意核对数据");

    private void Error_Click(object sender, RoutedEventArgs e) => VMessage.Error("网络异常，请稍后重试");

    private void Info_Click(object sender, RoutedEventArgs e) => VMessage.Info("这是一条消息提示", showClose: true);

    private void Notify_Click(object sender, RoutedEventArgs e)
        => VNotification.Success("审核通过", "「智能手表 Pro」已通过审核，可以发布。");

    private void Dialog_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new VDialog
        {
            Title = "对话框",
            Content = new TextBlock { Text = "这是一段对话框内容，遮罩只盖住内容区，标题栏仍然可以操作。", TextWrapping = TextWrapping.Wrap }
        };
        var close = new VButton { Content = "知道了", Type = VButtonType.Primary };
        close.Click += (_, _) => dialog.Close();
        dialog.Footer = close;
        dialog.Show();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Confirm("此操作将删除该文件, 是否继续?", "提示", confirmed =>
            VMessage.Info(confirmed ? "已确定" : "已取消"));

    private void Prompt_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Prompt("请输入邮箱", "提示", value =>
        {
            if (value is null)
                VMessage.Info("已取消");
            else
                VMessage.Success($"你输入的是：{value}");
        });
}
