using System.Collections.ObjectModel;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class TreePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VTree Width=""280"">
    <TreeViewItem Header=""系统管理"" IsExpanded=""True"">
        <TreeViewItem Header=""用户管理"" />
        <TreeViewItem Header=""角色管理"" />
    </TreeViewItem>
</co:VTree>",
        ["树选择"] = @"<co:VTreeSelect x:Name=""DepartmentSelect"" Width=""260"" />

// 数据源：VTreeNode 层级，Value 是回填给 SelectedValue 的值
DepartmentSelect.ItemsSource = new ObservableCollection<VTreeNode>
{
    new(""总部"", ""hq"")
    {
        Children =
        {
            new VTreeNode(""研发中心"", ""rd""),
            new VTreeNode(""市场部"", ""mkt"")
        }
    }
};"
    };

    public TreePage()
    {
        InitializeComponent();

        var root = new VTreeNode("总部", "hq") { IsExpanded = true };
        var research = new VTreeNode("研发中心", "rd") { IsExpanded = true };
        research.Children.Add(new VTreeNode("前端组", "rd-fe"));
        research.Children.Add(new VTreeNode("后端组", "rd-be"));
        root.Children.Add(research);
        root.Children.Add(new VTreeNode("市场部", "mkt"));
        root.Children.Add(new VTreeNode("财务部", "fin"));

        DepartmentSelect.ItemsSource = new ObservableCollection<VTreeNode> { root };
    }
}
