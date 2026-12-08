using System.Windows;
using System.Windows.Media;

namespace Vicoway.Wpf.Controls;

public static class ThemeColors
{
    private static readonly SolidColorBrush PrimaryFallback = Create("#409EFF");
    private static readonly SolidColorBrush PrimaryHoverFallback = Create("#66B1FF");
    private static readonly SolidColorBrush PrimaryPressedFallback = Create("#3A8EE6");
    private static readonly SolidColorBrush PrimaryLightFallback = Create("#ECF5FF");
    private static readonly SolidColorBrush SuccessFallback = Create("#67C23A");
    private static readonly SolidColorBrush SuccessHoverFallback = Create("#85CE61");
    private static readonly SolidColorBrush SuccessPressedFallback = Create("#5DAF2B");
    private static readonly SolidColorBrush SuccessLightFallback = Create("#F0F9EB");
    private static readonly SolidColorBrush WarningFallback = Create("#E6A23C");
    private static readonly SolidColorBrush WarningHoverFallback = Create("#EBB563");
    private static readonly SolidColorBrush WarningPressedFallback = Create("#CF9236");
    private static readonly SolidColorBrush WarningLightFallback = Create("#FDF6EC");
    private static readonly SolidColorBrush DangerFallback = Create("#F56C6C");
    private static readonly SolidColorBrush DangerHoverFallback = Create("#F78989");
    private static readonly SolidColorBrush DangerPressedFallback = Create("#DD6161");
    private static readonly SolidColorBrush DangerLightFallback = Create("#FEF0F0");
    private static readonly SolidColorBrush InfoFallback = Create("#909399");
    private static readonly SolidColorBrush InfoHoverFallback = Create("#A6A9AD");
    private static readonly SolidColorBrush InfoPressedFallback = Create("#82848A");
    private static readonly SolidColorBrush InfoLightFallback = Create("#F4F4F5");
    private static readonly SolidColorBrush TextFallback = Create("#303133");
    private static readonly SolidColorBrush RegularTextFallback = Create("#606266");
    private static readonly SolidColorBrush SecondaryTextFallback = Create("#909399");
    private static readonly SolidColorBrush PlaceholderFallback = Create("#A8ABB2");
    private static readonly SolidColorBrush BorderFallback = Create("#DCDFE6");
    private static readonly SolidColorBrush BorderLightFallback = Create("#E4E7ED");
    private static readonly SolidColorBrush BorderLighterFallback = Create("#EBEEF5");
    private static readonly SolidColorBrush FillFallback = Create("#F5F7FA");
    private static readonly SolidColorBrush FillLightFallback = Create("#FAFAFA");
    private static readonly SolidColorBrush WhiteFallback = Create("#FFFFFF");

    public static SolidColorBrush Primary => Resolve("VicowayPrimaryBrush", PrimaryFallback);
    public static SolidColorBrush PrimaryHover => Resolve("VicowayPrimaryHoverBrush", PrimaryHoverFallback);
    public static SolidColorBrush PrimaryPressed => Resolve("VicowayPrimaryPressedBrush", PrimaryPressedFallback);
    public static SolidColorBrush PrimaryLight => Resolve("VicowayPrimaryLightBrush", PrimaryLightFallback);
    public static SolidColorBrush Success => Resolve("VicowaySuccessBrush", SuccessFallback);
    public static SolidColorBrush SuccessHover => Resolve("VicowaySuccessHoverBrush", SuccessHoverFallback);
    public static SolidColorBrush SuccessPressed => Resolve("VicowaySuccessPressedBrush", SuccessPressedFallback);
    public static SolidColorBrush SuccessLight => Resolve("VicowaySuccessLightBrush", SuccessLightFallback);
    public static SolidColorBrush Warning => Resolve("VicowayWarningBrush", WarningFallback);
    public static SolidColorBrush WarningHover => Resolve("VicowayWarningHoverBrush", WarningHoverFallback);
    public static SolidColorBrush WarningPressed => Resolve("VicowayWarningPressedBrush", WarningPressedFallback);
    public static SolidColorBrush WarningLight => Resolve("VicowayWarningLightBrush", WarningLightFallback);
    public static SolidColorBrush Danger => Resolve("VicowayDangerBrush", DangerFallback);
    public static SolidColorBrush DangerHover => Resolve("VicowayDangerHoverBrush", DangerHoverFallback);
    public static SolidColorBrush DangerPressed => Resolve("VicowayDangerPressedBrush", DangerPressedFallback);
    public static SolidColorBrush DangerLight => Resolve("VicowayDangerLightBrush", DangerLightFallback);
    public static SolidColorBrush Info => Resolve("VicowayInfoBrush", InfoFallback);
    public static SolidColorBrush InfoHover => Resolve("VicowayInfoHoverBrush", InfoHoverFallback);
    public static SolidColorBrush InfoPressed => Resolve("VicowayInfoPressedBrush", InfoPressedFallback);
    public static SolidColorBrush InfoLight => Resolve("VicowayInfoLightBrush", InfoLightFallback);
    public static SolidColorBrush Text => Resolve("VicowayTextBrush", TextFallback);
    public static SolidColorBrush RegularText => Resolve("VicowayRegularTextBrush", RegularTextFallback);
    public static SolidColorBrush SecondaryText => Resolve("VicowaySecondaryTextBrush", SecondaryTextFallback);
    public static SolidColorBrush Placeholder => Resolve("VicowayPlaceholderBrush", PlaceholderFallback);
    public static SolidColorBrush Border => Resolve("VicowayBorderBrush", BorderFallback);
    public static SolidColorBrush BorderLight => Resolve("VicowayBorderLightBrush", BorderLightFallback);
    public static SolidColorBrush BorderLighter => Resolve("VicowayBorderLighterBrush", BorderLighterFallback);
    public static SolidColorBrush Fill => Resolve("VicowayFillBrush", FillFallback);
    public static SolidColorBrush FillLight => Resolve("VicowayFillLightBrush", FillLightFallback);
    public static SolidColorBrush Surface => Resolve("VicowaySurfaceBrush", WhiteFallback);
    public static SolidColorBrush OnPrimary => Resolve("VicowayOnPrimaryBrush", WhiteFallback);
    public static SolidColorBrush White => OnPrimary;

    private static SolidColorBrush Resolve(string key, SolidColorBrush fallback)
        => Application.Current?.TryFindResource(key) as SolidColorBrush ?? fallback;

    private static SolidColorBrush Create(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }
}

public static class ElementFonts
{
    public static FontFamily Family { get; } = new("Microsoft YaHei UI, 微软雅黑");
}
