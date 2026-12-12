using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public enum PickerKind
{
    Time,
    Date,
    DateTime,
    DateRange,
    DateTimeRange,
    MonthRange,
    TimeRange
}

/// <summary>日期选择器的选择单位（Element 的 type：date / week / month / year）。</summary>
public enum VDatePickerType
{
    Date,
    Week,
    Month,
    Year
}

/// <summary>日期范围选择器的类型（Element 的 daterange / datetimerange / monthrange）。</summary>
public enum VDateRangeType
{
    Date,
    DateTime,
    Month
}

public abstract class VDateTimePickerBase : Control
{
    public static readonly DependencyProperty SelectedDateProperty = DependencyProperty.Register(
        nameof(SelectedDate), typeof(DateTime?), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnSelectedDateChanged));

    public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
        nameof(Format), typeof(string), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata("yyyy-MM-dd HH:mm:ss", OnFormatChanged));

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata("请选择日期"));

    public static readonly DependencyProperty ClearableProperty = DependencyProperty.Register(
        nameof(Clearable), typeof(bool), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(true, OnClearableChanged));

    public static readonly DependencyProperty EditableProperty = DependencyProperty.Register(
        nameof(Editable), typeof(bool), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(true, OnEditableChanged));

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
        nameof(Size), typeof(VSize), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(DateTime?), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(null, OnRangeChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(DateTime?), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(null, OnRangeChanged));

    /// <summary>选择单位，只在 <see cref="VDatePicker"/> 上起作用。</summary>
    public static readonly DependencyProperty PickerTypeProperty = DependencyProperty.Register(
        nameof(PickerType), typeof(VDatePickerType), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(VDatePickerType.Date, OnPickerTypeChanged));

    /// <summary>
    /// 没有选中值时，面板打开后默认显示的日期（Element 的 default-value）。
    /// 只是显示，不会变成选中值。
    /// </summary>
    public static readonly DependencyProperty DefaultValueProperty = DependencyProperty.Register(
        nameof(DefaultValue), typeof(DateTime?), typeof(VDateTimePickerBase),
        new FrameworkPropertyMetadata(null));

    private ToggleButton? _toggle;
    protected Popup? _popup;
    private UIElement? _popupChild;
    private TextBox? _input;
    private TextBlock? _placeholder;
    private Button? _clearButton;
    private System.Windows.Controls.Calendar? _calendar;
    private FrameworkElement? _timePanel;
    private VTimePanel? _timeSpinner;
    private ComboBox? _rangeComboStyleSource;
    private System.Windows.Controls.Calendar? _rangeStartCalendar;
    private System.Windows.Controls.Calendar? _rangeEndCalendar;
    private Panel? _rangeStartTimePanel;
    private Panel? _rangeEndTimePanel;
    private FrameworkElement? _calendarPanel;
    private FrameworkElement? _rangePanel;
    private FrameworkElement? _unitRangePanel;
    private ContentControl? _unitHost;
    private ContentControl? _rangeStartUnitHost;
    private ContentControl? _rangeEndUnitHost;
    private PickerUnitPanel? _unitPanel;
    private readonly PickerUnitPanel?[] _rangeUnitPanels = new PickerUnitPanel?[2];
    private readonly ComboBox?[][] _rangeTimeRows = { new ComboBox?[3], new ComboBox?[3] };
    private Panel? _timeRangeStartPanel;
    private Panel? _timeRangeEndPanel;
    private FrameworkElement? _timeRangePanel;
    private readonly ComboBox?[][] _timeRangeRows = { new ComboBox?[3], new ComboBox?[3] };
    private int _unitYear;
    private readonly int[] _rangeUnitYears = new int[2];
    // 范围选择：正在点的这一段的起点（第一次点击）；没点过就是 null
    private DateTime? _rangeAnchor;
    private DateTime? _rangeStart;
    private DateTime? _rangeEnd;
    private FrameworkElement? _calendarIcon;
    private FrameworkElement? _clockIcon;
    private Window? _window;
    private DateTime _workingValue;
    private bool _synchronizingParts;
    private bool _committingInput;

    protected abstract PickerKind Kind { get; }

    static VDateTimePickerBase()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VDateTimePickerBase),
            new FrameworkPropertyMetadata(typeof(VDateTimePickerBase)));
    }

    protected VDateTimePickerBase()
    {
        _workingValue = GetFallbackValue();
        Loaded += VDateTimePickerBase_Loaded;
        Unloaded += VDateTimePickerBase_Unloaded;
    }

    public DateTime? SelectedDate
    {
        get => (DateTime?)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public string Format
    {
        get => (string?)GetValue(FormatProperty) ?? string.Empty;
        set => SetValue(FormatProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool Clearable
    {
        get => (bool)GetValue(ClearableProperty);
        set => SetValue(ClearableProperty, value);
    }

    public bool Editable
    {
        get => (bool)GetValue(EditableProperty);
        set => SetValue(EditableProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public DateTime? Minimum
    {
        get => (DateTime?)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public DateTime? Maximum
    {
        get => (DateTime?)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public VDatePickerType PickerType
    {
        get => (VDatePickerType)GetValue(PickerTypeProperty);
        set => SetValue(PickerTypeProperty, value);
    }

    public DateTime? DefaultValue
    {
        get => (DateTime?)GetValue(DefaultValueProperty);
        set => SetValue(DefaultValueProperty, value);
    }

    public event EventHandler? SelectedDateChanged;

    private const string RangeSeparator = " 至 ";

    private bool IsDayRange => Kind is PickerKind.DateRange or PickerKind.DateTimeRange;

    private bool IsRange => IsDayRange || Kind is PickerKind.MonthRange or PickerKind.TimeRange;

    private bool HasTime => Kind is PickerKind.Time or PickerKind.DateTime or PickerKind.DateTimeRange or PickerKind.TimeRange;

    private bool UsesUnitPanel => Kind == PickerKind.Date &&
                                   PickerType is VDatePickerType.Month or VDatePickerType.Year;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_toggle != null)
            _toggle.Click -= Toggle_Click;
        if (_popup != null)
        {
            _popup.Opened -= Popup_Opened;
            _popup.Closed -= Popup_Closed;
        }
        PopupWheelHelper.Detach(_popupChild);
        _popupChild = null;
        if (_input != null)
        {
            _input.PreviewMouseLeftButtonUp -= Input_PreviewMouseLeftButtonUp;
            _input.LostKeyboardFocus -= Input_LostKeyboardFocus;
            _input.KeyDown -= Input_KeyDown;
            _input.TextChanged -= Input_TextChanged;
        }
        if (_clearButton != null)
            _clearButton.Click -= ClearButton_Click;
        if (_calendar != null)
        {
            _calendar.SelectedDatesChanged -= Calendar_SelectedDatesChanged;
            _calendar.RemoveHandler(Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(Calendar_PreviewMouseUp));
        }
        if (_timeSpinner != null)
        {
            _timeSpinner.Confirmed -= TimeSpinner_Confirmed;
            _timeSpinner.Cancelled -= TimeSpinner_Cancelled;
        }
        foreach (var calendar in new[] { _rangeStartCalendar, _rangeEndCalendar })
        {
            if (calendar is null)
                continue;
            calendar.RemoveHandler(Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(RangeCalendar_PreviewMouseUp));
            calendar.DisplayDateChanged -= RangeCalendar_DisplayDateChanged;
        }
        foreach (var combo in _rangeTimeRows.SelectMany(row => row).OfType<ComboBox>())
            combo.SelectionChanged -= RangeTime_SelectionChanged;
        foreach (var combo in _timeRangeRows.SelectMany(row => row).OfType<ComboBox>())
            combo.SelectionChanged -= TimeRange_SelectionChanged;

        _toggle = GetTemplateChild("Toggle") as ToggleButton;
        _popup = GetTemplateChild("Popup") as Popup;
        _input = GetTemplateChild("Input") as TextBox;
        _placeholder = GetTemplateChild("PlaceholderText") as TextBlock;
        _clearButton = GetTemplateChild("ClearButton") as Button;
        _calendar = GetTemplateChild("Calendar") as System.Windows.Controls.Calendar;
        _calendarPanel = GetTemplateChild("CalendarPanel") as FrameworkElement;
        _timePanel = GetTemplateChild("TimePanel") as FrameworkElement;
        _timeSpinner = GetTemplateChild("TimeSpinner") as VTimePanel;
        _rangeComboStyleSource = GetTemplateChild("RangeComboStyleSource") as ComboBox;
        // 日历 / 时钟图标画在 Toggle 的模板里，本控件的 GetTemplateChild 找不到，UpdateIcons 里现取
        _calendarIcon = null;
        _clockIcon = null;
        _rangePanel = GetTemplateChild("RangePanel") as FrameworkElement;
        _rangeStartCalendar = GetTemplateChild("RangeStartCalendar") as System.Windows.Controls.Calendar;
        _rangeEndCalendar = GetTemplateChild("RangeEndCalendar") as System.Windows.Controls.Calendar;
        _rangeStartTimePanel = GetTemplateChild("RangeStartTimePanel") as Panel;
        _rangeEndTimePanel = GetTemplateChild("RangeEndTimePanel") as Panel;
        _unitHost = GetTemplateChild("UnitHost") as ContentControl;
        _timeRangePanel = GetTemplateChild("TimeRangePanel") as FrameworkElement;
        _timeRangeStartPanel = GetTemplateChild("TimeRangeStartPanel") as Panel;
        _timeRangeEndPanel = GetTemplateChild("TimeRangeEndPanel") as Panel;
        _unitRangePanel = GetTemplateChild("UnitRangePanel") as FrameworkElement;
        _rangeStartUnitHost = GetTemplateChild("RangeStartUnitHost") as ContentControl;
        _rangeEndUnitHost = GetTemplateChild("RangeEndUnitHost") as ContentControl;
        _unitPanel = null;
        _rangeUnitPanels[0] = null;
        _rangeUnitPanels[1] = null;

        if (_toggle != null)
            _toggle.Click += Toggle_Click;
        if (_popup != null)
        {
            _popup.Opened += Popup_Opened;
            _popup.Closed += Popup_Closed;
            _popupChild = _popup.Child;
            PopupWheelHelper.Attach(_popupChild);
        }
        if (_input != null)
        {
            _input.PreviewMouseLeftButtonUp += Input_PreviewMouseLeftButtonUp;
            _input.LostKeyboardFocus += Input_LostKeyboardFocus;
            _input.KeyDown += Input_KeyDown;
            _input.TextChanged += Input_TextChanged;
        }
        if (_clearButton != null)
            _clearButton.Click += ClearButton_Click;
        if (_calendar != null)
        {
            _calendar.SelectedDatesChanged += Calendar_SelectedDatesChanged;
            // 日历自己可能把这个事件标成已处理，所以要求处理过的也要收到
            _calendar.AddHandler(Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(Calendar_PreviewMouseUp), true);
        }
        if (_timeSpinner != null)
        {
            _timeSpinner.Confirmed += TimeSpinner_Confirmed;
            _timeSpinner.Cancelled += TimeSpinner_Cancelled;
        }

        foreach (var calendar in new[] { _rangeStartCalendar, _rangeEndCalendar })
        {
            if (calendar is null)
                continue;
            calendar.AddHandler(Mouse.PreviewMouseUpEvent, new MouseButtonEventHandler(RangeCalendar_PreviewMouseUp), true);
            calendar.DisplayDateChanged += RangeCalendar_DisplayDateChanged;
        }
        BuildRangeTimeRow(_rangeStartTimePanel, 0);
        BuildRangeTimeRow(_rangeEndTimePanel, 1);
        BuildRangeTimeRow(_timeRangeStartPanel, 0, _timeRangeRows, TimeRange_SelectionChanged);
        BuildRangeTimeRow(_timeRangeEndPanel, 1, _timeRangeRows, TimeRange_SelectionChanged);
        ApplySelectionMode();

        UpdateEditableState();
        UpdateClearButtonVisibility();
        UpdateKindVisibility();
        UpdateIcons();
        UpdateTimeUnits();
        UpdateDisplayText();
        SynchronizeEditor(GetDisplayValue(), includeCalendar: true);
    }

    // 周选择要把一整周标出来，单选模式放不下七天
    private void ApplySelectionMode()
    {
        if (_calendar != null)
            _calendar.SelectionMode = Kind == PickerKind.Date && PickerType == VDatePickerType.Week
                ? CalendarSelectionMode.MultipleRange
                : CalendarSelectionMode.SingleDate;
    }

    /// <summary>
    /// 没有选中值时面板显示哪一天：默认显示日期，再不行才用今天。
    /// </summary>
    protected DateTime GetDisplayValue()
    {
        var fallback = GetFallbackValue();
        return SelectedDate ?? ClampValue(DefaultValue) ?? fallback;
    }

    private static void OnPickerTypeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateTimePickerBase)sender;
        owner.ApplySelectionMode();
        owner.UpdateKindVisibility();
        owner.SynchronizeEditor(owner.GetDisplayValue(), includeCalendar: true);
    }

    private void BuildRangeTimeRow(Panel? panel, int row)
        => BuildRangeTimeRow(panel, row, _rangeTimeRows, RangeTime_SelectionChanged);

    private void BuildRangeTimeRow(Panel? panel, int row, ComboBox?[][] rows, SelectionChangedEventHandler handler)
    {
        if (panel is null)
            return;

        panel.Children.Clear();
        for (var i = 0; i < 3; i++)
        {
            if (i > 0)
            {
                var colon = new TextBlock
                {
                    Text = ":",
                    Width = 8,
                    Margin = new Thickness(3, 0, 3, 0),
                    FontSize = 14,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                colon.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
                panel.Children.Add(colon);
            }

            var combo = new ComboBox();

            // 样式对象从模板里拿，直接按 key 查在模板外找不到（键只存在于 Generic.xaml）
            if (_rangeComboStyleSource?.Style is { } comboStyle)
                combo.Style = comboStyle;
            PopulateTimeItems(combo, i == 0 ? 23 : 59);
            combo.SelectionChanged += handler;
            panel.Children.Add(combo);
            rows[row][i] = combo;
        }
    }

    private static void ShowTimeUnit(UIElement? element, bool show)
    {
        if (element != null)
            element.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 时 / 分 / 秒跟着 Format 走：格式里没有的单位不显示（比如 HH:mm 不显示秒）。
    /// </summary>
    private void UpdateTimeUnits()
    {
        var showHour = Format.IndexOfAny(new[] { 'H', 'h' }) >= 0;
        var showMinute = Format.IndexOf('m') >= 0;
        var showSecond = Format.IndexOf('s') >= 0;

        if (_timeSpinner is not null)
        {
            _timeSpinner.ShowHour = showHour;
            _timeSpinner.ShowMinute = showMinute;
            _timeSpinner.ShowSecond = showSecond;
        }
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsEnabledProperty)
        {
            if (!IsEnabled)
                ClosePopup();
            UpdateClearButtonVisibility();
        }
    }

    private static void OnSelectedDateChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateTimePickerBase)sender;
        var value = owner.ClampValue((DateTime?)e.NewValue);
        if (!NullableEquals(value, (DateTime?)e.NewValue))
        {
            owner.SetCurrentValue(SelectedDateProperty, value);
            return;
        }

        owner._workingValue = value ?? owner.GetFallbackValue();
        owner.UpdateDisplayText();
        owner.UpdateClearButtonVisibility();
        if (owner._popup?.IsOpen == true)
            owner.SynchronizeEditor(owner._workingValue, includeCalendar: true);
        owner.SelectedDateChanged?.Invoke(owner, EventArgs.Empty);
    }

    private static void OnFormatChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateTimePickerBase)sender;
        owner.UpdateTimeUnits();
        owner.UpdateDisplayText();
    }

    private static void OnClearableChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VDateTimePickerBase)sender).UpdateClearButtonVisibility();

    private static void OnEditableChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VDateTimePickerBase)sender).UpdateEditableState();

    private static void OnRangeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateTimePickerBase)sender;
        if (owner.SelectedDate is { } selected)
        {
            var clamped = owner.ClampValue(selected);
            if (clamped != selected)
                owner.SetCurrentValue(SelectedDateProperty, clamped);
        }

        owner._workingValue = owner.ClampValue(owner.SelectedDate ?? owner.GetFallbackValue())
            ?? owner.GetFallbackValue();
        if (owner._popup?.IsOpen == true)
            owner.SynchronizeEditor(owner._workingValue, includeCalendar: true);
        else
            owner.UpdateCalendarRange();
    }

    private DateTime GetFallbackValue()
    {
        var fallback = HasTime ? DateTime.Now : DateTime.Today;
        return ClampValue(NormalizeValue(fallback)) ?? fallback;
    }

    private DateTime? NormalizeValue(DateTime value)
        => HasTime ? value : value.Date;

    protected DateTime? ClampValue(DateTime? value)
    {
        if (value is not { } dateTime)
            return null;
        if (NormalizeValue(dateTime) != dateTime)
            dateTime = dateTime.Date;

        var minimum = Minimum;
        var maximum = Maximum;
        if (!HasTime)
        {
            minimum = minimum?.Date;
            maximum = maximum?.Date;
        }

        if (minimum is { } min && dateTime < min)
            dateTime = min;
        if (maximum is { } max && dateTime > max)
            dateTime = max;

        return NormalizeValue(dateTime);
    }

    protected static bool NullableEquals(DateTime? left, DateTime? right)
        => left.HasValue == right.HasValue && (!left.HasValue || left.Value == right!.Value);

    protected void UpdateDisplayText()
    {
        if (_input == null)
            return;
        if (_committingInput || _synchronizingParts)
            return;

        string text;
        if (IsRange)
        {
            var (start, end) = GetRangeValue();
            text = start is null || end is null
                ? string.Empty
                : FormatValue(start) + RangeSeparator + FormatValue(end);
        }
        else
        {
            text = FormatValue(SelectedDate);
        }

        if (_input.Text != text)
            _input.Text = text;
        UpdatePlaceholderVisibility();
    }

    private string FormatValue(DateTime? value)
    {
        if (value is not { } dateTime)
            return string.Empty;
        try
        {
            return dateTime.ToString(string.IsNullOrEmpty(Format) ? "yyyy-MM-dd HH:mm:ss" : Format,
                CultureInfo.CurrentCulture);
        }
        catch (ArgumentException)
        {
            return string.Empty;
        }
    }

    private void UpdatePlaceholderVisibility()
    {
        if (_placeholder != null)
            _placeholder.Visibility = string.IsNullOrEmpty(_input?.Text) ? Visibility.Visible : Visibility.Collapsed;
    }

    protected void UpdateClearButtonVisibility()
    {
        if (_clearButton != null)
            _clearButton.Visibility = Clearable && IsEnabled && HasValue
                ? Visibility.Visible
                : Visibility.Collapsed;
    }

    private void UpdateEditableState()
    {
        if (_input == null)
            return;
        _input.IsReadOnly = !Editable;
        _input.IsHitTestVisible = Editable;
        _input.Focusable = Editable;
        _input.Cursor = Editable ? Cursors.IBeam : Cursors.Arrow;
    }

    protected void UpdateKindVisibility()
    {
        SetVisible(_calendarPanel, (Kind is PickerKind.Date or PickerKind.DateTime) && !UsesUnitPanel);
        SetVisible(_timePanel, Kind is PickerKind.Time or PickerKind.DateTime);
        SetVisible(_timeRangePanel, Kind == PickerKind.TimeRange);
        SetVisible(_rangePanel, IsDayRange);
        SetVisible(_rangeStartTimePanel, Kind == PickerKind.DateTimeRange);
        SetVisible(_rangeEndTimePanel, Kind == PickerKind.DateTimeRange);
        SetVisible(_unitRangePanel, Kind == PickerKind.MonthRange);
        SetVisible(_unitHost, UsesUnitPanel && EnsureUnitPanels());
    }

    private static void SetVisible(FrameworkElement? element, bool visible)
    {
        if (element != null)
            element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>月 / 年面板现建一个，按钮样式取样式里的资源。</summary>
    private bool EnsureUnitPanels()
    {
        if (_unitPanel != null)
            return true;
        if (TryFindResource("VicowayPickerUnitButtonStyle") is not Style style || _unitHost is null)
            return false;

        _unitPanel = new PickerUnitPanel(style);
        _unitPanel.Picked += Unit_Picked;
        _unitPanel.Navigated += Unit_Navigated;
        _unitHost.Content = _unitPanel;
        return true;
    }

    private bool EnsureRangeUnitPanels()
    {
        if (_rangeUnitPanels[0] != null)
            return true;
        if (_rangeStartUnitHost is null || _rangeEndUnitHost is null ||
            TryFindResource("VicowayPickerUnitButtonStyle") is not Style style)
            return false;

        for (var side = 0; side < 2; side++)
        {
            // 回调不能用 for 的循环变量：两边会共用同一个值
            var current = side;
            var panel = new PickerUnitPanel(style);
            panel.Picked += index => RangeUnit_Picked(current, index);
            panel.Navigated += delta => RangeUnit_Navigated(current, delta);
            _rangeUnitPanels[side] = panel;
        }
        _rangeStartUnitHost.Content = _rangeUnitPanels[0];
        _rangeEndUnitHost.Content = _rangeUnitPanels[1];
        return true;
    }

    protected virtual bool HasValue => SelectedDate.HasValue;

    protected virtual void ClearSelection() => SetCurrentValue(SelectedDateProperty, null);

    // 范围选择器（VDateRangePicker）提供这几个；其它类型没有范围
    protected virtual (DateTime? Start, DateTime? End) GetRangeValue() => (null, null);

    protected virtual (DateTime? Start, DateTime? End) GetDefaultRange() => (null, null);

    protected virtual void SetRangeValue(DateTime? start, DateTime? end) { }

    protected void UpdateIcons()
    {
        // 图标在 ToggleButton 的模板里，要先让 Toggle 把模板套上才能按名字取到；
        // 取不到就一个都不显示——绝不能让日历和时钟叠着画
        if (_toggle is not null && (_calendarIcon is null || _clockIcon is null))
        {
            _toggle.ApplyTemplate();
            _calendarIcon ??= _toggle.Template?.FindName("CalendarIcon", _toggle) as FrameworkElement;
            _clockIcon ??= _toggle.Template?.FindName("ClockIcon", _toggle) as FrameworkElement;
        }

        var showClock = Kind is PickerKind.Time or PickerKind.TimeRange;
        if (_calendarIcon != null)
            _calendarIcon.Visibility = showClock ? Visibility.Collapsed : Visibility.Visible;
        if (_clockIcon != null)
            _clockIcon.Visibility = showClock ? Visibility.Visible : Visibility.Collapsed;
    }

    private static void PopulateTimeItems(ComboBox? comboBox, int maximum)
    {
        if (comboBox == null || comboBox.Items.Count > 0)
            return;

        // 直接放补零字符串：样式里的 ItemContainerStyle 不认 ItemStringFormat
        for (var i = 0; i <= maximum; i++)
            comboBox.Items.Add(i.ToString("D2"));
    }

    private void VDateTimePickerBase_Loaded(object sender, RoutedEventArgs e)
    {
        // 先摘掉上一次的订阅：Loaded 若在两次 Unloaded 之间重复触发，不能重复挂窗口事件
        UnhookWindow();

        _window = Window.GetWindow(this);
        if (_window is null)
            return;
        _window.PreviewMouseLeftButtonDown += Window_PreviewMouseLeftButtonDown;
        _window.PreviewMouseWheel += Window_PreviewMouseWheel;
        _window.Deactivated += Window_Deactivated;
    }

    private void VDateTimePickerBase_Unloaded(object sender, RoutedEventArgs e)
    {
        UnhookWindow();
        ClosePopup();
    }

    private void UnhookWindow()
    {
        if (_window is null)
            return;

        _window.PreviewMouseLeftButtonDown -= Window_PreviewMouseLeftButtonDown;
        _window.PreviewMouseWheel -= Window_PreviewMouseWheel;
        _window.Deactivated -= Window_Deactivated;
        _window = null;
    }

    private void Window_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_popup?.IsOpen != true)
            return;
        var source = e.OriginalSource as DependencyObject;
        if (source is not null && IsInsidePanel(source))
            return;
        ClosePopup();
    }

    private void Window_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        // Popup 窗口从不激活，滚轮消息实际走主窗口：在这里按光标位置找到弹出层里的时分秒列滚动，
        // 并把事件标记为已处理，外层页面就不会跟着一起滚
        if (e.Handled || _popup?.IsOpen != true || _popup.Child is not UIElement child)
            return;
        if (PopupWheelHelper.TryScrollAt(child, e.GetPosition(child), e.Delta))
            e.Handled = true;
    }

    /// <summary>
    /// 面板里面（包括面板里再弹出来的东西，比如时 / 分 / 秒的下拉）都算“里面”。
    /// 从被点元素沿父级往上走：走到本控件、Popup 或 Popup 内容根节点任意一个都算里面；
    /// 嵌套 Popup 的内容视觉上没有父级，要顺着它的逻辑父级跳回外层 Popup 再继续往上。
    /// 只走这一条链，不去遍历整棵 Popup 子树（那会把每次窗外点击都变成全树搜索，界面卡住）。
    /// </summary>
    private bool IsInsidePanel(DependencyObject source)
    {
        var child = _popup?.Child;
        for (var current = source; current is not null; current = PopupWheelHelper.GetParent(current))
        {
            if (ReferenceEquals(current, this) ||
                ReferenceEquals(current, _popup) ||
                (child is not null && ReferenceEquals(current, child)))
                return true;
        }
        return false;
    }

    private void Window_Deactivated(object? sender, EventArgs e) => ClosePopup();

    private void Toggle_Click(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || _popup == null)
            return;
        if (_popup.IsOpen)
            ClosePopup();
        else
            OpenPopup();
        e.Handled = true;
    }

    private void Input_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!IsEnabled || _popup == null || _input == null)
            return;

        // 输入框在 MouseDown 时抓了鼠标，要靠它自己处理 MouseUp 才放得掉。
        // 这里一旦把 Preview 标成已处理，TextBox 就收不到 MouseUp，捕获会一直留在输入框上：
        // 之后的鼠标消息全发给它，弹出面板和页面上其它控件都点不动，看着就像卡死。
        // 所以先把捕获放掉，并且不标记已处理，让 TextBox 正常走完自己的 MouseUp。
        if (ReferenceEquals(Mouse.Captured, _input))
            Mouse.Capture(null);

        OpenPopup();
    }

    private void Popup_Opened(object? sender, EventArgs e)
    {
        if (_toggle != null)
            _toggle.IsChecked = true;
        BeginRangeEditing();
        SynchronizeEditor(GetDisplayValue(), includeCalendar: true);
        // 面板刚打开时还没排版，日期格子要等一拍才找得到
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(RefreshDayTags));
    }

    private void Popup_Closed(object? sender, EventArgs e)
    {
        if (_toggle != null)
            _toggle.IsChecked = false;
    }

    private void OpenPopup()
    {
        if (_popup == null || _popup.IsOpen)
            return;
        BeginRangeEditing();
        SynchronizeEditor(GetDisplayValue(), includeCalendar: true);
        _popup.IsOpen = true;
    }

    private void ClosePopup()
    {
        if (_popup is { IsOpen: true })
        {
            _popup.IsOpen = false;
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled)
            return;
        ClearSelection();
        _workingValue = GetFallbackValue();
        ClosePopup();
        if (Editable)
            _input?.Focus();
        e.Handled = true;
    }

    private void Input_TextChanged(object sender, TextChangedEventArgs e)
        => UpdatePlaceholderVisibility();

    private void Input_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_committingInput || _input == null)
            return;
        CommitInput(closePopup: false);
    }

    private void Input_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            CommitInput(closePopup: true);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            UpdateDisplayText();
            ClosePopup();
            e.Handled = true;
        }
    }

    private void CommitInput(bool closePopup)
    {
        if (_input == null)
            return;
        _committingInput = true;
        try
        {
            var text = _input.Text.Trim();
            if (text.Length == 0)
            {
                SetCurrentValue(SelectedDateProperty, null);
            }
            else
            {
                try
                {
                    var format = string.IsNullOrEmpty(Format) ? "yyyy-MM-dd HH:mm:ss" : Format;
                    if (DateTime.TryParseExact(text, format, CultureInfo.CurrentCulture,
                            DateTimeStyles.None, out var parsed))
                    {
                        SetCurrentValue(SelectedDateProperty, parsed);
                    }
                }
                catch (ArgumentException)
                {
                }
            }

            if (closePopup)
                ClosePopup();
        }
        finally
        {
            _committingInput = false;
            UpdateDisplayText();
        }
    }

    private void Calendar_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_synchronizingParts || _calendar?.SelectedDate is not { } selected)
            return;

        if (Kind == PickerKind.Date)
        {
            TrySetSelectedDate(PickerType == VDatePickerType.Week ? GetWeekStart(selected) : selected.Date);
            return;
        }

        var time = GetSelectedTime();
        TrySetSelectedDate(selected.Date + time);
    }

    /// <summary>
    /// 点了一个日期就收起面板。日历是在这一下里才改选中日期的，所以推迟到它处理完再收。
    /// 点已经选中的那天也会收（这时选中日期没变，不会走 SelectedDatesChanged）。
    /// </summary>
    private void Calendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || e.OriginalSource is not DependencyObject source)
            return;

        for (var node = source; node is not null; node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
        {
            if (node is CalendarDayButton { IsEnabled: true })
            {
                Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(ClosePopup));
                return;
            }
            if (node is System.Windows.Controls.Calendar)
                return;
        }
    }

    /// <summary>
    /// 点「确定」：把面板上的时分秒落成值，然后收起来。
    /// </summary>
    private void TimeSpinner_Confirmed(object? sender, EventArgs e)
    {
        if (_synchronizingParts)
            return;

        var date = Kind == PickerKind.Time
            ? DateTime.Today
            : _calendar?.SelectedDate?.Date ?? SelectedDate?.Date ?? DateTime.Today;

        TrySetSelectedDate(date + GetSelectedTime());
        ClosePopup();
    }

    /// <summary>
    /// 点「取消」：直接收起，面板上改的时间不生效。
    /// </summary>
    private void TimeSpinner_Cancelled(object? sender, EventArgs e) => ClosePopup();

    // ---------- 时间范围 ----------

    private void SynchronizeTimeRange()
    {
        // 没有值也没有默认值时留空，不显示当前时间
        var empty = _rangeStart is null && _rangeEnd is null;
        var start = _rangeStart ?? GetFallbackValue();
        var end = _rangeEnd ?? start;
        if (empty)
        {
            // 没有值时也把三列摆成 00:00:00：空白框看着像控件坏了，
            // 只是显示默认，不会当成已选值（有选中动作才算选过）
            var wasSynchronizing = _synchronizingParts;
            _synchronizingParts = true;
            try
            {
                foreach (var combo in _timeRangeRows.SelectMany(row => row).OfType<ComboBox>())
                    combo.SelectedIndex = 0;
            }
            finally
            {
                _synchronizingParts = wasSynchronizing;
            }

            return;
        }
        SetTimeSelection(_timeRangeRows[0][0], start.Hour);
        SetTimeSelection(_timeRangeRows[0][1], start.Minute);
        SetTimeSelection(_timeRangeRows[0][2], start.Second);
        SetTimeSelection(_timeRangeRows[1][0], end.Hour);
        SetTimeSelection(_timeRangeRows[1][1], end.Minute);
        SetTimeSelection(_timeRangeRows[1][2], end.Second);
    }

    // 时间范围点一下就定一个值：改任意一栏都直接提交
    private void TimeRange_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_synchronizingParts || _timeRangeRows[0][0] is null || _timeRangeRows[1][0] is null)
            return;

        var today = DateTime.Today;
        SetRangeValue(today + ReadTime(_timeRangeRows[0]), today + ReadTime(_timeRangeRows[1]));
    }

    private TimeSpan GetSelectedTime()
    {
        // 没选的单位按 0 算：只点一个小时也能得到一个值
        return _timeSpinner?.Time ?? TimeSpan.Zero;
    }

    private void TrySetSelectedDate(DateTime? value)
    {
        var clamped = ClampValue(value);
        if (NullableEquals(SelectedDate, clamped))
        {
            UpdateDisplayText();
            return;
        }
        SetCurrentValue(SelectedDateProperty, clamped);
    }

    protected void SynchronizeEditor(DateTime value, bool includeCalendar)
    {
        _synchronizingParts = true;
        try
        {
            _workingValue = value;

            if (IsDayRange)
            {
                SynchronizeDayRange();
                return;
            }
            if (Kind == PickerKind.MonthRange)
            {
                SynchronizeMonthRange();
                return;
            }
            if (Kind == PickerKind.TimeRange)
            {
                SynchronizeTimeRange();
                return;
            }

            if (includeCalendar && UsesUnitPanel)
            {
                _unitYear = value.Year;
                ShowUnitPanel();
            }
            else if (includeCalendar && Kind != PickerKind.Time && _calendar != null)
            {
                UpdateCalendarRange();

                // 没有值就不预选：日历里已经画成选中的日子再点一次不会有变化，值就选不上
                var isWeek = Kind == PickerKind.Date && PickerType == VDatePickerType.Week;
                var selectedDate = SelectedDate is { } chosen
                    ? (isWeek ? GetWeekStart(chosen) : chosen.Date)
                    : (DateTime?)null;
                if (_calendar.SelectedDate != selectedDate)
                    _calendar.SelectedDate = selectedDate;
                if (isWeek && selectedDate is { } weekStart)
                {
                    for (var day = 1; day < 7; day++)
                        _calendar.SelectedDates.Add(weekStart.AddDays(day));
                }

                if (_calendar.DisplayDate < _calendar.DisplayDateStart ||
                    _calendar.DisplayDate > _calendar.DisplayDateEnd ||
                    _calendar.DisplayDate.Month != value.Month || _calendar.DisplayDate.Year != value.Year)
                {
                    _calendar.DisplayDate = new DateTime(value.Year, value.Month, 1);
                }
            }

            if (Kind != PickerKind.Date)
            {
                // 没有值也没有默认值时不预选，免得看着像已经选了一个时间
                if (_timeSpinner is not null)
                {
                    // 没有值也没默认值时三列都不预选，免得看着像已经选好了
                    _timeSpinner.Time = SelectedDate is null && DefaultValue is null && Kind == PickerKind.Time
                        ? null
                        : new TimeSpan(value.Hour, value.Minute, value.Second);
                }
            }
        }
        finally
        {
            _synchronizingParts = false;
        }
    }

    private static DateTime GetWeekStart(DateTime date)
    {
        var firstDay = (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        var offset = ((int)date.DayOfWeek - firstDay + 7) % 7;
        return date.Date.AddDays(-offset);
    }

    // ---------- 月 / 年 ----------

    private void ShowUnitPanel()
    {
        if (_unitPanel is null)
            return;

        if (PickerType == VDatePickerType.Month)
        {
            _unitPanel.Show(_unitYear + " 年", PickerUnitPanel.MonthNames,
                index => SelectedDate is { } selected && selected.Year == _unitYear && selected.Month == index + 1);
        }
        else
        {
            var first = _unitYear / 10 * 10;
            _unitPanel.Show(first + " 年 - " + (first + 9) + " 年", PickerUnitPanel.YearNames(first),
                index => SelectedDate is { Year: var year } && year == first + index);
        }
    }

    private void Unit_Navigated(int delta)
    {
        _unitYear += PickerType == VDatePickerType.Month ? delta : delta * 10;
        ShowUnitPanel();
    }

    private void Unit_Picked(int index)
    {
        var value = PickerType == VDatePickerType.Month
            ? new DateTime(_unitYear, index + 1, 1)
            : new DateTime(_unitYear / 10 * 10 + index, 1, 1);
        TrySetSelectedDate(value);
        ClosePopup();
    }

    // ---------- 范围 ----------

    /// <summary>
    /// 打开面板时把要显示的范围准备好：有值用值，没值用默认显示的起止，
    /// 再没有就不标，只把左右两栏翻到这个月和下个月。
    /// </summary>
    protected void BeginRangeEditing()
    {
        _rangeAnchor = null;
        var (start, end) = GetRangeValue();
        if (start is null && end is null)
            (start, end) = GetDefaultRange();
        _rangeStart = ClampValue(start);
        _rangeEnd = ClampValue(end);
        if (_rangeEnd is { } last && _rangeStart is { } first && last < first)
            (_rangeStart, _rangeEnd) = (_rangeEnd, _rangeStart);
    }

    private static DateTime MonthOf(DateTime value) => new(value.Year, value.Month, 1);

    private static DateTime FirstOfMonth(DateTime value) => new(value.Year, value.Month, 1);

    private void SynchronizeDayRange()
    {
        var startMonth = ClampMonth(MonthOf(_rangeStart ?? DateTime.Today));
        var endMonth = ClampMonth(MonthOf(_rangeEnd ?? startMonth.AddMonths(1)));
        if (endMonth <= startMonth)
            endMonth = ClampMonth(startMonth.AddMonths(1));

        ApplyCalendarRange(_rangeStartCalendar);
        ApplyCalendarRange(_rangeEndCalendar);
        ShowRangeOnCalendars(_rangeStart, _rangeEnd);
        SetDisplayMonth(_rangeStartCalendar, startMonth);
        SetDisplayMonth(_rangeEndCalendar, endMonth);

        if (Kind == PickerKind.DateTimeRange)
        {
            var start = _rangeStart ?? startMonth;
            var end = _rangeEnd ?? endMonth;
            SetTimeSelection(_rangeTimeRows[0][0], start.Hour);
            SetTimeSelection(_rangeTimeRows[0][1], start.Minute);
            SetTimeSelection(_rangeTimeRows[0][2], start.Second);
            SetTimeSelection(_rangeTimeRows[1][0], end.Hour);
            SetTimeSelection(_rangeTimeRows[1][1], end.Minute);
            SetTimeSelection(_rangeTimeRows[1][2], end.Second);
        }
    }

    private void SetDisplayMonth(System.Windows.Controls.Calendar? calendar, DateTime month)
    {
        if (calendar != null && calendar.DisplayDate != month)
            calendar.DisplayDate = month;
    }

    /// <summary>
    /// 两栏日历各自标出落在自己这个月里的那一段。
    /// </summary>
    private void ShowRangeOnCalendars(DateTime? start, DateTime? end)
    {
        var first = start?.Date;
        var last = end?.Date;
        _synchronizingParts = true;
        try
        {
            foreach (var calendar in new[] { _rangeStartCalendar, _rangeEndCalendar })
            {
                if (calendar is null)
                    continue;
                calendar.SelectedDates.Clear();
                if (first is { } from && last is { } to && (to - from).TotalDays <= 3660)
                {
                    for (var date = from; date <= to; date = date.AddDays(1))
                        calendar.SelectedDates.Add(date);
                }
            }
        }
        finally
        {
            _synchronizingParts = false;
        }
        RefreshDayTags();
    }

    /// <summary>
    /// 两头之间的日子换成浅色（Tag = Range），只有起点和终点是实心。
    /// 面板没排版完时找不到日期格子，所以打开面板后会再调一次。
    /// </summary>
    private void RefreshDayTags()
    {
        if (_popup?.IsOpen != true)
            return;

        if (IsDayRange)
        {
            TagRangeDays(_rangeStartCalendar, _rangeStart, _rangeEnd);
            TagRangeDays(_rangeEndCalendar, _rangeStart, _rangeEnd);
        }
        else if (Kind == PickerKind.Date && PickerType == VDatePickerType.Week && SelectedDate is { } week)
        {
            var weekStart = GetWeekStart(week);
            TagRangeDays(_calendar, weekStart, weekStart.AddDays(6));
        }
    }

    private static void TagRangeDays(System.Windows.Controls.Calendar? calendar, DateTime? start, DateTime? end)
    {
        if (calendar is null || start is null || end is null)
            return;

        var first = start.Value.Date;
        var last = end.Value.Date;
        foreach (var day in VisualDays(calendar))
        {
            var inside = day.DataContext is DateTime date && date > first && date < last;
            var tag = inside ? "Range" : null;
            if (!Equals(day.Tag, tag))
                day.Tag = tag;
        }
    }

    private static IEnumerable<CalendarDayButton> VisualDays(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is CalendarDayButton day)
                yield return day;
            foreach (var nested in VisualDays(child))
                yield return nested;
        }
    }

    // 点一下日期格子：日历自己先改选中，所以推迟一拍再按范围重排
    private void RangeCalendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left || FindDayButton(e.OriginalSource as DependencyObject) is not { } day)
            return;
        if (day.DataContext is not DateTime date)
            return;

        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => PickRangeDay(date)));
    }

    private static CalendarDayButton? FindDayButton(DependencyObject? source)
    {
        for (var node = source; node is not null; node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
        {
            if (node is CalendarDayButton dayButton)
                return dayButton.IsEnabled ? dayButton : null;
            if (node is System.Windows.Controls.Calendar)
                return null;
        }
        return null;
    }

    private void PickRangeDay(DateTime date)
    {
        if (_popup?.IsOpen != true)
            return;

        date = date.Date;
        if (_rangeAnchor is null)
        {
            _rangeAnchor = date;
            _rangeStart = date + ReadTime(_rangeTimeRows[0]);
            _rangeEnd = _rangeStart;
            ShowRangeOnCalendars(_rangeStart, _rangeEnd);
            return;
        }

        // 从后往前点也按先后来排；时间取两栏下面各自选好的
        var startTime = ReadTime(_rangeTimeRows[0]);
        var endTime = ReadTime(_rangeTimeRows[1]);
        var anchor = _rangeAnchor.Value.Date;
        SetRangeValue(
            (anchor < date ? anchor : date) + startTime,
            (anchor < date ? date : anchor) + endTime);
        ClosePopup();
    }

    private static TimeSpan ReadTime(ComboBox?[] row)
        => row[0] is { SelectedIndex: >= 0 } hour &&
           row[1] is { SelectedIndex: >= 0 } minute &&
           row[2] is { SelectedIndex: >= 0 } second
            ? new TimeSpan(hour.SelectedIndex, minute.SelectedIndex, second.SelectedIndex)
            : TimeSpan.Zero;

    // 点了开始日期之后，左边的时间只改开始、右边的只改结束
    private void RangeTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_synchronizingParts || _rangeAnchor is null)
            return;

        if (_rangeStart is { } start)
            _rangeStart = start.Date + ReadTime(_rangeTimeRows[0]);
        if (_rangeEnd is { } end && Kind == PickerKind.DateTimeRange)
            _rangeEnd = end.Date + ReadTime(_rangeTimeRows[1]);
    }

    // 两栏各自可以翻月，但右栏不能跑到左栏前面
    private void RangeCalendar_DisplayDateChanged(object? sender, CalendarDateChangedEventArgs e)
    {
        if (_synchronizingParts || _rangeStartCalendar is null || _rangeEndCalendar is null)
            return;

        _synchronizingParts = true;
        try
        {
            var left = _rangeStartCalendar.DisplayDate;
            var right = _rangeEndCalendar.DisplayDate;
            if (right <= left)
            {
                if (ReferenceEquals(sender, _rangeStartCalendar))
                    _rangeEndCalendar.DisplayDate = left.AddMonths(1);
                else
                    _rangeStartCalendar.DisplayDate = right.AddMonths(-1);
            }
        }
        finally
        {
            _synchronizingParts = false;
        }
    }

    // ---------- 月份范围 ----------

    private void SynchronizeMonthRange()
    {
        if (!EnsureRangeUnitPanels())
            return;

        var startYear = (_rangeStart ?? DateTime.Today).Year;
        var endYear = (_rangeEnd ?? (_rangeStart ?? DateTime.Today).AddYears(1)).Year;
        // 起止在同一年时右栏还是显示下一年，两栏才有区别
        if (endYear <= startYear)
            endYear = startYear + 1;
        _rangeUnitYears[0] = startYear;
        _rangeUnitYears[1] = endYear;
        ShowMonthRange();
    }

    private void ShowMonthRange()
    {
        for (var side = 0; side < 2; side++)
        {
            if (_rangeUnitPanels[side] is not { } panel)
                continue;
            var year = _rangeUnitYears[side];
            panel.Show(year + " 年", PickerUnitPanel.MonthNames, index => ContainsMonth(year, index));
        }
    }

    private bool ContainsMonth(int year, int index)
    {
        if (_rangeStart is not { } start || _rangeEnd is not { } end)
            return false;
        var month = new DateTime(year, index + 1, 1);
        return month >= FirstOfMonth(start) && month <= FirstOfMonth(end);
    }

    private void RangeUnit_Navigated(int side, int delta)
    {
        _rangeUnitYears[side] += delta;
        var other = 1 - side;
        if (_rangeUnitYears[other] < _rangeUnitYears[side])
            _rangeUnitYears[other] = _rangeUnitYears[side];
        ShowMonthRange();
    }

    private void RangeUnit_Picked(int side, int index)
    {
        var month = new DateTime(_rangeUnitYears[side], index + 1, 1);
        if (_rangeAnchor is null)
        {
            _rangeAnchor = month;
            _rangeStart = month;
            _rangeEnd = month;
            ShowMonthRange();
            return;
        }

        var anchor = _rangeAnchor.Value;
        SetRangeValue(anchor < month ? anchor : month, anchor < month ? month : anchor);
        ClosePopup();
    }

    private static void SetTimeSelection(ComboBox? comboBox, int value)
    {
        if (comboBox == null)
            return;

        // 选中项是 "08" 这种补零字符串，索引和数值一致
        if (comboBox.SelectedIndex != value)
            comboBox.SelectedIndex = value;
    }

    private DateTime ClampMonth(DateTime month)
    {
        if (Minimum is { } minimum)
        {
            var first = MonthOf(minimum);
            if (month < first)
                month = first;
        }
        if (Maximum is { } maximum)
        {
            var last = MonthOf(maximum);
            if (month > last)
                month = last;
        }
        return month;
    }

    private void ApplyCalendarRange(System.Windows.Controls.Calendar? calendar)
    {
        if (calendar is null)
            return;

        var start = Minimum?.Date;
        var end = Maximum?.Date;
        if (start is { } first && end is { } last && last < first)
            end = first;
        calendar.DisplayDateStart = start;
        calendar.DisplayDateEnd = end;
    }

    private void UpdateCalendarRange()
    {
        ApplyCalendarRange(_calendar);
    }
}

