using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VInputNumber : Control
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(VInputNumber),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnValueChanged, CoerceValue));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(VInputNumber),
        new FrameworkPropertyMetadata(double.MinValue, OnConfigurationChanged, CoerceMinimum));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(VInputNumber),
        new FrameworkPropertyMetadata(double.MaxValue, OnConfigurationChanged, CoerceMaximum));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step), typeof(double), typeof(VInputNumber),
        new FrameworkPropertyMetadata(1d, OnConfigurationChanged, CoerceStep));

    public static readonly DependencyProperty PrecisionProperty = DependencyProperty.Register(
        nameof(Precision), typeof(int), typeof(VInputNumber),
        new FrameworkPropertyMetadata(-1, OnConfigurationChanged, CoercePrecision));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VInputNumber),
            new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty ControlsProperty =
        DependencyProperty.Register(nameof(Controls), typeof(bool), typeof(VInputNumber),
            new FrameworkPropertyMetadata(true, OnControlsChanged));

    public static readonly DependencyProperty DisabledProperty =
        DependencyProperty.Register(nameof(Disabled), typeof(bool), typeof(VInputNumber),
            new FrameworkPropertyMetadata(false, OnDisabledChanged));

    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged), RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<double>), typeof(VInputNumber));

    private TextBox? _textBox;
    private Button? _increaseButton;
    private Button? _decreaseButton;
    private bool _syncingText;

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

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetCurrentValue(SizeProperty, value);
    }

    public bool Controls
    {
        get => (bool)GetValue(ControlsProperty);
        set => SetCurrentValue(ControlsProperty, value);
    }

    public bool Disabled
    {
        get => (bool)GetValue(DisabledProperty);
        set => SetCurrentValue(DisabledProperty, value);
    }

    public event RoutedPropertyChangedEventHandler<double> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    static VInputNumber()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VInputNumber),
            new FrameworkPropertyMetadata(typeof(VInputNumber)));
    }

    private static object CoerceMinimum(DependencyObject sender, object value)
    {
        var owner = (VInputNumber)sender;
        var minimum = (double)value;
        if (double.IsNaN(minimum))
            return double.MinValue;
        return minimum > owner.Maximum ? owner.Maximum : minimum;
    }

    private static object CoerceMaximum(DependencyObject sender, object value)
    {
        var owner = (VInputNumber)sender;
        var maximum = (double)value;
        if (double.IsNaN(maximum))
            return double.MaxValue;
        return maximum < owner.Minimum ? owner.Minimum : maximum;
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
        var owner = (VInputNumber)sender;
        var number = (double)value;
        if (double.IsNaN(number))
            number = 0d;
        if (number < owner.Minimum)
            number = owner.Minimum;
        else if (number > owner.Maximum)
            number = owner.Maximum;

        if (owner.Precision >= 0)
        {
            number = Math.Round(number, owner.Precision, MidpointRounding.AwayFromZero);
            number = Math.Clamp(number, owner.Minimum, owner.Maximum);
        }

        return number;
    }

    private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VInputNumber)sender;
        owner.SyncText();
        owner.UpdateControlState();
        owner.RaiseEvent(new RoutedPropertyChangedEventArgs<double>(
            (double)e.OldValue, (double)e.NewValue, ValueChangedEvent));
    }

    private static void OnConfigurationChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VInputNumber)sender;
        owner.CoerceValue(ValueProperty);
        owner.SetCurrentValue(ValueProperty, owner.Value);
        owner.SyncText();
        owner.UpdateControlState();
    }

    private static void OnControlsChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VInputNumber)sender).UpdateControlState();

    private static void OnDisabledChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VInputNumber)sender).UpdateControlState();

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_textBox != null)
        {
            _textBox.LostKeyboardFocus -= TextBox_LostKeyboardFocus;
            _textBox.KeyDown -= TextBox_KeyDown;
        }
        if (_increaseButton != null)
            _increaseButton.Click -= IncreaseButton_Click;
        if (_decreaseButton != null)
            _decreaseButton.Click -= DecreaseButton_Click;

        _textBox = GetTemplateChild("PART_TextBox") as TextBox;
        _increaseButton = GetTemplateChild("PART_IncreaseButton") as Button;
        _decreaseButton = GetTemplateChild("PART_DecreaseButton") as Button;

        if (_textBox != null)
        {
            _textBox.LostKeyboardFocus += TextBox_LostKeyboardFocus;
            _textBox.KeyDown += TextBox_KeyDown;
        }
        if (_increaseButton != null)
            _increaseButton.Click += IncreaseButton_Click;
        if (_decreaseButton != null)
            _decreaseButton.Click += DecreaseButton_Click;

        SyncText();
        UpdateControlState();
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsEnabledProperty)
            UpdateControlState();
    }

    private void UpdateControlState()
    {
        var enabled = IsEnabled && !Disabled;
        if (_textBox != null)
            _textBox.IsEnabled = enabled;
        if (_increaseButton != null)
            _increaseButton.IsEnabled = enabled && Value < Maximum;
        if (_decreaseButton != null)
            _decreaseButton.IsEnabled = enabled && Value > Minimum;
    }

    private string FormatValue(double value)
        => value.ToString(Precision >= 0 ? "F" + Precision.ToString(CultureInfo.InvariantCulture) : "R",
            CultureInfo.InvariantCulture);

    private void SyncText()
    {
        if (_textBox == null || _syncingText)
            return;

        _syncingText = true;
        try
        {
            _textBox.Text = FormatValue(Value);
            _textBox.CaretIndex = _textBox.Text.Length;
        }
        finally
        {
            _syncingText = false;
        }
    }

    private void CommitInput()
    {
        if (_textBox == null)
            return;

        var text = _textBox.Text.Trim();
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) &&
            !double.IsNaN(value) && !double.IsInfinity(value))
        {
            SetCurrentValue(ValueProperty, value);
        }

        SyncText();
    }

    private void TextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => CommitInput();

    private void TextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            CommitInput();
            _textBox?.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            SyncText();
            _textBox?.SelectAll();
            e.Handled = true;
        }
    }

    private void IncreaseButton_Click(object sender, RoutedEventArgs e)
    {
        SetCurrentValue(ValueProperty, Value + Step);
        SyncText();
        _textBox?.Focus();
        e.Handled = true;
    }

    private void DecreaseButton_Click(object sender, RoutedEventArgs e)
    {
        SetCurrentValue(ValueProperty, Value - Step);
        SyncText();
        _textBox?.Focus();
        e.Handled = true;
    }
}
