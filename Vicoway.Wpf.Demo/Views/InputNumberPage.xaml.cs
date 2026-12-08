using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class InputNumberPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VInputNumber x:Name=""BasicNumber"" Width=""220"" Value=""5"" ValueChanged=""Number_ValueChanged"" />
<TextBlock x:Name=""BasicValueText"" Text=""当前值：5"" />",
        ["步长 0.5"] = @"<co:VInputNumber Width=""220"" Value=""1.5"" Step=""0.5"" Precision=""1"" />",
        ["精度 2 位"] = @"<co:VInputNumber Width=""220"" Value=""3.14159"" Precision=""2"" />",
        ["数值范围"] = @"<co:VInputNumber Width=""220"" Value=""5"" Minimum=""0"" Maximum=""10"" />",
        ["禁用状态"] = @"<co:VInputNumber Width=""220"" Value=""8"" Disabled=""True"" />
<co:VInputNumber Width=""220"" Value=""8"" IsEnabled=""False"" />",
        ["尺寸与步进器"] = @"<co:VInputNumber Width=""180"" Size=""Small"" />
<co:VInputNumber Width=""180"" />
<co:VInputNumber Width=""200"" Size=""Large"" />
<co:VInputNumber Width=""220"" Controls=""False"" />"
    };

    public InputNumberPage() => InitializeComponent();

    private void Number_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (FindName("BasicValueText") is TextBlock valueText)
            valueText.Text = "当前值：" + e.NewValue.ToString(CultureInfo.InvariantCulture);
    }
}
