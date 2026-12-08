using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class RatePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VRate x:Name=""BasicRate"" Value=""4"" ValueChanged=""Rate_ValueChanged"" />
<TextBlock x:Name=""BasicValueText"" Text=""当前值：4"" />",
        ["尺寸"] = @"<co:VRate Size=""Small"" Value=""3"" />
<co:VRate Value=""3"" />
<co:VRate Size=""Large"" Value=""3"" />",
        ["辅助文字与分数"] = @"<co:VRate ShowText=""True"" Value=""4""
           Texts=""{StaticResource RateTexts}"" />
<co:VRate ShowScore=""True"" Value=""3.5"" />

<!-- RateTexts 定义 -->
<x:Array x:Key=""RateTexts"" Type=""sys:String"">
    <sys:String>非常差</sys:String>
    <sys:String>失望</sys:String>
    <sys:String>一般</sys:String>
    <sys:String>满意</sys:String>
    <sys:String>非常惊喜</sys:String>
</x:Array>",
        ["半星"] = @"<co:VRate AllowHalf=""True"" ShowScore=""True"" Value=""2.5"" />

<!-- 点击星形左半边可选择半星 -->",
        ["区分颜色"] = @"<co:VRate ShowScore=""True"" Value=""3.5""
           LowColor=""#99A9BF"" MidColor=""#F7BA2A"" HighColor=""#FF9900"" />

<!-- 低分 ≤2 灰色，≤4 黄色，>4 橙色，界限可用 LowThreshold/HighThreshold 调整 -->",
        ["其它 icon"] = @"<co:VRate LowIcon=""Sad"" MidIcon=""Neutral"" HighIcon=""Happy"" VoidIcon=""Neutral""
           ShowText=""True"" Texts=""{StaticResource FaceTexts}"" Value=""5"" />

<!-- 三档图标随分数切换：≤LowThreshold 哭脸、≤HighThreshold 平脸、高分笑脸，
     未选中图标用 VoidIcon 指定，可选 Star / Sad / Neutral / Happy -->",
        ["清除"] = @"<co:VRate Clearable=""True"" Value=""4"" />

<!-- 再次点击当前分值可清零 -->",
        ["只读"] = @"<co:VRate Disabled=""True"" AllowHalf=""True"" Value=""3.5"" />"
    };

    public RatePage() => InitializeComponent();

    private void Rate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (FindName("BasicValueText") is TextBlock text)
            text.Text = "当前值：" + e.NewValue.ToString(CultureInfo.InvariantCulture);
    }
}
