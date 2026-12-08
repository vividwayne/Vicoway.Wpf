namespace Vicoway.Wpf.Demo.Views;

public partial class TimePickerPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VTimePicker x:Name=""BasicTimePicker"" Width=""240"" />
<TextBlock Text=""{Binding SelectedDate, ElementName=BasicTimePicker, StringFormat='当前 SelectedDate：{0}'}"" />",
        ["禁用与清空"] = @"<co:VTimePicker Width=""240"" Clearable=""True"" />
<co:VTimePicker Width=""240"" IsEnabled=""False"" />",
        ["格式与尺寸"] = @"<co:VTimePicker Width=""180"" Size=""Small"" Format=""HH:mm"" />
<co:VTimePicker Width=""220"" Size=""Large"" Format=""HH:mm:ss"" />
<co:VTimePicker Width=""220"" DefaultValue=""08:30"" />",
        ["任意时间范围"] = @"<co:VTimeRangePicker Width=""300"" />
<co:VTimeRangePicker Width=""300"" DefaultStart=""09:00"" DefaultEnd=""18:00"" />",
        ["固定时间点"] = @"<co:VTimeSelect Width=""200"" />
<co:VTimeSelect Width=""200"" StartTime=""00:00"" EndTime=""23:59"" Step=""02:00""
               MinTime=""08:00"" MaxTime=""20:00"" />"
    };

    public TimePickerPage()
    {
        InitializeComponent();
        var time = DateTime.Today.AddHours(9).AddMinutes(30);
        BasicTimePicker.SelectedDate = time;
        ClearableTimePicker.SelectedDate = time.AddMinutes(15);
        ShortTimePicker.SelectedDate = time.AddHours(1);
    }
}
