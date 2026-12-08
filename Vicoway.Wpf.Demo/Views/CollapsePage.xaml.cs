using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class CollapsePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VCollapse>
    <co:VCollapseItem Header=""一致性 Consistency"" ItemName=""1"" IsExpanded=""True"">
        <TextBlock Text=""与现实生活一致……"" TextWrapping=""Wrap"" />
    </co:VCollapseItem>
    <co:VCollapseItem Header=""反馈 Feedback"" ItemName=""2"">
        <TextBlock Text=""控制反馈……"" TextWrapping=""Wrap"" />
    </co:VCollapseItem>
</co:VCollapse>",
        ["手风琴模式"] = @"<!-- Accordion=true 时同时只展开一项 -->
<co:VCollapse Accordion=""True"">
    <co:VCollapseItem Header=""一致性 Consistency"" ItemName=""1""> ... </co:VCollapseItem>
    <co:VCollapseItem Header=""反馈 Feedback"" ItemName=""2""> ... </co:VCollapseItem>
    <co:VCollapseItem Header=""效率 Efficiency"" ItemName=""3""> ... </co:VCollapseItem>
</co:VCollapse>",
        ["自定义标题"] = @"<co:VCollapseItem ItemName=""a"">
    <co:VCollapseItem.Header>
        <StackPanel Orientation=""Horizontal"">
            <TextBlock Text=""一致性 Consistency"" VerticalAlignment=""Center"" />
            <Path Data=""M 8,1 A 7,7 0 1 1 7.99,1 Z M 8,5 L 8,9""
                  Stroke=""{DynamicResource VicowayPrimaryBrush}"" Width=""14"" Height=""14""
                  Margin=""8,0,0,0"" VerticalAlignment=""Center"" IsHitTestVisible=""False"" />
        </StackPanel>
    </co:VCollapseItem.Header>
    <TextBlock Text=""正文内容"" TextWrapping=""Wrap"" />
</co:VCollapseItem>",
        ["禁用与无箭头"] = @"<co:VCollapse>
    <co:VCollapseItem Header=""正常面板"" ItemName=""1""> ... </co:VCollapseItem>
    <co:VCollapseItem Header=""禁用面板"" ItemName=""2"" IsEnabled=""False""> ... </co:VCollapseItem>
    <co:VCollapseItem Header=""不显示箭头"" ItemName=""3"" ShowToggleIcon=""False""> ... </co:VCollapseItem>
</co:VCollapse>"
    };

    public CollapsePage() => InitializeComponent();
}