/// <summary>
/// 日期范围选择器：点两次确定起止，从后往前点也会排好。
/// 日期时间范围里，时间在两栏日历下面各自选，点完两个日期后带上并收起面板。
/// 没有值时面板默认显示 <see cref="DefaultStart"/> 到 <see cref="DefaultEnd"/> 这一段。
/// </summary>
public class VDateRangePicker : VDateTimePickerBase
{
    public static readonly DependencyProperty RangeTypeProperty = DependencyProperty.Register(
        nameof(RangeType), typeof(VDateRangeType), typeof(VDateRangePicker),
        new FrameworkPropertyMetadata(VDateRangeType.Date, OnRangeTypeChanged));

    public static readonly DependencyProperty StartDateProperty = DependencyProperty.Register(
        nameof(StartDate), typeof(DateTime?), typeof(VDateRangePicker),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnRangeValueChanged));

    public static readonly DependencyProperty EndDateProperty = DependencyProperty.Register(
        nameof(EndDate), typeof(DateTime?), typeof(VDateRangePicker),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnRangeValueChanged));

    public static readonly DependencyProperty DefaultStartProperty = DependencyProperty.Register(
        nameof(DefaultStart), typeof(DateTime?), typeof(VDateRangePicker),
        new FrameworkPropertyMetadata(null));

    public static readonly DependencyProperty DefaultEndProperty = DependencyProperty.Register(
        nameof(DefaultEnd), typeof(DateTime?), typeof(VDateRangePicker),
        new FrameworkPropertyMetadata(null));

    private bool _settingRange;

    protected override PickerKind Kind => RangeType switch
    {
        VDateRangeType.DateTime => PickerKind.DateTimeRange,
        VDateRangeType.Month => PickerKind.MonthRange,
        _ => PickerKind.DateRange
    };

    public VDateRangePicker()
    {
        // 范围是点出来的，不让直接敲文字
        SetCurrentValue(EditableProperty, false);
        SetCurrentValue(FormatProperty, "yyyy-MM-dd");
        SetCurrentValue(PlaceholderProperty, "开始日期 至 结束日期");
    }

    public VDateRangeType RangeType
    {
        get => (VDateRangeType)GetValue(RangeTypeProperty);
        set => SetValue(RangeTypeProperty, value);
    }

    /// <summary>范围的开始。</summary>
    public DateTime? StartDate
    {
        get => (DateTime?)GetValue(StartDateProperty);
        set => SetValue(StartDateProperty, value);
    }

    /// <summary>范围的结束。</summary>
    public DateTime? EndDate
    {
        get => (DateTime?)GetValue(EndDateProperty);
        set => SetValue(EndDateProperty, value);
    }

    /// <summary>没有值时，面板默认显示的这一段的开始（Element 的 default-value）。</summary>
    public DateTime? DefaultStart
    {
        get => (DateTime?)GetValue(DefaultStartProperty);
        set => SetValue(DefaultStartProperty, value);
    }

    /// <summary>没有值时，面板默认显示的这一段的结束。</summary>
    public DateTime? DefaultEnd
    {
        get => (DateTime?)GetValue(DefaultEndProperty);
        set => SetValue(DefaultEndProperty, value);
    }

    /// <summary>起止日期变化（选一次只触发一次）。</summary>
    public event EventHandler? RangeChanged;

    private static void OnRangeTypeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateRangePicker)sender;
        // 格式和占位文字还是哪种类型的默认值，就跟着类型换
        var (format, placeholder) = owner.RangeType switch
        {
            VDateRangeType.DateTime => ("yyyy-MM-dd HH:mm:ss", "开始日期 至 结束日期"),
            VDateRangeType.Month => ("yyyy-MM", "开始月份 至 结束月份"),
            _ => ("yyyy-MM-dd", "开始日期 至 结束日期")
        };
        var defaults = new[] { "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM" };
        if (string.IsNullOrEmpty(owner.Format) || defaults.Contains(owner.Format))
            owner.SetCurrentValue(FormatProperty, format);
        if (string.IsNullOrEmpty(owner.Placeholder) || owner.Placeholder.Contains(" 至 "))
            owner.SetCurrentValue(PlaceholderProperty, placeholder);

        owner.UpdateKindVisibility();
        owner.UpdateIcons();
        owner.UpdateDisplayText();
        owner.UpdateClearButtonVisibility();
    }

    private static void OnRangeValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VDateRangePicker)sender;
        if (owner._settingRange)
            return;

        owner.ClampRange();
        owner.UpdateDisplayText();
        owner.UpdateClearButtonVisibility();
        if (owner._popup?.IsOpen == true)
        {
            owner.BeginRangeEditing();
            owner.SynchronizeEditor(owner.GetDisplayValue(), includeCalendar: true);
        }
        owner.RangeChanged?.Invoke(owner, EventArgs.Empty);
    }

    protected override bool HasValue => StartDate.HasValue || EndDate.HasValue;

    protected override void ClearSelection() => SetRangeValue(null, null);

    protected override (DateTime? Start, DateTime? End) GetRangeValue() => (StartDate, EndDate);

    protected override (DateTime? Start, DateTime? End) GetDefaultRange() => (DefaultStart, DefaultEnd);

    protected override void SetRangeValue(DateTime? start, DateTime? end)
    {
        _settingRange = true;
        try
        {
            var (clampedStart, clampedEnd) = (ClampValue(start), ClampValue(end));
            if (clampedEnd is { } last && clampedStart is { } first && last < first)
                (clampedStart, clampedEnd) = (clampedEnd, clampedStart);
            SetCurrentValue(StartDateProperty, clampedStart);
            SetCurrentValue(EndDateProperty, clampedEnd);
        }
        finally
        {
            _settingRange = false;
        }

        UpdateDisplayText();
        UpdateClearButtonVisibility();
        RangeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ClampRange()
    {
        var (start, end) = (ClampValue(StartDate), ClampValue(EndDate));
        if (NullableEquals(start, StartDate) && NullableEquals(end, EndDate))
            return;

        _settingRange = true;
        try
        {
            SetCurrentValue(StartDateProperty, start);
            SetCurrentValue(EndDateProperty, end);
        }
        finally
        {
            _settingRange = false;
        }
    }
}

