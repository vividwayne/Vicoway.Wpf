using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Vicoway.Wpf.Enums;
using Expression = System.Linq.Expressions.Expression;

namespace Vicoway.Wpf.Controls;

public sealed class VTableFilterOption
{
    public string Text { get; init; } = string.Empty;
    public object? Value { get; init; }
}

public sealed class VTableFilterSelection : INotifyPropertyChanged
{
    private bool _isChecked;

    public VTableFilterSelection(VTableFilterOption option)
    {
        Option = option;
        FilterText = Convert.ToString(option.Value, CultureInfo.InvariantCulture);
    }

    public VTableFilterOption Option { get; }

    internal string? FilterText { get; }
    public Action? Changed { get; set; }

    public bool IsChecked
    {
        get => _isChecked;
        set
        {
            if (_isChecked == value)
                return;
            _isChecked = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToggleButton.IsChecked)));
            Changed?.Invoke();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public sealed class VTablePageChangedEventArgs : EventArgs
{
    public VTablePageChangedEventArgs(int currentPage, int pageSize, int totalCount)
    {
        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public int CurrentPage { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
}

public class VTableColumn : DataGridTextColumn
{
    public static readonly DependencyProperty FiltersProperty = DependencyProperty.Register(
        nameof(Filters), typeof(IReadOnlyList<VTableFilterOption>), typeof(VTableColumn),
        new PropertyMetadata(null, OnFiltersChanged));

    public static readonly DependencyProperty FilterMemberPathProperty = DependencyProperty.Register(
        nameof(FilterMemberPath), typeof(string), typeof(VTableColumn), new PropertyMetadata(null));

    public static readonly DependencyPropertyKey FilterSelectionsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(FilterSelections), typeof(IReadOnlyList<VTableFilterSelection>), typeof(VTableColumn),
        new PropertyMetadata(Array.Empty<VTableFilterSelection>()));

    public static readonly DependencyProperty FilterSelectionsProperty = FilterSelectionsPropertyKey.DependencyProperty;

    public IReadOnlyList<VTableFilterOption>? Filters
    {
        get => (IReadOnlyList<VTableFilterOption>?)GetValue(FiltersProperty);
        set => SetValue(FiltersProperty, value);
    }

    public string? FilterMemberPath
    {
        get => (string?)GetValue(FilterMemberPathProperty);
        set => SetValue(FilterMemberPathProperty, value);
    }

    public IReadOnlyList<VTableFilterSelection> FilterSelections
        => (IReadOnlyList<VTableFilterSelection>)GetValue(FilterSelectionsProperty);

    internal event Action? FilterChanged;

    private static void OnFiltersChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var column = (VTableColumn)sender;
        var options = e.NewValue as IReadOnlyList<VTableFilterOption> ?? Array.Empty<VTableFilterOption>();
        var selections = options.Select(option => new VTableFilterSelection(option)
        {
            Changed = () => column.FilterChanged?.Invoke()
        }).ToArray();
        column.SetValue(FilterSelectionsPropertyKey, selections);
        if (selections.Length > 0 && column.HeaderTemplate == null)
            column.HeaderTemplate = CreateFilterHeaderTemplate();
    }

    private static DataTemplate CreateFilterHeaderTemplate()
    {
        var root = new FrameworkElementFactory(typeof(StackPanel));
        root.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
        root.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);

        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetBinding(ContentPresenter.ContentProperty,
            new Binding($"{nameof(DataGridColumnHeader.Column)}.{nameof(DataGridColumn.Header)}")
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridColumnHeader)
            }
        });
        content.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        root.AppendChild(content);

        var toggleFactory = new FrameworkElementFactory(typeof(ToggleButton));
        toggleFactory.SetValue(FrameworkElement.WidthProperty, 26d);
        toggleFactory.SetValue(FrameworkElement.HeightProperty, 26d);
        toggleFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(6, 0, 0, 0));
        toggleFactory.SetValue(Control.BackgroundProperty, Brushes.Transparent);
        toggleFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0));
        toggleFactory.SetValue(FrameworkElement.CursorProperty, Cursors.Hand);
        toggleFactory.SetValue(FrameworkElement.ToolTipProperty, "筛选");
        // 纯图标按钮没有文本内容，屏幕阅读器读不到，补一个名字
        toggleFactory.SetValue(AutomationProperties.NameProperty, "筛选");

        var toggleTemplate = new ControlTemplate(typeof(ToggleButton));
        var borderFactory = new FrameworkElementFactory(typeof(Border));
        borderFactory.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
        var pathFactory = new FrameworkElementFactory(typeof(System.Windows.Shapes.Path));
        pathFactory.SetValue(System.Windows.Shapes.Path.DataProperty, Geometry.Parse("M 2,3 L 14,3 L 9,9 L 9,13 L 7,12 L 7,9 Z"));
        pathFactory.SetValue(System.Windows.Shapes.Path.WidthProperty, 13d);
        pathFactory.SetValue(System.Windows.Shapes.Path.HeightProperty, 13d);
        pathFactory.SetValue(System.Windows.Shapes.Path.StretchProperty, Stretch.Uniform);
        pathFactory.SetBinding(System.Windows.Shapes.Path.StrokeProperty, new Binding(nameof(Control.Foreground))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridColumnHeader)
            }
        });
        pathFactory.SetValue(System.Windows.Shapes.Path.StrokeThicknessProperty, 1.2d);
        borderFactory.AppendChild(pathFactory);
        toggleTemplate.VisualTree = borderFactory;

        var popupFactory = new FrameworkElementFactory(typeof(Popup));
        popupFactory.SetValue(Popup.PlacementProperty, PlacementMode.Bottom);
        popupFactory.SetValue(Popup.AllowsTransparencyProperty, true);
        popupFactory.SetValue(Popup.StaysOpenProperty, false);
        popupFactory.SetValue(Popup.PopupAnimationProperty, PopupAnimation.Fade);
        popupFactory.SetBinding(Popup.IsOpenProperty, new Binding(nameof(ToggleButton.IsChecked))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent)
        });
        var popupBorder = new FrameworkElementFactory(typeof(Border));
        popupBorder.SetBinding(Border.BackgroundProperty, new Binding(nameof(VTable.Background))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(VTable)
            }
        });
        popupBorder.SetBinding(Border.BorderBrushProperty, new Binding(nameof(VTable.BorderBrush))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(VTable)
            }
        });
        popupBorder.SetValue(Border.BorderThicknessProperty, new Thickness(1));
        popupBorder.SetValue(Border.CornerRadiusProperty, new CornerRadius(4));
        popupBorder.SetValue(Border.PaddingProperty, new Thickness(6));
        popupBorder.SetValue(Border.MinWidthProperty, 150d);
        var panelFactory = new FrameworkElementFactory(typeof(StackPanel));
        var itemsFactory = new FrameworkElementFactory(typeof(ItemsControl));
        itemsFactory.SetBinding(ItemsControl.ItemsSourceProperty, new Binding($"{nameof(DataGridColumnHeader.Column)}.{nameof(FilterSelections)}")
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridColumnHeader)
            }
        });
        var itemTemplate = new DataTemplate();
        var checkFactory = new FrameworkElementFactory(typeof(VCheckBox));
        checkFactory.SetBinding(ContentControl.ContentProperty, new Binding("Option.Text"));
        checkFactory.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(ToggleButton.IsChecked)) { Mode = BindingMode.TwoWay });
        checkFactory.SetValue(Control.PaddingProperty, new Thickness(4, 2, 4, 2));
        itemTemplate.VisualTree = checkFactory;
        itemsFactory.SetValue(ItemsControl.ItemTemplateProperty, itemTemplate);
        panelFactory.AppendChild(itemsFactory);
        var clearFactory = new FrameworkElementFactory(typeof(VButton));
        clearFactory.SetValue(ContentControl.ContentProperty, "清空筛选");
        clearFactory.SetBinding(FrameworkElement.TagProperty, new Binding(nameof(DataGridColumnHeader.Column))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridColumnHeader)
            }
        });
        clearFactory.SetValue(VButton.TypeProperty, VButtonType.Default);
        clearFactory.SetValue(VButton.SizeProperty, VSize.Small);
        clearFactory.SetValue(Control.MarginProperty, new Thickness(0, 6, 0, 0));
        panelFactory.AppendChild(clearFactory);
        popupBorder.AppendChild(panelFactory);
        popupFactory.AppendChild(popupBorder);
        var toggleRoot = new FrameworkElementFactory(typeof(Grid));
        toggleRoot.AppendChild(borderFactory);
        toggleRoot.AppendChild(popupFactory);
        toggleTemplate.VisualTree = toggleRoot;
        toggleFactory.SetValue(Control.TemplateProperty, toggleTemplate);
        root.AppendChild(toggleFactory);
        return new DataTemplate { VisualTree = root };
    }
}

