namespace Vicoway.Wpf.Demo.Views;

public partial class DatePickerPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VDatePicker x:Name=""BasicDatePicker"" Width=""260"" />
<TextBlock Text=""{Binding SelectedDate, ElementName=BasicDatePicker, StringFormat='当前 SelectedDate：{0:yyyy-MM-dd}'}"" />",
        ["禁用与清空"] = @"<co:VDatePicker Width=""260"" Clearable=""True"" />
<co:VDatePicker Width=""260"" IsEnabled=""False"" />",
        ["格式与范围"] = @"<co:VDatePicker Width=""220"" Size=""Small"" Format=""yyyy/MM/dd"" />
<co:VDatePicker x:Name=""RangedDatePicker"" Width=""260"" Size=""Large""
               Format=""yyyy年MM月dd日""
               Minimum=""{Binding MinimumDate}"" Maximum=""{Binding MaximumDate}"" />",
        ["其他日期单位"] = @"<co:VDatePicker Width=""200"" PickerType=""Week"" Format=""yyyy 第 ww 周"" />
<co:VDatePicker Width=""200"" PickerType=""Month"" Format=""yyyy 年 MM 月"" />
<co:VDatePicker Width=""200"" PickerType=""Year"" Format=""yyyy 年"" />",
        ["默认显示日期"] = @"<co:VDatePicker Width=""260"" DefaultValue=""2026-05-20"" />
<co:VDateTimePicker Width=""280"" DefaultValue=""2026-05-20 08:30:00"" />"
    };

    public DatePickerPage()
    {
        InitializeComponent();
        var today = DateTime.Today;
        BasicDatePicker.SelectedDate = today;
        ClearableDatePicker.SelectedDate = today.AddDays(-3);
        RangedDatePicker.Minimum = today.AddDays(-7);
        RangedDatePicker.Maximum = today.AddDays(14);
        RangedDatePicker.SelectedDate = today.AddDays(2);
    }
}
