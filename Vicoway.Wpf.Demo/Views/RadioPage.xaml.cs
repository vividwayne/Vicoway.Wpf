namespace Vicoway.Wpf.Demo.Views;

public partial class RadioPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["Value / Content"] = @"<co:VRadioGroup SelectedValue=""{Binding CityId}"">
    <co:VRadioButton Content=""北京"" Value=""1"" />
    <co:VRadioButton Content=""上海"" Value=""2"" />
    <co:VRadioButton Content=""广州"" Value=""3"" />
</co:VRadioGroup>",
        ["基础用法"] = @"<co:VRadioButton Content=""选项 A"" GroupName=""DemoRadio"" IsChecked=""True"" />
<co:VRadioButton Content=""选项 B"" GroupName=""DemoRadio"" />
<co:VRadioButton Content=""选项 C"" GroupName=""DemoRadio"" />",
        ["边框单选"] = @"<co:VRadioButton Content=""选项 A"" GroupName=""BorderRadio"" IsChecked=""True"" IsBordered=""True"" />
<co:VRadioButton Content=""选项 B"" GroupName=""BorderRadio"" IsBordered=""True"" />
<co:VRadioButton Content=""选项 C"" GroupName=""BorderRadio"" IsBordered=""True"" />",
        ["单选按钮"] = @"<co:VRadioButton Content=""选项 A"" GroupName=""ButtonRadio"" IsChecked=""True"" IsButton=""True"" />
<co:VRadioButton Content=""选项 B"" GroupName=""ButtonRadio"" IsButton=""True"" />
<co:VRadioButton Content=""选项 C"" GroupName=""ButtonRadio"" IsButton=""True"" />
<co:VRadioButton Content=""禁用"" GroupName=""ButtonRadio"" IsButton=""True"" IsEnabled=""False"" />",
        ["禁用状态"] = @"<co:VRadioButton Content=""禁用选项"" GroupName=""DisabledRadio"" IsChecked=""True""
                  IsEnabled=""False"" />"
    };

    public RadioPage() => InitializeComponent();
}
