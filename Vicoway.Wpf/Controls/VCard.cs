using System.Windows;
using System.Windows.Controls;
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

    static VCard()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCard), new FrameworkPropertyMetadata(typeof(VCard)));
    }
}
