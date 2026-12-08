using System.Windows;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Views;

/// <summary>
/// 登录页。演示项目不校验账号，任意输入都能进。
/// </summary>
public partial class LoginWindow : Window
{
    public LoginWindow() => InitializeComponent();

    // CaptionHeight 为 0，拖动要自己实现
    private void Root_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            return;
        }

        if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
            DragMove();
    }

    private void RefreshCaptcha_Click(object sender, RoutedEventArgs e) => Captcha.Reset();

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        var name = UsernameInput.Text.Trim();
        if (name.Length == 0)
        {
            VMessage.Warning("请输入账号");
            return;
        }

        if (!Captcha.IsVerified)
        {
            VMessage.Warning("请先拖动滑块完成安全验证");
            return;
        }

        App.SignIn(new Session(name, "管理员"));
        new ShellWindow().Show();
        Close();
    }
}
