using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Vicoway.Wpf.Controls;

/// <summary>树节点：标题 + 值 + 子节点。<see cref="VTreeSelect"/> 用它作为数据源。</summary>
public class VTreeNode : INotifyPropertyChanged
{
    private string _header = string.Empty;
    private bool _isExpanded;

    public VTreeNode()
    {
    }

    public VTreeNode(string header, object? value = null)
    {
        _header = header;
        Value = value;
    }

    public string Header
    {
        get => _header;
        set
        {
            if (_header == value)
                return;
            _header = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Header)));
        }
    }

    /// <summary>选中后回填给 <see cref="VTreeSelect.SelectedValue"/> 的值。</summary>
    public object? Value { get; set; }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value)
                return;
            _isExpanded = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
        }
    }

    public ObservableCollection<VTreeNode> Children { get; } = new();

    public event PropertyChangedEventHandler? PropertyChanged;

    public override string ToString() => Header;
}

/// <summary>树形控件：带展开箭头、悬停和选中态的树。</summary>
public class VTree : TreeView
{
    static VTree()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTree),
            new FrameworkPropertyMetadata(typeof(VTree)));
    }
}

/// <summary>
/// 树选择：点开下拉，在树里选一个节点，回填 <see cref="SelectedValue"/> 并显示标题路径。
/// </summary>
public class VTreeSelect : Control
{
    public static readonly DependencyProperty ItemsSourceProperty = DependencyProperty.Register(
        nameof(ItemsSource), typeof(IEnumerable), typeof(VTreeSelect),
        new PropertyMetadata(null, OnItemsSourceChanged));

    public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register(
        nameof(SelectedValue), typeof(object), typeof(VTreeSelect),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedValueChanged));

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(VTreeSelect), new PropertyMetadata("请选择"));

    private ToggleButton? _toggle;
    private Popup? _popup;
    private VTree? _tree;
    private TextBlock? _text;
    private UIElement? _wheelChild;
    private VTreeNode? _selectedNode;

    static VTreeSelect()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTreeSelect),
            new FrameworkPropertyMetadata(typeof(VTreeSelect)));
    }

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public object? SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>当前选中的节点。</summary>
    public VTreeNode? SelectedNode => _selectedNode;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_tree is not null)
            _tree.SelectedItemChanged -= Tree_SelectedItemChanged;
        PopupWheelHelper.Detach(_wheelChild);
        _wheelChild = null;

        _toggle = GetTemplateChild("PART_Toggle") as ToggleButton;
        _popup = GetTemplateChild("PART_Popup") as Popup;
        _tree = GetTemplateChild("PART_Tree") as VTree;
        _text = GetTemplateChild("PART_Text") as TextBlock;

        if (_popup is not null)
        {
            _wheelChild = _popup.Child;
            PopupWheelHelper.Attach(_wheelChild);
        }

        if (_tree is not null)
        {
            _tree.SelectedItemChanged += Tree_SelectedItemChanged;
            RebuildTree();
        }

        UpdateText();
    }

    private static void OnItemsSourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VTreeSelect)sender).RebuildTree();

    private static void OnSelectedValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VTreeSelect)sender).UpdateText();

    private void RebuildTree()
    {
        if (_tree is null)
            return;

        _tree.Items.Clear();
        if (ItemsSource is null)
            return;

        foreach (var node in ItemsSource.OfType<VTreeNode>())
            _tree.Items.Add(CreateItem(node));
    }

    private static TreeViewItem CreateItem(VTreeNode node)
    {
        var item = new TreeViewItem
        {
            Header = node.Header,
            Tag = node,
            IsExpanded = node.IsExpanded
        };

        foreach (var child in node.Children)
            item.Items.Add(CreateItem(child));

        return item;
    }

    private void Tree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        _selectedNode = (e.NewValue as TreeViewItem)?.Tag as VTreeNode;
        SetCurrentValue(SelectedValueProperty, _selectedNode?.Value);

        // 选完就收起来；用 IsChecked 收，下拉和开关状态保持一致
        if (_toggle is not null)
            _toggle.IsChecked = false;
    }

    private void UpdateText()
    {
        if (_text is null)
            return;

        var node = _selectedNode ?? FindNode(SelectedValue);
        _text.Text = node is null ? Placeholder : BuildPath(node);
    }

    private VTreeNode? FindNode(object? value)
    {
        if (value is null || ItemsSource is null)
            return null;

        foreach (var root in ItemsSource.OfType<VTreeNode>())
        {
            if (FindNode(root, value) is { } found)
                return found;
        }

        return null;
    }

    private static VTreeNode? FindNode(VTreeNode node, object value)
    {
        if (Equals(node.Value, value))
            return node;

        foreach (var child in node.Children)
        {
            if (FindNode(child, value) is { } found)
                return found;
        }

        return null;
    }

    /// <summary>选中节点的标题路径，比如「系统管理 / 用户管理」。</summary>
    private string BuildPath(VTreeNode node)
    {
        var parts = new List<string> { node.Header };
        if (ItemsSource is null)
            return node.Header;

        foreach (var root in ItemsSource.OfType<VTreeNode>())
        {
            if (TryBuildPath(root, node, parts))
                break;
        }

        parts.Reverse();
        return string.Join(" / ", parts);
    }

    private static bool TryBuildPath(VTreeNode current, VTreeNode target, List<string> parts)
    {
        if (ReferenceEquals(current, target))
            return true;

        foreach (var child in current.Children)
        {
            if (!TryBuildPath(child, target, parts))
                continue;

            parts.Add(current.Header);
            return true;
        }

        return false;
    }
}
