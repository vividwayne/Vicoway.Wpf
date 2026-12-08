using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Demo.Samples;

/// <summary>
/// 无边框窗口 + 自定义标题栏（最小化 / 最大化·还原 / 关闭）。
/// 依赖 WindowChrome，最大化时不会盖住任务栏。
/// </summary>
public partial class CustomChromeWindow : Window
{
    private const string MaximizeIcon = "M 0.5,0.5 L 8.5,0.5 L 8.5,8.5 L 0.5,8.5 Z";
    private const string RestoreIcon = "M 2,0.5 L 8.5,0.5 L 8.5,7 M 0.5,2 L 7,2 L 7,8.5 L 0.5,8.5 Z";

    public CustomChromeWindow()
    {
        InitializeComponent();

        // 最大化 / 还原时切换图标
        StateChanged += (_, _) => UpdateMaximizeIcon();
    }

    /// <summary>
    /// 标题栏空白处：按住拖动窗口，双击切换最大化。
    /// </summary>
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            ToggleMaximize();
            return;
        }

        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e)
        => ToggleMaximize();

    private void Close_Click(object sender, RoutedEventArgs e)
        => Close();

    private void ToggleMaximize()
        => WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;

    private void UpdateMaximizeIcon()
    {
        if (MaxIcon is null)
            return;

        MaxIcon.Data = Geometry.Parse(WindowState == WindowState.Maximized ? RestoreIcon : MaximizeIcon);
        MaxButton.ToolTip = WindowState == WindowState.Maximized ? "还原" : "最大化";
    }

    /// <summary>
    /// 无边框窗口里同样可以弹 VDialog，只要窗口根元素是 Panel。
    /// </summary>
    private void OpenDialog_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new VDialog
        {
            Title = "来自无边框窗口",
            Content = new TextBlock
            {
                Text = "对话框叠在内容区（PART_DialogHost）上，弹在自定义标题栏下面。",
                TextWrapping = TextWrapping.Wrap
            }
        };

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        var confirm = new VButton { Content = "知道了", Type = VButtonType.Primary };
        confirm.Click += (_, _) => dialog.Close("ok");
        footer.Children.Add(confirm);

        dialog.Footer = footer;
        dialog.Show();
    }
}
