using System.Windows;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Demo.Samples;

namespace Vicoway.Wpf.Demo.Views;

public partial class ChromePage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["示例窗口"] = @"// 打开示例窗口（放在 Samples/CustomChromeWindow.xaml）
var window = new CustomChromeWindow
{
    Owner = Window.GetWindow(this)
};
window.Show();

// 窗口本身：把内容区包一层 Panel 并命名为 PART_DialogHost，
// VDialog 就叠在它上面、弹在自定义标题栏下面；
// 没有这个名字时退回到窗口根元素（必须是 Panel）
<Window WindowStyle=""None"" ResizeMode=""CanResize""
        WindowStartupLocation=""CenterOwner"">
    <Grid>
        <Border ...>   <!-- 标题栏 + 内容 -->
        </Border>
    </Grid>
</Window>",
        ["标题栏切换"] = @"// VWindow 自带开关：true = 用系统标题栏（自绘的隐藏），false = 自绘。
// 窗口显示之后也能切换，主窗口立刻变样
var window = Window.GetWindow(this) as VWindow;
if (window is not null)
    window.UseSystemCaption = useSystemCaption;

// 也可以直接写在 XAML 里
<co:VWindow UseSystemCaption=""True"" ... />",
        ["WindowChrome 配置"] = @"<Window WindowStyle=""None"" ResizeMode=""CanResize"">

    <!-- CaptionHeight=0：整个窗口都不算系统标题栏，拖动/双击自己实现
         ResizeBorderThickness：保留边缘拖拽缩放
         UseAeroCaptionButtons=False：关掉系统自带的按钮区域 -->
    <WindowChrome.WindowChrome>
        <WindowChrome CaptionHeight=""0""
                      ResizeBorderThickness=""6""
                      GlassFrameThickness=""0""
                      CornerRadius=""0""
                      UseAeroCaptionButtons=""False"" />
    </WindowChrome.WindowChrome>

</Window>

// 为什么不用裸 WindowStyle=""None""：
// 裸 None 在最大化时会盖住任务栏，要自己处理 WM_GETMINMAXINFO；
// WindowChrome 已经处理好了工作区边界。",
        ["标题栏按钮"] = @"<!-- 三个按钮：最小化 / 最大化·还原 / 关闭 -->
<StackPanel Orientation=""Horizontal"" HorizontalAlignment=""Right"">
    <Button x:Name=""MinButton"" Style=""{StaticResource ChromeButton}"" Click=""Minimize_Click"" ToolTip=""最小化"">
        <Path Data=""M 0,1 L 10,1"" Width=""10"" Height=""2"" Stretch=""None"" StrokeThickness=""1""
              Stroke=""{Binding Foreground, RelativeSource={RelativeSource AncestorType=Button}}"" />
    </Button>

    <Button x:Name=""MaxButton"" Style=""{StaticResource ChromeButton}"" Click=""Maximize_Click"" ToolTip=""最大化 / 还原"">
        <Path x:Name=""MaxIcon"" Data=""M 0.5,0.5 L 8.5,0.5 L 8.5,8.5 L 0.5,8.5 Z""
              Width=""9"" Height=""9"" Stretch=""None"" StrokeThickness=""1""
              Stroke=""{Binding Foreground, RelativeSource={RelativeSource AncestorType=Button}}"" />
    </Button>

    <Button x:Name=""CloseButton"" Style=""{StaticResource ChromeCloseButton}"" Click=""Close_Click"" ToolTip=""关闭"">
        <Path Data=""M 1,1 L 9,9 M 9,1 L 1,9"" Width=""10"" Height=""10"" Stretch=""None"" StrokeThickness=""1.2""
              Stroke=""{Binding Foreground, RelativeSource={RelativeSource AncestorType=Button}}"" />
    </Button>
</StackPanel>

// 样式里必须加这一句，否则 chrome 区域的按钮点不到
<Setter Property=""WindowChrome.IsHitTestVisibleInChrome"" Value=""True"" />",
        ["窗口行为"] = @"// 标题栏空白处：拖动移动，双击切换最大化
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

private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
private void Maximize_Click(object sender, RoutedEventArgs e) => ToggleMaximize();
private void Close_Click(object sender, RoutedEventArgs e) => Close();

private void ToggleMaximize()
    => WindowState = WindowState == WindowState.Maximized
        ? WindowState.Normal
        : WindowState.Maximized;

// 最大化后把图标换成「还原」样式
private void UpdateMaximizeIcon()
{
    MaxIcon.Data = Geometry.Parse(WindowState == WindowState.Maximized
        ? ""M 2,0.5 L 8.5,0.5 L 8.5,7 M 0.5,2 L 7,2 L 7,8.5 L 0.5,8.5 Z""
        : ""M 0.5,0.5 L 8.5,0.5 L 8.5,8.5 L 0.5,8.5 Z"");

    MaxButton.ToolTip = WindowState == WindowState.Maximized ? ""还原"" : ""最大化"";
}

// 构造函数里挂上
StateChanged += (_, _) => UpdateMaximizeIcon();"
    };

    public ChromePage()
    {
        InitializeComponent();
        CaptionModeGroup.SelectedValue = Window.GetWindow(this) is VWindow { UseSystemCaption: true } ? "System" : "Custom";
    }

    /// <summary>
    /// 切换整个 Demo 主窗口的标题栏：系统原生 / 自绘。
    /// </summary>
    private void CaptionMode_Changed(object sender, RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is VWindow window)
            window.UseSystemCaption = CaptionModeGroup.SelectedValue as string == "System";
    }

    private void OpenSample_Click(object sender, RoutedEventArgs e)
    {
        var window = new CustomChromeWindow
        {
            Owner = Window.GetWindow(this)
        };

        window.Show();
    }
}
