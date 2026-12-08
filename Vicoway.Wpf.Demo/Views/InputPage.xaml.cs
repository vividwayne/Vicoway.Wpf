namespace Vicoway.Wpf.Demo.Views;

public partial class InputPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础输入"] = @"<co:VInput Width=""260"" Placeholder=""请输入内容"" />
<co:VInput Width=""260"" Text=""有值时显示清除图标"" Clearable=""True"" />
<co:VInput Width=""260"" Placeholder=""禁用状态"" IsEnabled=""False"" />",
        ["前后图标"] = @"<co:VInput Width=""320"" Placeholder=""搜索内容"">
    <co:VInput.Prefix>
        <Grid Width=""16"" Height=""16"">
            <Ellipse Stroke=""#909399"" StrokeThickness=""1.3"" />
            <Path Data=""M 11,11 L 15,15"" Stroke=""#909399"" StrokeThickness=""1.3"" />
        </Grid>
    </co:VInput.Prefix>
</co:VInput>

<co:VInput Width=""280"" Text=""12.50"">
    <co:VInput.Suffix>
        <TextBlock Text=""kg"" Foreground=""#909399"" FontSize=""12"" />
    </co:VInput.Suffix>
</co:VInput>",
        ["密码与尺寸"] = @"<co:VPasswordBox Width=""260"" Password=""secret"" />
<co:VInput Width=""240"" Placeholder=""小尺寸"" Size=""Small"" />
<co:VInput Width=""260"" Placeholder=""大尺寸"" Size=""Large"" />"
    };

    public InputPage() => InitializeComponent();
}
