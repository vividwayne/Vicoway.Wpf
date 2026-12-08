using System.Windows;

namespace Vicoway.Wpf.Admin;

/// <summary>
/// 侧边栏菜单的一项。Children 非空时是可折叠的分组，否则是可打开的页面。
/// </summary>
public sealed class MenuItemDef
{
    public MenuItemDef(string key, string title, string icon, params MenuItemDef[] children)
    {
        Key = key;
        Title = title;
        Icon = icon;
        Children = children.ToList();
    }

    public string Key { get; }
    public string Title { get; }

    /// <summary>
    /// 24×24 网格上的描边路径。
    /// </summary>
    public string Icon { get; }
    public IReadOnlyList<MenuItemDef> Children { get; }

    public bool IsGroup => Children.Count > 0;

    /// <summary>
    /// 递归查找指定 key 的菜单项。
    /// </summary>
    public MenuItemDef? Find(string key)
    {
        if (Key == key)
            return this;
        foreach (var child in Children)
        {
            if (child.Find(key) is { } found)
                return found;
        }

        return null;
    }

    /// <summary>
    /// 后台模板的菜单：key 与页面的路由一致，改菜单只改这里。
    /// </summary>
    public static readonly IReadOnlyList<MenuItemDef> Root = new[]
    {
        new MenuItemDef("dashboard", "首页", "M 3,13 L 10,13 L 10,20 L 3,20 Z M 14,4 L 21,4 L 21,20 L 14,20 Z M 14,10 L 21,10"),
        new MenuItemDef("table", "表格", "M 3,5 L 21,5 L 21,19 L 3,19 Z M 3,10 L 21,10 M 3,15 L 21,15 M 9,10 L 9,19 M 15,10 L 15,19"),
        new MenuItemDef("form", "表单", "M 5,3 L 19,3 L 19,21 L 5,21 Z M 8,8 L 16,8 M 8,12 L 16,12 M 8,16 L 13,16"),
        new MenuItemDef("components", "组件",
            "M 4,4 L 10,4 L 10,10 L 4,10 Z M 14,4 L 20,4 L 20,10 L 14,10 Z M 4,14 L 10,14 L 10,20 L 4,20 Z M 14,14 L 20,14 L 20,20 L 14,20 Z",
            new MenuItemDef("components-basic", "基础组件", "M 4,4 L 20,4 L 20,20 L 4,20 Z"),
            new MenuItemDef("components-feedback", "反馈组件", "M 12,3 L 22,20 L 2,20 Z M 12,10 L 12,14 M 12,16 L 12,16.5")),
        new MenuItemDef("profile", "个人中心", "M 12,11 A 4,4 0 1 1 11.99,11 Z M 4,20 C 4,16 8,15 12,15 C 16,15 20,16 20,20"),
    };
}
