using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class CarouselPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<!-- 默认 hover 指示器触发 -->
<co:VCarousel Height=""150"">
    <co:VCarouselItem Background=""#D3DCE6"">
        <TextBlock Text=""1"" FontSize=""18"" HorizontalAlignment=""Center"" VerticalAlignment=""Center"" />
    </co:VCarouselItem>
    <co:VCarouselItem Background=""#99A9BF""> ... </co:VCarouselItem>
</co:VCarousel>

<!-- click 指示器触发 -->
<co:VCarousel Height=""150"" Trigger=""Click"">
    ...
</co:VCarousel>",
        ["指示器位置"] = @"<!-- 指示器显示在容器外部 -->
<co:VCarousel Height=""120"" IndicatorPosition=""Outside"">
    ...
</co:VCarousel>

<!-- 不显示指示器 -->
<co:VCarousel Height=""120"" IndicatorPosition=""None"">
    ...
</co:VCarousel>",
        ["切换箭头"] = @"<!-- arrow: Hover(默认) / Always / Never -->
<co:VCarousel Height=""150"" Arrow=""Always"" Interval=""5000"">
    ...
</co:VCarousel>",
        ["卡片化"] = @"<co:VCarousel Height=""180"" Type=""Card"" Interval=""4000"">
    <co:VCarouselItem Background=""#D3DCE6""> ... </co:VCarouselItem>
    <!-- 共 6 页 -->
</co:VCarousel>",
        ["竖向切换"] = @"<co:VCarousel Height=""180"" Direction=""Vertical"" Arrow=""Always"">
    <co:VCarouselItem Background=""#D3DCE6""> ... </co:VCarouselItem>
    <co:VCarouselItem Background=""#99A9BF""> ... </co:VCarouselItem>
    <co:VCarouselItem Background=""#D3DCE6""> ... </co:VCarouselItem>
</co:VCarousel>"
    };

    public CarouselPage() => InitializeComponent();
}
