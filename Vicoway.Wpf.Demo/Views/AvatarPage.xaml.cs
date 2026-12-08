using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Vicoway.Wpf.Demo.Views;

public partial class AvatarPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基本用法"] = @"<!-- 图片 -->
<co:VAvatar Source=""/Assets/avatar.png"" />

<!-- 图标 -->
<co:VAvatar>
    <co:VAvatar.Icon>
        <Path Data=""M 12,10 A 4,4 0 1 1 12,2 A 4,4 0 1 1 12,10 Z
                        M 4,20 C 4,15.6 8,13 12,13 C 16,13 20,15.6 20,20 Z""
              Fill=""White"" Width=""24"" Height=""24"" Stretch=""Uniform"" />
    </co:VAvatar.Icon>
</co:VAvatar>

<!-- 文字 -->
<co:VAvatar Content=""USER"" />",
        ["形状"] = @"<co:VAvatar Source=""...""></co:VAvatar>          <!-- 圆形（默认） -->
<co:VAvatar Shape=""Square"" Source=""..."" /> <!-- 方形 -->",
        ["尺寸"] = @"<co:VAvatar Size=""Large"" Source=""..."" /> <!-- 50px -->
<co:VAvatar Source=""..."" />                <!-- 40px（默认） -->
<co:VAvatar Size=""Small"" Source=""..."" /> <!-- 24px -->",
        ["加载失败"] = @"<co:VAvatar x:Name=""ErrorAvatar"" Content=""U""
           ImageFailed=""ErrorAvatar_ImageFailed"" />

// 指向一个无法访问的图片地址，加载失败后触发回退
ErrorAvatar.Source = new BitmapImage(new Uri(""http://127.0.0.1:1/avatar.png""));

<!-- 图片加载失败时自动回退到 Icon 或 Content，并触发 ImageFailed -->"
    };

    public AvatarPage()
    {
        InitializeComponent();

        // 远程图片异步加载失败，用于演示失败后的回退
        ErrorAvatar.Source = new BitmapImage(new Uri("http://127.0.0.1:1/avatar.png"));
    }

    private void ErrorAvatar_ImageFailed(object sender, EventArgs e)
    {
        if (FindName("ErrorText") is TextBlock text)
            text.Text = "图片加载失败，已回退到文字";
    }
}
