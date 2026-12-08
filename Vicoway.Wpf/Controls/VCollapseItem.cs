using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 折叠面板中的一项。标题用继承来的 Header，内容用 Content，展开时高度平滑过渡。
/// </summary>
public class VCollapseItem : HeaderedContentControl
{
    private static readonly TimeSpan ExpandDuration = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan CollapseDuration = TimeSpan.FromMilliseconds(240);

    public static readonly DependencyProperty ItemNameProperty = DependencyProperty.Register(
        nameof(ItemName), typeof(string), typeof(VCollapseItem), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsExpandedProperty = DependencyProperty.Register(
        nameof(IsExpanded), typeof(bool), typeof(VCollapseItem),
        new FrameworkPropertyMetadata(false,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnIsExpandedChanged));

    public static readonly DependencyProperty ShowToggleIconProperty = DependencyProperty.Register(
        nameof(ShowToggleIcon), typeof(bool), typeof(VCollapseItem), new PropertyMetadata(true));

    private Border? _contentHost;

    static VCollapseItem()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCollapseItem),
            new FrameworkPropertyMetadata(typeof(VCollapseItem)));
    }

    public VCollapseItem()
    {
        Loaded += (_, _) => ApplyExpandedState(false);
    }

    /// <summary>
    /// 唯一标识，供 VCollapse.ActiveNames 使用。
    /// </summary>
    public string ItemName
    {
        get => (string)GetValue(ItemNameProperty);
        set => SetValue(ItemNameProperty, value);
    }

    /// <summary>
    /// 是否展开。
    /// </summary>
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public bool ShowToggleIcon
    {
        get => (bool)GetValue(ShowToggleIconProperty);
        set => SetValue(ShowToggleIconProperty, value);
    }

    internal VCollapse? Owner { get; set; }

    public void Expand() => IsExpanded = true;

    public void Collapse() => IsExpanded = false;

    public void Toggle() => IsExpanded = !IsExpanded;

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _contentHost = GetTemplateChild("PART_Content") as Border;
        ApplyExpandedState(false);
    }

    /// <summary>
    /// 同步展开状态到模板：展开时量出自然高度做 0 → 目标高度的动画，结束后交还给 Auto。
    /// </summary>
    private void ApplyExpandedState(bool animate)
    {
        if (_contentHost is null)
            return;

        _contentHost.BeginAnimation(FrameworkElement.HeightProperty, null);

        if (IsExpanded)
        {
            _contentHost.Visibility = Visibility.Visible;

            var target = MeasureContentHeight();
            if (!animate || target <= 0)
            {
                _contentHost.Height = double.NaN;
                return;
            }

            _contentHost.Height = 0;
            var animation = new DoubleAnimation(0, target, ExpandDuration)
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            animation.Completed += (_, _) => ReleaseHeight(double.NaN);
            _contentHost.BeginAnimation(FrameworkElement.HeightProperty, animation);
            return;
        }

        if (!animate || _contentHost.ActualHeight <= 0)
        {
            _contentHost.Visibility = Visibility.Collapsed;
            _contentHost.Height = 0;
            return;
        }

        var animationOut = new DoubleAnimation(_contentHost.ActualHeight, 0, CollapseDuration)
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };
        animationOut.Completed += (_, _) =>
        {
            ReleaseHeight(0);
            if (_contentHost is not null)
                _contentHost.Visibility = Visibility.Collapsed;
        };
        _contentHost.BeginAnimation(FrameworkElement.HeightProperty, animationOut);
    }

    private void ReleaseHeight(double value)
    {
        if (_contentHost is null)
            return;

        _contentHost.BeginAnimation(FrameworkElement.HeightProperty, null);
        _contentHost.Height = value;
    }

    private double MeasureContentHeight()
    {
        if (_contentHost?.Child is not FrameworkElement child)
            return 0;

        var width = _contentHost.ActualWidth > 0 ? _contentHost.ActualWidth : ActualWidth;
        if (width <= 0)
            return 0;

        child.Measure(new Size(width, double.PositiveInfinity));
        return child.DesiredSize.Height;
    }

    private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not VCollapseItem item)
            return;

        item.ApplyExpandedState(true);
        item.Owner?.NotifyExpanded(item);
    }
}
