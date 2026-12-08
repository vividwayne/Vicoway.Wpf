using System.Windows;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class BadgePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VBadge Value=""12"">
    <co:VButton Content=""评论"" />
</co:VBadge>
<co:VBadge Value=""3"" Type=""Primary"">
    <co:VButton Content=""回复"" />
</co:VBadge>
<co:VBadge Value=""120"" Max=""99"">
    <co:VButton Content=""消息"" />
</co:VBadge>",
        ["最大值"] = @"<!-- Max 默认 99，超过时显示 “99+” -->
<co:VBadge Value=""10"" Max=""10"">
    <co:VButton Content=""10 / 10"" />
</co:VBadge>
<co:VBadge Value=""120"" Max=""99"">
    <co:VButton Content=""120 / 99"" />
</co:VBadge>",
        ["类型"] = @"<co:VBadge Value=""1"" Type=""Primary"">…</co:VBadge>
<co:VBadge Value=""2"" Type=""Success"">…</co:VBadge>
<co:VBadge Value=""3"" Type=""Warning"">…</co:VBadge>
<co:VBadge Value=""4"" Type=""Danger"">…</co:VBadge>
<co:VBadge Value=""5"" Type=""Info"">…</co:VBadge>",
        ["小圆点"] = @"<co:VBadge IsDot=""True"">
    <co:VButton Content=""通知"" />
</co:VBadge>
<co:VBadge IsDot=""True"" Type=""Success"">…</co:VBadge>
<co:VBadge IsDot=""True"" Hidden=""True"">…</co:VBadge>",
        ["独立使用"] = @"<co:VBadge Value=""8"" />
<co:VBadge Value=""100"" Max=""99"" Type=""Success"" />
<co:VBadge IsDot=""True"" Type=""Warning"" />",
        ["隐藏"] = @"<co:VBadge Value=""99"" Max=""99"" Hidden=""{Binding IsChecked, ElementName=HiddenSwitch}"">
    <co:VButton Content=""消息"" />
</co:VBadge>
<co:VSwitch x:Name=""HiddenSwitch"" IsChecked=""True"" />"
    };

    public BadgePage() => InitializeComponent();

    private void HiddenSwitch_Changed(object sender, RoutedEventArgs e)
    {
        if (FindName("HiddenBadge") is VBadge badge && FindName("HiddenSwitch") is VSwitch toggle)
            badge.Hidden = toggle.IsChecked != true;
    }
}
