namespace Vicoway.Wpf.Demo.Views;

public partial class DateTimePickerPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VDateTimePicker x:Name=""BasicDateTimePicker"" Width=""300"" />
<TextBlock Text=""{Binding SelectedDate, ElementName=BasicDateTimePicker, StringFormat='当前 SelectedDate：{0:yyyy-MM-dd HH:mm:ss}'}"" />",
        ["禁用与清空"] = @"<co:VDateTimePicker Width=""300"" Clearable=""True"" />
<co:VDateTimePicker Width=""300"" IsEnabled=""False"" />",
        ["格式与范围"] = @"<co:VDateTimePicker Width=""280"" Size=""Small"" Format=""yyyy/MM/dd HH:mm"" />
<co:VDateTimePicker x:Name=""RangedDateTimePicker"" Width=""300"" Size=""Large""
                   Format=""yyyy年MM月dd日 HH:mm:ss""
                   Minimum=""{Binding MinimumDate}"" Maximum=""{Binding MaximumDate}"" />"
    };

    public DateTimePickerPage()
    {
        InitializeComponent();
        var now = DateTime.Now;
        BasicDateTimePicker.SelectedDate = now;
        ClearableDateTimePicker.SelectedDate = now.AddHours(-2);
        RangedDateTimePicker.Minimum = now.Date.AddDays(-7);
        RangedDateTimePicker.Maximum = now.Date.AddDays(14).AddHours(23).AddMinutes(59).AddSeconds(59);
        RangedDateTimePicker.SelectedDate = now.AddDays(2);
    }
}
