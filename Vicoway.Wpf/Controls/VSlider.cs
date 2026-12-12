using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 滑块：在最小值和最大值之间拖动取值，支持步长、精度和键盘操作。
/// 鼠标捕获落在本控件上（<see cref="OnMouseLeftButtonUp"/> 也挂在本控件上），
/// 捕获元素和 MouseUp 处理器必须是同一个，否则捕获放不掉、整个窗口的鼠标会失效。
/// </summary>
public class VSlider : Control
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(VSlider),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnValueChanged, CoerceValue));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(VSlider),
        new FrameworkPropertyMetadata(0d, OnRangeChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(VSlider),
        new FrameworkPropertyMetadata(100d, OnRangeChanged));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step), typeof(double), typeof(VSlider),
        new FrameworkPropertyMetadata(1d, OnRangeChanged, CoerceStep));

    public static readonly DependencyProperty PrecisionProperty = DependencyProperty.Register(
        nameof(Precision), typeof(int), typeof(VSlider),
        new FrameworkPropertyMetadata(-1, OnRangeChanged, CoercePrecision));

    /// <summary>拖动时是否在滑块上方显示当前值。</summary>
    public static readonly DependencyProperty ShowValueProperty = DependencyProperty.Register(
        nameof(ShowValue), typeof(bool), typeof(VSlider), new PropertyMetadata(false));

    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged), RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<double>), typeof(VSlider));

    private const double ThumbSize = 16;

    private FrameworkElement? _fill;
    private FrameworkElement? _thumb;
    private FrameworkElement? _valueBubble;
    private TextBlock? _valueText;
    private bool _dragging;

    static VSlider()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VSlider),
            new FrameworkPropertyMetadata(typeof(VSlider)));
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetCurrentValue(ValueProperty, value);
    }

    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetCurrentValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetCurrentValue(MaximumProperty, value);
    }

    public double Step
    {
        get => (double)GetValue(StepProperty);
        set => SetCurrentValue(StepProperty, value);
    }

    public int Precision
    {
        get => (int)GetValue(PrecisionProperty);
        set => SetCurrentValue(PrecisionProperty, value);
    }

    public bool ShowValue
    {
        get => (bool)GetValue(ShowValueProperty);
        set => SetCurrentValue(ShowValueProperty, value);
    }

    public event RoutedPropertyChangedEventHandler<double> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _fill = GetTemplateChild("PART_Fill") as FrameworkElement;
        _thumb = GetTemplateChild("PART_Thumb") as FrameworkElement;
        _valueBubble = GetTemplateChild("PART_ValueBubble") as FrameworkElement;
        _valueText = GetTemplateChild("PART_ValueText") as TextBlock;
        UpdateVisual();
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsEnabledProperty)
            UpdateVisual();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo info)
    {
        base.OnRenderSizeChanged(info);
        UpdateVisual();
    }

    private static object CoerceStep(DependencyObject sender, object value)
    {
        var step = (double)value;
        return double.IsFinite(step) && step > 0 ? step : 1d;
    }

    private static object CoercePrecision(DependencyObject sender, object value)
        => value is int precision && precision >= 0 ? Math.Min(precision, 15) : -1;

    private static object CoerceValue(DependencyObject sender, object value)
    {
        var owner = (VSlider)sender;
        var number = (double)value;
        if (double.IsNaN(number) || double.IsInfinity(number))
            number = owner.Minimum;

        var minimum = owner.Minimum;
        var maximum = Math.Max(minimum, owner.Maximum);
        number = Math.Clamp(number, minimum, maximum);

        // 先按步长吸附，再按精度取整；取整后可能越界，再钳一次
        if (owner.Step > 0 && maximum > minimum)
            number = minimum + Math.Round((number - minimum) / owner.Step, MidpointRounding.AwayFromZero) * owner.Step;

        if (owner.Precision >= 0)
            number = Math.Round(number, owner.Precision, MidpointRounding.AwayFromZero);

        return Math.Clamp(number, minimum, maximum);
    }

    private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VSlider)sender;
        owner.UpdateVisual();
        owner.RaiseEvent(new RoutedPropertyChangedEventArgs<double>(
            (double)e.OldValue, (double)e.NewValue, ValueChangedEvent));
    }

    private static void OnRangeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VSlider)sender;
        owner.CoerceValue(ValueProperty);
        owner.SetCurrentValue(ValueProperty, owner.Value);
        owner.UpdateVisual();
    }

    private double Ratio
    {
        get
        {
            var range = Maximum - Minimum;
            return range <= 0 ? 0 : Math.Clamp((Value - Minimum) / range, 0, 1);
        }
    }

    private void UpdateVisual()
    {
        var usable = Math.Max(0, ActualWidth - ThumbSize);
        var offset = Ratio * usable;

        if (_fill is not null)
            _fill.Width = offset + ThumbSize / 2;

        if (_thumb is not null)
        {
            if (_thumb.RenderTransform is not TranslateTransform translate)
            {
                translate = new TranslateTransform();
                _thumb.RenderTransform = translate;
            }
            translate.X = offset;
        }

        // 气泡跟着滑块走，并且不让它溢出控件左右边界
        if (_valueBubble is not null)
        {
            if (_valueBubble.RenderTransform is not TranslateTransform bubbleTranslate)
            {
                bubbleTranslate = new TranslateTransform();
                _valueBubble.RenderTransform = bubbleTranslate;
            }

            var bubbleWidth = _valueBubble.ActualWidth > 0 ? _valueBubble.ActualWidth : 36;
            var centered = offset + ThumbSize / 2 - bubbleWidth / 2;
            bubbleTranslate.X = Math.Clamp(centered, 0, Math.Max(0, ActualWidth - bubbleWidth));
        }

        if (_valueText is not null)
            _valueText.Text = FormatValue(Value);

        UpdateAutomationName();
    }

    private string FormatValue(double value)
        => value.ToString(Precision >= 0 ? "F" + Precision.ToString(CultureInfo.InvariantCulture) : "0.##",
            CultureInfo.InvariantCulture);

    /// <summary>屏幕阅读器读到的名字；调用方自己设过就不覆盖。</summary>
    private void UpdateAutomationName()
    {
        if (ReadLocalValue(AutomationProperties.NameProperty) == DependencyProperty.UnsetValue)
            AutomationProperties.SetName(this, $"滑块 {FormatValue(Value)}");
    }

    private void UpdateValueFromPoint(Point point)
    {
        var usable = Math.Max(1, ActualWidth - ThumbSize);
        var ratio = Math.Clamp((point.X - ThumbSize / 2) / usable, 0, 1);
        SetCurrentValue(ValueProperty, Minimum + ratio * (Maximum - Minimum));
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (!IsEnabled)
            return;

        Focus();
        UpdateValueFromPoint(e.GetPosition(this));
        _dragging = CaptureMouse();
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_dragging)
            UpdateValueFromPoint(e.GetPosition(this));
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        if (!_dragging)
            return;

        _dragging = false;
        ReleaseMouseCapture();
        e.Handled = true;
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        _dragging = false;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!IsEnabled)
            return;

        var step = Step > 0 ? Step : (Maximum - Minimum) / 100;
        switch (e.Key)
        {
            case Key.Left:
            case Key.Down:
                SetCurrentValue(ValueProperty, Value - step);
                e.Handled = true;
                break;
            case Key.Right:
            case Key.Up:
                SetCurrentValue(ValueProperty, Value + step);
                e.Handled = true;
                break;
            case Key.PageDown:
                SetCurrentValue(ValueProperty, Value - step * 10);
                e.Handled = true;
                break;
            case Key.PageUp:
                SetCurrentValue(ValueProperty, Value + step * 10);
                e.Handled = true;
                break;
            case Key.Home:
                SetCurrentValue(ValueProperty, Minimum);
                e.Handled = true;
                break;
            case Key.End:
                SetCurrentValue(ValueProperty, Maximum);
                e.Handled = true;
                break;
        }
    }
}
