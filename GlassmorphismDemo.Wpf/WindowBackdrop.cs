using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace GlassmorphismDemo.Wpf;

/// <summary>
/// 当前窗口使用的背景材质。
/// </summary>
public enum BackdropMode
{
    None,
    Acrylic,
    Mica
}

/// <summary>
/// WPF 窗口系统级磨砂封装。
/// Windows 11 使用 DWM 的 Acrylic/Mica，Windows 10 回退到 AccentPolicy 亚克力。
/// </summary>
public static class WindowBackdrop
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwaSystemBackdropType = 38;

    private const int DwmbtNone = 1;
    private const int DwmbtMica = 2;
    private const int DwmbtAcrylic = 3;
    private const int DwmcptRound = 2;

    public static bool Apply(Window window, BackdropMode mode, bool darkMode)
    {
        IntPtr hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero)
        {
            return false;
        }

        SetDarkMode(hwnd, darkMode);
        SetRoundedCorners(hwnd);

        // 亚克力优先走 AccentPolicy：WPF 的透明窗口只有这条路径能稳定铺满整个客户区。
        if (mode == BackdropMode.Acrylic &&
            SetWindows10Accent(hwnd, darkMode, enabled: true))
        {
            return true;
        }

        ExtendFrameIntoClientArea(hwnd);

        // Windows 11 22H2 及以上由 DWM 直接提供系统级云母；无效果也走这里关闭背景。
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            int backdrop = mode switch
            {
                BackdropMode.Mica => DwmbtMica,
                BackdropMode.Acrylic => DwmbtAcrylic,
                _ => DwmbtNone
            };

            int result = DwmSetWindowAttribute(
                hwnd,
                DwmwaSystemBackdropType,
                ref backdrop,
                sizeof(int));

            return result >= 0;
        }

        // Windows 10 没有 Mica，选择 Mica 时也回退到亚克力，保证 Demo 可见。
        if (mode == BackdropMode.None)
        {
            return SetWindows10Accent(hwnd, darkMode, enabled: false);
        }

        return SetWindows10Accent(hwnd, darkMode, enabled: true);
    }

    public static string GetSystemSupportText()
    {
        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            return "Windows 11：DWM 系统级 Acrylic / Mica";
        }

        return "Windows 10：AccentPolicy 亚克力回退";
    }

    private static void SetDarkMode(IntPtr hwnd, bool darkMode)
    {
        int value = darkMode ? 1 : 0;
        DwmSetWindowAttribute(
            hwnd,
            DwmwaUseImmersiveDarkMode,
            ref value,
            sizeof(int));
    }

    private static void SetRoundedCorners(IntPtr hwnd)
    {
        int preference = DwmcptRound;
        DwmSetWindowAttribute(
            hwnd,
            DwmwaWindowCornerPreference,
            ref preference,
            sizeof(int));
    }

    private static void ExtendFrameIntoClientArea(IntPtr hwnd)
    {
        // -1 表示把整个客户区扩展成玻璃区域；否则 DWM 背景只存在于系统边框。
        var margins = new Margins
        {
            Left = -1,
            Right = -1,
            Top = -1,
            Bottom = -1
        };

        DwmExtendFrameIntoClientArea(hwnd, ref margins);
    }

    private static bool SetWindows10Accent(IntPtr hwnd, bool darkMode, bool enabled)
    {
        // AABBGGRR：深色用低饱和蓝黑 tint，保持壁纸能透出来。
        uint gradientColor = enabled
            ? darkMode ? 0x99201410u : 0x99F5F7FFu
            : 0x00000000u;

        var accent = new AccentPolicy
        {
            AccentState = enabled
                ? AccentState.AccentEnableAcrylicBlurBehind
                : AccentState.AccentDisabled,
            AccentFlags = 0x20,
            GradientColor = gradientColor,
            AnimationId = 0
        };

        int size = Marshal.SizeOf<AccentPolicy>();
        IntPtr dataPointer = Marshal.AllocHGlobal(size);

        try
        {
            Marshal.StructureToPtr(accent, dataPointer, false);

            var data = new WindowCompositionAttributeData
            {
                Attribute = WindowCompositionAttribute.WcaAccentPolicy,
                Data = dataPointer,
                SizeOfData = size
            };

            return SetWindowCompositionAttribute(hwnd, ref data) != 0;
        }
        finally
        {
            Marshal.FreeHGlobal(dataPointer);
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref Margins margins);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attribute,
        ref int value,
        int valueSize);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attribute,
        ref bool value,
        int valueSize);

    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(
        IntPtr hwnd,
        ref WindowCompositionAttributeData data);

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public AccentState AccentState;
        public uint AccentFlags;
        public uint GradientColor;
        public uint AnimationId;
    }

    private enum AccentState
    {
        AccentDisabled = 0,
        AccentEnableGradient = 1,
        AccentEnableTransparentGradient = 2,
        AccentEnableBlurBehind = 3,
        AccentEnableAcrylicBlurBehind = 4,
        AccentEnableHostBackdrop = 5
    }

    private enum WindowCompositionAttribute
    {
        WcaAccentPolicy = 19
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public WindowCompositionAttribute Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }
}
