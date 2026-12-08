using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 步骤条。子项为 VStep，根据 Active 自动推导每一步的状态。
/// </summary>
public class VSteps : ItemsControl
{
    private readonly List<VStep> _ownedSteps = new();

    public static readonly DependencyProperty ActiveProperty = DependencyProperty.Register(
        nameof(Active), typeof(int), typeof(VSteps), new PropertyMetadata(0, OnStepLayoutChanged));

    public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
        nameof(Direction), typeof(VStepDirection), typeof(VSteps), new PropertyMetadata(VStepDirection.Horizontal, OnStepLayoutChanged));

    public static readonly DependencyProperty AlignCenterProperty = DependencyProperty.Register(
        nameof(AlignCenter), typeof(bool), typeof(VSteps), new PropertyMetadata(false, OnStepLayoutChanged));

    public static readonly DependencyProperty SimpleProperty = DependencyProperty.Register(
        nameof(Simple), typeof(bool), typeof(VSteps), new PropertyMetadata(false, OnStepLayoutChanged));

    public static readonly DependencyProperty ProcessStatusProperty = DependencyProperty.Register(
        nameof(ProcessStatus), typeof(VStepStatus), typeof(VSteps), new PropertyMetadata(VStepStatus.Process, OnStepLayoutChanged));

    public static readonly DependencyProperty FinishStatusProperty = DependencyProperty.Register(
        nameof(FinishStatus), typeof(VStepStatus), typeof(VSteps), new PropertyMetadata(VStepStatus.Finish, OnStepLayoutChanged));

    /// <summary>
    /// 每步的固定宽度（px）。0 表示按容器宽度自适应平分。
    /// </summary>
    public static readonly DependencyProperty SpaceProperty = DependencyProperty.Register(
        nameof(Space), typeof(double), typeof(VSteps), new PropertyMetadata(0d, OnStepLayoutChanged));

    static VSteps()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VSteps), new FrameworkPropertyMetadata(typeof(VSteps)));
    }

    public int Active
    {
        get => (int)GetValue(ActiveProperty);
        set => SetValue(ActiveProperty, value);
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

    public VStepStatus ProcessStatus
    {
        get => (VStepStatus)GetValue(ProcessStatusProperty);
        set => SetValue(ProcessStatusProperty, value);
    }

    public VStepStatus FinishStatus
    {
        get => (VStepStatus)GetValue(FinishStatusProperty);
        set => SetValue(FinishStatusProperty, value);
    }

    public double Space
    {
        get => (double)GetValue(SpaceProperty);
        set => SetValue(SpaceProperty, value);
    }

    protected override DependencyObject GetContainerForItemOverride() => new VStep();

    protected override bool IsItemItsOwnContainerOverride(object item) => item is VStep;

    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        RefreshSteps();
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        // 自适应模式下宽度依赖容器实际宽度，尺寸变化后重新分配
        if (sizeInfo.WidthChanged)
            RefreshSteps();
    }

    /// <summary>
    /// 重新计算每一步的序号、位置与状态。
    /// </summary>
    internal void RefreshSteps()
    {
        var steps = new List<VStep>();
        foreach (var item in Items)
        {
            if (item is VStep step)
                steps.Add(step);
        }

        // VStep 是自包含容器，移除时不会走 ClearContainerForItemOverride，需显式解绑
        foreach (var previous in _ownedSteps)
        {
            if (!steps.Contains(previous))
                previous.DetachOwner();
        }
        _ownedSteps.Clear();
        _ownedSteps.AddRange(steps);

        if (steps.Count == 0)
            return;

        var width = ResolveStepWidth(steps.Count);

        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            step.AttachOwner(this);
            step.SetDisplayIndex(i + 1);
            step.IsLast = i == steps.Count - 1;
            step.Direction = Simple ? VStepDirection.Horizontal : Direction;
            step.AlignCenter = AlignCenter;
            step.Simple = Simple;
            ApplyWidth(step, width);

            // 手动指定优先，否则：已完成 / 进行中 / 等待
            step.SetEffectiveStatus(step.Status ?? (i < Active
                ? FinishStatus
                : i == Active ? ProcessStatus : VStepStatus.Wait));
        }
    }

    private double ResolveStepWidth(int count)
    {
        // 竖式与简洁风格不定宽，交给布局自适应
        if (Simple || Direction == VStepDirection.Vertical)
            return double.NaN;

        if (Space > 0)
            return Space;

        var available = ActualWidth - Padding.Left - Padding.Right;
        return available > 0 ? available / count : double.NaN;
    }

    private static void ApplyWidth(VStep step, double width)
    {
        var current = step.Width;
        if (double.IsNaN(current) && double.IsNaN(width))
            return;

        if (!double.IsNaN(current) && !double.IsNaN(width) && Math.Abs(current - width) < 0.5)
            return;

        step.Width = width;
    }

    private static void OnStepLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => (d as VSteps)?.RefreshSteps();
}
