using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 单个步骤。状态、序号、是否末位等由所属 VSteps 统一计算后写入，
/// 手动设置 Status 可以覆盖自动计算的状态。
/// </summary>
public class VStep : Control
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(VStep), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
        nameof(Description), typeof(string), typeof(VStep), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 自定义图标。设置后圆点内显示图形，不再显示序号。
    /// </summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon), typeof(Geometry), typeof(VStep), new PropertyMetadata(null, OnIconChanged));

    /// <summary>
    /// 手动指定状态；为 null 时由 VSteps 依据 Active 自动推导。
    /// </summary>
    public static readonly DependencyProperty StatusProperty = DependencyProperty.Register(
        nameof(Status), typeof(VStepStatus?), typeof(VStep), new PropertyMetadata(null, OnStatusChanged));

    private static readonly DependencyPropertyKey EffectiveStatusPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(EffectiveStatus), typeof(VStepStatus), typeof(VStep), new PropertyMetadata(VStepStatus.Wait));

    public static readonly DependencyProperty EffectiveStatusProperty = EffectiveStatusPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey DisplayIndexPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(DisplayIndex), typeof(int), typeof(VStep), new PropertyMetadata(1));

    public static readonly DependencyProperty DisplayIndexProperty = DisplayIndexPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey HasIconPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasIcon), typeof(bool), typeof(VStep), new PropertyMetadata(false));

    public static readonly DependencyProperty HasIconProperty = HasIconPropertyKey.DependencyProperty;

    public static readonly DependencyProperty IsLastProperty = DependencyProperty.Register(
        nameof(IsLast), typeof(bool), typeof(VStep), new PropertyMetadata(false));

    public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
        nameof(Direction), typeof(VStepDirection), typeof(VStep), new PropertyMetadata(VStepDirection.Horizontal));

    public static readonly DependencyProperty AlignCenterProperty = DependencyProperty.Register(
        nameof(AlignCenter), typeof(bool), typeof(VStep), new PropertyMetadata(false));

    public static readonly DependencyProperty SimpleProperty = DependencyProperty.Register(
        nameof(Simple), typeof(bool), typeof(VStep), new PropertyMetadata(false));

    private VSteps? _owner;

    static VStep()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VStep), new FrameworkPropertyMetadata(typeof(VStep)));
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public Geometry? Icon
    {
        get => (Geometry?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public VStepStatus? Status
    {
        get => (VStepStatus?)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// 实际生效的状态（手动 Status 优先，否则由 VSteps 计算）。
    /// </summary>
    public VStepStatus EffectiveStatus => (VStepStatus)GetValue(EffectiveStatusProperty);

    /// <summary>
    /// 展示用序号，从 1 开始。
    /// </summary>
    public int DisplayIndex => (int)GetValue(DisplayIndexProperty);

    public bool HasIcon => (bool)GetValue(HasIconProperty);

    public bool IsLast
    {
        get => (bool)GetValue(IsLastProperty);
        set => SetValue(IsLastProperty, value);
    }

    public VStepDirection Direction
    {
        get => (VStepDirection)GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    public bool AlignCenter
    {
        get => (bool)GetValue(AlignCenterProperty);
        set => SetValue(AlignCenterProperty, value);
    }

    public bool Simple
    {
        get => (bool)GetValue(SimpleProperty);
        set => SetValue(SimpleProperty, value);
    }

    /// <summary>
    /// 绑定所属步骤条，供 Status 变化时回传刷新。
    /// </summary>
    internal void AttachOwner(VSteps owner) => _owner = owner;

    internal void DetachOwner() => _owner = null;

    internal void SetDisplayIndex(int index) => SetValue(DisplayIndexPropertyKey, index);

    internal void SetEffectiveStatus(VStepStatus status) => SetValue(EffectiveStatusPropertyKey, status);

    private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => d.SetValue(HasIconPropertyKey, e.NewValue is not null);

    private static void OnStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => (d as VStep)?._owner?.RefreshSteps();
}
