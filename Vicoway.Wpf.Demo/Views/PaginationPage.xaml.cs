namespace Vicoway.Wpf.Demo.Views;

public partial class PaginationPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础分页"] = @"<co:VPagination Total=""53"" PageSize=""10"" CurrentPage=""{Binding PageIndex}""
               Layout=""prev, pager, next"" />",
        ["背景与小尺寸"] = @"<co:VPagination Total=""100"" PageSize=""10"" CurrentPage=""3""
               Small=""True"" PaginationBackground=""True""
               Layout=""prev, pager, next"" />",
        ["较多页码"] = @"<co:VPagination Total=""530"" PageSize=""10"" CurrentPage=""5""
               PagerCount=""9"" Layout=""prev, pager, next"" />",
        ["完整功能"] = @"<co:VPagination Total=""400"" PageSize=""20"" CurrentPage=""4""
               PageSizes=""{StaticResource DemoPageSizes}""
               Layout=""total, sizes, prev, pager, next, jumper"" />",
        ["三种尺寸"] = @"<co:VPagination Total=""80"" PageSize=""10"" Size=""Large"" PaginationBackground=""True"" />
<co:VPagination Total=""80"" PageSize=""10"" />
<co:VPagination Total=""80"" PageSize=""10"" Size=""Small"" PaginationBackground=""True"" />",
        ["直接指定总页数"] = @"<!-- PageCount 对应 Element 的 page-count；不设时由 Total / PageSize 自动计算 -->
<co:VPagination PageCount=""8"" CurrentPage=""2"" Layout=""prev, pager, next, jumper"" />",
        ["自定义上一页 / 下一页"] = @"<!-- PrevContent / NextContent 可以是文字，也可以是任意控件 -->
<co:VPagination Total=""60"" PageSize=""10"" CurrentPage=""3""
               PrevContent=""上一页"" NextContent=""下一页"" Layout=""prev, pager, next"" />

<!-- 只改文字 -->
<co:VPagination PrevText=""上一页"" NextText=""下一页"" />",
        ["部分靠右"] = @"<!-- -&gt; 之后的部件靠右；部件按书写顺序排列 -->
<co:VPagination Total=""200"" PageSize=""10"" Width=""720""
               Layout=""total, prev, pager, next, ->, jumper"" />"
    };

    public PaginationPage() => InitializeComponent();
}
