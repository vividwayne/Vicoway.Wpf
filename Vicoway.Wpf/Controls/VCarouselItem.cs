using System.Windows;
using System.Windows.Controls;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 走马灯中的一页。
/// </summary>
public class VCarouselItem : ContentControl
{
    public static readonly DependencyProperty SlideNameProperty = DependencyProperty.Register(
        nameof(SlideName), typeof(string), typeof(VCarouselItem), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(VCarouselItem), new PropertyMetadata(string.Empty));

    static VCarouselItem()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCarouselItem),
            new FrameworkPropertyMetadata(typeof(VCarouselItem)));
    }

    /// <summary>
    /// 幻灯片标识，供 VCarousel.SetActiveItem(string) 定位。
    /// 因 WPF 的 FrameworkElement.Name 已被 x:Name 占用，这里改用 SlideName。
    /// </summary>
    public string SlideName
    {
        get => (string)GetValue(SlideNameProperty);
        set => SetValue(SlideNameProperty, value);
    }

    /// <summary>
    /// 指示器上显示的文本（保留字段，当前指示器为色条样式）。
    /// </summary>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }
}
