using System.Windows;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class PopconfirmPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VPopconfirm Message=""确定删除这条记录吗？"" Confirmed=""Popconfirm_Confirmed"">
    <co:VButton Content=""删除"" Type=""Danger"" />
</co:VPopconfirm>

<!-- 自定义按钮文案 -->
<co:VPopconfirm Message=""提交后将无法修改，是否继续？""
                ConfirmText=""继续"" CancelText=""再想想""
                Confirmed=""Popconfirm_Confirmed"">
    <co:VButton Content=""提交"" Type=""Primary"" />
</co:VPopconfirm>",
        ["不同方位"] = @"<!-- 与 Tooltip 一样支持 12 种方位 -->
<co:VPopconfirm Message=""气泡在上方"" Placement=""Top"" Confirmed=""Popconfirm_Confirmed"">
    <co:VButton Content=""上方"" />
</co:VPopconfirm>"
    };

    public PopconfirmPage() => InitializeComponent();

    private void Popconfirm_Confirmed(object? sender, bool confirmed)
        => VMessage.Info(confirmed ? "已确认" : "已取消");
}
