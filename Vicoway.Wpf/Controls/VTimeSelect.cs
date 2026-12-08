using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 固定时间点选择（Element 的 time-select）：下拉列出 <see cref="StartTime"/> 到 <see cref="EndTime"/> 之间、
/// 每隔 <see cref="Step"/> 的时间点。选中值就是字符串，比如 "09:30"。
/// </summary>
public class VTimeSelect : ComboBox
{
    public static readonly DependencyProperty StartTimeProperty = DependencyProperty.Register(
        nameof(StartTime), typeof(TimeSpan), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(TimeSpan.FromHours(8.5), OnOptionsChanged));

    public static readonly DependencyProperty EndTimeProperty = DependencyProperty.Register(
        nameof(EndTime), typeof(TimeSpan), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(TimeSpan.FromHours(18), OnOptionsChanged));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step), typeof(TimeSpan), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(TimeSpan.FromMinutes(30), OnOptionsChanged));

    /// <summary>最早可选的时间点；比它早的会禁用。</summary>
    public static readonly DependencyProperty MinTimeProperty = DependencyProperty.Register(
        nameof(MinTime), typeof(TimeSpan?), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(null, OnOptionsChanged));

    /// <summary>最晚可选的时间点；比它晚的会禁用。</summary>
    public static readonly DependencyProperty MaxTimeProperty = DependencyProperty.Register(
        nameof(MaxTime), typeof(TimeSpan?), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(null, OnOptionsChanged));

    /// <summary>选中的时间点，比如 "09:30"；没选是 null。可以双向绑定。</summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(string), typeof(VTimeSelect),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    private bool _syncingValue;
    private UIElement? _wheelChild;
    private bool _suppressValueChangedNotification;
    private int _valueChangeDepth;

    private const int MaxItemCount = 10000;

    static VTimeSelect()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTimeSelect),
            new FrameworkPropertyMetadata(typeof(VTimeSelect)));
    }

    public VTimeSelect()
    {
        IsEditable = false;
        // 样式是显式的键：默认样式里不能再设 OverridesDefaultStyle
        SetResourceReference(StyleProperty, "VicowayTimeSelectStyle");
        RefreshItems();
    }

    /// <summary>选中的时间点变了。</summary>
    public event EventHandler? ValueChanged;

    /// <summary>第一个时间点，默认 08:30。</summary>
    public TimeSpan StartTime
    {
        get => (TimeSpan)GetValue(StartTimeProperty);
        set => SetValue(StartTimeProperty, value);
    }

    /// <summary>最后一个时间点，默认 18:00。</summary>
    public TimeSpan EndTime
    {
        get => (TimeSpan)GetValue(EndTimeProperty);
        set => SetValue(EndTimeProperty, value);
    }

    /// <summary>步长，默认 30 分钟。</summary>
    public TimeSpan Step
    {
        get => (TimeSpan)GetValue(StepProperty);
        set => SetValue(StepProperty, value);
    }

    public TimeSpan? MinTime
    {
        get => (TimeSpan?)GetValue(MinTimeProperty);
        set => SetValue(MinTimeProperty, value);
    }

    public TimeSpan? MaxTime
    {
        get => (TimeSpan?)GetValue(MaxTimeProperty);
        set => SetValue(MaxTimeProperty, value);
    }

    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    private static void OnOptionsChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VTimeSelect)sender).RefreshItems();

    private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VTimeSelect)sender;
        // SelectValue 可能把值修正到实际能选中的项上（值为禁用/不存在的时间点时修正为空），
        // 修正会再触发一次本回调；只在最外层发一次事件，避免一次变化报两次
        var outermost = owner._valueChangeDepth == 0;
        owner._valueChangeDepth++;
        try
        {
            owner.SelectValue(e.NewValue as string);
        }
        finally
        {
            owner._valueChangeDepth--;
        }

        if (outermost && !owner._suppressValueChangedNotification)
            owner.ValueChanged?.Invoke(owner, EventArgs.Empty);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        PopupWheelHelper.Detach(_wheelChild);
        _wheelChild = (GetTemplateChild("PART_Popup") as Popup)?.Child;
        PopupWheelHelper.Attach(_wheelChild);
    }

    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        base.OnSelectionChanged(e);
        if (_syncingValue)
            return;

        _syncingValue = true;
        try
        {
            SetCurrentValue(ValueProperty, (SelectedItem as ComboBoxItem)?.Content as string);
        }
        finally
        {
            _syncingValue = false;
        }
    }

    /// <summary>按字符串选中对应的时间点；不可选的或不存在的改为无选中，并把 Value 同步成实际选中项。</summary>
    private void SelectValue(string? value)
    {
        var item = Items.OfType<ComboBoxItem>()
            .FirstOrDefault(candidate => Equals(candidate.Content, value) && candidate.IsEnabled);
        var effective = item?.Content as string;

        _syncingValue = true;
        try
        {
            if (!ReferenceEquals(SelectedItem, item))
                SelectedItem = item;
            if (!Equals(Value, effective))
                SetCurrentValue(ValueProperty, effective);
        }
        finally
        {
            _syncingValue = false;
        }
    }

    private void RefreshItems()
    {
        // 重列时间点会清掉选中项，列完再放回去；过程里的选中变化只在最终值真的变了时报一次
        var selected = Value;
        _suppressValueChangedNotification = true;
        _syncingValue = true;
        try
        {
            Items.Clear();
            var start = ClampTimeOfDay(StartTime);
            var end = ClampTimeOfDay(EndTime);
            var minTime = MinTime.HasValue ? (TimeSpan?)ClampTimeOfDay(MinTime.Value) : null;
            var maxTime = MaxTime.HasValue ? (TimeSpan?)ClampTimeOfDay(MaxTime.Value) : null;
            if (Step > TimeSpan.Zero && end >= start)
            {
                var stepTicks = Step.Ticks;
                // 步长极小的时候时间点会爆炸成几百万个，先卡住上限避免界面卡死
                var count = Math.Min(MaxItemCount, (end - start).Ticks / stepTicks);
                for (long i = 0; i <= count; i++)
                {
                    var time = start + TimeSpan.FromTicks(i * stepTicks);
                    var text = time.ToString(@"hh\:mm");
                    var enabled = (!minTime.HasValue || time >= minTime.Value) &&
                                  (!maxTime.HasValue || time <= maxTime.Value);
                    Items.Add(new ComboBoxItem { Content = text, IsEnabled = enabled });
                }
            }

            SelectValue(selected);
        }
        finally
        {
            _syncingValue = false;
            _suppressValueChangedNotification = false;
        }

        if (!Equals(Value, selected))
            ValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private static TimeSpan ClampTimeOfDay(TimeSpan value)
    {
        if (value < TimeSpan.Zero)
            return TimeSpan.Zero;
        var max = TimeSpan.FromDays(1) - TimeSpan.FromTicks(1);
        return value > max ? max : value;
    }
}
