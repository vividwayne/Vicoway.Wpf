namespace Vicoway.Wpf.Demo.Views;

public partial class DividerPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<TextBlock Text=""青春是一个短暂的美梦，当你醒来时，它早已消失无踪。"" />

<co:VDivider />

<TextBlock Text=""少量的邪恶足以抵消全部高贵的品质，害得人声名狼藉。"" />",
        ["设置文案"] = @"<!-- content-position: Left / Center(默认) / Right -->
<co:VDivider Content=""少年包青天"" ContentPosition=""Left"" />

<!-- 线上也可以放任意内容 -->
<co:VDivider>
    <Path Data=""M 6,1 L 6,7 M 6,7 L 3,11 L 9,11 Z M 1,11 L 11,11""
          Stroke=""{DynamicResource VicowayPrimaryBrush}"" Width=""16"" Height=""16"" Stretch=""Uniform"" />
</co:VDivider>

<co:VDivider Content=""阿里云"" ContentPosition=""Right"" />",
        ["垂直分割"] = @"<StackPanel Orientation=""Horizontal"">
    <TextBlock Text=""雨纷纷"" VerticalAlignment=""Center"" />
    <co:VDivider Direction=""Vertical"" Margin=""16,0"" />
    <TextBlock Text=""旧故里"" VerticalAlignment=""Center"" />
    <co:VDivider Direction=""Vertical"" Margin=""16,0"" />
    <TextBlock Text=""草木深"" VerticalAlignment=""Center"" />
</StackPanel>"
    };

    public DividerPage() => InitializeComponent();
}
