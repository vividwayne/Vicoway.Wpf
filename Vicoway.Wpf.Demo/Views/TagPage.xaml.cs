using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class TagPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["标签类型"] = @"<co:VTag Content=""主要"" Type=""Primary"" />
<co:VTag Content=""成功"" Type=""Success"" />
<co:VTag Content=""警告"" Type=""Warning"" />
<co:VTag Content=""危险"" Type=""Danger"" />
<co:VTag Content=""信息"" Type=""Info"" />
<co:VTag Content=""禁用"" Type=""Info"" IsEnabled=""False"" />",
        ["标签尺寸"] = @"<co:VTag Content=""小尺寸"" Size=""Small"" />
<co:VTag Content=""默认尺寸"" />
<co:VTag Content=""大尺寸"" Size=""Large"" />",
        ["可关闭标签"] = @"<WrapPanel x:Name=""ClosableTags"">
    <co:VTag Content=""点击关闭 1"" Closable=""True"" Closed=""Tag_Closed"" />
    <co:VTag Content=""点击关闭 2"" Type=""Success"" Closable=""True"" Closed=""Tag_Closed"" />
    <co:VTag Content=""点击关闭 3"" Type=""Warning"" Closable=""True"" Closed=""Tag_Closed"" />
    <co:VTag Content=""禁用不可关闭"" Type=""Danger"" Closable=""True"" IsEnabled=""False"" />
</WrapPanel>"
    };

    public TagPage() => InitializeComponent();

    private void Tag_Closed(object sender, RoutedEventArgs e)
    {
        if (sender is VTag tag && tag.Parent is Panel panel)
            panel.Children.Remove(tag);
    }
}
