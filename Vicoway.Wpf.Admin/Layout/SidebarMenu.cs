using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Layout;

/// <summary>
/// 侧边栏菜单：深色底，支持可折叠的分组，折叠整个侧栏时只显示图标。
/// 对应 vue-element-admin 的 sidebar。
/// </summary>
public sealed class SidebarMenu : ScrollViewer
{
    private static readonly Brush SidebarBackground = Freeze("#304156");
    private static readonly Brush HoverBackground = Freeze("#263445");
    private static readonly Brush ItemForeground = Freeze("#BFCBD9");
    private static readonly Brush TitleForeground = Freeze("#FFFFFF");

    private readonly StackPanel _root = new();
    private readonly Dictionary<string, Border> _rows = new();
    private readonly Dictionary<string, Panel> _groupPanels = new();
    private readonly Dictionary<string, RotateTransform> _arrows = new();
    private readonly Dictionary<string, Border> _panelHosts = new();
    /// <summary>
    /// 每个分组当前有效的高度动画。快速连点时上一次动画的完成回调可能晚于新动画开始，
    /// 回调里据此判断自己是否已经过期，过期就不动界面。
    /// </summary>
    private readonly Dictionary<string, System.Windows.Media.Animation.AnimationTimeline> _activeHeightAnimations = new();
    private readonly HashSet<string> _openGroups = new();
    private IReadOnlyList<MenuItemDef> _menu = Array.Empty<MenuItemDef>();
    private string _activeKey = string.Empty;

    public SidebarMenu()
    {
        Background = SidebarBackground;
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        Content = _root;
    }

    public event Action<MenuItemDef>? ItemClick;

    /// <summary>
    /// 整个侧栏是否折叠成只显示图标。
    /// </summary>
    public bool IsCollapsed { get; private set; }

    public void SetMenu(IReadOnlyList<MenuItemDef> menu)
    {
        _menu = menu;
        Rebuild();
    }

    public void SetCollapsed(bool collapsed)
    {
        if (IsCollapsed == collapsed)
            return;

        IsCollapsed = collapsed;
        Rebuild();
    }

    /// <summary>
    /// 高亮指定 key 的菜单项，并展开它所在的分组。
    /// </summary>
    public void SetActive(string key)
    {
        _activeKey = key;
        foreach (var group in _menu.Where(item => item.IsGroup))
        {
            if (!group.Children.Any(child => child.Key == key))
                continue;

            // 切到分组里的页面时，分组要展开（带动画），否则只高亮了看不见的菜单项
            if (_openGroups.Add(group.Key))
                UpdateGroupState(group, animate: true);
        }

        ApplyActive();
    }

    private void Rebuild()
    {
        _root.Children.Clear();
        _rows.Clear();
        _groupPanels.Clear();
        _arrows.Clear();
        _panelHosts.Clear();

        foreach (var item in _menu)
        {
            if (item.IsGroup)
                _root.Children.Add(BuildGroup(item));
            else
                _root.Children.Add(BuildLeafRow(item, indent: false));
        }

        ApplyActive();
    }

    private FrameworkElement BuildGroup(MenuItemDef group)
    {
        var header = BuildRowShell(group.Title, group.Icon, 44, out var title, out var icon);
        // 子菜单面板：外面套一层负责裁剪的容器，展开 / 收起时动画容器的高度
        var panel = new StackPanel();
        var panelHost = new Border { ClipToBounds = true, Child = panel };
        var arrow = new Path
        {
            Data = Geometry.Parse("M 6,9 L 12,15 L 18,9"),
            Width = 12,
            Height = 12,
            Stretch = Stretch.Uniform,
            StrokeThickness = 2,
            StrokeLineJoin = PenLineJoin.Round,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Stroke = ItemForeground,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 20, 0)
        };
        var rotation = new RotateTransform(0, 6, 6);
        arrow.RenderTransform = rotation;
        _arrows[group.Key] = rotation;
        header.MouseLeftButtonUp += (_, _) => ToggleGroup(group.Key);
        header.Child = new Grid { Children = { title, icon, arrow } };

        foreach (var child in group.Children)
            panel.Children.Add(BuildLeafRow(child, indent: true));

