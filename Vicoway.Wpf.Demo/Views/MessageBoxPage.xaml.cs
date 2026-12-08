using System.Windows;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Demo.Views;

public partial class MessageBoxPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["三种形态"] = @"// 提示：只有一个确定按钮
VMessageBox.Alert(""操作已完成"", ""提示"");

// 确认：回调参数是是否点了确定
VMessageBox.Confirm(""确认删除该记录吗？"", ""提示"", confirmed =>
{
    VMessage.Info(confirmed ? ""已删除"" : ""已取消"");
});

// 输入：回调参数是输入内容，取消时为 null
VMessageBox.Prompt(""请输入新的名称"", ""重命名"", text =>
{
    if (text is not null) VMessage.Success($""新名称：{text}"");
});",
        ["不同状态图标"] = @"// 第三个参数控制图标与配色
VMessageBox.Alert(""保存成功"", ""成功"", VToastType.Success);
VMessageBox.Alert(""磁盘空间不足"", ""警告"", VToastType.Warning);
VMessageBox.Alert(""连接超时"", ""错误"", VToastType.Error);"
    };

    public MessageBoxPage() => InitializeComponent();

    private void Alert_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Alert("操作已完成，这是一条提示信息。", "提示", closed: () => VMessage.Info("Alert 已关闭"));

    private void Confirm_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Confirm("确认删除该记录吗？此操作不可撤销。", "确认",
            confirmed => VMessage.Info(confirmed ? "已确认删除" : "已取消"));

    private void Prompt_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Prompt("请输入新的名称：", "重命名", text =>
        {
            if (text is null)
                VMessage.Info("已取消");
            else
                VMessage.Success($"新名称：{text}");
        }, "未命名文件");

    private void Success_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Alert("保存成功。", "成功", VToastType.Success);

    private void Warning_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Alert("磁盘空间不足，请清理后再试。", "警告", VToastType.Warning);

    private void Error_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Alert("连接超时，请检查网络。", "错误", VToastType.Error);
}
