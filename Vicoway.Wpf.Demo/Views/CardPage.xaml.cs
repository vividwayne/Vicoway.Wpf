namespace Vicoway.Wpf.Demo.Views;

public partial class CardPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础卡片"] = @"<co:VCard Header=""仓库信息"" Width=""520"">
    <StackPanel>
        <TextBlock Text=""Yaoud 自动化复核中心"" FontSize=""16"" FontWeight=""SemiBold"" />
        <TextBlock Text=""支持波次、拣货箱和复核任务的基础信息展示。"" />
    </StackPanel>
</co:VCard>",
        ["无标题卡片"] = @"<co:VCard Width=""520"" BodyPadding=""24"">
    <StackPanel Orientation=""Horizontal"">
        <TextBlock Text=""纯手写组件"" FontSize=""15"" FontWeight=""SemiBold"" />
        <TextBlock Text=""无第三方 UI 依赖"" Foreground=""#909399"" />
    </StackPanel>
</co:VCard>",
        ["阴影"] = @"<!-- Shadow：Always（默认）/ Hover / Never -->
<co:VCard Header=""始终显示"" Shadow=""Always"" />
<co:VCard Header=""悬停显示"" Shadow=""Hover"" />
<co:VCard Header=""不显示"" Shadow=""Never"" />"
    };

    public CardPage() => InitializeComponent();
}
