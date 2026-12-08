using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 分页。对齐 Element 的 Pagination：layout 用逗号分隔的部件名决定显示什么、按什么顺序排。
/// 部件：sizes（每页条数）、prev、pager、next、jumper（跳页）、total（总条数）；
/// "->" 或 "->>" 之后的部件靠右。
/// </summary>
public class VPagination : Control
{
    public static readonly DependencyProperty CurrentPageProperty = DependencyProperty.Register(
        nameof(CurrentPage), typeof(int), typeof(VPagination),
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnCurrentPageChanged, CoerceCurrentPage));

    public static readonly DependencyProperty PageSizeProperty = DependencyProperty.Register(
        nameof(PageSize), typeof(int), typeof(VPagination),
        new FrameworkPropertyMetadata(10, OnPageSizeChanged, CoercePageSize));

    public static readonly DependencyProperty TotalProperty = DependencyProperty.Register(
        nameof(Total), typeof(int), typeof(VPagination),
        new FrameworkPropertyMetadata(0, OnPagingChanged, CoerceTotal));

    public static readonly DependencyProperty PageCountProperty = DependencyProperty.Register(
        nameof(PageCount), typeof(int), typeof(VPagination),
        new FrameworkPropertyMetadata(0, OnPageCountChanged, CoercePageCount));

    public static readonly DependencyProperty LayoutProperty = DependencyProperty.Register(
        nameof(Layout), typeof(string), typeof(VPagination),
        new FrameworkPropertyMetadata("prev, pager, next, jumper, ->, total", OnPagingChanged));

    public static readonly DependencyProperty PageSizesProperty = DependencyProperty.Register(
        nameof(PageSizes), typeof(int[]), typeof(VPagination),
        new FrameworkPropertyMetadata(new[] { 10, 20, 30, 40, 50, 100 }, OnPagingChanged));

    public static readonly DependencyProperty PagerCountProperty = DependencyProperty.Register(
        nameof(PagerCount), typeof(int), typeof(VPagination),
        new FrameworkPropertyMetadata(7, OnPagingChanged, CoercePagerCount));

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
        nameof(Size), typeof(VSize), typeof(VPagination),
        new PropertyMetadata(VSize.Default, OnAppearanceChanged));

    public static readonly DependencyProperty SmallProperty = DependencyProperty.Register(
        nameof(Small), typeof(bool), typeof(VPagination), new PropertyMetadata(false, OnAppearanceChanged));

    /// <summary>
    /// 只读：Size 为 Small 或 Small 为 true。
    /// </summary>
    private static readonly DependencyPropertyKey IsCompactPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsCompact), typeof(bool), typeof(VPagination), new PropertyMetadata(false));

    public static readonly DependencyProperty PaginationBackgroundProperty = DependencyProperty.Register(
        nameof(PaginationBackground), typeof(bool), typeof(VPagination), new PropertyMetadata(false));

    public static readonly DependencyProperty HideOnSinglePageProperty = DependencyProperty.Register(
        nameof(HideOnSinglePage), typeof(bool), typeof(VPagination), new PropertyMetadata(false, OnPagingChanged));

    public static readonly DependencyProperty PrevTextProperty = DependencyProperty.Register(
        nameof(PrevText), typeof(string), typeof(VPagination), new PropertyMetadata(string.Empty, OnPagingChanged));

    public static readonly DependencyProperty NextTextProperty = DependencyProperty.Register(
        nameof(NextText), typeof(string), typeof(VPagination), new PropertyMetadata(string.Empty, OnPagingChanged));

    public static readonly DependencyProperty PrevContentProperty = DependencyProperty.Register(
        nameof(PrevContent), typeof(object), typeof(VPagination), new PropertyMetadata(null, OnPagingChanged));

    public static readonly DependencyProperty NextContentProperty = DependencyProperty.Register(
        nameof(NextContent), typeof(object), typeof(VPagination), new PropertyMetadata(null, OnPagingChanged));

    private Panel? _leftPanel;
    private Panel? _rightPanel;
    private Button? _previousButton;
    private Button? _nextButton;
    private ListBox? _pageList;
    private VSelect? _sizeSelector;
    private FrameworkElement? _jumperPanel;
    private TextBox? _jumperInput;
    private TextBlock? _totalText;
    private bool _syncing;
    private bool _refreshing;
    private bool _hiddenBySinglePage;
    private bool _applyingSinglePageVisibility;
    private int _pageCountOverride;
    private int _effectivePageCount = 1;

    /// <summary>当前页变化（对应 Element 的 current-change）。</summary>
    public event EventHandler<int>? CurrentPageChanged;
    /// <summary>每页条数变化（对应 Element 的 size-change）。</summary>
    public event EventHandler<int>? PageSizeChanged;
    public event EventHandler<int>? PrevClick;
    public event EventHandler<int>? NextClick;

    public int CurrentPage
    {
        get => (int)GetValue(CurrentPageProperty);
        set => SetValue(CurrentPageProperty, value);
    }

    public int PageSize
    {
        get => (int)GetValue(PageSizeProperty);
        set => SetValue(PageSizeProperty, value);
    }

    public int Total
    {
        get => (int)GetValue(TotalProperty);
        set => SetValue(TotalProperty, value);
    }

    /// <summary>
    /// 总页数。对应 Element 的 page-count：设为大于 0 的值时直接采用，
    /// 不再由 Total / PageSize 计算；为 0（默认）时自动计算，并把结果回写到本属性。
    /// </summary>
    public int PageCount
    {
        get => (int)GetValue(PageCountProperty);
        set => SetValue(PageCountProperty, value);
    }

    public string Layout
    {
        get => (string)GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    public int[] PageSizes
    {
        get => (int[])GetValue(PageSizesProperty);
        set => SetValue(PageSizesProperty, value);
    }

    public int PagerCount
    {
        get => (int)GetValue(PagerCountProperty);
        set => SetValue(PagerCountProperty, value);
    }

    /// <summary>
    /// 尺寸：Large / Default / Small，对应 Element Plus 的 size。
    /// </summary>
    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>
    /// 紧凑模式，对应 Element UI 2 的 small。等价于 Size="Small"，两者任一生效即可。
    /// </summary>
    public bool Small
    {
        get => (bool)GetValue(SmallProperty);
        set => SetValue(SmallProperty, value);
    }

    public bool IsCompact => (bool)GetValue(IsCompactPropertyKey.DependencyProperty);

    /// <summary>
    /// 页码按钮带浅色底，对应 Element 的 background。
    /// </summary>
    public bool PaginationBackground
    {
        get => (bool)GetValue(PaginationBackgroundProperty);
        set => SetValue(PaginationBackgroundProperty, value);
    }

    public bool HideOnSinglePage
    {
        get => (bool)GetValue(HideOnSinglePageProperty);
        set => SetValue(HideOnSinglePageProperty, value);
    }

    public string PrevText
    {
        get => (string)GetValue(PrevTextProperty);
        set => SetValue(PrevTextProperty, value);
    }

    public string NextText
    {
        get => (string)GetValue(NextTextProperty);
        set => SetValue(NextTextProperty, value);
    }

    /// <summary>
    /// 自定义「上一页」按钮的内容，对应 Element 的 prev 插槽。设置后覆盖 PrevText。
    /// </summary>
    public object? PrevContent
    {
        get => GetValue(PrevContentProperty);
        set => SetValue(PrevContentProperty, value);
    }

    /// <summary>
    /// 自定义「下一页」按钮的内容，对应 Element 的 next 插槽。设置后覆盖 NextText。
    /// </summary>
    public object? NextContent
    {
        get => GetValue(NextContentProperty);
        set => SetValue(NextContentProperty, value);
    }

    private static object CoerceCurrentPage(DependencyObject sender, object value)
        => Math.Clamp((int)value, 1, ((VPagination)sender)._effectivePageCount);

    private static object CoercePageSize(DependencyObject sender, object value)
        => Math.Max(1, (int)value);

    private static object CoerceTotal(DependencyObject sender, object value)
        => Math.Max(0, (int)value);

    private static object CoercePageCount(DependencyObject sender, object value)
        => Math.Max(0, (int)value);

    private static object CoercePagerCount(DependencyObject sender, object value)
    {
        var count = Math.Clamp((int)value, 5, 21);
        return count % 2 == 0 ? count - 1 : count;
    }

    private static void OnCurrentPageChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var pagination = (VPagination)sender;
        pagination.Refresh();
        pagination.CurrentPageChanged?.Invoke(pagination, (int)e.NewValue);
    }

    private static void OnPageSizeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var pagination = (VPagination)sender;
        pagination.Refresh();
        pagination.PageSizeChanged?.Invoke(pagination, (int)e.NewValue);
    }

    private static void OnPageCountChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var pagination = (VPagination)sender;
        if (!pagination._refreshing)
            pagination._pageCountOverride = Math.Max(0, (int)e.NewValue);
        pagination.Refresh();
    }

    private static void OnPagingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VPagination)sender).Refresh();

    private static void OnAppearanceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((VPagination)d).UpdateCompactState();

    private void UpdateCompactState()
        => SetValue(IsCompactPropertyKey, Small || Size == VSize.Small);

    static VPagination()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VPagination), new FrameworkPropertyMetadata(typeof(VPagination)));
    }

    public VPagination() => UpdateCompactState();

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        DetachTemplateParts();

        _leftPanel = GetTemplateChild("LeftPanel") as Panel;
        _rightPanel = GetTemplateChild("RightPanel") as Panel;
        _previousButton = GetTemplateChild("PreviousButton") as Button;
        _nextButton = GetTemplateChild("NextButton") as Button;
        _pageList = GetTemplateChild("PageList") as ListBox;
        _sizeSelector = GetTemplateChild("SizeSelector") as VSelect;
        _jumperPanel = GetTemplateChild("JumperPanel") as FrameworkElement;
        _totalText = GetTemplateChild("TotalText") as TextBlock;

        _jumperInput = _jumperPanel?.FindName("JumperInput") as TextBox;
        if (_previousButton != null)
            _previousButton.Click += PreviousButton_Click;
        if (_nextButton != null)
            _nextButton.Click += NextButton_Click;
        if (_pageList != null)
            _pageList.SelectionChanged += PageList_SelectionChanged;
        if (_sizeSelector != null)
            _sizeSelector.SelectionChanged += SizeSelector_SelectionChanged;
        if (_jumperInput != null)
        {
            _jumperInput.LostFocus += JumperInput_LostFocus;
            _jumperInput.KeyDown += JumperInput_KeyDown;
        }

        Refresh();
    }

    private void DetachTemplateParts()
    {
        if (_previousButton != null)
            _previousButton.Click -= PreviousButton_Click;
        if (_nextButton != null)
            _nextButton.Click -= NextButton_Click;
        if (_pageList != null)
            _pageList.SelectionChanged -= PageList_SelectionChanged;
        if (_sizeSelector != null)
            _sizeSelector.SelectionChanged -= SizeSelector_SelectionChanged;
        if (_jumperInput != null)
        {
            _jumperInput.LostFocus -= JumperInput_LostFocus;
            _jumperInput.KeyDown -= JumperInput_KeyDown;
        }
    }

    private void PreviousButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentPage <= 1)
            return;
        SetCurrentValue(CurrentPageProperty, CurrentPage - 1);
        PrevClick?.Invoke(this, CurrentPage);
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentPage >= PageCount)
            return;
        SetCurrentValue(CurrentPageProperty, CurrentPage + 1);
        NextClick?.Invoke(this, CurrentPage);
    }

    private void PageList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_syncing && _pageList?.SelectedItem is int page)
            SetCurrentValue(CurrentPageProperty, page);
    }

    private void SizeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_syncing && _sizeSelector?.SelectedValue is int size)
            SetCurrentValue(PageSizeProperty, size);
    }

    private void JumperInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;
        ApplyJumper();
        e.Handled = true;
    }

    private void JumperInput_LostFocus(object sender, RoutedEventArgs e) => ApplyJumper();

    private void ApplyJumper()
    {
        if (_jumperInput == null)
            return;
        if (int.TryParse(_jumperInput.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var page))
            SetCurrentValue(CurrentPageProperty, page);
        _jumperInput.Text = CurrentPage.ToString(CultureInfo.CurrentCulture);
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        // 外部代码改了 Visibility 就接管它的控制权，单页隐藏逻辑不要再替它翻回来
        if (e.Property == VisibilityProperty && !_applyingSinglePageVisibility)
            _hiddenBySinglePage = false;
    }

    private void ApplySinglePageVisibility()
    {
        if (HideOnSinglePage && PageCount <= 1)
        {
            if (_hiddenBySinglePage)
                return;
            _applyingSinglePageVisibility = true;
            try { Visibility = Visibility.Collapsed; }
            finally { _applyingSinglePageVisibility = false; }
            _hiddenBySinglePage = true;
        }
        else if (_hiddenBySinglePage)
        {
            _applyingSinglePageVisibility = true;
            try { Visibility = Visibility.Visible; }
            finally { _applyingSinglePageVisibility = false; }
            _hiddenBySinglePage = false;
        }
    }

    private void Refresh()
    {
        // 总页数：显式设置过就用它，否则按总数算
        _refreshing = true;
        var derived = Math.Max(1, (int)(((long)Total + PageSize - 1) / PageSize));
        _effectivePageCount = _pageCountOverride > 0 ? _pageCountOverride : derived;
        if (PageCount != _effectivePageCount)
            SetCurrentValue(PageCountProperty, _effectivePageCount);
        _refreshing = false;

        // 总页数变小时，当前页要跟着收回来
        CoerceValue(CurrentPageProperty);

        ApplySinglePageVisibility();

        ApplyLayout();

        if (_previousButton != null)
        {
            _previousButton.IsEnabled = CurrentPage > 1;
            _previousButton.Content = PrevContent ?? (string.IsNullOrEmpty(PrevText) ? "‹" : PrevText);
        }

        if (_nextButton != null)
        {
            _nextButton.IsEnabled = CurrentPage < PageCount;
            _nextButton.Content = NextContent ?? (string.IsNullOrEmpty(NextText) ? "›" : NextText);
        }

        if (_sizeSelector != null)
        {
            _syncing = true;
            _sizeSelector.ItemsSource = PageSizes;
            _sizeSelector.SelectedValue = PageSize;
            _syncing = false;
        }

        if (_totalText != null)
            _totalText.Text = $"共 {Total} 条";
        if (_jumperInput != null && !_jumperInput.IsKeyboardFocusWithin)
            _jumperInput.Text = CurrentPage.ToString(CultureInfo.CurrentCulture);
        if (_pageList == null)
            return;

        _syncing = true;
        _pageList.ItemsSource = BuildPageItems();
        _pageList.SelectedItem = CurrentPage;
        _syncing = false;
    }

    /// <summary>
    /// 按 Layout 排布各部件：按书写顺序排列，"->" / "->>" 之后的部件移到右侧。
    /// </summary>
    private void ApplyLayout()
    {
        if (_leftPanel is null || _rightPanel is null)
            return;

        var layout = (Layout ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var hasPush = false;
        foreach (var token in layout)
            hasPush |= token is "->" or "->>";

        var pushIndex = Array.FindIndex(layout, token => token is "->" or "->>");
        var useRight = hasPush && pushIndex == 0;
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var part in new FrameworkElement?[] { _sizeSelector, _previousButton, _pageList, _nextButton, _jumperPanel, _totalText })
        {
            if (part is null)
                continue;
            if (part.Parent is Panel parent)
                parent.Children.Remove(part);
            part.Visibility = Visibility.Collapsed;
        }

        foreach (var token in layout)
        {
            if (token is "->" or "->>")
            {
                useRight = true;
                continue;
            }

            if (!visited.Add(token))
                continue;

            var part = token.ToLowerInvariant() switch
            {
                "sizes" => _sizeSelector,
                "prev" => _previousButton,
                "pager" => _pageList,
                "next" => _nextButton,
                "jumper" => _jumperPanel,
                "total" => _totalText,
                _ => null
            };
            if (part is null)
                continue;

            var target = useRight ? _rightPanel : _leftPanel;
            target.Children.Add(part);
            part.Visibility = Visibility.Visible;
        }
    }

    private List<object> BuildPageItems()
    {
        var pages = new List<int>();
        if (PageCount <= PagerCount)
        {
            pages = Enumerable.Range(1, PageCount).ToList();
        }
        else
        {
            var innerCount = PagerCount - 2;
            var start = Math.Max(2, CurrentPage - innerCount / 2);
            var end = Math.Min(PageCount - 1, start + innerCount - 1);
            start = Math.Max(2, end - innerCount + 1);
            pages = Enumerable.Range(start, end - start + 1).Prepend(1).Append(PageCount).ToList();
        }

        var items = new List<object>();
        for (var i = 0; i < pages.Count; i++)
        {
            if (i > 0 && pages[i] - pages[i - 1] > 1)
                items.Add("…");
            items.Add(pages[i]);
        }

        return items;
    }
}