        _groupPanels[group.Key] = panel;
        _panelHosts[group.Key] = panelHost;
        UpdateGroupState(group, animate: false);

        var container = new StackPanel();
        container.Children.Add(header);
        container.Children.Add(panelHost);
        return container;
    }

    /// <summary>
    /// 展开或收起一个分组（侧栏折叠时直接打开分组里的第一个页面）。返回分组现在是否展开。
    /// </summary>
    internal bool ToggleGroup(string key)
    {
        var group = _menu.FirstOrDefault(item => item.Key == key);
        if (group is null || !group.IsGroup)
            return false;

        if (IsCollapsed)
        {
            // 折叠时没有子菜单可展开：直接打开分组里的第一个页面
            if (group.Children.Count > 0)
                ItemClick?.Invoke(group.Children[0]);
            return false;
        }

        var open = !_openGroups.Remove(key);
        if (open)
            _openGroups.Add(key);
        UpdateGroupState(group, animate: true);
        return open;
    }

    /// <summary>给自测用：分组箭头当前的角度，展开时转到 180。</summary>
    internal double GetArrowAngle(string key)
        => _arrows.TryGetValue(key, out var arrow) ? arrow.Angle : -1;

    /// <summary>给自测用：子菜单面板当前看得见的高度。</summary>
    internal double GetGroupHeight(string key)
        => _panelHosts.TryGetValue(key, out var host) ? host.ActualHeight : -1;

    private Border BuildLeafRow(MenuItemDef item, bool indent)
    {
        var row = BuildRowShell(item.Title, item.Icon, indent ? 44 : 50, out var title, out var icon);
        if (indent)
        {
            // 子菜单不显示图标，只留出缩进
            icon.Visibility = Visibility.Collapsed;
            title.Margin = new Thickness(54, 0, 0, 0);
        }

        row.Child = new Grid { Children = { title, icon } };
        if (IsCollapsed && indent)
            row.Visibility = Visibility.Collapsed;

        row.MouseLeftButtonUp += (_, _) => ItemClick?.Invoke(item);
        _rows[item.Key] = row;
        return row;
    }

    private Border BuildRowShell(string titleText, string iconData, double height, out TextBlock title, out Path icon)
    {
        var showTitle = !IsCollapsed;
        title = new TextBlock
        {
            Text = titleText,
            FontSize = 14,
            Foreground = ItemForeground,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(showTitle ? 54 : 0, 0, 0, 0),
            Visibility = showTitle ? Visibility.Visible : Visibility.Collapsed
        };
        icon = new Path
        {
            Data = Geometry.Parse(iconData),
            Width = 18,
            Height = 18,
            Stretch = Stretch.Uniform,
            StrokeThickness = 1.6,
            StrokeLineJoin = PenLineJoin.Round,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            Stroke = ItemForeground,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(18, 0, 0, 0)
        };

        var row = new Border
        {
            Height = height,
            Background = Brushes.Transparent,
            Cursor = Cursors.Hand,
            Tag = titleText,
            ToolTip = showTitle ? null : titleText
        };

        // 一级菜单整行都是点击区域，子菜单留出左侧缩进
        row.MouseEnter += (_, _) => row.Background = HoverBackground;
        row.MouseLeave += (_, _) => ApplyRowBrush(row);
        return row;
    }

    /// <summary>
    /// 同步分组的展开状态：箭头旋转 0 ↔ 180，子菜单高度在 0 ↔ 自然高度之间过渡。
    /// animate 为 false 时直接跳到终点（重建菜单时用）。
    /// </summary>
    private void UpdateGroupState(MenuItemDef group, bool animate)
    {
        if (!_groupPanels.TryGetValue(group.Key, out var panel) ||
            !_panelHosts.TryGetValue(group.Key, out var host) ||
            !_arrows.TryGetValue(group.Key, out var arrow))
            return;

        var open = _openGroups.Contains(group.Key);
        var fullHeight = 44d * group.Children.Count;

        if (!animate)
        {
            arrow.BeginAnimation(RotateTransform.AngleProperty, null);
            arrow.Angle = open ? 180 : 0;
            _activeHeightAnimations.Remove(group.Key);
            host.BeginAnimation(FrameworkElement.HeightProperty, null);
            host.Height = double.NaN;
            host.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
            return;
        }

        var duration = TimeSpan.FromMilliseconds(200);

        // 缓动函数不能在多个动画之间共用同一个实例，每个动画各建一个
        static CubicEase NewEase() => new() { EasingMode = EasingMode.EaseOut };

        arrow.BeginAnimation(RotateTransform.AngleProperty,
            new DoubleAnimation(open ? 180 : 0, duration) { EasingFunction = NewEase() });

        if (open)
        {
            if (host.Visibility == Visibility.Visible && double.IsNaN(host.Height))
                return;

            host.Visibility = Visibility.Visible;
            // 当前值（可能还是 Auto）当作起点不可靠：先明确置 0，再只给终点。
            // 显式写 From 的写法在这里会瞬间跳到终点，不要用
            host.Height = 0;
            var expand = new DoubleAnimation(fullHeight, duration) { EasingFunction = NewEase() };
            _activeHeightAnimations[group.Key] = expand;
            expand.Completed += (_, _) => FinishHeightAnimation(group, host, expand);
            host.BeginAnimation(FrameworkElement.HeightProperty, expand);
            return;
        }

        if (host.Visibility != Visibility.Visible)
            return;

        host.Height = host.ActualHeight;
        var collapse = new DoubleAnimation(0, duration) { EasingFunction = NewEase() };
        _activeHeightAnimations[group.Key] = collapse;
        collapse.Completed += (_, _) => FinishHeightAnimation(group, host, collapse);
        host.BeginAnimation(FrameworkElement.HeightProperty, collapse);
    }

    /// <summary>
    /// 高度动画结束后的收尾。只处理仍然有效的那个动画；如果期间又点了分组、开始了新动画，这里就什么都不做。
    /// </summary>
    private void FinishHeightAnimation(
        MenuItemDef group, Border host, System.Windows.Media.Animation.AnimationTimeline animation)
    {
        if (!ReferenceEquals(_activeHeightAnimations.GetValueOrDefault(group.Key), animation))
            return;

        _activeHeightAnimations.Remove(group.Key);
        host.BeginAnimation(FrameworkElement.HeightProperty, null);
        if (_openGroups.Contains(group.Key))
        {
            host.Height = double.NaN;
            host.Visibility = Visibility.Visible;
        }
        else
        {
            host.Height = 0;
            host.Visibility = Visibility.Collapsed;
        }
    }

    private void ApplyActive()
    {
        foreach (var pair in _rows)
            ApplyRowBrush(pair.Value);

        // 分组里有激活项时，分组标题用白色
        foreach (var group in _menu.Where(item => item.IsGroup))
        {
            var activeChild = group.Children.Any(child => child.Key == _activeKey);
            if (_groupPanels.TryGetValue(group.Key, out var panel) && panel.Parent is Border panelHost && panelHost.Parent is StackPanel container &&
                container.Children[0] is Border header && header.Child is Grid grid &&
                grid.Children[0] is TextBlock title)
                title.Foreground = activeChild ? TitleForeground : ItemForeground;
        }
    }

    private void ApplyRowBrush(Border row)
    {
        var key = _rows.FirstOrDefault(pair => ReferenceEquals(pair.Value, row)).Key;
        row.Background = key == _activeKey && !IsCollapsed ? HoverBackground : Brushes.Transparent;

        if (row.Child is Grid grid)
        {
            var active = key == _activeKey;
            foreach (var child in grid.Children)
            {
                // 激活态的主色挂资源引用：直接赋 ThemeColors 快照在切换主题后不会更新
                if (child is TextBlock text)
                {
                    if (active)
                        text.SetResourceReference(TextBlock.ForegroundProperty, "VicowayPrimaryBrush");
                    else
                        text.Foreground = ItemForeground;
                }
                else if (child is Path path && path.Width >= 17)
                {
                    if (active)
                        path.SetResourceReference(Shape.StrokeProperty, "VicowayPrimaryBrush");
                    else
                        path.Stroke = ItemForeground;
                }
            }
        }
    }

    private static SolidColorBrush Freeze(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }
}
