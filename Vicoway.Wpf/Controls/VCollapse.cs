using System.Windows;
using System.Windows.Controls;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 折叠面板。子项为 VCollapseItem；Accordion 为 true 时同时只能展开一项。
/// </summary>
public class VCollapse : ItemsControl
{
    public static readonly DependencyProperty AccordionProperty = DependencyProperty.Register(
        nameof(Accordion), typeof(bool), typeof(VCollapse), new PropertyMetadata(false));

    private bool _syncing;

    static VCollapse()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCollapse),
            new FrameworkPropertyMetadata(typeof(VCollapse)));
    }

    /// <summary>
    /// 手风琴模式：展开一项时自动收起其它项。
    /// </summary>
    public bool Accordion
    {
        get => (bool)GetValue(AccordionProperty);
        set => SetValue(AccordionProperty, value);
    }

    /// <summary>
    /// 当前展开项的标识集合。
    /// </summary>
    public IReadOnlyList<string> ActiveNames
    {
        get
        {
            var names = new List<string>();
            var index = 0;
            foreach (var item in Items.OfType<VCollapseItem>())
            {
                if (item.IsExpanded)
                    names.Add(string.IsNullOrEmpty(item.ItemName) ? index.ToString() : item.ItemName);
                index++;
            }

            return names;
        }
    }

    /// <summary>
    /// 展开项变化时触发。
    /// </summary>
    public event EventHandler<VCollapseChangeEventArgs>? Change;

    internal void NotifyExpanded(VCollapseItem item)
    {
        if (_syncing)
            return;

        if (Accordion && item.IsExpanded)
        {
            _syncing = true;
            foreach (var other in Items.OfType<VCollapseItem>())
            {
                if (!ReferenceEquals(other, item) && other.IsExpanded)
                    other.IsExpanded = false;
            }

            _syncing = false;
        }

        Change?.Invoke(this, new VCollapseChangeEventArgs(ActiveNames));
    }

    protected override DependencyObject GetContainerForItemOverride() => new VCollapseItem();

    protected override bool IsItemItsOwnContainerOverride(object item) => item is VCollapseItem;

    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);

        if (element is VCollapseItem collapseItem)
            collapseItem.Owner = this;
    }

    protected override void ClearContainerForItemOverride(DependencyObject element, object item)
    {
        base.ClearContainerForItemOverride(element, item);

        if (element is VCollapseItem collapseItem)
            collapseItem.Owner = null;
    }
}

/// <summary>
/// 折叠面板展开项变化的事件参数。
/// </summary>
public sealed class VCollapseChangeEventArgs : EventArgs
{
    public VCollapseChangeEventArgs(IReadOnlyList<string> activeNames) => ActiveNames = activeNames;

    /// <summary>
    /// 变化后处于展开状态的项标识。
    /// </summary>
    public IReadOnlyList<string> ActiveNames { get; }
}