public class VTable : DataGrid
{
    public static readonly DependencyProperty ShowSelectionColumnProperty = DependencyProperty.Register(
        nameof(ShowSelectionColumn), typeof(bool), typeof(VTable), new PropertyMetadata(false, OnSelectionChanged));

    public static readonly DependencyProperty ShowExpandColumnProperty = DependencyProperty.Register(
        nameof(ShowExpandColumn), typeof(bool), typeof(VTable), new PropertyMetadata(false, OnExpandChanged));

    public static readonly DependencyProperty IsLoadingProperty = DependencyProperty.Register(
        nameof(IsLoading), typeof(bool), typeof(VTable), new PropertyMetadata(false));

    public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(
        nameof(EmptyText), typeof(string), typeof(VTable), new PropertyMetadata("暂无数据"));

    public static readonly DependencyProperty ShowPaginationProperty = DependencyProperty.Register(
        nameof(ShowPagination), typeof(bool), typeof(VTable), new PropertyMetadata(false));

    public static readonly DependencyProperty CurrentPageProperty = DependencyProperty.Register(
        nameof(CurrentPage), typeof(int), typeof(VTable),
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnPaginationChanged, CoercePage));

    public static readonly DependencyProperty PageSizeProperty = DependencyProperty.Register(
        nameof(PageSize), typeof(int), typeof(VTable),
        new FrameworkPropertyMetadata(10, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnPaginationChanged, CoercePageSize));

    public static readonly DependencyProperty TotalCountProperty = DependencyProperty.Register(
        nameof(TotalCount), typeof(int), typeof(VTable),
        new FrameworkPropertyMetadata(0, OnPaginationChanged, CoerceTotal));

    private static readonly ConcurrentDictionary<(Type Type, string Path), Func<object, object?>> PathAccessors = new();

    private DataGridTemplateColumn? _selectionColumn;
    private DataGridTemplateColumn? _expandColumn;
    private VCheckBox? _selectionHeader;
    private readonly HashSet<VTableColumn> _filterColumns = new();
    private bool _syncingSelection;
    private bool _suppressFilter;
    private bool _applyingFilter;
    private bool _raisingPaginationChanged;
    private bool _paginationChangedPending;
    private bool _clampingCurrentPage;

    /// <summary>分页状态变化时通知宿主重新计算 ItemsSource 与 TotalCount。</summary>
    public event EventHandler<VTablePageChangedEventArgs>? PaginationChanged;
    public event EventHandler? FilterChanged;

    public VTable()
    {
        Columns.CollectionChanged += Columns_CollectionChanged;
        SelectionChanged += Table_SelectionChanged;
        AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(FilterButton_Click));
    }

    public Style? HeaderStyle
    {
        get => ColumnHeaderStyle;
        set => ColumnHeaderStyle = value;
    }

    public Style? ColumnStyle
    {
        get => CellStyle;
        set => CellStyle = value;
    }

    public bool ShowSelectionColumn
    {
        get => (bool)GetValue(ShowSelectionColumnProperty);
        set => SetValue(ShowSelectionColumnProperty, value);
    }

    public bool ShowExpandColumn
    {
        get => (bool)GetValue(ShowExpandColumnProperty);
        set => SetValue(ShowExpandColumnProperty, value);
    }

    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    public string EmptyText
    {
        get => (string)GetValue(EmptyTextProperty);
        set => SetValue(EmptyTextProperty, value);
    }

    /// <summary>只显示分页页脚，不会自动切片 ItemsSource。</summary>
    public bool ShowPagination
    {
        get => (bool)GetValue(ShowPaginationProperty);
        set => SetValue(ShowPaginationProperty, value);
    }

    /// <summary>当前页码；宿主应在 PaginationChanged 中更新数据。</summary>
    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    /// <summary>每页条数；宿主应在 PaginationChanged 中更新数据。</summary>
    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    /// <summary>筛选后的总条数，由宿主维护。</summary>
    public int TotalCount
    {
        get => (int)GetValue(TotalCountProperty);
        set => SetValue(TotalCountProperty, value);
    }

    /// <summary>是否使用宿主托管分页；启用时由宿主负责数据切片。</summary>
    public bool IsPaginationHostManaged => ShowPagination;

    private static object CoercePage(DependencyObject sender, object value) => Math.Max(1, (int)value);
    private static object CoercePageSize(DependencyObject sender, object value) => Math.Max(1, (int)value);
    private static object CoerceTotal(DependencyObject sender, object value) => Math.Max(0, (int)value);

    private static void OnPaginationChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var table = (VTable)sender;
        // 钳制页码触发的回调不单独发事件：外层会以钳制后的最终值发一次
        if (table._clampingCurrentPage)
            return;
        // 事件处理中改了分页属性：先记下，当前这轮发完再以最新状态补发一次
        if (table._raisingPaginationChanged)
        {
            table._paginationChangedPending = true;
            return;
        }

        table._raisingPaginationChanged = true;
        try
        {
            do
            {
                table._paginationChangedPending = false;
                var pageCount = Math.Max(1, (int)(((long)table.TotalCount + table.PageSize - 1) / table.PageSize));
                if (table.CurrentPage > pageCount)
                {
                    table._clampingCurrentPage = true;
                    try { table.SetCurrentValue(CurrentPageProperty, pageCount); }
                    finally { table._clampingCurrentPage = false; }
                }
                table.PaginationChanged?.Invoke(table, new VTablePageChangedEventArgs(table.CurrentPage, table.PageSize, table.TotalCount));
            } while (table._paginationChangedPending);
        }
        finally
        {
            table._raisingPaginationChanged = false;
        }
    }

    private static void OnSelectionChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var table = (VTable)sender;
        table.SelectionMode = (bool)e.NewValue ? DataGridSelectionMode.Extended : DataGridSelectionMode.Single;
        table.RebuildSpecialColumns();
    }

    private static void OnExpandChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VTable)sender).RebuildSpecialColumns();

    static VTable()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTable), new FrameworkPropertyMetadata(typeof(VTable)));
    }

    private void Columns_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            // Clear() 不带 OldItems，只能按自己记的名单退订
            foreach (var item in _filterColumns)
                item.FilterChanged -= ApplyFilters;
            _filterColumns.Clear();
            foreach (var item in Columns.OfType<VTableColumn>())
                HookFilterColumn(item);
            return;
        }

        if (e.OldItems != null)
        {
            foreach (var item in e.OldItems.OfType<VTableColumn>())
            {
                item.FilterChanged -= ApplyFilters;
                _filterColumns.Remove(item);
            }
        }

        if (e.NewItems != null)
        {
            foreach (var item in e.NewItems.OfType<VTableColumn>())
                HookFilterColumn(item);
        }
    }

    private void HookFilterColumn(VTableColumn column)
    {
        if (_filterColumns.Add(column))
            column.FilterChanged += ApplyFilters;
    }

    private void Table_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        => UpdateSelectionHeaderState();

    private void RebuildSpecialColumns()
    {
        if (_selectionColumn != null)
            Columns.Remove(_selectionColumn);
        if (_expandColumn != null)
            Columns.Remove(_expandColumn);
        _selectionColumn = null;
        _expandColumn = null;
        if (_selectionHeader != null)
        {
            _selectionHeader.Checked -= SelectionHeader_Checked;
            _selectionHeader.Unchecked -= SelectionHeader_Unchecked;
            _selectionHeader = null;
        }

        if (ShowExpandColumn)
        {
            _expandColumn = CreateExpandColumn();
            Columns.Insert(0, _expandColumn);
        }

        if (ShowSelectionColumn)
        {
            _selectionColumn = CreateSelectionColumn();
            Columns.Insert(0, _selectionColumn);
        }

        UpdateSelectionHeaderState();
    }

    private DataGridTemplateColumn CreateSelectionColumn()
    {
        _selectionHeader = new VCheckBox
        {
            IsThreeState = true,
            Width = 16,
            Height = 16,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        _selectionHeader.Checked += SelectionHeader_Checked;
        _selectionHeader.Unchecked += SelectionHeader_Unchecked;

        var checkFactory = new FrameworkElementFactory(typeof(VCheckBox));
        checkFactory.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(DataGridRow.IsSelected))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridRow)
            },
            Mode = BindingMode.TwoWay
        });
        checkFactory.SetValue(FrameworkElement.WidthProperty, 16d);
        checkFactory.SetValue(FrameworkElement.HeightProperty, 16d);
        checkFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        checkFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        return new DataGridTemplateColumn
        {
            Header = _selectionHeader,
            Width = new DataGridLength(48),
            CanUserReorder = false,
            CanUserResize = false,
            CellTemplate = new DataTemplate { VisualTree = checkFactory }
        };
    }

    private void SelectionHeader_Checked(object sender, RoutedEventArgs e)
    {
        if (!_syncingSelection)
            SelectAll();
    }

    private void SelectionHeader_Unchecked(object sender, RoutedEventArgs e)
    {
        if (!_syncingSelection)
            UnselectAll();
    }

    private void UpdateSelectionHeaderState()
    {
        if (_selectionHeader == null || _syncingSelection)
            return;
        var total = Items.Count;
        var selected = SelectedItems.Count;
        _syncingSelection = true;
        _selectionHeader.SetCurrentValue(ToggleButton.IsCheckedProperty,
            selected == 0 ? false : selected >= total ? true : null);
        _syncingSelection = false;
    }

    private static DataGridTemplateColumn CreateExpandColumn()
    {
        var toggleFactory = new FrameworkElementFactory(typeof(ToggleButton));
        toggleFactory.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(DataGridRow.DetailsVisibility))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridRow)
            },
            Converter = new DetailsVisibilityConverter(),
            Mode = BindingMode.TwoWay
        });
        toggleFactory.SetValue(FrameworkElement.WidthProperty, 28d);
        toggleFactory.SetValue(FrameworkElement.HeightProperty, 28d);
        toggleFactory.SetValue(Control.BackgroundProperty, Brushes.Transparent);
        toggleFactory.SetValue(Control.BorderThicknessProperty, new Thickness(0));
        toggleFactory.SetValue(ContentControl.ContentProperty, "›");
        toggleFactory.SetValue(TextElement.FontSizeProperty, 18d);
        toggleFactory.SetBinding(TextElement.ForegroundProperty, new Binding(nameof(Control.Foreground))
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
            {
                AncestorType = typeof(DataGridRow)
            }
        });
        toggleFactory.SetValue(FrameworkElement.CursorProperty, Cursors.Hand);
        var style = new Style(typeof(ToggleButton));
        style.Triggers.Add(new Trigger { Property = ToggleButton.IsCheckedProperty, Value = true, Setters = { new Setter(ContentControl.ContentProperty, "⌄") } });
        toggleFactory.SetValue(FrameworkElement.StyleProperty, style);
        return new DataGridTemplateColumn
        {
            Width = new DataGridLength(48),
            CanUserReorder = false,
            CanUserResize = false,
            CellTemplate = new DataTemplate { VisualTree = toggleFactory }
        };
    }

    private void FilterButton_Click(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is Button { Tag: VTableColumn column } button && button.Content as string == "清空筛选")
            ClearFilters(column);
    }

    public void ClearFilters(VTableColumn column)
    {
        _suppressFilter = true;
        foreach (var selection in column.FilterSelections)
            selection.IsChecked = false;
        _suppressFilter = false;
        ApplyFilters();
    }

    public void ClearFilters()
    {
        _suppressFilter = true;
        foreach (var column in Columns.OfType<VTableColumn>())
        {
            foreach (var selection in column.FilterSelections)
                selection.IsChecked = false;
        }

        _suppressFilter = false;
        ApplyFilters();
    }

    public IEnumerable<object> GetFilteredRows(IEnumerable<object> rows)
    {
        var active = GetActiveFilterColumns();
        return active.Length == 0 ? rows : rows.Where(item => MatchesActiveFilters(item, active));
    }

    private VTableColumn[] GetActiveFilterColumns() => Columns.OfType<VTableColumn>()
        .Where(column => column.FilterSelections.Any(selection => selection.IsChecked))
        .ToArray();

    private static bool MatchesActiveFilters(object item, VTableColumn[] columns)
    {
        foreach (var column in columns)
        {
            var path = GetFilterPath(column);
            if (string.IsNullOrEmpty(path))
                return false;

            var valueText = Convert.ToString(GetPathValue(item, path), CultureInfo.InvariantCulture);
            var matched = false;
            foreach (var selection in column.FilterSelections)
            {
                if (!selection.IsChecked)
                    continue;
                if (string.Equals(valueText, selection.FilterText, StringComparison.OrdinalIgnoreCase))
                {
                    matched = true;
                    break;
                }
            }

            if (!matched)
                return false;
        }

        return true;
    }

    private void ApplyFilters() => ApplyFiltersCore(notify: true);

    private void ApplyFiltersCore(bool notify = true)
    {
        if (_suppressFilter || _applyingFilter)
            return;
        _applyingFilter = true;
        try
        {
            var active = GetActiveFilterColumns();
            Items.Filter = active.Length == 0 ? null : item => MatchesActiveFilters(item, active);
            if (notify)
                FilterChanged?.Invoke(this, EventArgs.Empty);
        }
        finally
        {
            _applyingFilter = false;
        }
    }

    private static string? GetFilterPath(VTableColumn column)
    {
        var binding = (column as DataGridBoundColumn)?.Binding as Binding;
        return column.FilterMemberPath ?? column.SortMemberPath ?? binding?.Path?.Path;
    }

    private static object? GetPathValue(object item, string path)
        => PathAccessors.GetOrAdd((item.GetType(), path), CreatePathAccessor)(item);

    private static object? GetPathSegmentValue(object? source, System.Reflection.PropertyInfo property)
        => source is null ? null : property.GetValue(source);

    private static Func<object, object?> CreatePathAccessor((Type Type, string Path) key)
    {
        try
        {
            var parameter = Expression.Parameter(typeof(object), "item");
            var segmentMethod = typeof(VTable).GetMethod(nameof(GetPathSegmentValue), BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new InvalidOperationException("Missing path segment accessor.");
            Expression current = parameter;
            var currentType = key.Type;
            foreach (var segment in key.Path.Split('.'))
            {
                var property = currentType.GetProperty(segment);
                if (property is null)
                    return _ => null;
                // 逐步走 object 并在取属性前判空，中间对象为 null 时整体返回 null 而不是抛异常
                current = Expression.Call(segmentMethod, current, Expression.Constant(property));
                currentType = property.PropertyType;
            }

            return Expression.Lambda<Func<object, object?>>(current, parameter).Compile();
        }
        catch
        {
            return item => GetPathValueReflection(item, key.Path);
        }
    }

    private static object? GetPathValueReflection(object item, string path)
    {
        object? current = item;
        foreach (var segment in path.Split('.'))
        {
            if (current is null)
                return null;
            current = current.GetType().GetProperty(segment)?.GetValue(current);
        }

        return current;
    }

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        // 数据源更换只是把现有筛选重新套上去，不是筛选条件变化，不应触发 FilterChanged
        ApplyFiltersCore(notify: false);
        UpdateSelectionHeaderState();
    }
}

internal sealed class DetailsVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is Visibility.Visible;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is true ? Visibility.Visible : Visibility.Collapsed;
}
