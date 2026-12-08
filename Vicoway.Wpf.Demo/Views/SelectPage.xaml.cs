namespace Vicoway.Wpf.Demo.Views;

public partial class SelectPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["Value / Label"] = @"<co:VSelect Width=""240"" SelectedValue=""{Binding CityId}"">
    <co:VSelectItem Value=""1"" Label=""北京"" />
    <co:VSelectItem Value=""2"" Label=""上海"" />
    <co:VSelectItem Value=""3"" Label=""广州"" />
</co:VSelect>",
        ["基础选择"] = @"<co:VSelect Width=""240"" Placeholder=""请选择"">
    <ComboBoxItem>拣货箱号</ComboBoxItem>
    <ComboBoxItem>波次号</ComboBoxItem>
    <ComboBoxItem>复核台</ComboBoxItem>
</co:VSelect>

<co:VSelect Width=""240"" Placeholder=""请选择"" SelectedIndex=""0"" Clearable=""True"">
    <ComboBoxItem>选项一</ComboBoxItem>
    <ComboBoxItem>选项二</ComboBoxItem>
    <ComboBoxItem>选项三</ComboBoxItem>
</co:VSelect>",
        ["尺寸"] = @"<co:VSelect Width=""220"" Placeholder=""小尺寸"" Size=""Small"">
    <ComboBoxItem>小尺寸选项</ComboBoxItem>
</co:VSelect>
<co:VSelect Width=""220"" Placeholder=""默认尺寸"">
    <ComboBoxItem>默认尺寸选项</ComboBoxItem>
</co:VSelect>
<co:VSelect Width=""220"" Placeholder=""大尺寸"" Size=""Large"">
    <ComboBoxItem>大尺寸选项</ComboBoxItem>
</co:VSelect>",
        ["禁用状态"] = @"<co:VSelect Width=""260"" Placeholder=""禁用选择器"" IsEnabled=""False"">
    <ComboBoxItem>不可选择</ComboBoxItem>
</co:VSelect>"
    };

    public SelectPage()
    {
        InitializeComponent();
        CitySelect.SelectedValue = "1";
    }
}
