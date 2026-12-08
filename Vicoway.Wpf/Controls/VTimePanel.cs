using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 时间面板（对应 Element 的 time-picker 面板）：时 / 分 / 秒 三列可滚动列表，
/// 顶部是单位标题，底部是「取消 / 确定」。
/// 本身不带下拉框，由上层决定放在弹出层还是别的容器里。
/// </summary>
public class VTimePanel : Control
{
    public static readonly DependencyProperty TimeProperty = DependencyProperty.Register(
        nameof(Time), typeof(TimeSpan?), typeof(VTimePanel),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTimeChanged));

    public static readonly DependencyProperty ShowHourProperty = DependencyProperty.Register(
        nameof(ShowHour), typeof(bool), typeof(VTimePanel), new PropertyMetadata(true, OnUnitVisibilityChanged));

    public static readonly DependencyProperty ShowMinuteProperty = DependencyProperty.Register(
        nameof(ShowMinute), typeof(bool), typeof(VTimePanel), new PropertyMetadata(true, OnUnitVisibilityChanged));

    public static readonly DependencyProperty ShowSecondProperty = DependencyProperty.Register(
        nameof(ShowSecond), typeof(bool), typeof(VTimePanel), new PropertyMetadata(true, OnUnitVisibilityChanged));

    private ListBox? _hours;
    private ListBox? _minutes;
    private ListBox? _seconds;
    private UniformGrid? _columnHost;
    private UniformGrid? _headerHost;
    private TextBlock? _hourHeader;
    private TextBlock? _minuteHeader;
    private TextBlock? _secondHeader;
    private FrameworkElement? _hourCell;
    private FrameworkElement? _minuteCell;
    private FrameworkElement? _secondCell;
    private Button? _confirmButton;
    private Button? _cancelButton;
    private bool _syncing;

    static VTimePanel()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTimePanel),
            new FrameworkPropertyMetadata(typeof(VTimePanel)));
    }

    public VTimePanel()
    {
        // 弹出层打开时才有真实尺寸，布局稳定后再对齐一次（构造时只挂一次，避免模板重套时越挂越多）
        Loaded += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(SyncFromTime));
    }

    /// <summary>当前时间；三列都没选时为 null。</summary>
    public TimeSpan? Time
    {
        get => (TimeSpan?)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    public bool ShowHour
    {
        get => (bool)GetValue(ShowHourProperty);
        set => SetValue(ShowHourProperty, value);
    }

    public bool ShowMinute
    {
        get => (bool)GetValue(ShowMinuteProperty);
        set => SetValue(ShowMinuteProperty, value);
    }

    public bool ShowSecond
    {
        get => (bool)GetValue(ShowSecondProperty);
        set => SetValue(ShowSecondProperty, value);
    }

    /// <summary>点了「确定」。</summary>
    public event EventHandler? Confirmed;

    /// <summary>点了「取消」。</summary>
    public event EventHandler? Cancelled;

    public override void OnApplyTemplate()
    {
        DetachParts();

        base.OnApplyTemplate();

        _hours = GetTemplateChild("PART_HourList") as ListBox;
        _minutes = GetTemplateChild("PART_MinuteList") as ListBox;
        _seconds = GetTemplateChild("PART_SecondList") as ListBox;
        _columnHost = GetTemplateChild("PART_ColumnHost") as UniformGrid;
        _headerHost = GetTemplateChild("PART_HeaderHost") as UniformGrid;
        _hourHeader = GetTemplateChild("PART_HourHeader") as TextBlock;
        _minuteHeader = GetTemplateChild("PART_MinuteHeader") as TextBlock;
        _secondHeader = GetTemplateChild("PART_SecondHeader") as TextBlock;
        _hourCell = GetTemplateChild("PART_HourCell") as FrameworkElement;
        _minuteCell = GetTemplateChild("PART_MinuteCell") as FrameworkElement;
        _secondCell = GetTemplateChild("PART_SecondCell") as FrameworkElement;

        Fill(_hours, 24);
        Fill(_minutes, 60);
        Fill(_seconds, 60);

        if (_hours is not null)
            _hours.SelectionChanged += OnColumnSelectionChanged;
        if (_minutes is not null)
            _minutes.SelectionChanged += OnColumnSelectionChanged;
        if (_seconds is not null)
            _seconds.SelectionChanged += OnColumnSelectionChanged;

        if (GetTemplateChild("PART_Confirm") is Button confirm)
        {
            _confirmButton = confirm;
            confirm.Click += ConfirmButton_Click;
        }

        if (GetTemplateChild("PART_Cancel") is Button cancel)
        {
            _cancelButton = cancel;
            cancel.Click += CancelButton_Click;
        }

        ApplyUnitVisibility();
        SyncFromTime();
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e) => Confirmed?.Invoke(this, EventArgs.Empty);

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);

    private void DetachParts()
    {
        if (_hours is not null)
            _hours.SelectionChanged -= OnColumnSelectionChanged;
        if (_minutes is not null)
            _minutes.SelectionChanged -= OnColumnSelectionChanged;
        if (_seconds is not null)
            _seconds.SelectionChanged -= OnColumnSelectionChanged;
        if (_confirmButton is not null)
            _confirmButton.Click -= ConfirmButton_Click;
        if (_cancelButton is not null)
            _cancelButton.Click -= CancelButton_Click;
    }

    private static void Fill(ListBox? list, int count)
    {
        if (list is null || list.Items.Count > 0)
            return;

        // 00 / 01 / … 和 Element 一致，两列宽固定，滚动时不会左右抖
        for (var i = 0; i < count; i++)
            list.Items.Add(i.ToString("D2"));
    }

    private void OnColumnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_syncing)
            return;

        var hour = Math.Max(0, _hours?.SelectedIndex ?? 0);
        var minute = Math.Max(0, _minutes?.SelectedIndex ?? 0);
        var second = Math.Max(0, _seconds?.SelectedIndex ?? 0);

        SetCurrentValue(TimeProperty, new TimeSpan(hour, minute, second));

        if (sender is ListBox list)
            CenterSelected(list);
    }

    private void CenterSelected(ListBox list)
    {
        if (list.SelectedIndex < 0 || !IsLoaded)
            return;

        if (FindScrollViewer(list) is not { } scroll)
            return;

        // 面板刚打开时还没排过版，视口是 0，等一轮布局再算
        if (scroll.ViewportHeight <= 0)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => CenterSelected(list)));
            return;
        }

        var itemHeight = list.ItemContainerGenerator.ContainerFromIndex(list.SelectedIndex) is ListBoxItem item
                         && item.ActualHeight > 0
            ? item.ActualHeight
            : 32d;

        // 列表内容上下各留了半屏，滚到 index * 高度就等于把该项放在正中
        scroll.ScrollToVerticalOffset(list.SelectedIndex * itemHeight);
        scroll.UpdateLayout();
    }

    private static ScrollViewer? FindScrollViewer(DependencyObject root)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is ScrollViewer viewer)
                return viewer;

            if (FindScrollViewer(child) is { } nested)
                return nested;
        }

        return null;
    }

    private void ApplyUnitVisibility()
    {
        ShowCell(_hourCell, ShowHour);
        ShowCell(_minuteCell, ShowMinute);
        ShowCell(_secondCell, ShowSecond);

        // 表头也要跟着隐藏，否则 UniformGrid 会把「秒」换行挤到「时」下面
        ShowCell(_hourHeader, ShowHour);
        ShowCell(_minuteHeader, ShowMinute);
        ShowCell(_secondHeader, ShowSecond);

        var count = (ShowHour ? 1 : 0) + (ShowMinute ? 1 : 0) + (ShowSecond ? 1 : 0);

        if (_columnHost is not null)
            _columnHost.Columns = Math.Max(1, count);
        if (_headerHost is not null)
            _headerHost.Columns = Math.Max(1, count);
    }

    private static void ShowCell(FrameworkElement? cell, bool show)
        => cell?.SetCurrentValue(VisibilityProperty, show ? Visibility.Visible : Visibility.Collapsed);

    private void SyncFromTime()
    {
        _syncing = true;

        try
        {
            var time = Time;

            SetIndex(_hours, time?.Hours ?? -1);
            SetIndex(_minutes, time?.Minutes ?? -1);
            SetIndex(_seconds, time?.Seconds ?? -1);
        }
        finally
        {
            _syncing = false;
        }

        if (_hours is not null)
            CenterSelected(_hours);
        if (_minutes is not null)
            CenterSelected(_minutes);
        if (_seconds is not null)
            CenterSelected(_seconds);
    }

    private static void SetIndex(ListBox? list, int index)
    {
        if (list is null)
            return;

        list.SelectedIndex = index < 0 || index >= list.Items.Count ? -1 : index;
    }

    private static void OnTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((VTimePanel)d).SyncFromTime();

    private static void OnUnitVisibilityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((VTimePanel)d).ApplyUnitVisibility();
}