/// <summary>
/// 月 / 年面板：一行标题加翻页箭头，下面 4×3 的格子。代码里现建，所以不放进 XAML。
/// </summary>
internal sealed class PickerUnitPanel : Grid
{
    public static readonly string[] MonthNames =
    {
        "一月", "二月", "三月", "四月", "五月", "六月",
        "七月", "八月", "九月", "十月", "十一月", "十二月"
    };

    private readonly TextBlock _title = new();
    private readonly Button[] _items = new Button[12];

    /// <summary>点了第几个格子（从 0 开始）。</summary>
    public event Action<int>? Picked;

    /// <summary>点了翻页箭头：-1 往前，+1 往后。</summary>
    public event Action<int>? Navigated;

    public PickerUnitPanel(Style buttonStyle)
    {
        for (var i = 0; i < 3; i++)
            RowDefinitions.Add(new RowDefinition { Height = i == 1 ? new GridLength(8) : GridLength.Auto });
        Margin = new Thickness(4);

        var header = new Grid { Margin = new Thickness(0, 4, 0, 0) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });
        header.ColumnDefinitions.Add(new ColumnDefinition());
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(32) });

        header.Children.Add(CreateNavigationButton(buttonStyle, "M 10,3 L 5,8 L 10,13", -1));

        _title.FontSize = 14;
        _title.FontWeight = FontWeights.SemiBold;
        _title.HorizontalAlignment = HorizontalAlignment.Center;
        _title.VerticalAlignment = VerticalAlignment.Center;
        _title.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        SetColumn(_title, 1);
        header.Children.Add(_title);

        var next = CreateNavigationButton(buttonStyle, "M 6,3 L 11,8 L 6,13", 1);
        SetColumn(next, 2);
        header.Children.Add(next);
        Children.Add(header);

        var cells = new UniformGrid { Rows = 3, Columns = 4 };
        for (var i = 0; i < _items.Length; i++)
        {
            var index = i;
            _items[i] = new Button
            {
                Style = buttonStyle,
                Height = 36,
                Margin = new Thickness(4),
                FontSize = 13
            };
            _items[i].Click += (_, _) => Picked?.Invoke(index);
            cells.Children.Add(_items[i]);
        }
        SetRow(cells, 2);
        Children.Add(cells);
    }

    public static string[] YearNames(int firstYear)
        => Enumerable.Range(firstYear, 12).Select(year => year.ToString()).ToArray();

    /// <summary>
    /// 换标题和格子内容；<paramref name="isSelected"/> 说哪些格子要标成选中。
    /// </summary>
    public void Show(string title, string[] items, Func<int, bool> isSelected)
    {
        _title.Text = title;
        for (var i = 0; i < _items.Length; i++)
        {
            _items[i].Content = items[i];
            var tag = isSelected(i) ? "Selected" : null;
            if (!Equals(_items[i].Tag, tag))
                _items[i].Tag = tag;
        }
    }

    private Button CreateNavigationButton(Style buttonStyle, string arrow, int delta)
    {
        var icon = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(arrow),
            Width = 16,
            Height = 16,
            StrokeThickness = 1.6,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round
        };
        icon.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "VicowayRegularTextBrush");

        var button = new Button
        {
            Style = buttonStyle,
            Width = 28,
            Height = 28,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Content = icon
        };
        button.Click += (_, _) => Navigated?.Invoke(delta);
        return button;
    }
}

