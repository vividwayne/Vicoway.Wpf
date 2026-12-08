using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VBadge : ContentControl
{    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(object), typeof(VBadge), new PropertyMetadata(null, OnBadgeChanged));

    public static readonly DependencyProperty MaxProperty = DependencyProperty.Register(
        nameof(Max), typeof(int), typeof(VBadge), new PropertyMetadata(99, OnBadgeChanged));

    public static readonly DependencyProperty IsDotProperty = DependencyProperty.Register(
        nameof(IsDot), typeof(bool), typeof(VBadge), new PropertyMetadata(false, OnBadgeChanged));

    public static readonly DependencyProperty HiddenProperty = DependencyProperty.Register(
        nameof(Hidden), typeof(bool), typeof(VBadge), new PropertyMetadata(false, OnBadgeChanged));

    public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
        nameof(Type), typeof(VBadgeType), typeof(VBadge),
        new PropertyMetadata(VBadgeType.Danger, OnBadgeChanged));

    private Border? _badge;
    private TextBlock? _text;
    private ContentPresenter? _contentHost;
    private TranslateTransform? _offset;

    static VBadge()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VBadge),
            new FrameworkPropertyMetadata(typeof(VBadge)));
    }

    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetCurrentValue(ValueProperty, value);
    }

    public int Max
    {
        get => (int)GetValue(MaxProperty);
        set => SetCurrentValue(MaxProperty, value);
    }

    public bool IsDot
    {
        get => (bool)GetValue(IsDotProperty);
        set => SetCurrentValue(IsDotProperty, value);
    }

    public bool Hidden
    {
        get => (bool)GetValue(HiddenProperty);
        set => SetCurrentValue(HiddenProperty, value);
    }

    public VBadgeType Type
    {
        get => (VBadgeType)GetValue(TypeProperty);
        set => SetCurrentValue(TypeProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_badge != null)
            _badge.SizeChanged -= Badge_SizeChanged;
        _badge = GetTemplateChild("PART_Badge") as Border;
        _text = GetTemplateChild("PART_Text") as TextBlock;
        _contentHost = GetTemplateChild("PART_Content") as ContentPresenter;
        _offset = GetTemplateChild("PART_Offset") as TranslateTransform;
        if (_badge != null)
            _badge.SizeChanged += Badge_SizeChanged;
        UpdateBadge();
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateBadge();
    }

    private static void OnBadgeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VBadge)sender).UpdateBadge();

    private void UpdateBadge()
    {
        if (_badge is null || _text is null)
            return;

        var display = FormatValue();
        _text.Text = display;
        var visible = !Hidden && (IsDot || display.Length > 0);
        _badge.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

        var hasContent = Content is not null;
        if (_contentHost is not null)
            _contentHost.Visibility = hasContent ? Visibility.Visible : Visibility.Collapsed;

        if (hasContent)
        {
            _badge.HorizontalAlignment = HorizontalAlignment.Right;
            _badge.VerticalAlignment = VerticalAlignment.Top;
        }
        else
        {
            _badge.HorizontalAlignment = HorizontalAlignment.Left;
            _badge.VerticalAlignment = VerticalAlignment.Center;
        }

        _badge.Margin = new Thickness(0);
        UpdateBadgeOffset();
    }

    private void Badge_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateBadgeOffset();

    private void UpdateBadgeOffset()
    {
        if (_badge is null || _offset is null)
            return;
        if (Content is null)
        {
            _offset.X = 0;
            _offset.Y = 0;
            return;
        }

        _offset.X = Math.Max(0, _badge.ActualWidth - 10);
        _offset.Y = -_badge.ActualHeight / 2;
    }

    private string FormatValue()
    {
        if (Value is null)
            return string.Empty;

        var text = Convert.ToString(Value, CultureInfo.InvariantCulture) ?? string.Empty;
        if (Max > 0)
        {
            try
            {
                var number = Convert.ToDouble(Value, CultureInfo.InvariantCulture);
                if (number > Max)
                    return Max.ToString(CultureInfo.InvariantCulture) + "+";
            }
            catch (FormatException)
            {
                // Non-numeric values are displayed as-is.
            }
            catch (InvalidCastException)
            {
                // Non-numeric values are displayed as-is.
            }
        }

        return text;
    }
}
