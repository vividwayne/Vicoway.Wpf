namespace Vicoway.Wpf.Demo.Views;

public partial class ProgressPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础进度"] = @"<TextBlock Text=""65%"" />
<co:VProgressBar Width=""520"" Value=""65"" />
<TextBlock Text=""35%"" />
<co:VProgressBar Width=""520"" Value=""35"" Height=""6"" />",
        ["自定义高度"] = @"<co:VProgressBar Width=""520"" Value=""82"" Height=""12"" />
<co:VProgressBar Width=""520"" Value=""48"" Height=""4"" />"
    };

    public ProgressPage() => InitializeComponent();
}
