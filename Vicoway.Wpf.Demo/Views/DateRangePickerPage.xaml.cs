namespace Vicoway.Wpf.Demo.Views;

public partial class DateRangePickerPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["选择日期范围"] = @"<co:VDateRangePicker x:Name=""BasicDateRangePicker"" Width=""300"" />
<co:VDateRangePicker Width=""300"" Size=""Large""
                     StartDate=""2026-11-03"" EndDate=""2026-11-28"" />",
        ["选择日期时间范围"] = @"<co:VDateRangePicker Width=""420"" RangeType=""DateTime"" />",
        ["选择月份范围"] = @"<co:VDateRangePicker Width=""260"" RangeType=""Month"" />",
        ["默认显示日期"] = @"<co:VDateRangePicker Width=""300""
                     DefaultStart=""2026-11-01"" DefaultEnd=""2026-12-01"" />"
    };

    public DateRangePickerPage()
    {
        InitializeComponent();
        ValueDateRangePicker.StartDate = new DateTime(2026, 11, 3);
        ValueDateRangePicker.EndDate = new DateTime(2026, 11, 28);
        YearMonthRangePicker.StartDate = new DateTime(2026, 3, 1);
        YearMonthRangePicker.EndDate = new DateTime(2026, 8, 1);
    }
}
