namespace Vicoway.Wpf.Demo.Views;

public partial class SliderPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VSlider Width=""320"" Value=""30"" />",
        ["步长与精度"] = @"<!-- Step 吸附间隔，Precision 小数位数 -->
<co:VSlider Minimum=""0"" Maximum=""100"" Step=""10"" Value=""40"" />
<co:VSlider Minimum=""0"" Maximum=""1"" Step=""0.05"" Precision=""2"" Value=""0.35"" />",
        ["数值气泡与禁用"] = @"<!-- 不设 ShowValue 时，悬停 / 拖动 / 聚焦才显示数值 -->
<co:VSlider Value=""60"" ShowValue=""True"" />
<co:VSlider Value=""45"" IsEnabled=""False"" />"
    };

    public SliderPage() => InitializeComponent();
}
