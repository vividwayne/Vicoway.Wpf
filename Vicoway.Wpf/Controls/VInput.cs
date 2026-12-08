using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VInput : TextBox
{
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(VInput),
            new FrameworkPropertyMetadata("请输入"));

    public static readonly DependencyProperty ClearableProperty =
        DependencyProperty.Register(nameof(Clearable), typeof(bool), typeof(VInput),
            new FrameworkPropertyMetadata(false, OnClearableChanged));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VInput),
            new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty PrefixProperty =
        DependencyProperty.Register(nameof(Prefix), typeof(object), typeof(VInput),
            new FrameworkPropertyMetadata(null));

    public static readonly DependencyProperty SuffixProperty =
        DependencyProperty.Register(nameof(Suffix), typeof(object), typeof(VInput),
            new FrameworkPropertyMetadata(null));

    public static readonly DependencyProperty ContentPaddingProperty =
        DependencyProperty.Register(nameof(ContentPadding), typeof(Thickness), typeof(VInput),
            new FrameworkPropertyMetadata(new Thickness(12, 0, 12, 0)));

    private Button? _clearButton;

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

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public object? Prefix
    {
        get => GetValue(PrefixProperty);
        set => SetValue(PrefixProperty, value);
    }

    public object? Suffix
    {
        get => GetValue(SuffixProperty);
        set => SetValue(SuffixProperty, value);
    }

    public Thickness ContentPadding
    {
        get => (Thickness)GetValue(ContentPaddingProperty);
        set => SetValue(ContentPaddingProperty, value);
    }

    static VInput()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VInput),
            new FrameworkPropertyMetadata(typeof(VInput)));
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_clearButton != null)
            _clearButton.Click -= ClearButton_Click;
        _clearButton = GetTemplateChild("ClearButton") as Button;
        if (_clearButton != null)
            _clearButton.Click += ClearButton_Click;
        UpdateClearButtonVisibility();
    }

    private static void OnClearableChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VInput)sender).UpdateClearButtonVisibility();

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsEnabledProperty)
            UpdateClearButtonVisibility();
    }

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        UpdateClearButtonVisibility();
    }

    private void UpdateClearButtonVisibility()
    {
        if (_clearButton != null)
            _clearButton.Visibility = Clearable && IsEnabled && !string.IsNullOrEmpty(Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        Clear();
        Focus();
        e.Handled = true;
    }
}

public class VPasswordBox : Control
{
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(VPasswordBox),
            new FrameworkPropertyMetadata("请输入密码"));

    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.Register(nameof(Password), typeof(string), typeof(VPasswordBox),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordChanged));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VPasswordBox),
            new FrameworkPropertyMetadata(VSize.Default));

    private PasswordBox? _passwordBox;

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    static VPasswordBox()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VPasswordBox),
            new FrameworkPropertyMetadata(typeof(VPasswordBox)));
    }

    private static void OnPasswordChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is VPasswordBox owner && owner._passwordBox != null && owner._passwordBox.Password != (string)e.NewValue)
            owner._passwordBox.Password = (string)e.NewValue;
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_passwordBox != null)
            _passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;
        _passwordBox = GetTemplateChild("PART_PasswordBox") as PasswordBox;
        if (_passwordBox == null)
            return;
        _passwordBox.Password = Password;
        _passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_passwordBox != null && Password != _passwordBox.Password)
            SetCurrentValue(PasswordProperty, _passwordBox.Password);
    }
}
