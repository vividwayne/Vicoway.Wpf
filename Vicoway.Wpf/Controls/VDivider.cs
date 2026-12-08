using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 分割线。Content 为线上文案（仅横向有效），文案底色取 Background，需与所在容器保持一致。
/// </summary>
public class VDivider : ContentControl
{
    public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
        nameof(Direction), typeof(VDividerDirection), typeof(VDivider),
        new PropertyMetadata(VDividerDirection.Horizontal));

    public static readonly DependencyProperty ContentPositionProperty = DependencyProperty.Register(
        nameof(ContentPosition), typeof(VDividerContentPosition), typeof(VDivider),
        new PropertyMetadata(VDividerContentPosition.Center));

    static VDivider()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VDivider),
            new FrameworkPropertyMetadata(typeof(VDivider)));
    }

    /// <summary>
    /// 分割线方向。
    /// </summary>
    public VDividerDirection Direction
    {
        get => (VDividerDirection)GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>
    /// 文案的位置，仅横向分割线有效。
    /// </summary>
    public VDividerContentPosition ContentPosition
    {
        get => (VDividerContentPosition)GetValue(ContentPositionProperty);
        set => SetValue(ContentPositionProperty, value);
    }
}