/// <summary>
/// 时间范围选择器：左右两栏时分秒，改任意一栏都直接提交 <see cref="VDateRangePicker.StartDate"/> /
/// <see cref="VDateRangePicker.EndDate"/>（日期部分是当天，有意义的是时间）。
/// 没有值时先用 <see cref="VDateRangePicker.DefaultStart"/> / <see cref="VDateRangePicker.DefaultEnd"/> 显示。
/// </summary>
public class VTimeRangePicker : VDateRangePicker
{
    protected override PickerKind Kind => PickerKind.TimeRange;

    public VTimeRangePicker()
    {
        SetCurrentValue(FormatProperty, "HH:mm:ss");
        SetCurrentValue(PlaceholderProperty, "开始时间 至 结束时间");
    }
}

public class VTimePicker : VDateTimePickerBase
{
    protected override PickerKind Kind => PickerKind.Time;

    public VTimePicker()
    {
        SetCurrentValue(FormatProperty, "HH:mm:ss");
        SetCurrentValue(PlaceholderProperty, "请选择时间");
    }
}

public class VDatePicker : VDateTimePickerBase
{
    protected override PickerKind Kind => PickerKind.Date;

    public VDatePicker()
    {
        SetCurrentValue(FormatProperty, "yyyy-MM-dd");
        SetCurrentValue(PlaceholderProperty, "请选择日期");
    }
}

public class VDateTimePicker : VDateTimePickerBase
{
    protected override PickerKind Kind => PickerKind.DateTime;

    public VDateTimePicker()
    {
        SetCurrentValue(FormatProperty, "yyyy-MM-dd HH:mm:ss");
        SetCurrentValue(PlaceholderProperty, "请选择日期和时间");
    }
}
