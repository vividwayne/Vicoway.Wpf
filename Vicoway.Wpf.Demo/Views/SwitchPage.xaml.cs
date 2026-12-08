namespace Vicoway.Wpf.Demo.Views;

public partial class SwitchPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VSwitch IsChecked=""True"" />
<co:VSwitch />",
        ["禁用状态"] = @"<co:VSwitch IsChecked=""True"" IsEnabled=""False"" />"
    };

    public SwitchPage() => InitializeComponent();
}
