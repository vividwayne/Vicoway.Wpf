using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Views;

/// <summary>
/// 后台主框架：侧边栏 + 顶部导航 + 标签页 + 内容区。页面按 key 路由。
/// </summary>
public partial class ShellWindow : VWindow
{
    private const string NotFoundKey = "404";

    /// <summary>
    /// 页面路由：key 与菜单一致。新加页面只要在这里登记。
    /// </summary>
    private readonly Dictionary<string, Func<UIElement>> _pageFactories = new()
    {
        ["dashboard"] = () => new DashboardPage(),
        ["table"] = () => new TablePage(),
        ["form"] = () => new FormPage(),
        ["components-basic"] = () => new ComponentsBasicPage(),
        ["components-feedback"] = () => new ComponentsFeedbackPage(),
        ["profile"] = () => new ProfilePage(),
        [NotFoundKey] = () => new NotFoundPage()
    };

    private readonly Dictionary<string, UIElement> _pages = new();
    private bool _sidebarCollapsed;

    public ShellWindow()
    {
        InitializeComponent();

        var session = App.CurrentSession ?? new Session("访客", "游客");
        UserAvatar.Content = session.Initial;
        UserName.Text = session.Name;

        HamburgerIcon.Data = Geometry.Parse("M 4,7 L 20,7 M 4,12 L 20,12 M 4,17 L 20,17");
        // SelectedIndex 不能写在 XAML 里：那时还没有子项，不会选中
        ThemeSelector.SelectedIndex = 0;
        Menu.SetMenu(MenuItemDef.Root);
        Menu.ItemClick += item => Navigate(item.Key);
        Tags.NavigateRequested += Navigate;
        Tags.CloseRequested += CloseTag;

        // 面包屑和标题
        Navigate("dashboard");

        if (Environment.GetEnvironmentVariable("ADMIN_TEST") == "1")
            Loaded += async (_, _) => await RunCheckAsync();
    }

