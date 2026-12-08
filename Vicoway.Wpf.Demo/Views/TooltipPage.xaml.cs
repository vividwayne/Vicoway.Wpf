namespace Vicoway.Wpf.Demo.Views;

public partial class TooltipPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["九种方向"] = @"<!-- placement: Top / TopStart / TopEnd / Bottom / BottomStart / BottomEnd
                Left / LeftStart / LeftEnd / Right / RightStart / RightEnd -->
<co:VTooltip Text=""Top Center 提示文字"" Placement=""Top"">
    <co:VButton Content=""上边"" />
</co:VTooltip>

<co:VTooltip Text=""Top Left 提示文字"" Placement=""TopStart"">
    <co:VButton Content=""上左"" />
</co:VTooltip>",
        ["深浅主题"] = @"<!-- 默认深色，PopupEffect=""Light"" 切换为浅色 -->
<co:VTooltip Text=""深色提示"" Placement=""Top"">
    <co:VButton Content=""Dark"" />
</co:VTooltip>

<co:VTooltip Text=""浅色提示"" Placement=""Top"" PopupEffect=""Light"">
    <co:VButton Content=""Light"" />
</co:VTooltip>",
        ["富内容提示"] = @"<!-- TipContent 接受任意元素，覆盖 Text -->
<co:VTooltip Placement=""Right"" PopupEffect=""Light"">
    <co:VTooltip.TipContent>
        <StackPanel Width=""180"">
            <TextBlock Text=""多行信息"" FontWeight=""SemiBold"" />
            <TextBlock Text=""第二行说明文字，可以放任意内容。"" TextWrapping=""Wrap"" Margin=""0,4,0,0"" />
        </StackPanel>
    </co:VTooltip.TipContent>
    <co:VButton Content=""悬停看富内容"" Type=""Primary"" />
</co:VTooltip>"
    };

    public TooltipPage() => InitializeComponent();
}
