using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VRate : Control
{
    private static readonly Geometry StarShape = Geometry.Parse(
        "M 10,0 L 12.94,5.95 L 19.51,6.91 L 14.76,11.55 L 15.88,18.09 L 10,15 L 4.12,18.09 L 5.24,11.55 L 0.49,6.91 L 7.06,5.95 Z");

    private static readonly Geometry SadFaceShape = CreateFaceGeometry(
        "M 5.6,14 A 5,5 0 0 1 14.4,14 A 7.4,7.4 0 0 0 5.6,14 Z");

    private static readonly Geometry NeutralFaceShape = CreateFaceGeometry(
        "M 5.6,12.7 L 14.4,12.7 L 14.4,14 L 5.6,14 Z");

    private static readonly Geometry HappyFaceShape = CreateFaceGeometry(
        "M 5.6,11.6 A 5,5 0 0 0 14.4,11.6 A 7.4,7.4 0 0 1 5.6,11.6 Z");

    private static readonly string[] DefaultTexts = { "非常差", "失望", "一般", "满意", "非常惊喜" };

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(VRate),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnValueChanged, CoerceValue));

    public static readonly DependencyProperty MaxProperty = DependencyProperty.Register(
        nameof(Max), typeof(int), typeof(VRate),
        new FrameworkPropertyMetadata(5, OnMaxChanged, CoerceMax));

    public static readonly DependencyProperty AllowHalfProperty = DependencyProperty.Register(
        nameof(AllowHalf), typeof(bool), typeof(VRate), new PropertyMetadata(false, OnAppearanceChanged));

    public static readonly DependencyProperty ClearableProperty = DependencyProperty.Register(
        nameof(Clearable), typeof(bool), typeof(VRate), new PropertyMetadata(false));

    public static readonly DependencyProperty DisabledProperty = DependencyProperty.Register(
        nameof(Disabled), typeof(bool), typeof(VRate), new PropertyMetadata(false, OnAppearanceChanged));

    public static readonly DependencyProperty LowThresholdProperty = DependencyProperty.Register(
        nameof(LowThreshold), typeof(double), typeof(VRate), new PropertyMetadata(2d, OnAppearanceChanged, CoerceLowThreshold));

    public static readonly DependencyProperty HighThresholdProperty = DependencyProperty.Register(
        nameof(HighThreshold), typeof(double), typeof(VRate), new PropertyMetadata(4d, OnAppearanceChanged, CoerceHighThreshold));

    public static readonly DependencyProperty LowColorProperty = DependencyProperty.Register(
        nameof(LowColor), typeof(Brush), typeof(VRate),
        new PropertyMetadata(CreateFrozenBrush("#F7BA2A"), OnAppearanceChanged));

    public static readonly DependencyProperty MidColorProperty = DependencyProperty.Register(
        nameof(MidColor), typeof(Brush), typeof(VRate),
        new PropertyMetadata(CreateFrozenBrush("#F7BA2A"), OnAppearanceChanged));

    public static readonly DependencyProperty HighColorProperty = DependencyProperty.Register(
        nameof(HighColor), typeof(Brush), typeof(VRate),
        new PropertyMetadata(CreateFrozenBrush("#F7BA2A"), OnAppearanceChanged));

    public static readonly DependencyProperty VoidColorProperty = DependencyProperty.Register(
        nameof(VoidColor), typeof(Brush), typeof(VRate),
        new PropertyMetadata(CreateFrozenBrush("#C6D1DE"), OnAppearanceChanged));

    public static readonly DependencyProperty LowIconProperty = DependencyProperty.Register(
        nameof(LowIcon), typeof(VRateIconKind), typeof(VRate),
        new PropertyMetadata(VRateIconKind.Star, OnAppearanceChanged));

    public static readonly DependencyProperty MidIconProperty = DependencyProperty.Register(
        nameof(MidIcon), typeof(VRateIconKind), typeof(VRate),
        new PropertyMetadata(VRateIconKind.Star, OnAppearanceChanged));

    public static readonly DependencyProperty HighIconProperty = DependencyProperty.Register(
        nameof(HighIcon), typeof(VRateIconKind), typeof(VRate),
        new PropertyMetadata(VRateIconKind.Star, OnAppearanceChanged));

    public static readonly DependencyProperty VoidIconProperty = DependencyProperty.Register(
        nameof(VoidIcon), typeof(VRateIconKind), typeof(VRate),
        new PropertyMetadata(VRateIconKind.Star, OnAppearanceChanged));

    public static readonly DependencyProperty ShowTextProperty = DependencyProperty.Register(
        nameof(ShowText), typeof(bool), typeof(VRate), new PropertyMetadata(false, OnTextChanged));

    public static readonly DependencyProperty ShowScoreProperty = DependencyProperty.Register(
        nameof(ShowScore), typeof(bool), typeof(VRate), new PropertyMetadata(false, OnTextChanged));

    public static readonly DependencyProperty TextColorProperty = DependencyProperty.Register(
        nameof(TextColor), typeof(Brush), typeof(VRate), new PropertyMetadata(null));

    public static readonly DependencyProperty TextsProperty = DependencyProperty.Register(
        nameof(Texts), typeof(string[]), typeof(VRate), new PropertyMetadata(DefaultTexts, OnTextChanged));

    public static readonly DependencyProperty StarSizeProperty = DependencyProperty.Register(
        nameof(StarSize), typeof(double), typeof(VRate), new PropertyMetadata(18d, OnLayoutChanged, CoerceStarSize));

    public static readonly DependencyProperty GapProperty = DependencyProperty.Register(
        nameof(Gap), typeof(double), typeof(VRate), new PropertyMetadata(6d, OnLayoutChanged, CoerceGap));

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
        nameof(Size), typeof(VSize), typeof(VRate), new FrameworkPropertyMetadata(VSize.Default));

    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged), RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<double>), typeof(VRate));

    private StackPanel? _starsHost;
    private TextBlock? _textBlock;
    private readonly List<Path> _voidPaths = new();
    private readonly List<Path> _activePaths = new();
    private double? _hoverValue;
    private bool _captured;

    public VRate()
    {
        Focusable = true;
    }

    static VRate()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VRate), new FrameworkPropertyMetadata(typeof(VRate)));
    }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetCurrentValue(ValueProperty, value);
    }

    public int Max
    {
        get => (int)GetValue(MaxProperty);
        set => SetCurrentValue(MaxProperty, value);
    }

    public bool AllowHalf
    {
        get => (bool)GetValue(AllowHalfProperty);
        set => SetCurrentValue(AllowHalfProperty, value);
    }

    public bool Clearable
    {
        get => (bool)GetValue(ClearableProperty);
        set => SetCurrentValue(ClearableProperty, value);
    }

    public bool Disabled
    {
        get => (bool)GetValue(DisabledProperty);
        set => SetCurrentValue(DisabledProperty, value);
    }

    public double LowThreshold
    {
        get => (double)GetValue(LowThresholdProperty);
        set => SetCurrentValue(LowThresholdProperty, value);
    }

    public double HighThreshold
    {
        get => (double)GetValue(HighThresholdProperty);
        set => SetCurrentValue(HighThresholdProperty, value);
    }

    public Brush LowColor
    {
        get => (Brush)GetValue(LowColorProperty);
        set => SetCurrentValue(LowColorProperty, value);
    }

    public Brush MidColor
    {
        get => (Brush)GetValue(MidColorProperty);
        set => SetCurrentValue(MidColorProperty, value);
    }

    public Brush HighColor
    {
        get => (Brush)GetValue(HighColorProperty);
        set => SetCurrentValue(HighColorProperty, value);
    }

    public Brush VoidColor
    {
        get => (Brush)GetValue(VoidColorProperty);
        set => SetCurrentValue(VoidColorProperty, value);
    }

    public VRateIconKind LowIcon
    {
        get => (VRateIconKind)GetValue(LowIconProperty);
        set => SetCurrentValue(LowIconProperty, value);
    }

    public VRateIconKind MidIcon
    {
        get => (VRateIconKind)GetValue(MidIconProperty);
        set => SetCurrentValue(MidIconProperty, value);
    }

    public VRateIconKind HighIcon
    {
        get => (VRateIconKind)GetValue(HighIconProperty);
        set => SetCurrentValue(HighIconProperty, value);
    }

    public VRateIconKind VoidIcon
    {
        get => (VRateIconKind)GetValue(VoidIconProperty);
        set => SetCurrentValue(VoidIconProperty, value);
    }

    public bool ShowText
    {
        get => (bool)GetValue(ShowTextProperty);
        set => SetCurrentValue(ShowTextProperty, value);
    }

    public bool ShowScore
    {
        get => (bool)GetValue(ShowScoreProperty);
        set => SetCurrentValue(ShowScoreProperty, value);
    }

    public Brush? TextColor
    {
        get => (Brush?)GetValue(TextColorProperty);
        set => SetCurrentValue(TextColorProperty, value);
    }

    public string[] Texts
    {
        get => (string[])GetValue(TextsProperty);
        set => SetCurrentValue(TextsProperty, value);
    }

    public double StarSize
    {
        get => (double)GetValue(StarSizeProperty);
        set => SetCurrentValue(StarSizeProperty, value);
    }

    public double Gap
    {
        get => (double)GetValue(GapProperty);
        set => SetCurrentValue(GapProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetCurrentValue(SizeProperty, value);
    }

    public event RoutedPropertyChangedEventHandler<double> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    private bool IsInteractive => IsEnabled && !Disabled;

    private static Brush CreateFrozenBrush(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }

    private static Geometry CreateFaceGeometry(string mouthData)
    {
        var group = new GeometryGroup { FillRule = FillRule.EvenOdd };
        group.Children.Add(new EllipseGeometry(new Point(10, 10), 9, 9));
        group.Children.Add(new EllipseGeometry(new Point(6.9, 7.9), 1.1, 1.1));
        group.Children.Add(new EllipseGeometry(new Point(13.1, 7.9), 1.1, 1.1));
        group.Children.Add(Geometry.Parse(mouthData));
        group.Freeze();
        return group;
    }

    private static Geometry ResolveIcon(VRateIconKind kind) => kind switch
    {
        VRateIconKind.Sad => SadFaceShape,
        VRateIconKind.Neutral => NeutralFaceShape,
        VRateIconKind.Happy => HappyFaceShape,
        _ => StarShape
    };

    private static object CoerceStarSize(DependencyObject sender, object value)
    {
        var size = (double)value;
        return double.IsFinite(size) && size > 0 ? size : 18d;
    }

    private static object CoerceGap(DependencyObject sender, object value)
    {
        var gap = (double)value;
        return double.IsFinite(gap) ? Math.Max(0, gap) : 6d;
    }

    private static object CoerceLowThreshold(DependencyObject sender, object value)
    {
        var threshold = (double)value;
        return double.IsFinite(threshold) ? Math.Max(0, threshold) : 2d;
    }

    private static object CoerceHighThreshold(DependencyObject sender, object value)
    {
        var threshold = (double)value;
        return double.IsFinite(threshold) ? Math.Max(0, threshold) : 4d;
    }

    private static object CoerceMax(DependencyObject sender, object value)
        => Math.Max(1, (int)value);

    private static object CoerceValue(DependencyObject sender, object value)
    {
        var owner = (VRate)sender;
        var number = (double)value;
        if (double.IsNaN(number) || number < 0)
            number = 0;
        if (number > owner.Max)
            number = owner.Max;
        if (owner.AllowHalf)
            number = Math.Round(number * 2, MidpointRounding.AwayFromZero) / 2d;
        return number;
    }

    private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VRate)sender;
        owner.UpdateStars();
        owner.UpdateText();
        owner.RaiseEvent(new RoutedPropertyChangedEventArgs<double>(
            (double)e.OldValue, (double)e.NewValue, ValueChangedEvent));
    }

    private static void OnMaxChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VRate)sender;
        owner.CoerceValue(ValueProperty);
        owner.SetCurrentValue(ValueProperty, owner.Value);
        owner.RebuildStars();
        owner.UpdateStars();
        owner.UpdateText();
    }

    private static void OnAppearanceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VRate)sender;
        owner.CoerceValue(ValueProperty);
        owner.SetCurrentValue(ValueProperty, owner.Value);
        owner.UpdateStars();
        owner.UpdateControlState();
    }

    private static void OnTextChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VRate)sender).UpdateText();

    private static void OnLayoutChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var owner = (VRate)sender;
        owner.RebuildStars();
        owner.UpdateStars();
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_starsHost != null)
        {
            _starsHost.MouseMove -= StarsHost_MouseMove;
            _starsHost.MouseLeave -= StarsHost_MouseLeave;
            _starsHost.MouseLeftButtonDown -= StarsHost_MouseDown;
            _starsHost.MouseLeftButtonUp -= StarsHost_MouseUp;
            _starsHost.LostMouseCapture -= StarsHost_LostMouseCapture;
        }

        _starsHost = GetTemplateChild("PART_Stars") as StackPanel;
        _textBlock = GetTemplateChild("PART_Text") as TextBlock;

        if (_starsHost != null)
        {
            _starsHost.MouseMove += StarsHost_MouseMove;
            _starsHost.MouseLeave += StarsHost_MouseLeave;
            _starsHost.MouseLeftButtonDown += StarsHost_MouseDown;
            _starsHost.MouseLeftButtonUp += StarsHost_MouseUp;
            _starsHost.LostMouseCapture += StarsHost_LostMouseCapture;
        }

        RebuildStars();
        UpdateStars();
        UpdateText();
        UpdateControlState();
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsEnabledProperty)
            UpdateControlState();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsInteractive)
            return;
        var step = AllowHalf ? 0.5 : 1d;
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
            case Key.Home:
                SetCurrentValue(ValueProperty, 0d);
                e.Handled = true;
                break;
            case Key.End:
                SetCurrentValue(ValueProperty, (double)Max);
                e.Handled = true;
                break;
        }
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        ResetCapture();
    }

    private void ResetCapture()
    {
        _captured = false;
        _hoverValue = null;
        UpdateStars();
    }

    private void RebuildStars()
    {
        if (_starsHost == null)
            return;
        _starsHost.Children.Clear();
        _voidPaths.Clear();
        _activePaths.Clear();
        for (var i = 0; i < Max; i++)
        {
            var cell = new Grid
            {
                Width = StarSize,
                Height = StarSize,
                Margin = new Thickness(0, 0, i == Max - 1 ? 0 : Gap, 0),
                Background = Brushes.Transparent
            };
            var voidPath = new Path
            {
                Data = StarShape,
                Stretch = Stretch.Uniform,
                Fill = VoidColor,
                StrokeThickness = 0,
                IsHitTestVisible = false
            };
            var activePath = new Path
            {
                Data = StarShape,
                Stretch = Stretch.Uniform,
                StrokeThickness = 0,
                IsHitTestVisible = false,
                Visibility = Visibility.Collapsed
            };
            cell.Children.Add(voidPath);
            cell.Children.Add(activePath);
            _starsHost.Children.Add(cell);
            _voidPaths.Add(voidPath);
            _activePaths.Add(activePath);
        }
    }

    private void UpdateStars()
    {
        if (_starsHost == null)
            return;
        var effective = _hoverValue ?? Value;
        var brush = LevelBrush(effective);
        var icon = LevelIcon(effective);
        var voidIcon = ResolveIcon(VoidIcon);
        for (var i = 0; i < _activePaths.Count; i++)
        {
            var active = _activePaths[i];
            var full = effective >= i + 1;
            var half = !full && effective >= i + 0.5;
            if (full || half)
            {
                active.Visibility = Visibility.Visible;
                active.Data = icon;
                active.Fill = brush;
                active.Clip = half ? new RectangleGeometry(new Rect(0, 0, StarSize / 2, StarSize)) : null;
            }
            else
            {
                active.Visibility = Visibility.Collapsed;
                active.Clip = null;
            }

            _voidPaths[i].Data = voidIcon;
            _voidPaths[i].Fill = VoidColor;
        }
    }

    private Geometry LevelIcon(double value)
    {
        if (value <= LowThreshold)
            return ResolveIcon(LowIcon);
        if (value <= HighThreshold)
            return ResolveIcon(MidIcon);
        return ResolveIcon(HighIcon);
    }

    /// <summary>星形没有文本内容，屏幕阅读器读不到；调用方自己设过名字就不覆盖。</summary>
    private void UpdateAutomationName()
    {
        if (ReadLocalValue(AutomationProperties.NameProperty) == DependencyProperty.UnsetValue)
            AutomationProperties.SetName(this, $"评分 {Value:0.##} / {Max}");
    }

    private void UpdateText()
    {
        UpdateAutomationName();
        if (_textBlock == null)
            return;
        var show = (ShowText || ShowScore) && Value > 0;
        if (!show)
        {
            _textBlock.Visibility = Visibility.Collapsed;
            return;
        }

        if (ShowText && Texts is { Length: > 0 })
        {
            var index = (int)Math.Ceiling(Value) - 1;
            index = Math.Clamp(index, 0, Texts.Length - 1);
            _textBlock.Text = Texts[index];
        }
        else
        {
            var score = Value % 1 == 0
                ? ((int)Value).ToString(CultureInfo.InvariantCulture)
                : Value.ToString("0.0", CultureInfo.InvariantCulture);
            _textBlock.Text = score + " 分";
        }

        _textBlock.Visibility = Visibility.Visible;
    }

    private void UpdateControlState()
    {
        if (_starsHost != null)
            _starsHost.Cursor = IsInteractive ? Cursors.Hand : Cursors.Arrow;
    }

    private Brush LevelBrush(double value)
    {
        if (value <= LowThreshold)
            return LowColor;
        if (value <= HighThreshold)
            return MidColor;
        return HighColor;
    }

    private double PointerToValue(double x)
    {
        var cell = Math.Max(1, StarSize + Gap);
        var index = (int)Math.Floor(x / cell);
        if (index < 0)
            index = 0;
        if (index > Max - 1)
            index = Max - 1;
        var offset = x - index * cell;
        return AllowHalf && offset < StarSize / 2 ? index + 0.5 : index + 1;
    }

    private void StarsHost_MouseMove(object sender, MouseEventArgs e)
    {
        if (!IsInteractive || _starsHost == null)
            return;
        var preview = PointerToValue(e.GetPosition(_starsHost).X);
        if (_captured)
        {
            if (Math.Abs(Value - preview) > 0.001)
                SetCurrentValue(ValueProperty, preview);
            _hoverValue = preview;
            UpdateStars();
            return;
        }

        if (e.LeftButton == MouseButtonState.Pressed)
            return;
        if (_hoverValue != preview)
        {
            _hoverValue = preview;
            UpdateStars();
        }
    }

    private void StarsHost_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (!IsInteractive || _starsHost == null)
            return;
        Focus();
        var preview = PointerToValue(e.GetPosition(_starsHost).X);
        _hoverValue = preview;
        // 捕获必须落在 _starsHost 上：MouseMove / MouseUp 的处理器都挂在它身上。
        // 抓在本控件上时，捕获元素的路由不包含子元素，MouseUp 永远到不了 _starsHost，
        // 鼠标捕获就再也放不掉——整个窗口的鼠标输入都会卡在这个评分控件上。
        _captured = _starsHost.CaptureMouse();
        if (Clearable && Math.Abs(preview - Value) < 0.001)
            SetCurrentValue(ValueProperty, 0d);
        else
            SetCurrentValue(ValueProperty, preview);
        UpdateStars();
        e.Handled = true;
    }

    private void StarsHost_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_captured)
            return;
        _captured = false;
        _starsHost?.ReleaseMouseCapture();
    }

    private void StarsHost_LostMouseCapture(object sender, MouseEventArgs e) => ResetCapture();

    private void StarsHost_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_captured || _hoverValue == null)
            return;
        _hoverValue = null;
        UpdateStars();
    }
}