    /// <summary>
    /// 自测：逐个页面打开并截图，核对路由、菜单高亮、标签页和几个关键控件。异常则退出码非 0。
    /// </summary>
    private async Task RunCheckAsync()
    {
        try
        {
            var routes = new (string Key, string PageType)[]
            {
                ("dashboard", nameof(DashboardPage)),
                ("table", nameof(TablePage)),
                ("form", nameof(FormPage)),
                ("components-basic", nameof(ComponentsBasicPage)),
                ("components-feedback", nameof(ComponentsFeedbackPage)),
                ("profile", nameof(ProfilePage)),
                ("404", nameof(NotFoundPage))
            };

            foreach (var (key, pageType) in routes)
            {
                Navigate(key);
                // 自适应宽度的表格列要等调度器空转一轮才定宽，只做一次布局会量到初始宽度
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                UpdateLayout();

                if (ContentHost.Content is null || ContentHost.Content.GetType().Name != pageType)
                    throw new InvalidOperationException($"Route '{key}' showed '{ContentHost.Content?.GetType().Name ?? "null"}', expected '{pageType}'.");
                if (Tags.ActiveKey != key)
                    throw new InvalidOperationException($"Tags view did not activate '{key}'.");
                SaveImage($"admin-{key}.png");

            }

            // 未知路由落到 404
            Navigate("no-such-page");
            UpdateLayout();
            if (ContentHost.Content is not NotFoundPage)
                throw new InvalidOperationException("Unknown route did not fall back to the 404 page.");

            // 关闭一个标签后切到相邻标签
            Navigate("profile");
            CloseTag("profile");
            if (Tags.ActiveKey == "profile" || ContentHost.Content is ProfilePage)
                throw new InvalidOperationException("Closing a tag did not leave the closed page.");

            // 折叠侧栏
            Hamburger_Click(this, new RoutedEventArgs());
            UpdateLayout();
            if (SidebarColumn.Width.Value != 54 || !Menu.IsCollapsed)
                throw new InvalidOperationException("Sidebar did not collapse.");
            Hamburger_Click(this, new RoutedEventArgs());

            // 侧栏菜单：点分组标题时箭头和子菜单要有过渡动画，不能瞬间跳到终点
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            if (Menu.GetArrowAngle("components") != 180 || Menu.GetGroupHeight("components") <= 0)
                throw new InvalidOperationException(
                    $"The components group should start expanded: angle={Menu.GetArrowAngle("components")}, height={Menu.GetGroupHeight("components")}, active={Tags.ActiveKey}.");
            // 无界面环境下动画时钟不是均匀推进的，所以要短间隔多次采样，采到中间状态即可
            async Task<(double Angle, double Height, bool SawMid, string Trace)> SampleAsync(Func<bool> inMid)
            {
                var sawMid = false;
                var trace = new List<string>();
                for (var i = 0; i < 25; i++)
                {
                    await Task.Delay(16);
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                    UpdateLayout();
                    var angle = Menu.GetArrowAngle("components");
                    var height = Menu.GetGroupHeight("components");
                    trace.Add($"{angle:F0}/{height:F0}/");
                    if (inMid())
                        sawMid = true;
                    if (i > 3 && Math.Abs(angle % 180) < 0.5)
                        break;
                }

                return (Menu.GetArrowAngle("components"), Menu.GetGroupHeight("components"), sawMid, string.Join(" ", trace));
            }

            var fullHeight = 44 * 2;   // 两个子菜单项，每项 44
            Menu.ToggleGroup("components");
            var collapse = await SampleAsync(() =>
            {
                var angle = Menu.GetArrowAngle("components");
                var height = Menu.GetGroupHeight("components");
                return angle > 0.5 && angle < 179.5 && height > 0.5 && height < fullHeight - 0.5;
            });
            if (!collapse.SawMid)
                throw new InvalidOperationException($"Group did not animate while collapsing: {collapse.Trace}.");
            if (collapse.Angle > 0.5 || collapse.Height > 0.5)
                throw new InvalidOperationException($"Group did not finish collapsing: angle={collapse.Angle}, height={collapse.Height}.");

            Menu.ToggleGroup("components");
            var expand = await SampleAsync(() =>
            {
                var angle = Menu.GetArrowAngle("components");
                var height = Menu.GetGroupHeight("components");
                return angle > 0.5 && angle < 179.5 && height > 0.5 && height < fullHeight - 0.5;
            });
            if (!expand.SawMid)
                throw new InvalidOperationException($"Group did not animate while expanding: {expand.Trace}.");
            if (Math.Abs(expand.Angle - 180) > 0.5 || Math.Abs(expand.Height - fullHeight) > 1)
                throw new InvalidOperationException($"Group did not finish expanding: angle={expand.Angle}, height={expand.Height}.");

            // 动画进行到一半时截一张图
            Menu.ToggleGroup("components");
            for (var i = 0; i < 25; i++)
            {
                await Task.Delay(16);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                UpdateLayout();
                var midHeight = Menu.GetGroupHeight("components");
                if (midHeight > 20 && midHeight < fullHeight - 20)
                {
                    SaveImage("admin-menu-animating.png");
                    break;
                }
            }

            // 快速连点：上一段动画还没结束就开始下一段，最终状态必须是「展开且完整」
            for (var i = 0; i < 3; i++)
                Menu.ToggleGroup("components");
            await Task.Delay(600);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            var rapidAngle = Menu.GetArrowAngle("components");
            var rapidHeight = Menu.GetGroupHeight("components");
            if (Math.Abs(rapidAngle - 180) > 0.5 || Math.Abs(rapidHeight - fullHeight) > 1)
                throw new InvalidOperationException(
                    $"Rapid toggling left the group in a wrong state: angle={rapidAngle}, height={rapidHeight}.");
            SaveImage("admin-menu-after-rapid-toggles.png");

            // 切到分组里的页面时，分组要自动展开
            Menu.ToggleGroup("components");
            await Task.Delay(600);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            Navigate("components-basic");
            await Task.Delay(600);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            UpdateLayout();
            if (Math.Abs(Menu.GetArrowAngle("components") - 180) > 0.5 || Math.Abs(Menu.GetGroupHeight("components") - fullHeight) > 1)
                throw new InvalidOperationException("Navigating to a page inside a group did not expand the group.");

            // 头像设了比默认更小的宽高时，根元素必须跟着变小，内容不能被截
            foreach (var size in new[] { 20, 30, 64 })
            {
                var probe = new VAvatar { Content = "王", Width = size, Height = size };
                var probeHost = new Border { Width = 300, Height = 120, Child = probe, HorizontalAlignment = HorizontalAlignment.Left };
                var layoutRoot = (Panel)Content;
                Grid.SetColumn(probeHost, 1);
                Panel.SetZIndex(probeHost, 2000);
                layoutRoot.Children.Add(probeHost);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                UpdateLayout();

                var root = probe.Template?.FindName("PART_Root", probe) as FrameworkElement;
                var presenter = probe.Template?.FindName("PART_Content", probe) as FrameworkElement;
                if (root is null || Math.Abs(root.ActualWidth - size) > 0.5 || Math.Abs(probe.ActualWidth - size) > 0.5)
                    throw new InvalidOperationException(
                        $"VAvatar Width={size}: control={probe.ActualWidth}, root={root?.ActualWidth}.");
                if (presenter is null || presenter.ActualWidth > probe.ActualWidth + 0.5 || presenter.ActualHeight > probe.ActualHeight + 0.5)
                    throw new InvalidOperationException(
                        $"VAvatar Width={size}: content {presenter?.ActualWidth}x{presenter?.ActualHeight} overflows the avatar.");

                layoutRoot.Children.Remove(probeHost);
            }

            // 滑块验证码：拖到缺口上通过；拖偏了失败并换图
            var captcha = new Controls.SliderCaptcha();
            var passed = 0;
            var failed = 0;
            captcha.Verified += (_, _) => passed++;
            captcha.Failed += (_, _) => failed++;
            captcha.DebugDragTo(captcha.TargetX + 2);
            if (!captcha.IsVerified || passed != 1)
                throw new InvalidOperationException("Slider captcha did not accept a drop within tolerance.");

            // 通过的那一刻，缺口和小块在画面上必须真的重合，否则用户照着缺口拖永远对不上
            captcha.UpdateLayout();
            var (holeLeft, pieceLeft) = captcha.VisualLefts;
            if (Math.Abs(holeLeft - pieceLeft) > 0.5)
                throw new InvalidOperationException(
                    $"Slider captcha gap and piece do not line up visually: gap left={holeLeft}, piece left={pieceLeft}.");
            captcha.Reset();
            if (captcha.IsVerified)
                throw new InvalidOperationException("Slider captcha did not reset.");
            var missedX = captcha.TargetX + 40;
            captcha.DebugDragTo(missedX);
            if (captcha.IsVerified || failed != 1)
                throw new InvalidOperationException("Slider captcha accepted a drop that missed the gap.");

            // 表格页：筛选后总数变化
            Navigate("table");
            await Task.Delay(80);
            var tablePage = (TablePage)_pages["table"];
            var grid = (VTable)tablePage.FindName("Grid");
            var keyword = (VInput)tablePage.FindName("KeywordInput");
            var before = grid.TotalCount;
            keyword.Text = "北京";
            grid.CurrentPage = 1;
            tablePage.Reload();
            if (grid.TotalCount >= before || grid.TotalCount == 0)
                throw new InvalidOperationException($"Table filter did not narrow the rows: before={before}, after={grid.TotalCount}.");

            Shutdown(0);
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "admin-check-failed.txt"), ex.ToString());
            Shutdown(1);
        }

        void Shutdown(int code)
        {
            Application.Current.Shutdown(code);
        }
    }

    private void SaveImage(string name)
    {
        var width = (int)Math.Ceiling(ActualWidth);
        var height = (int)Math.Ceiling(ActualHeight);
        var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
        bitmap.Render(this);
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, name));
        encoder.Save(stream);
    }

    /// <summary>
    /// 打开一个页面：有标签就激活，没有就新开。
    /// </summary>
    public void Navigate(string key)
    {
        if (!_pageFactories.ContainsKey(key))
            key = NotFoundKey;

        if (!_pages.TryGetValue(key, out var page))
        {
            page = _pageFactories[key]();
            _pages[key] = page;
        }

        ContentHost.Content = page;

        var item = MenuItemDef.Root.FirstOrDefault(menu => menu.Key == key);
        var group = MenuItemDef.Root.FirstOrDefault(menu => menu.Children.Any(child => child.Key == key));
        var title = item?.Title ?? group?.Children.First(child => child.Key == key).Title ?? "页面未找到";

        Tags.Open(key, title);
        Menu.SetActive(key);
        Breadcrumb.Text = group is null
            ? $"首页 / {title}"
            : $"首页 / {group.Title} / {title}";
    }

    private void CloseTag(string key)
    {
        var next = Tags.Close(key);
        if (next is not null)
            Navigate(next);
    }

    private void Hamburger_Click(object sender, RoutedEventArgs e)
    {
        _sidebarCollapsed = !_sidebarCollapsed;
        SidebarColumn.Width = new GridLength(_sidebarCollapsed ? 54 : 210);
        Menu.SetCollapsed(_sidebarCollapsed);

        // 折叠时只留图标，文字放不下
        foreach (var child in LogoPanel.Children)
        {
            if (child is TextBlock text)
                text.Visibility = _sidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
            else if (child is Border icon)
                icon.Margin = new Thickness(_sidebarCollapsed ? -10 : 0, 0, 0, 0);
        }
    }

    private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is VSelect { SelectedValue: string value } &&
            Enum.TryParse(value, out ThemeMode theme))
        {
            ThemeManager.ApplyTheme(theme);
        }
    }

    private void Profile_Click(object sender, RoutedEventArgs e)
    {
        UserMenu.Close();
        Navigate("profile");
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        UserMenu.Close();
        App.SignOut(this);
    }
}
