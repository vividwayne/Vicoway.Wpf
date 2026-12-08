namespace Vicoway.Wpf.Demo.Views;

public partial class ButtonPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["按钮类型"] = @"<co:VButton Content=""默认"" />
<co:VButton Content=""主要"" Type=""Primary"" />
<co:VButton Content=""成功"" Type=""Success"" />
<co:VButton Content=""警告"" Type=""Warning"" />
<co:VButton Content=""危险"" Type=""Danger"" />
<co:VButton Content=""信息"" Type=""Info"" />
<co:VButton Content=""文字"" Type=""Text"" />
<co:VButton Content=""链接"" Type=""Link"" />",
        ["Link 颜色"] = @"<co:VButton Content=""主要链接"" Type=""Link"" LinkColor=""Primary"" />
<co:VButton Content=""成功链接"" Type=""Link"" LinkColor=""Success"" />
<co:VButton Content=""警告链接"" Type=""Link"" LinkColor=""Warning"" />
<co:VButton Content=""危险链接"" Type=""Link"" LinkColor=""Danger"" />
<co:VButton Content=""信息链接"" Type=""Link"" LinkColor=""Info"" />
<co:VButton Content=""禁用链接"" Type=""Link"" IsEnabled=""False"" />",
        ["尺寸与状态"] = @"<co:VButton Content=""小尺寸"" Size=""Small"" />
<co:VButton Content=""默认尺寸"" />
<co:VButton Content=""大尺寸"" Size=""Large"" Type=""Primary"" />
<co:VButton Content=""圆角"" Type=""Primary"" Round=""True"" />
<co:VButton Content=""禁用"" IsEnabled=""False"" />",
        ["加载状态"] = @"<co:VSwitch x:Name=""LoadingSwitch"" IsChecked=""True"" />
<co:VButton Content=""加载中"" Type=""Primary""
           IsLoading=""{Binding IsChecked, ElementName=LoadingSwitch}"" />
<co:VButton Content=""默认按钮"" IsLoading=""True"" />",
        ["图标按钮"] = @"<co:VButton Type=""Primary"" IconOnly=""True"" ToolTip=""搜索"">
    <co:VButton.Icon>
        <Grid Width=""16"" Height=""16"">
            <Ellipse Stroke=""White"" StrokeThickness=""1.4"" />
            <Path Data=""M 11,11 L 15,15"" Stroke=""White"" StrokeThickness=""1.4""
                  StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round"" />
        </Grid>
    </co:VButton.Icon>
</co:VButton>

<co:VButton Content=""搜索"" Type=""Primary"">
    <co:VButton.Icon>
        <Grid Width=""15"" Height=""15"">
            <Ellipse Stroke=""White"" StrokeThickness=""1.4"" />
            <Path Data=""M 10,10 L 14,14"" Stroke=""White"" StrokeThickness=""1.4"" />
        </Grid>
    </co:VButton.Icon>
</co:VButton>"
    };

    public ButtonPage() => InitializeComponent();
}
