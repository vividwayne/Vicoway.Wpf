using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VButton : Button
{
    public static readonly DependencyProperty TypeProperty =
        DependencyProperty.Register(nameof(Type), typeof(VButtonType), typeof(VButton),
            new FrameworkPropertyMetadata(VButtonType.Default));

    public static readonly DependencyProperty LinkColorProperty =
        DependencyProperty.Register(nameof(LinkColor), typeof(VLinkColor), typeof(VButton),
            new FrameworkPropertyMetadata(VLinkColor.Primary));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VButton),
            new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty RoundProperty =
        DependencyProperty.Register(nameof(Round), typeof(bool), typeof(VButton),
            new FrameworkPropertyMetadata(false));

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(VButton),
            new FrameworkPropertyMetadata(new CornerRadius(4)));

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(object), typeof(VButton),
            new FrameworkPropertyMetadata(null));

    public static readonly DependencyProperty IconOnlyProperty =
        DependencyProperty.Register(nameof(IconOnly), typeof(bool), typeof(VButton),
            new FrameworkPropertyMetadata(false));

    public static readonly DependencyProperty IsLoadingProperty =
        DependencyProperty.Register(nameof(IsLoading), typeof(bool), typeof(VButton),
            new FrameworkPropertyMetadata(false));

    public VButtonType Type
    {
        get => (VButtonType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public VLinkColor LinkColor
    {
        get => (VLinkColor)GetValue(LinkColorProperty);
        set => SetValue(LinkColorProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    public bool Round
    {
        get => (bool)GetValue(RoundProperty);
        set => SetValue(RoundProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public bool IconOnly
    {
        get => (bool)GetValue(IconOnlyProperty);
        set => SetValue(IconOnlyProperty, value);
    }

    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    protected override void OnClick()
    {
        if (IsLoading)
            return;
        base.OnClick();
    }

    static VButton()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VButton),
            new FrameworkPropertyMetadata(typeof(VButton)));
    }
}
