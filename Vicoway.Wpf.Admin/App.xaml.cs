using System.Windows;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Admin.Views;

namespace Vicoway.Wpf.Admin;

public partial class App : Application
{
    /// <summary>
    /// 轻量的全局会话：登录后才有用户，退出后清掉。
    /// </summary>
    public static Session? CurrentSession { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 自测：跳过登录直接进主界面，逐页截图后退出
        if (Environment.GetEnvironmentVariable("ADMIN_TEST") == "1")
        {
            SignIn(new Session("王小明", "管理员"));
            new ShellWindow().Show();

            // 登录页也截一张图：弹出来、渲染、关掉
            var login = new LoginWindow { WindowStartupLocation = WindowStartupLocation.Manual, Left = -4000 };
            login.Loaded += (_, _) =>
            {
                var width = (int)Math.Ceiling(login.ActualWidth);
                var height = (int)Math.Ceiling(login.ActualHeight);
                var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
                bitmap.Render(login);
                var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
                using var stream = System.IO.File.Create(System.IO.Path.Combine(AppContext.BaseDirectory, "admin-login.png"));
                encoder.Save(stream);
                login.Close();
            };
            login.Show();
            return;
        }

        new LoginWindow().Show();
    }

    public static void SignIn(Session session)
    {
        CurrentSession = session;
    }

    /// <summary>
    /// 退出登录：关掉主界面，回到登录页。
    /// </summary>
    public static void SignOut(Window shell)
    {
        CurrentSession = null;
        new LoginWindow().Show();
        shell.Close();
    }
}
