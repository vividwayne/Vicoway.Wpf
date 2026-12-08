namespace Vicoway.Wpf.Enums;

public enum VButtonType
{
    Default,
    Primary,
    Success,
    Warning,
    Danger,
    Info,
    Text,
    Link
}

public enum VLinkColor
{
    Primary,
    Success,
    Warning,
    Danger,
    Info
}

public enum VSize
{
    Small,
    Default,
    Large
}

public enum VTagType
{
    Primary,
    Success,
    Warning,
    Danger,
    Info
}

public enum VRateIconKind
{
    Star,
    Sad,
    Neutral,
    Happy
}

public enum VBadgeType
{
    Primary,
    Success,
    Warning,
    Danger,
    Info
}

public enum VAvatarShape
{
    Circle,
    Square
}

/// <summary>
/// 卡片阴影的显示时机，对应 Element 的 shadow：always / hover / never。
/// </summary>
public enum VCardShadow
{
    Always,
    Hover,
    Never
}

/// <summary>
/// 步骤状态，对应 Element 的 wait / process / finish / error / success。
/// </summary>
public enum VStepStatus
{
    Wait,
    Process,
    Finish,
    Success,
    Error
}

/// <summary>
/// 步骤条方向。
/// </summary>
public enum VStepDirection
{
    Horizontal,
    Vertical
}

/// <summary>
/// 走马灯指示器的触发方式。
/// </summary>
public enum VCarouselTrigger
{
    Hover,
    Click
}

/// <summary>
/// 走马灯指示器的位置。
/// </summary>
public enum VCarouselIndicatorPosition
{
    Inside,
    Outside,
    None
}

/// <summary>
/// 走马灯切换箭头的显示时机。
/// </summary>
public enum VCarouselArrow
{
    Hover,
    Always,
    Never
}

/// <summary>
/// 走马灯类型。
/// </summary>
public enum VCarouselType
{
    Default,
    Card
}

/// <summary>
/// 走马灯切换方向。
/// </summary>
public enum VCarouselDirection
{
    Horizontal,
    Vertical
}

/// <summary>
/// 分割线方向。
/// </summary>
public enum VDividerDirection
{
    Horizontal,
    Vertical
}

/// <summary>
/// 分割线文案的位置。
/// </summary>
public enum VDividerContentPosition
{
    Left,
    Center,
    Right
}

/// <summary>
/// 消息 / 通知的主题类型。
/// </summary>
public enum VToastType
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// 通知的弹出位置。
/// </summary>
public enum VNotificationPosition
{
    TopRight,
    TopLeft,
    BottomRight,
    BottomLeft
}

/// <summary>
/// 浮层相对目标元素的方位：四个方向 + 起始 / 居中 / 末尾对齐。
/// </summary>
public enum VPopupPlacement
{
    Top,
    TopStart,
    TopEnd,
    Bottom,
    BottomStart,
    BottomEnd,
    Left,
    LeftStart,
    LeftEnd,
    Right,
    RightStart,
    RightEnd
}

/// <summary>
/// 浮层的触发方式。
/// </summary>
public enum VPopupTrigger
{
    Hover,
    Click,
    Focus,
    Manual
}

/// <summary>
/// 浮层配色。
/// </summary>
public enum VPopupEffect
{
    Dark,
    Light
}
