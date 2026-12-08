using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class CheckboxPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["Value / Content"] = @"<co:VCheckBox Content=""北京"" Value=""1"" IsChecked=""True"" />",
        ["基础用法"] = @"<co:VCheckBox Content=""选中"" IsChecked=""True"" />
<co:VCheckBox Content=""未选中"" />",
        ["禁用状态"] = @"<co:VCheckBox Content=""选中且禁用"" IsChecked=""True"" IsEnabled=""False"" />
<co:VCheckBox Content=""未选中且禁用"" IsEnabled=""False"" />"
    };

    public CheckboxPage()
    {
        InitializeComponent();
        CheckboxValueText.Text = $"当前勾选值：{BeijingCheckbox.Value}";
    }

    private void ValueCheckbox_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is not VCheckBox checkBox || FindName("CheckboxValueText") is not TextBlock valueText)
            return;

        valueText.Text = checkBox.IsChecked == true
            ? $"当前勾选值：{checkBox.Value}"
            : "当前未勾选";
    }
}
