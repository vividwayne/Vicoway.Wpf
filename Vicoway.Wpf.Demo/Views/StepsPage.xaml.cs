using System.Windows;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class StepsPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VSteps x:Name=""BasicSteps"" Active=""1"">
    <co:VStep Title=""步骤 1"" />
    <co:VStep Title=""步骤 2"" />
    <co:VStep Title=""步骤 3"" />
</co:VSteps>

<!-- 代码中修改 Active 即可切换进度 -->
BasicSteps.Active++;",
        ["状态步骤条"] = @"<!-- finish-status 修改已完成步骤的外观 -->
<co:VSteps Active=""1"" FinishStatus=""Success"">
    <co:VStep Title=""已完成"" />
    <co:VStep Title=""进行中"" />
    <co:VStep Title=""步骤 3"" />
</co:VSteps>

<!-- process-status 修改当前步骤的外观 -->
<co:VSteps Active=""1"" ProcessStatus=""Error"">
    <co:VStep Title=""已完成"" />
    <co:VStep Title=""出错了"" />
    <co:VStep Title=""步骤 3"" />
</co:VSteps>

<!-- 也可以单独指定某一步的状态 -->
<co:VSteps Active=""2"">
    <co:VStep Title=""已完成"" />
    <co:VStep Title=""手动标记成功"" Status=""Success"" />
    <co:VStep Title=""步骤 3"" />
</co:VSteps>",
        ["带描述的步骤条"] = @"<co:VSteps Active=""1"">
    <co:VStep Title=""填写信息"" Description=""录入基础资料与联系方式"" />
    <co:VStep Title=""审核资料"" Description=""核对上传的证明材料是否完整"" />
    <co:VStep Title=""完成开通"" Description=""审核通过后自动开通账号"" />
</co:VSteps>",
        ["居中的步骤条"] = @"<co:VSteps Active=""2"" AlignCenter=""True"">
    <co:VStep Title=""步骤 1"" Description=""描述文字居中显示"" />
    <co:VStep Title=""步骤 2"" Description=""描述文字居中显示"" />
    <co:VStep Title=""步骤 3"" Description=""描述文字居中显示"" />
    <co:VStep Title=""步骤 4"" Description=""描述文字居中显示"" />
</co:VSteps>",
        ["竖式步骤条"] = @"<co:VSteps Active=""1"" Direction=""Vertical"">
    <co:VStep Title=""步骤 1"" Description=""提交申请"" />
    <co:VStep Title=""步骤 2"" Description=""等待人工审核，通常需要一个工作日"" />
    <co:VStep Title=""步骤 3"" Description=""开通完成"" />
</co:VSteps>",
        ["简洁风格"] = @"<!-- simple 下 align-center / description / direction / space 失效 -->
<co:VSteps Active=""1"" Simple=""True"">
    <co:VStep Title=""步骤 1"" />
    <co:VStep Title=""步骤 2"" />
    <co:VStep Title=""步骤 3"" />
</co:VSteps>",
        ["带图标的步骤条"] = @"<!-- Icon 传 Geometry（路径数据），设置后圆点内显示图标而非序号 -->
<co:VSteps Active=""1"">
    <co:VStep Title=""编辑"" Icon=""M 2,11 L 11,2 L 14,5 L 5,14 L 2,14 Z"" />
    <co:VStep Title=""上传"" Icon=""M 7,2 L 7,10 M 4,7 L 7,10 L 10,7 M 2,11 L 2,14 L 14,14 L 14,11"" />
    <co:VStep Title=""完成"" Icon=""M 1,7 L 5,11 L 13,3"" />
</co:VSteps>"
    };

    public StepsPage() => InitializeComponent();

    /// <summary>
    /// 前进一格，走到末尾后回到第一步。
    /// </summary>
    private void Next_Click(object sender, RoutedEventArgs e)
    {
        var count = BasicSteps.Items.Count;
        if (count == 0)
            return;

        BasicSteps.Active = BasicSteps.Active >= count - 1 ? 0 : BasicSteps.Active + 1;
    }

    /// <summary>
    /// 回退一格，不小于第一步。
    /// </summary>
    private void Prev_Click(object sender, RoutedEventArgs e)
    {
        if (BasicSteps.Active > 0)
            BasicSteps.Active--;
    }
}
