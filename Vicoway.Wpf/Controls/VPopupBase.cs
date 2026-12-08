using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 锚定浮层基类。Tooltip / Popover / Popconfirm 都继承它，共用 12 种定位、箭头与触发方式。
/// Content 放的是触发元素（被包裹的那个控件）。
/// </summary>
public class VPopupBase : ContentControl
{
    private const double ArrowSize = 6;
    private const double RestSpace = 6;

    public static readonly DependencyProperty PlacementProperty = DependencyProperty.Register(
        nameof(Placement), typeof(VPopupPlacement), typeof(VPopupBase),
        new PropertyMetadata(VPopupPlacement.Bottom, OnPlacementChanged));

    public static readonly DependencyProperty TriggerProperty = DependencyProperty.Register(
        nameof(Trigger), typeof(VPopupTrigger), typeof(VPopupBase),
        new PropertyMetadata(VPopupTrigger.Hover));

    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen), typeof(bool), typeof(VPopupBase),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOpenChanged));

    public static readonly DependencyProperty ShowArrowProperty = DependencyProperty.Register(
        nameof(ShowArrow), typeof(bool), typeof(VPopupBase), new PropertyMetadata(true));

    public static readonly DependencyProperty PopupEffectProperty = DependencyProperty.Register(
        nameof(PopupEffect), typeof(VPopupEffect), typeof(VPopupBase), new PropertyMetadata(VPopupEffect.Dark));

    public static readonly DependencyProperty OffsetProperty = DependencyProperty.Register(
        nameof(Offset), typeof(double), typeof(VPopupBase), new PropertyMetadata(0d));

    public static readonly DependencyProperty OpenDelayProperty = DependencyProperty.Register(
        nameof(OpenDelay), typeof(int), typeof(VPopupBase), new PropertyMetadata(0));

    public static readonly DependencyProperty CloseDelayProperty = DependencyProperty.Register(
        nameof(CloseDelay), typeof(int), typeof(VPopupBase), new PropertyMetadata(120));

    public static readonly DependencyProperty PopupContentProperty = DependencyProperty.Register(
        nameof(PopupContent), typeof(object), typeof(VPopupBase), new PropertyMetadata(null));

    private Popup? _popup;
    private UIElement? _wheelChild;
    private Path? _arrow;
    private DispatcherTimer? _openTimer;
    private DispatcherTimer? _closeTimer;
    private int _lastCloseTick;
    private bool _closingByCode;
    private bool _suppressNextClick;

    static VPopupBase()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VPopupBase),
            new FrameworkPropertyMetadata(typeof(VPopupBase)));
    }

    public VPopupBase()
    {
        MouseEnter += OnTargetMouseEnter;
        MouseLeave += OnTargetMouseLeave;

        // 必须用隧道事件 PreviewMouseUp：内部的 Button 会把 MouseLeftButtonUp 标记为已处理，
        // 冒泡到不了这里；而 PreviewMouseLeftButtonUp 本身是直接事件，也不会向上路由
        PreviewMouseUp += OnTargetClick;
        IsKeyboardFocusWithinChanged += OnFocusChanged;

        // 控件被移出视觉树时，把可能还挂着的延时定时器停掉，否则它们会继续持有本控件
        Unloaded += (_, _) =>
        {
            _openTimer?.Stop();
            _closeTimer?.Stop();
        };
    }

    public VPopupPlacement Placement
    {
        get => (VPopupPlacement)GetValue(PlacementProperty);
        set => SetValue(PlacementProperty, value);
    }

    public VPopupTrigger Trigger
    {
        get => (VPopupTrigger)GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    /// <summary>
    /// 浮层是否显示。
    /// </summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public bool ShowArrow
    {
        get => (bool)GetValue(ShowArrowProperty);
        set => SetValue(ShowArrowProperty, value);
    }

    /// <summary>
    /// 深色 / 浅色主题。
    /// </summary>
    public VPopupEffect PopupEffect
    {
        get => (VPopupEffect)GetValue(PopupEffectProperty);
        set => SetValue(PopupEffectProperty, value);
    }

    /// <summary>
    /// 与目标元素的额外间距。
    /// </summary>
    public double Offset
    {
        get => (double)GetValue(OffsetProperty);
        set => SetValue(OffsetProperty, value);
    }

    public int OpenDelay
    {
        get => (int)GetValue(OpenDelayProperty);
        set => SetValue(OpenDelayProperty, value);
    }

    public int CloseDelay
    {
        get => (int)GetValue(CloseDelayProperty);
        set => SetValue(CloseDelayProperty, value);
    }

    /// <summary>
    /// 浮层里的内容，由子类构建。
    /// </summary>
    public object? PopupContent
    {
        get => GetValue(PopupContentProperty);
        set => SetValue(PopupContentProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_popup is not null)
            _popup.Closed -= OnPopupClosed;
        PopupWheelHelper.Detach(_wheelChild);
        _wheelChild = null;

        _popup = GetTemplateChild("PART_Popup") as Popup;
        _arrow = GetTemplateChild("PART_Arrow") as Path;

        if (_popup is not null)
        {
            _popup.PlacementTarget = this;
            _popup.Placement = PlacementMode.Custom;
            _popup.CustomPopupPlacementCallback = PlacePopup;
            _popup.Closed += OnPopupClosed;
            _wheelChild = _popup.Child;
            PopupWheelHelper.Attach(_wheelChild);
        }

        ApplyPlacement();
    }

    /// <summary>
    /// 打开浮层。子类可重写以构建内容。
    /// </summary>
    public virtual void Open()
    {
        if (_popup is null)
            return;

        PopupContent = BuildPopupContent();
        _popup.StaysOpen = Trigger != VPopupTrigger.Click;
        SetCurrentValue(IsOpenProperty, true);
    }

    public virtual void Close()
    {
        // 代码主动关闭不算"点外面"，不能触发重开保护
        _closingByCode = true;
        SetCurrentValue(IsOpenProperty, false);
        _closingByCode = false;
    }

    /// <summary>
    /// 构建浮层内容，子类重写。
    /// </summary>
    protected virtual object? BuildPopupContent() => PopupContent;

    private void OnTargetMouseEnter(object sender, MouseEventArgs e)
    {
        if (Trigger != VPopupTrigger.Hover)
            return;

        CancelClose();
        if (OpenDelay > 0)
        {
            _openTimer?.Stop();
            _openTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(OpenDelay) };
            _openTimer.Tick += (_, _) =>
            {
                _openTimer?.Stop();
                Open();
            };
            _openTimer.Start();
        }
        else
        {
            Open();
        }
    }

    private void OnTargetMouseLeave(object sender, MouseEventArgs e)
    {
        if (Trigger != VPopupTrigger.Hover)
            return;

        _openTimer?.Stop();
        CloseAfterDelay();
    }

    /// <summary>
    /// 点了目标本身时：StaysOpen=false 会先在鼠标按下阶段把浮层关掉，
    /// 紧接着的抬起事件不该再把它打开，否则表现为"点不关"。
    /// </summary>
    private void OnTargetClick(object sender, MouseButtonEventArgs e)
    {
        if (Trigger != VPopupTrigger.Click || e.ChangedButton != MouseButton.Left)
            return;

        var justClosedByOutsideClick = _suppressNextClick && Environment.TickCount - _lastCloseTick < 300;
        _suppressNextClick = false;

        if (justClosedByOutsideClick)
            return;

        if (IsOpen)
            Close();
        else
            Open();
    }

    private void OnFocusChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (Trigger != VPopupTrigger.Focus)
            return;

        if ((bool)e.NewValue)
            Open();
        else
            Close();
    }

    private void CloseAfterDelay()
    {
        if (CloseDelay <= 0)
        {
            Close();
            return;
        }

        _closeTimer?.Stop();
        _closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(CloseDelay) };
        _closeTimer.Tick += (_, _) =>
        {
            _closeTimer?.Stop();
            Close();
        };
        _closeTimer.Start();
    }

    private void CancelClose() => _closeTimer?.Stop();

    private void OnPopupClosed(object? sender, EventArgs e)
    {
        // Popup 带淡出动画，Closed 是异步到达的：
        // 如果这期间已经被重新打开（Popup 仍处于打开状态），这条就是上一次关闭的迟到事件，忽略
        if (_popup is { IsOpen: true })
            return;

        // 同理，_closingByCode 此时早已复位，只能靠"鼠标是否按着"判断是不是点击外部触发的关闭
        if (!_closingByCode && Mouse.LeftButton == MouseButtonState.Pressed)
        {
            _suppressNextClick = true;
            _lastCloseTick = Environment.TickCount;
        }

        if (IsOpen)
            SetCurrentValue(IsOpenProperty, false);
    }

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is VPopupBase popup && !(bool)e.NewValue)
            popup.CancelClose();
    }

    private static void OnPlacementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => (d as VPopupBase)?.ApplyPlacement();

    /// <summary>
    /// 按方位设置箭头指向，并刷新定位。
    /// </summary>
    private void ApplyPlacement()
    {
        if (_arrow is null || _popup is null)
            return;

        SetArrowDirection(Placement);

        // 定位变了要重新算一次
        if (_popup.IsOpen)
        {
            _popup.HorizontalOffset += 0.1;
            _popup.HorizontalOffset -= 0.1;
        }
    }

    /// <summary>
    /// 按方位设置箭头指向（气泡被翻到对侧时也要跟着翻）。
    /// </summary>
    private void SetArrowDirection(VPopupPlacement placement)
    {
        if (_arrow is null)
            return;

        (_arrow.Data, _arrow.HorizontalAlignment, _arrow.VerticalAlignment) = placement switch
        {
            VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd =>
                (Geometry.Parse("M 0,0 L 6,6 L 12,0"), HorizontalAlignment.Left, VerticalAlignment.Bottom),
            VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd =>
                (Geometry.Parse("M 0,6 L 6,0 L 12,6"), HorizontalAlignment.Left, VerticalAlignment.Top),
            VPopupPlacement.Left or VPopupPlacement.LeftStart or VPopupPlacement.LeftEnd =>
                (Geometry.Parse("M 0,0 L 6,6 L 0,12"), HorizontalAlignment.Right, VerticalAlignment.Top),
            _ => (Geometry.Parse("M 6,0 L 0,6 L 6,12"), HorizontalAlignment.Left, VerticalAlignment.Top)
        };
    }

    /// <summary>
    /// 自定义定位：先按方位算出气泡左上角，再按目标中心校准箭头位置。
    /// </summary>
    private CustomPopupPlacement[] PlacePopup(Size popupSize, Size targetSize, Point offset)
    {
        var bounds = GetAllowedBounds();
        var targetOrigin = PointToScreen(new Point(0, 0));

        // 先按声明的方位算；放不下就翻到对侧（和 popper.js 的行为一致）
        var effective = Placement;
        var (x, y) = ComputePosition(effective, popupSize, targetSize);

        if (!FitsIn(targetOrigin, x, y, popupSize, bounds))
        {
            var mirrored = Mirror(effective);
            var (mirroredX, mirroredY) = ComputePosition(mirrored, popupSize, targetSize);

            if (FitsIn(targetOrigin, mirroredX, mirroredY, popupSize, bounds))
            {
                effective = mirrored;
                x = mirroredX;
                y = mirroredY;
            }
        }

        SetArrowDirection(effective);

        // 两侧都放不下时才做钳制：保证至少完整可见
        var screenX = targetOrigin.X + x;
        var screenY = targetOrigin.Y + y;

        screenX = Math.Max(bounds.Left + 4, Math.Min(screenX, bounds.Right - popupSize.Width - 4));
        screenY = Math.Max(bounds.Top + 4, Math.Min(screenY, bounds.Bottom - popupSize.Height - 4));

        x = screenX - targetOrigin.X;
        y = screenY - targetOrigin.Y;

        UpdateArrowPosition(popupSize, targetSize, x, y, effective);
        return new[] { new CustomPopupPlacement(new Point(x, y), PopupPrimaryAxis.None) };
    }

    /// <summary>
    /// 按方位算出气泡左上角（相对目标元素）。
    /// </summary>
    private (double X, double Y) ComputePosition(VPopupPlacement placement, Size popupSize, Size targetSize)
    {
        var gap = RestSpace + Offset;
        var horizontalSide = IsHorizontalSide(placement);

        var (x, y) = placement switch
        {
            VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd =>
                (0d, -(popupSize.Height + gap)),

            VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd =>
                (0d, targetSize.Height + gap),

            VPopupPlacement.Left or VPopupPlacement.LeftStart or VPopupPlacement.LeftEnd =>
                (-(popupSize.Width + gap), 0d),

            _ => (targetSize.Width + gap, 0d)
        };

        // 沿目标那一条边的对齐方向不同：上下方位调横向，左右方位调纵向
        if (horizontalSide)
        {
            x += placement switch
            {
                VPopupPlacement.TopStart or VPopupPlacement.BottomStart => 0d,
                VPopupPlacement.TopEnd or VPopupPlacement.BottomEnd => targetSize.Width - popupSize.Width,
                _ => (targetSize.Width - popupSize.Width) / 2
            };
        }
        else
        {
            y += placement switch
            {
                VPopupPlacement.LeftStart or VPopupPlacement.RightStart => 0d,
                VPopupPlacement.LeftEnd or VPopupPlacement.RightEnd => targetSize.Height - popupSize.Height,
                _ => (targetSize.Height - popupSize.Height) / 2
            };
        }

        return (x, y);
    }

    private static bool FitsIn(Point targetOrigin, double x, double y, Size popupSize, Rect bounds)
    {
        var left = targetOrigin.X + x;
        var top = targetOrigin.Y + y;

        return left >= bounds.Left &&
               top >= bounds.Top &&
               left + popupSize.Width <= bounds.Right &&
               top + popupSize.Height <= bounds.Bottom;
    }

    private static VPopupPlacement Mirror(VPopupPlacement placement) => placement switch
    {
        VPopupPlacement.Top => VPopupPlacement.Bottom,
        VPopupPlacement.TopStart => VPopupPlacement.BottomStart,
        VPopupPlacement.TopEnd => VPopupPlacement.BottomEnd,
        VPopupPlacement.Bottom => VPopupPlacement.Top,
        VPopupPlacement.BottomStart => VPopupPlacement.TopStart,
        VPopupPlacement.BottomEnd => VPopupPlacement.TopEnd,
        VPopupPlacement.Left => VPopupPlacement.Right,
        VPopupPlacement.LeftStart => VPopupPlacement.RightStart,
        VPopupPlacement.LeftEnd => VPopupPlacement.RightEnd,
        VPopupPlacement.Right => VPopupPlacement.Left,
        VPopupPlacement.RightStart => VPopupPlacement.LeftStart,
        _ => VPopupPlacement.LeftEnd
    };

    private static bool IsHorizontalSide(VPopupPlacement placement) =>
        placement is VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd
            or VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd;

    /// <summary>
    /// 气泡允许出现的范围：宿主窗口客户区（屏幕像素），拿不到时退回屏幕工作区。
    /// </summary>
    private Rect GetAllowedBounds()
    {
        var owner = Window.GetWindow(this);
        if (owner is not null && owner.IsVisible && owner.ActualWidth > 0)
        {
            var topLeft = owner.PointToScreen(new Point(0, 0));
            var bottomRight = owner.PointToScreen(new Point(owner.ActualWidth, owner.ActualHeight));
            return new Rect(topLeft, bottomRight);
        }

        var matrix = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformToDevice
                     ?? Matrix.Identity;
        var workArea = SystemParameters.WorkArea;
        return new Rect(matrix.Transform(workArea.TopLeft), matrix.Transform(workArea.BottomRight));
    }

    /// <summary>
    /// 上下方向的浮层，箭头横向对准目标中心；左右方向的浮层，箭头纵向对准目标中心。
    /// 必须用 RenderTransform 而不是 Margin：Margin 会参与布局，箭头右移会撑大容器，
    /// 容器变大又让箭头更靠右，形成正反馈（表现为气泡被拉到屏宽）。
    /// </summary>
    private void UpdateArrowPosition(Size popupSize, Size targetSize, double x, double y, VPopupPlacement placement)
    {
        if (_arrow is null || !ShowArrow)
            return;

        if (_arrow.RenderTransform is not TranslateTransform translate)
        {
            translate = new TranslateTransform();
            _arrow.RenderTransform = translate;
        }

        if (IsHorizontalSide(placement))
        {
            var center = targetSize.Width / 2 - x - ArrowSize;
            var max = Math.Max(4, popupSize.Width - ArrowSize * 2 - 4);
            translate.X = Math.Max(4, Math.Min(center, max));
            translate.Y = 0;
        }
        else
        {
            var center = targetSize.Height / 2 - y - ArrowSize;
            var max = Math.Max(4, popupSize.Height - ArrowSize * 2 - 4);
            translate.X = 0;
            translate.Y = Math.Max(4, Math.Min(center, max));
        }
    }
}
