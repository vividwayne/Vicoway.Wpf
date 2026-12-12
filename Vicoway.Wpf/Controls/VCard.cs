using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VCard : ContentControl
{
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header), typeof(object), typeof(VCard), new PropertyMetadata(null));

    public static readonly DependencyProperty BodyPaddingProperty = DependencyProperty.Register(
        nameof(BodyPadding), typeof(Thickness), typeof(VCard), new PropertyMetadata(new Thickness(20)));

    public static readonly DependencyProperty ShadowProperty = DependencyProperty.Register(
        nameof(Shadow), typeof(VCardShadow), typeof(VCard), new PropertyMetadata(VCardShadow.Always));

    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius), typeof(CornerRadius), typeof(VCard), new PropertyMetadata(new CornerRadius(8)));

    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// 阴影显示时机：始终显示 / 仅悬停 / 不显示。默认 Always。
    /// </summary>
    public VCardShadow Shadow
    {
        get => (VCardShadow)GetValue(ShadowProperty);
        set => SetValue(ShadowProperty, value);
    }

    public Thickness BodyPadding
    {
        get => (Thickness)GetValue(BodyPaddingProperty);
        set => SetValue(BodyPaddingProperty, value);
    }

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    static VCard()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCard), new FrameworkPropertyMetadata(typeof(VCard)));
    }

    private Border? _shadowBorder;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _shadowBorder = GetTemplateChild("ShadowBorder") as Border;
        UpdateShadowClip();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo info)
    {
        base.OnRenderSizeChanged(info);
        UpdateShadowClip();
    }

    /// <summary>
    /// 投影层要挖掉卡片自身占的那一块，否则半透明卡片会把身后的投影透出来。
    /// </summary>
    private void UpdateShadowClip()
    {
        if (_shadowBorder is null || ActualWidth <= 0 || ActualHeight <= 0)
        {
            return;
        }

        double offset = _shadowBorder.Margin.Top;
        var hole = new RectangleGeometry(
            new Rect(0, -offset, ActualWidth, ActualHeight),
            CornerRadius.TopLeft,
            CornerRadius.TopLeft);
        var outer = new RectangleGeometry(
            new Rect(-ActualWidth, -ActualHeight * 2, ActualWidth * 3, ActualHeight * 4));

        _shadowBorder.Clip = new CombinedGeometry(GeometryCombineMode.Exclude, outer, hole);
    }
}
