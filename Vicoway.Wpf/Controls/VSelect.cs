using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VSelectItem : ComboBoxItem
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(object), typeof(VSelectItem), new PropertyMetadata(null));

    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(VSelectItem),
        new PropertyMetadata(string.Empty, OnLabelChanged));

    public object Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    private static void OnLabelChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        ((VSelectItem)sender).SetCurrentValue(ContentProperty, e.NewValue);
    }
}

public class VSelect : ComboBox
{
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(VSelect),
            new FrameworkPropertyMetadata("请选择"));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VSelect),
            new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty ClearableProperty =
        DependencyProperty.Register(nameof(Clearable), typeof(bool), typeof(VSelect),
            new FrameworkPropertyMetadata(false));

    private ToggleButton? _toggle;
    private UIElement? _wheelChild;
    private RotateTransform? _arrowTransform;
    private Button? _clearButton;
    private bool _userSetSelectedValuePath;
    private bool _applyingAutoSelectedValuePath;

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public bool Clearable
    {
        get => (bool)GetValue(ClearableProperty);
        set => SetValue(ClearableProperty, value);
    }

    static VSelect()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VSelect),
            new FrameworkPropertyMetadata(typeof(VSelect)));
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == SelectedValuePathProperty && !_applyingAutoSelectedValuePath)
            _userSetSelectedValuePath = true;
    }

    protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        if (_userSetSelectedValuePath)
            return;

        // 只有在没有任何人设过 SelectedValuePath 时才按项类型自动推导；
        // 项的构成变了（比如从 VSelectItem 换成普通对象）就把推导结果跟着换
        var desired = Items.Cast<object>().Any(item => item is VSelectItem) ? nameof(VSelectItem.Value) : string.Empty;
        if (Equals(SelectedValuePath, desired))
            return;

        _applyingAutoSelectedValuePath = true;
        try { SetCurrentValue(SelectedValuePathProperty, desired); }
        finally { _applyingAutoSelectedValuePath = false; }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_clearButton != null)
            _clearButton.Click -= ClearButton_Click;
        PopupWheelHelper.Detach(_wheelChild);
        _wheelChild = null;
        _clearButton = GetTemplateChild("ClearButton") as Button;
        if (_clearButton != null)
            _clearButton.Click += ClearButton_Click;
        if (_toggle != null)
            _toggle.Loaded -= Toggle_Loaded;
        _toggle = GetTemplateChild("Toggle") as ToggleButton;
        if (_toggle == null)
            return;
        _toggle.Loaded += Toggle_Loaded;
        _wheelChild = (GetTemplateChild("Popup") as Popup)?.Child;
        PopupWheelHelper.Attach(_wheelChild);
        Dispatcher.BeginInvoke(CacheArrowTransform, DispatcherPriority.Loaded);
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedItem = null;
        Focus();
        e.Handled = true;
    }

    private void Toggle_Loaded(object sender, RoutedEventArgs e) => CacheArrowTransform();

    private void CacheArrowTransform()
    {
        if (_toggle?.Template?.FindName("Arrow", _toggle) is not Path arrow)
            return;

        _arrowTransform = arrow.RenderTransform is RotateTransform transform
            ? transform.Clone()
            : new RotateTransform();
        arrow.RenderTransform = _arrowTransform;
    }

    protected override void OnDropDownOpened(EventArgs e)
    {
        base.OnDropDownOpened(e);
        AnimateArrow(180);
    }

    protected override void OnDropDownClosed(EventArgs e)
    {
        base.OnDropDownClosed(e);
        AnimateArrow(0);
    }

    private void AnimateArrow(double angle)
    {
        _arrowTransform?.BeginAnimation(RotateTransform.AngleProperty,
            new DoubleAnimation(angle, TimeSpan.FromMilliseconds(200))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            });
    }
}
