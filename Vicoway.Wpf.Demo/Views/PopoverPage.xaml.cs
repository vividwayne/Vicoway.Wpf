using System.Windows;
using System.Windows.Media;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class PopoverPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["触发方式"] = @"<!-- trigger: Hover / Click / Focus / Manual -->
<co:VPopover Title=""悬停触发"" Trigger=""Hover""
             Body=""鼠标移入按钮时弹出，移出后自动收起。"">
    <co:VButton Content=""hover 激活"" />
</co:VPopover>

<co:VPopover Title=""点击触发"" Trigger=""Click""
             Body=""点击按钮弹出，再次点击或点空白处收起。"">
    <co:VButton Content=""click 激活"" Type=""Primary"" />
</co:VPopover>

<!-- Manual 由 IsOpen 自己控制 -->
<co:VPopover Title=""手动触发"" Trigger=""Manual"">
    <co:VButton Content=""manual 激活"" Click=""Manual_Click"" />
</co:VPopover>",
        ["自定义内容与方位"] = @"<co:VPopover Placement=""TopStart"" Title=""嵌套内容"" BoxWidth=""240"">
    <co:VPopover.Body>
        <StackPanel>
            <TextBlock Text=""Body 可以是任意元素。"" TextWrapping=""Wrap"" />
            <WrapPanel Margin=""0,8,0,0"">
                <co:VTag Content=""标签一"" Type=""Primary"" />
            </WrapPanel>
        </StackPanel>
    </co:VPopover.Body>
    <co:VButton Content=""右上角对齐"" />
</co:VPopover>"
    };

    public PopoverPage() => InitializeComponent();

    private void Manual_Click(object sender, RoutedEventArgs e)
    {
        if (FindParent<VPopover>(sender as DependencyObject) is { } popover)
            popover.IsOpen = !popover.IsOpen;
    }

    private static T? FindParent<T>(DependencyObject? current) where T : DependencyObject
    {
        while (current is not null)
        {
            if (current is T match)
                return match;

            current = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);
        }

        return null;
    }
}
