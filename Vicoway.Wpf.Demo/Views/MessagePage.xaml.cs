using System.Windows;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class MessagePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["不同状态"] = @"VMessage.Success(""恭喜你，这是一条成功消息"");
VMessage.Warning(""警告哦，这是一条警告消息"");
VMessage.Info(""这是一条消息提示"");
VMessage.Error(""错了哦，这是一条错误消息"");",
        ["可关闭与居中"] = @"// showClose 显示关闭按钮；center 让文字居中
VMessage.Show(""这是一条可关闭的提示"", showClose: true);
VMessage.Show(""居中的文字"", center: true);

// 连续调用会自上而下堆叠
VMessage.Success(""第一条"");
VMessage.Warning(""第二条"");
VMessage.Error(""第三条"");",
        ["不自动关闭"] = @"// duration = 0 表示不自动关闭
VMessage.Show(""这条消息不会自动消失"", duration: 0);

// 一次性关闭全部
VMessage.CloseAll();"
    };

    public MessagePage() => InitializeComponent();

    private void Success_Click(object sender, RoutedEventArgs e)
        => VMessage.Success("恭喜你，这是一条成功消息");

    private void Warning_Click(object sender, RoutedEventArgs e)
        => VMessage.Warning("警告哦，这是一条警告消息");

    private void Info_Click(object sender, RoutedEventArgs e)
        => VMessage.Info("这是一条消息提示");

    private void Error_Click(object sender, RoutedEventArgs e)
        => VMessage.Error("错了哦，这是一条错误消息");

    private void Closable_Click(object sender, RoutedEventArgs e)
        => VMessage.Show("这是一条可关闭的提示", showClose: true);

    private void Center_Click(object sender, RoutedEventArgs e)
        => VMessage.Show("居中的文字", center: true);

    private void Batch_Click(object sender, RoutedEventArgs e)
    {
        VMessage.Success("第一条");
        VMessage.Warning("第二条");
        VMessage.Error("第三条");
    }

    private void Persistent_Click(object sender, RoutedEventArgs e)
        => VMessage.Show("这条消息不会自动消失，点右侧 × 或下面的按钮关闭", duration: 0, showClose: true);

    private void CloseAll_Click(object sender, RoutedEventArgs e) => VMessage.CloseAll();
}
