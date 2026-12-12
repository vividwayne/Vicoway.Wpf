using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GlassmorphismDemo.Wpf;

/// <summary>
/// 读取当前桌面壁纸，生成一张带高斯模糊和白色薄雾的 ImageBrush。
/// 这样即使系统 DWM 材质没有铺满客户区，窗口也能稳定呈现磨砂透明效果。
/// </summary>
public static class DesktopBackdrop
{
    private const uint SpiGetDesktopWallpaper = 0x0073;

    public static Brush CreateBlurredWallpaperBrush(
        double width,
        double height,
        Color tint,
        double blurRadius = 44)
    {
        if (width < 2 || height < 2)
        {
            return CreateFallbackBrush();
        }

        string wallpaperPath = GetWallpaperPath();
        if (string.IsNullOrWhiteSpace(wallpaperPath) || !File.Exists(wallpaperPath))
        {
            return CreateFallbackBrush();
        }

        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.UriSource = new Uri(wallpaperPath, UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();

            var image = new Image
            {
                Source = bitmap,
                Stretch = Stretch.UniformToFill,
                Width = width,
                Height = height,
                Effect = new System.Windows.Media.Effects.BlurEffect
                {
                    Radius = blurRadius,
                    KernelType = System.Windows.Media.Effects.KernelType.Gaussian
                }
            };

            var tintLayer = new Rectangle
            {
                Width = width,
                Height = height,
                Fill = new SolidColorBrush(tint)
            };

            var visual = new Grid
            {
                Width = width,
                Height = height,
                ClipToBounds = true
            };
            visual.Children.Add(image);
            visual.Children.Add(tintLayer);
            visual.Measure(new Size(width, height));
            visual.Arrange(new Rect(0, 0, width, height));
            visual.UpdateLayout();

            var target = new RenderTargetBitmap(
                (int)Math.Ceiling(width),
                (int)Math.Ceiling(height),
                96,
                96,
                PixelFormats.Pbgra32);
            target.Render(visual);
            target.Freeze();

            var brush = new ImageBrush(target)
            {
                Stretch = Stretch.Fill,
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top
            };
            brush.Freeze();
            return brush;
        }
        catch
        {
            return CreateFallbackBrush();
        }
    }

    private static Brush CreateFallbackBrush()
    {
        var brush = new LinearGradientBrush(
            Color.FromRgb(245, 248, 255),
            Color.FromRgb(218, 228, 245),
            new Point(0, 0),
            new Point(1, 1));
        brush.Freeze();
        return brush;
    }

    private static string GetWallpaperPath()
    {
        var buffer = new StringBuilder(1024);
        bool success = SystemParametersInfo(
            SpiGetDesktopWallpaper,
            (uint)buffer.Capacity,
            buffer,
            0);

        return success ? buffer.ToString() : string.Empty;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(
        uint uiAction,
        uint uiParam,
        StringBuilder pvParam,
        uint fWinIni);
}
