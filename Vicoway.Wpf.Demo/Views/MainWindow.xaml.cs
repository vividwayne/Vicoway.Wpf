using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Demo.Samples;
using Vicoway.Wpf.Demo.Models;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Demo.Views;

public partial class MainWindow : VWindow
{
    public ObservableCollection<DemoMenuItem> MenuItems { get; } = new();

    private readonly Dictionary<string, Func<ExamplePage>> _pageFactories = new();
    private readonly Dictionary<string, ExamplePage> _pages = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        ThemeSelector.SelectedIndex = 0;

        MenuItems.Add(new DemoMenuItem
        {
            Title = "Overview",
            Description = "组件库介绍与快速开始",
            IconGeometry = "M 2,2 L 7,2 L 7,7 L 2,7 Z M 9,2 L 14,2 L 14,7 L 9,7 Z M 2,9 L 7,9 L 7,14 L 2,14 Z M 9,9 L 14,9 L 14,14 L 9,14 Z",
            PageKey = "overview"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "自定义标题栏",
            Description = "无边框窗口与最小化/最大化/关闭",
            IconGeometry = "M 2,4 L 16,4 L 16,15 L 2,15 Z M 2,7.5 L 16,7.5 M 4,5.7 L 5.5,5.7 M 12,12.6 L 14,12.6",
            PageKey = "chrome"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Button",
            Description = "类型、尺寸、状态、图标与链接按钮",
            IconGeometry = "M 3,3 L 13,3 L 13,13 L 3,13 Z",
            PageKey = "button"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Input",
            Description = "占位、清除、前后图标与密码",
            IconGeometry = "M 2,4 L 14,4 L 14,12 L 2,12 Z M 11,7 L 12,7",
            PageKey = "input"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Select",
            Description = "选项、尺寸、清空与弹出动画",
            IconGeometry = "M 3,3 L 13,3 L 13,13 L 3,13 Z M 8,7 L 9,8 L 10,7",
            PageKey = "select"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Checkbox",
            Description = "选中、未选中与禁用状态",
            IconGeometry = "M 3,3 L 13,3 L 13,13 L 3,13 Z M 5,8 L 7,10 L 11,6",
            PageKey = "checkbox"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Radio",
            Description = "单选按钮与分组选择",
            IconGeometry = "M 8,2 A 6,6 0 1 0 8,14 A 6,6 0 1 0 8,2 Z M 8,5 A 3,3 0 1 0 8,11 A 3,3 0 1 0 8,5 Z",
            PageKey = "radio"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Switch",
            Description = "开启、关闭与禁用状态",
            IconGeometry = "M 2,5 L 14,5 A 3,3 0 0 1 14,11 L 2,11 A 3,3 0 0 1 2,5 Z M 5,8 L 5,8",
            PageKey = "switch"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Progress",
            Description = "基础进度与不同高度",
            IconGeometry = "M 2,4 L 14,4 L 14,12 L 2,12 Z M 5,8 L 10,8",
            PageKey = "progress"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Card",
            Description = "标题卡片与无标题内容容器",
            IconGeometry = "M 2,3 L 14,3 L 14,13 L 2,13 Z M 2,7 L 14,7",
            PageKey = "card"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Pagination",
            Description = "页码、上一页、下一页与省略号",
            IconGeometry = "M 2,5 L 14,5 L 14,11 L 2,11 Z M 5,8 L 5,8 M 8,8 L 8,8 M 11,8 L 11,8",
            PageKey = "pagination"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Table",
            Description = "Element 风格数据表格",
            IconGeometry = "M 2,2 L 14,2 L 14,14 L 2,14 Z M 2,6 L 14,6 M 2,10 L 14,10 M 7,2 L 7,14",
            PageKey = "table"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Tag",
            Description = "类型、尺寸与可关闭标签",
            IconGeometry = "M 2,4 L 14,4 L 14,11 L 2,11 Z M 11,2 L 11,5 M 11,10 L 11,13",
            PageKey = "tag"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Badge",
            Description = "数字、圆点与类型标记",
            IconGeometry = "M 2,5 L 10,5 L 10,14 L 2,14 Z M 13,2 A 2.5,2.5 0 1 0 13,7 A 2.5,2.5 0 1 0 13,2",
            PageKey = "badge"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Avatar",
            Description = "图片、图标与文字头像",
            IconGeometry = "M 1,8 A 7,7 0 1 0 15,8 A 7,7 0 1 0 1,8 M 8,4 A 2.6,2.6 0 1 1 8,9.2 A 2.6,2.6 0 1 1 8,4 M 3.6,14 C 4.6,11.6 6.2,11 8,11 C 9.8,11 11.4,11.6 12.4,14",
            PageKey = "avatar"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "InputNumber",
            Description = "步长、精度、范围与加减按钮",
            IconGeometry = "M 2,2 L 14,2 L 14,14 L 2,14 Z M 5,5 L 5,9 M 3,7 L 7,7 M 10,7 L 13,7",
            PageKey = "input-number"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Tree",
            Description = "树形控件与树选择",
            IconGeometry = "M 3,3 L 7,3 L 7,7 L 3,7 Z M 9,9 L 13,9 L 13,13 L 9,13 Z M 5,7 L 5,11 L 9,11",
            PageKey = "tree"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Form",
            Description = "表单：标题、校验规则与整体校验",
            IconGeometry = "M 2,3 L 14,3 L 14,5 L 2,5 Z M 2,8 L 14,8 L 14,10 L 2,10 Z M 2,13 L 14,13 L 14,15 L 2,15 Z",
            PageKey = "form"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Slider",
            Description = "滑块：步长、精度与键盘操作",
            IconGeometry = "M 2,8 L 14,8 M 9,5 L 12,8 L 9,11",
            PageKey = "slider"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Rate",
            Description = "评分、半星、辅助文字与只读",
            IconGeometry = "M 8,0.5 L 10.3,5.1 L 15.4,5.8 L 11.7,9.4 L 12.6,14.5 L 8,12.1 L 3.4,14.5 L 4.3,9.4 L 0.6,5.8 L 5.7,5.1 Z",
            PageKey = "rate"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "TimePicker",
            Description = "时间选择、格式与清空",
            IconGeometry = "M 8,2 A 6,6 0 1 0 8,14 A 6,6 0 1 0 8,2 Z M 8,5 L 8,8 L 11,9",
            PageKey = "time-picker"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "DatePicker",
            Description = "日期选择与日期格式",
            IconGeometry = "M 2,4 L 14,4 L 14,14 L 2,14 Z M 2,8 L 14,8 M 5,2 L 5,5 M 11,2 L 11,5",
            PageKey = "date-picker"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "DateTimePicker",
            Description = "日期与时间组合选择",
            IconGeometry = "M 2,4 L 14,4 L 14,14 L 2,14 Z M 2,8 L 14,8 M 5,2 L 5,5 M 8,11 L 8,13 L 11,13",
            PageKey = "datetime-picker"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "DateRangePicker",
            Description = "日期 / 月份范围选择",
            IconGeometry = "M 1,4 L 7,4 L 7,14 L 1,14 Z M 9,4 L 15,4 L 15,14 L 9,14 Z M 3,2 L 3,5 M 13,2 L 13,5",
            PageKey = "date-range-picker"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Upload",
            Description = "文件选择、拖拽、列表与移除",
            IconGeometry = "M 7,2 L 7,10 M 4,7 L 7,10 L 10,7 M 2,11 L 2,14 L 14,14 L 14,11",
            PageKey = "upload"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Steps",
            Description = "步骤条：横向竖向、居中、简洁与状态",
            IconGeometry = "M 2,9 L 16,9 M 5,6 L 5,12 M 9,6 L 9,12 M 13,6 L 13,12",
            PageKey = "steps"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Carousel",
            Description = "走马灯：自动播放、指示器、卡片与竖向",
            IconGeometry = "M 2,4 L 16,4 L 16,14 L 2,14 Z M 5,9 L 7,7 M 5,9 L 7,11 M 13,9 L 11,7 M 13,9 L 11,11",
            PageKey = "carousel"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Collapse",
            Description = "折叠面板：手风琴、自定义标题与禁用",
            IconGeometry = "M 2,4 L 16,4 M 2,9 L 16,9 M 2,14 L 16,14 M 12,7 L 14,9 L 12,11",
            PageKey = "collapse"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Divider",
            Description = "分割线：横向、竖向与线上文案",
            IconGeometry = "M 2,9 L 16,9 M 2,9 L 16,9",
            PageKey = "divider"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Message",
            Description = "消息提示：四种状态与自动关闭",
            IconGeometry = "M 2,3 L 16,3 L 16,12 L 8,12 L 4,15 L 4,12 L 2,12 Z",
            PageKey = "message"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Notification",
            Description = "通知：四角弹出与偏移",
            IconGeometry = "M 5,13 L 13,13 M 8,2.5 L 8,1.5 M 4,12 L 4,8 A 4,4 0 0 1 12,8 L 12,12 Z M 6.5,13 A 1.5,1.5 0 0 0 9.5,13",
            PageKey = "notification"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Dialog",
            Description = "对话框：遮罩、页脚与回调",
            IconGeometry = "M 2,3 L 16,3 L 16,14 L 2,14 Z M 2,7 L 16,7 M 5,5 L 5.5,5",
            PageKey = "dialog"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "MessageBox",
            Description = "消息框：alert / confirm / prompt",
            IconGeometry = "M 2,3 L 16,3 L 16,12 L 8,12 L 4,15 L 4,12 L 2,12 Z M 8,6 L 8,9 M 8,10 L 8,10.2",
            PageKey = "message-box"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Tooltip",
            Description = "文字提示：12 种方位与深浅配色",
            IconGeometry = "M 3,3 L 13,3 L 13,10 L 3,10 Z M 6,10 L 8,13 L 10,10",
            PageKey = "tooltip"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Popover",
            Description = "弹出框：四种触发方式与自定义内容",
            IconGeometry = "M 2,2 L 12,2 L 12,10 L 2,10 Z M 5,12 L 15,12 L 15,6",
            PageKey = "popover"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "主题与玻璃",
            Description = "配色、玻璃质感与背景氛围自由搭配",
            IconGeometry = "M 2,2 L 14,2 L 14,14 L 2,14 Z M 2,8 L 14,8 M 8,2 L 8,14",
            PageKey = "theme"
        });
        MenuItems.Add(new DemoMenuItem
        {
            Title = "Popconfirm",
            Description = "气泡确认框：就地确认删除",
            IconGeometry = "M 2,3 L 16,3 L 16,12 L 8,12 L 4,15 L 4,12 L 2,12 Z M 6,7 L 8,9 L 11,6",
            PageKey = "popconfirm"
        });

        _pageFactories["overview"] = () => new OverviewPage();
        _pageFactories["button"] = () => new ButtonPage();
        _pageFactories["input"] = () => new InputPage();
        _pageFactories["select"] = () => new SelectPage();
        _pageFactories["checkbox"] = () => new CheckboxPage();
        _pageFactories["radio"] = () => new RadioPage();
        _pageFactories["switch"] = () => new SwitchPage();
        _pageFactories["progress"] = () => new ProgressPage();
        _pageFactories["card"] = () => new CardPage();
        _pageFactories["pagination"] = () => new PaginationPage();
        _pageFactories["table"] = () => new TablePage();
        _pageFactories["tag"] = () => new TagPage();
        _pageFactories["badge"] = () => new BadgePage();
        _pageFactories["avatar"] = () => new AvatarPage();
        _pageFactories["input-number"] = () => new InputNumberPage();
        _pageFactories["rate"] = () => new RatePage();
        _pageFactories["slider"] = () => new SliderPage();
        _pageFactories["form"] = () => new FormPage();
        _pageFactories["tree"] = () => new TreePage();
        _pageFactories["time-picker"] = () => new TimePickerPage();
        _pageFactories["date-picker"] = () => new DatePickerPage();
        _pageFactories["datetime-picker"] = () => new DateTimePickerPage();
        _pageFactories["date-range-picker"] = () => new DateRangePickerPage();
        _pageFactories["upload"] = () => new UploadPage();
        _pageFactories["steps"] = () => new StepsPage();
        _pageFactories["carousel"] = () => new CarouselPage();
        _pageFactories["collapse"] = () => new CollapsePage();
        _pageFactories["divider"] = () => new DividerPage();
        _pageFactories["message"] = () => new MessagePage();
        _pageFactories["notification"] = () => new NotificationPage();
        _pageFactories["dialog"] = () => new DialogPage();
        _pageFactories["message-box"] = () => new MessageBoxPage();
        _pageFactories["chrome"] = () => new ChromePage();
        _pageFactories["tooltip"] = () => new TooltipPage();
        _pageFactories["popover"] = () => new PopoverPage();
        _pageFactories["popconfirm"] = () => new PopconfirmPage();
        _pageFactories["theme"] = () => new ThemePage();

        MenuList.SelectedItem = MenuItems[0];
        if (Environment.GetEnvironmentVariable("AUTOTEST") == "1")
            Loaded += (_, _) => Dispatcher.BeginInvoke(RunAutotest, DispatcherPriority.ApplicationIdle);
    }

    private void MenuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MenuList.SelectedItem is DemoMenuItem item)
            ShowPage(item.PageKey);
    }

    private void ShowPage(string pageKey)
    {
        if (!_pages.TryGetValue(pageKey, out var page))
        {
            page = _pageFactories[pageKey]();
            _pages[pageKey] = page;
        }

        ContentHost.Content = page;
        var item = MenuItems.First(menu => menu.PageKey == pageKey);
        HeaderTitle.Text = item.Title;
        HeaderDescription.Text = item.Description;
    }

    private void SelectPage(string pageKey)
    {
        var item = MenuItems.First(menu => menu.PageKey == pageKey);
        MenuList.SelectedItem = item;
        if (!ReferenceEquals(MenuList.SelectedItem, item))
            ShowPage(pageKey);
    }

    private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is VSelect { SelectedValue: string value } &&
            Enum.TryParse(value, out ThemeMode theme))
            ThemeManager.ApplyTheme(theme);
    }

    private async void RunAutotest()
    {
        try
        {
            await RunAutotestCore();
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "demo-check-failed.txt"), ex.ToString());
            Application.Current.Shutdown(1);
        }
    }

    private async Task RunAutotestCore()
    {
        SaveImage("demo-overview.png");
        SelectPage("button");
        UpdateLayout();
        SaveImage("demo-button.png");
        if (ContentHost.Content is ButtonPage buttonPage)
        {
            VerifySourceButtons(buttonPage);
            VerifyLinkColors(buttonPage);
            VerifyButtonLoading();
        }

        SelectPage("input");
        UpdateLayout();
        SaveImage("demo-input.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("select");
        UpdateLayout();
        SaveImage("demo-select.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifySelectItemPadding();
        await VerifySelectVirtualization();
        SelectPage("checkbox");
        UpdateLayout();
        SaveImage("demo-checkbox.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("radio");
        UpdateLayout();
        SaveImage("demo-radio.png");
        VerifyValueControls();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("switch");
        UpdateLayout();
        SaveImage("demo-switch.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("progress");
        UpdateLayout();
        SaveImage("demo-progress.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("card");
        UpdateLayout();
        SaveImage("demo-card.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyCardShadow();
        SelectPage("pagination");
        UpdateLayout();
        SaveImage("demo-pagination.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyPagination();
        SelectPage("table");
        UpdateLayout();
        SaveImage("demo-table.png");
        var tablePage = (TablePage)ContentHost.Content;
        var tableScroll = FindScrollViewer(tablePage);
        tableScroll?.ScrollToEnd();
        UpdateLayout();
        SaveImage("demo-table-styled.png");
        tableScroll?.ScrollToTop();
        VerifySourceButtons(tablePage);
        VerifyTable();
        SelectPage("tag");
        UpdateLayout();
        SaveImage("demo-tag.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("badge");
        UpdateLayout();
        SaveImage("demo-badge.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyBadge();
        SelectPage("avatar");
        UpdateLayout();
        var avatarErrorText = (ContentHost.Content as AvatarPage)?.FindName("ErrorText") as TextBlock;
        var avatarDeadline = DateTime.UtcNow.AddSeconds(8);
        while (avatarErrorText is not null && avatarErrorText.Text != "图片加载失败，已回退到文字" &&
               DateTime.UtcNow < avatarDeadline)
            await Task.Delay(50);
        SaveImage("demo-avatar.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyAvatar();
        SelectPage("input-number");
        UpdateLayout();
        SaveImage("demo-input-number.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("rate");
        UpdateLayout();
        SaveImage("demo-rate.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyRate();
        SelectPage("time-picker");
        UpdateLayout();
        SaveImage("demo-time-picker.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        if (ContentHost.Content is TimePickerPage timePage)
        {
            CapturePickerPopup((VDateTimePickerBase)timePage.FindName("BasicTimePicker")!, "demo-time-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)timePage.FindName("ShortTimePicker")!, "demo-time-picker-hm-popup.png");
            CapturePickerPopup((VDateTimePickerBase)timePage.FindName("BasicTimeRangePicker")!, "demo-time-range-picker-popup.png");
        }
        SelectPage("date-picker");
        UpdateLayout();
        SaveImage("demo-date-picker.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        if (ContentHost.Content is DatePickerPage datePage)
        {
            CapturePickerPopup((VDateTimePickerBase)datePage.FindName("BasicDatePicker")!, "demo-date-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)datePage.FindName("WeekDatePicker")!, "demo-week-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)datePage.FindName("MonthDatePicker")!, "demo-month-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)datePage.FindName("YearDatePicker")!, "demo-year-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)datePage.FindName("DefaultDatePicker")!, "demo-default-date-picker-popup.png");
        }
        SelectPage("datetime-picker");
        UpdateLayout();
        SaveImage("demo-datetime-picker.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        if (ContentHost.Content is DateTimePickerPage dateTimePage)
            CapturePickerPopup((VDateTimePickerBase)dateTimePage.FindName("BasicDateTimePicker")!, "demo-datetime-picker-popup.png");
        SelectPage("date-range-picker");
        UpdateLayout();
        SaveImage("demo-date-range-picker.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        if (ContentHost.Content is DateRangePickerPage rangePage)
        {
            CapturePickerPopup((VDateTimePickerBase)rangePage.FindName("BasicDateRangePicker")!, "demo-date-range-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)rangePage.FindName("DateTimeRangePicker")!, "demo-datetime-range-picker-popup.png");
            CapturePickerPopup((VDateTimePickerBase)rangePage.FindName("MonthRangePicker")!, "demo-month-range-picker-popup.png");
        }
        VerifyNewControls();

        SelectPage("steps");
        UpdateLayout();
        SaveImage("demo-steps.png");
        if (FindVisualChild<ScrollViewer>((DependencyObject)ContentHost.Content)?.Content is UIElement fullPage)
            SaveElementImage(fullPage, "demo-steps-full.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifySteps();
        SelectPage("carousel");
        UpdateLayout();
        SaveImage("demo-carousel.png");
        if (FindVisualChild<ScrollViewer>((DependencyObject)ContentHost.Content)?.Content is UIElement carouselPageContent)
            SaveElementImage(carouselPageContent, "demo-carousel-full.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        await VerifyCarousel();
        SelectPage("collapse");
        UpdateLayout();
        SaveImage("demo-collapse.png");
        if (FindVisualChild<ScrollViewer>((DependencyObject)ContentHost.Content)?.Content is UIElement collapseContent)
            SaveElementImage(collapseContent, "demo-collapse-full.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyCollapse();
        SelectPage("divider");
        UpdateLayout();
        SaveImage("demo-divider.png");
        if (FindVisualChild<ScrollViewer>((DependencyObject)ContentHost.Content)?.Content is UIElement dividerContent)
            SaveElementImage(dividerContent, "demo-divider-full.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyDivider();
        SelectPage("message");
        UpdateLayout();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("notification");
        UpdateLayout();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        await VerifyToast();
        SelectPage("dialog");
        UpdateLayout();
        SaveImage("demo-dialog-page.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyDialog();
        VerifyNestedDialog();
        SelectPage("tooltip");
        UpdateLayout();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyPopup();
        SelectPage("popover");
        UpdateLayout();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("popconfirm");
        UpdateLayout();
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        VerifyPopconfirm();
        await VerifyAllPopups();
        await VerifyNoLeaks();
        VerifyColumnUnhookOnReset();
        VerifyChromeWindow();
        SelectPage("chrome");
        UpdateLayout();
        SaveImage("demo-chrome-page.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        SelectPage("upload");
        UpdateLayout();
        SaveImage("demo-upload.png");
        VerifySourceButtons((ExamplePage)ContentHost.Content);
        await VerifyNewComponents();
        SelectPage("button");
        UpdateLayout();
        VerifyThemes();
        await VerifyWindowChrome();
        Close();
    }

    /// <summary>
    /// 校验步骤条：序号、末位标记与状态推导是否正确。
    /// </summary>
    private void VerifySteps()
    {
        var stepsPage = (StepsPage)ContentHost.Content;
        var basic = (VSteps)stepsPage.FindName("BasicSteps")!;
        var steps = basic.Items.OfType<VStep>().ToArray();

        if (steps.Length != 3)
            throw new InvalidOperationException($"Steps count mismatch: {steps.Length}");

        for (var i = 0; i < steps.Length; i++)
        {
            if (steps[i].DisplayIndex != i + 1)
                throw new InvalidOperationException($"DisplayIndex mismatch at index {i}: {steps[i].DisplayIndex}");
        }

        if (steps[0].IsLast || !steps[^1].IsLast)
            throw new InvalidOperationException("IsLast flag is incorrect");

        // Active=1 时：第 1 步已完成、第 2 步进行中、第 3 步等待
        if (steps[0].EffectiveStatus != VStepStatus.Finish ||
            steps[1].EffectiveStatus != VStepStatus.Process ||
            steps[2].EffectiveStatus != VStepStatus.Wait)
            throw new InvalidOperationException(
                $"Status derivation mismatch: {steps[0].EffectiveStatus},{steps[1].EffectiveStatus},{steps[2].EffectiveStatus}");

        // 前进后前两步都应变为已完成
        basic.Active = 2;
        UpdateLayout();
        if (steps[0].EffectiveStatus != VStepStatus.Finish || steps[1].EffectiveStatus != VStepStatus.Finish)
            throw new InvalidOperationException("Active change did not refresh finished steps");

        basic.Active = 1;
        UpdateLayout();
    }

    /// <summary>
    /// 校验走马灯：切换、循环回绕、自动播放与卡片模式。
    /// </summary>
    private async Task VerifyCarousel()
    {
        var page = (CarouselPage)ContentHost.Content;
        var basic = (VCarousel)page.FindName("BasicCarousel")!;
        var items = basic.Items.OfType<VCarouselItem>().ToArray();

        if (items.Length != 4)
            throw new InvalidOperationException($"Carousel item count mismatch: {items.Length}");

        // 演示页开着自动播放，先归零再断言，避免受时序影响
        basic.SetActiveItem(0);
        UpdateLayout();
        if (basic.CurrentIndex != 0)
            throw new InvalidOperationException($"Carousel initial index mismatch: {basic.CurrentIndex}");

        basic.Next();
        UpdateLayout();
        if (basic.CurrentIndex != 1)
            throw new InvalidOperationException($"Carousel Next failed: {basic.CurrentIndex}");

        basic.Prev();
        UpdateLayout();
        if (basic.CurrentIndex != 0)
            throw new InvalidOperationException($"Carousel Prev failed: {basic.CurrentIndex}");

        // loop=true 时，从第一页向前应回绕到最后一页
        basic.Prev();
        UpdateLayout();
        if (basic.CurrentIndex != items.Length - 1)
            throw new InvalidOperationException($"Carousel loop failed: {basic.CurrentIndex}");

        basic.SetActiveItem(0);
        UpdateLayout();

        // 自动播放。悬停会暂停（预期行为），自动化环境里鼠标可能正好停在控件上，
        // 这里临时关闭命中测试来模拟「鼠标不在上面」。
        basic.IsHitTestVisible = false;
        UpdateLayout();
        basic.Interval = 150;
        basic.Autoplay = true;
        var before = basic.CurrentIndex;
        await Task.Delay(700);
        var advanced = basic.CurrentIndex != before;
        basic.Autoplay = false;
        basic.IsHitTestVisible = true;

        if (!advanced && !basic.IsMouseOver)
            throw new InvalidOperationException(
                $"Carousel autoplay did not advance the slide. " +
                $"Autoplay={basic.Autoplay}, IsLoaded={basic.IsLoaded}, Interval={basic.Interval}, " +
                $"IsMouseOver={basic.IsMouseOver}, CurrentIndex={basic.CurrentIndex}");
        basic.Autoplay = false;

        // 卡片模式
        var card = (VCarousel)page.FindName("CardCarousel")!;
        card.SetActiveItem(0);
        UpdateLayout();
        card.Next();
        UpdateLayout();
        if (card.CurrentIndex != 1)
            throw new InvalidOperationException($"Card carousel Next failed: {card.CurrentIndex}");

        card.SetActiveItem(5);
        UpdateLayout();
        if (card.CurrentIndex != 5)
            throw new InvalidOperationException($"Card carousel SetActiveItem failed: {card.CurrentIndex}");
    }

    /// <summary>
    /// 校验折叠面板：初始展开、多开互不影响、手风琴互斥与 ActiveNames。
    /// </summary>
    private void VerifyCollapse()
    {
        var page = (CollapsePage)ContentHost.Content;
        var basic = (VCollapse)page.FindName("BasicCollapse")!;
        var items = basic.Items.OfType<VCollapseItem>().ToArray();

        if (items.Length != 4)
            throw new InvalidOperationException($"Collapse item count mismatch: {items.Length}");

        if (!items[0].IsExpanded)
            throw new InvalidOperationException("Collapse initial expanded state is incorrect");

        // 非手风琴：允许多项同时展开
        items[2].IsExpanded = true;
        UpdateLayout();
        if (!items[0].IsExpanded || !items[2].IsExpanded)
            throw new InvalidOperationException("Collapse allowed multiple panels did not expand");

        if (basic.ActiveNames.Count != 2)
            throw new InvalidOperationException($"Collapse ActiveNames mismatch: {basic.ActiveNames.Count}");

        items[2].Collapse();
        UpdateLayout();
        if (items[2].IsExpanded)
            throw new InvalidOperationException("Collapse item did not collapse");

        // 手风琴：展开一项应自动收起其它项
        var accordion = (VCollapse)page.FindName("AccordionCollapse")!;
        var accItems = accordion.Items.OfType<VCollapseItem>().ToArray();
        if (accItems.Length != 4)
            throw new InvalidOperationException($"Accordion item count mismatch: {accItems.Length}");

        accItems[0].IsExpanded = true;
        accItems[2].IsExpanded = true;
        UpdateLayout();

        if (accItems[0].IsExpanded)
            throw new InvalidOperationException("Accordion did not collapse the previous panel");

        if (!accItems[2].IsExpanded)
            throw new InvalidOperationException("Accordion did not expand the clicked panel");

        if (accordion.ActiveNames.Count != 1 || accordion.ActiveNames[0] != "3")
            throw new InvalidOperationException(
                $"Accordion ActiveNames mismatch: [{string.Join(",", accordion.ActiveNames)}]");

        // ShowToggleIcon=false 时模板里的箭头应当隐藏
        var mixed = (VCollapse)page.FindName("MixedCollapse")!;
        var noIconItem = mixed.Items.OfType<VCollapseItem>().Last();
        if (noIconItem.Template.FindName("Chevron", noIconItem) is not FrameworkElement chevron ||
            chevron.Visibility != Visibility.Collapsed)
            throw new InvalidOperationException("ShowToggleIcon=false did not hide the toggle icon");
    }

    /// <summary>
    /// 校验分割线：文案位置对齐与竖向切换时线条的显隐。
    /// </summary>
    private void VerifyDivider()
    {
        var page = (DividerPage)ContentHost.Content;

        var left = (VDivider)page.FindName("LeftDivider")!;
        UpdateLayout();
        if (left.Template.FindName("TextHost", left) is not FrameworkElement leftHost ||
            leftHost.HorizontalAlignment != HorizontalAlignment.Left)
            throw new InvalidOperationException("Divider content-position=left was not applied");

        var vertical = (VDivider)page.FindName("VerticalDivider")!;
        UpdateLayout();
        if (vertical.Template.FindName("Line", vertical) is not FrameworkElement horizontalLine ||
            horizontalLine.Visibility != Visibility.Collapsed)
            throw new InvalidOperationException("Divider vertical mode still shows the horizontal line");

        if (vertical.Template.FindName("VerticalLine", vertical) is not FrameworkElement verticalLine ||
            verticalLine.Visibility != Visibility.Visible)
            throw new InvalidOperationException("Divider vertical mode did not show the vertical line");

        // 竖线应当真正撑起高度（与同行文字相称），而不是塌成 0
        if (vertical.ActualHeight < 12)
            throw new InvalidOperationException(
                $"Divider vertical height is too small: {vertical.ActualWidth}x{vertical.ActualHeight}");
    }

    /// <summary>
    /// 校验消息与通知：弹出后确实出现了承载窗口，关闭后窗口回收。
    /// </summary>
    private async Task VerifyToast()
    {
        VMessage.CloseAll();
        VNotification.CloseAll();
        UpdateLayout();

        var baseline = Application.Current.Windows.Count;

        var message = VMessage.Success("自测消息", 0);
        UpdateLayout();
        if (Application.Current.Windows.Count != baseline + 1)
            throw new InvalidOperationException(
                $"Message host window did not appear. windows={Application.Current.Windows.Count}, baseline={baseline}");

        if (message.Type != VToastType.Success)
            throw new InvalidOperationException("Message type was not applied");

        // 入场动画：刚弹出时应当是半透明/带位移的中间态
        if (message.Opacity >= 0.99)
            throw new InvalidOperationException($"Message entrance animation did not start. opacity={message.Opacity}");

        // 相对主窗口定位：toast 的水平中心必须和主窗口中心对齐
        var toastWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(window => !ReferenceEquals(window, this));
        if (toastWindow is null)
            throw new InvalidOperationException("Toast window was not found");

        var origin = GetWindowOriginDip();
        var expectedLeft = origin.X + (ActualWidth - toastWindow.Width) / 2;
        if (Math.Abs(toastWindow.Left - expectedLeft) > 4)
            throw new InvalidOperationException(
                $"Message is not centered on the main window. left={toastWindow.Left}, expected={expectedLeft}");

        if (toastWindow.Top < origin.Y - 1 || toastWindow.Top > origin.Y + ActualHeight)
            throw new InvalidOperationException(
                $"Message is outside the main window. top={toastWindow.Top}, windowTop={origin.Y}");

        // 等入场动效播完再截图，否则拍到的是淡入中途
        await Task.Delay(400);
        if (message.Opacity < 0.99)
            throw new InvalidOperationException($"Message entrance animation did not finish. opacity={message.Opacity}");
        SaveElementImage(message, "demo-message-card.png");

        VMessage.CloseAll();
        UpdateLayout();
        if (Application.Current.Windows.Count != baseline)
            throw new InvalidOperationException(
                $"Message host window was not closed. windows={Application.Current.Windows.Count}");

        var notification = VNotification.Show("标题", "内容", VToastType.Warning, 0, VNotificationPosition.BottomLeft);
        UpdateLayout();
        if (Application.Current.Windows.Count != baseline + 1)
            throw new InvalidOperationException("Notification host window did not appear");

        if (notification.Title != "标题" || notification.Type != VToastType.Warning)
            throw new InvalidOperationException("Notification option was not applied");

        await Task.Delay(400);
        SaveElementImage(notification, "demo-notification-card.png");

        VNotification.Close(notification);
        UpdateLayout();
        if (Application.Current.Windows.Count != baseline)
            throw new InvalidOperationException("Notification host window was not closed after close");
    }

    /// <summary>
    /// 校验对话框：打开后挂上遮罩、关闭后卸载，结果能带回；MessageBox 的按钮与回调要通。
    /// </summary>
    private void VerifyDialog()
    {
        var dialog = new VDialog
        {
            Title = "自测弹窗",
            Content = new TextBlock { Text = "内容" }
        };

        if (dialog.IsOpen)
            throw new InvalidOperationException("Dialog should be closed initially");

        dialog.Show();
        UpdateLayout();

        if (!dialog.IsOpen)
            throw new InvalidOperationException("Dialog did not open");

        if (dialog.Template.FindName("Box", dialog) is not FrameworkElement)
            throw new InvalidOperationException("Dialog template was not applied");

        if (!IsInVisualTreeOf(this, dialog))
            throw new InvalidOperationException("Dialog was not attached to the window overlay");

        SaveElementImage(this, "demo-dialog-open.png");

        // 遮罩必须铺满并带半透明底色，否则底下内容仍可点、视觉上也没有层次
        if (dialog.Template.FindName("PART_Mask", dialog) is not Border mask)
            throw new InvalidOperationException("Dialog mask was not found");

        if (mask.Background is not SolidColorBrush { Color.A: > 0 and < 255 })
            throw new InvalidOperationException("Dialog mask is not semi-transparent");

        if (mask.ActualWidth < ActualWidth * 0.9)
            throw new InvalidOperationException(
                $"Dialog mask did not cover the window: {mask.ActualWidth} / {ActualWidth}");

        dialog.Close("ok");
        UpdateLayout();

        if (dialog.IsOpen)
            throw new InvalidOperationException("Dialog did not close");

        if (dialog.Result as string != "ok")
            throw new InvalidOperationException($"Dialog result mismatch: {dialog.Result}");

        // MessageBox.Confirm：按钮存在、关闭后回调能拿到结果
        var captured = false;
        var box = VMessageBox.Confirm("确认删除？", "提示", confirmed => captured = confirmed);
        UpdateLayout();

        if (!box.IsOpen)
            throw new InvalidOperationException("MessageBox did not open");

        if (box.Footer is not Panel { Children.Count: 2 })
            throw new InvalidOperationException("MessageBox footer should contain two buttons");

        SaveElementImage(this, "demo-messagebox-open.png");

        box.Close(true);
        UpdateLayout();

        if (!captured)
            throw new InvalidOperationException("MessageBox callback did not receive true");

        // 没有页脚时内容必须自带下边距，否则会贴到对话框底边
        var noFooter = new VDialog { Title = "无页脚", Content = new TextBlock { Text = "内容" } };

        // 遮罩必须真的让背景变暗：取内容区左侧的像素比较亮度。
        // 对话框叠在内容区（PART_DialogHost）上，标题栏不参与，所以不能取左上角
        var before = GetLuminance(this, 6, 200);
        noFooter.Show();
        UpdateLayout();
        var during = GetLuminance(this, 6, 200);

        if (during > before - 40)
            throw new InvalidOperationException(
                $"Dialog mask does not dim the window: before={before}, during={during}");

        // 对话框应叠在内容区上，标题栏保持在遮罩之上
        var dialogHost = Template.FindName("PART_DialogHost", this);
        if (!ReferenceEquals(VisualTreeHelper.GetParent(noFooter), dialogHost))
            throw new InvalidOperationException("VDialog should be mounted under the content host, below the caption bar.");

        var contentPart = noFooter.Template.FindName("PART_Content", noFooter) as FrameworkElement;
        if (contentPart is null || contentPart.Margin.Bottom < 1)
            throw new InvalidOperationException(
                $"Dialog content has no bottom margin without footer: {contentPart?.Margin.Bottom}");

        if (noFooter.Template.FindName("FooterHost", noFooter) is FrameworkElement { Visibility: Visibility.Visible })
            throw new InvalidOperationException("Dialog footer should be hidden when Footer is null");

        noFooter.Close();
        UpdateLayout();

        // 超长内容：高度不能超出窗口，中间要能滚动，页头页脚要固定
        var longBody = new StackPanel();
        for (var i = 1; i <= 40; i++)
            longBody.Children.Add(new TextBlock { Text = $"第 {i} 行内容", Height = 24 });

        var longDialog = new VDialog { Title = "超长内容", Content = longBody };
        var longFooter = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        longFooter.Children.Add(new VButton { Content = "关闭" });
        longDialog.Footer = longFooter;

        longDialog.Show();
        UpdateLayout();

        if (longDialog.Template.FindName("Box", longDialog) is not FrameworkElement longBox)
            throw new InvalidOperationException("Long dialog box part missing");

        if (longBox.ActualHeight > ActualHeight - 20)
            throw new InvalidOperationException(
                $"Long dialog exceeds the window: box={longBox.ActualHeight:F1}, window={ActualHeight:F1}");

        if (longDialog.Template.FindName("PART_Content", longDialog) is not ScrollViewer contentScroll)
            throw new InvalidOperationException("Dialog content should be scrollable");

        if (contentScroll.ScrollableHeight <= 0)
            throw new InvalidOperationException(
                $"Long content is not scrollable: extent={contentScroll.ExtentHeight:F1}, viewport={contentScroll.ViewportHeight:F1}");

        SaveElementImage(this, "demo-dialog-long.png");

        var longLuma = GetLuminance(this, 6, 200);
        if (longLuma > before - 40)
            throw new InvalidOperationException(
                $"Long dialog mask does not dim: before={before}, during={longLuma}");

        longDialog.Close();
        UpdateLayout();

        // 头 + 内容 + 页脚 的实际排版
        var formBody = new StackPanel();
        formBody.Children.Add(new TextBlock { Text = "项目名称", Margin = new Thickness(0, 0, 0, 6) });
        formBody.Children.Add(new VInput { Placeholder = "请输入项目名称" });
        formBody.Children.Add(new TextBlock { Text = "负责人", Margin = new Thickness(0, 14, 0, 6) });
        formBody.Children.Add(new VInput { Placeholder = "负责人" });

        var switchRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
        switchRow.Children.Add(new VSwitch { IsChecked = true, VerticalAlignment = VerticalAlignment.Center });
        switchRow.Children.Add(new TextBlock
        {
            Text = "创建后立即启用",
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        });
        formBody.Children.Add(switchRow);

        var formDialog = new VDialog { Title = "新建项目", DialogWidth = 420, Content = formBody };

        var formFooter = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        formFooter.Children.Add(new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) });
        formFooter.Children.Add(new VButton { Content = "确定", Type = VButtonType.Primary });
        formDialog.Footer = formFooter;

        formDialog.Show();
        UpdateLayout();
        SaveElementImage(this, "demo-dialog-form.png");
        formDialog.Close();
        UpdateLayout();

        // 页脚按钮：点击 → Close(result) → Closed 回调拿到结果
        string? footerResult = null;
        var footerDialog = new VDialog { Title = "页脚按钮", Content = new TextBlock { Text = "内容" } };

        var okButton = new VButton { Content = "确定", Type = VButtonType.Primary };
        okButton.Click += (_, _) => footerDialog.Close("确定");

        var footerPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        footerPanel.Children.Add(okButton);
        footerDialog.Footer = footerPanel;
        footerDialog.Closed += (_, _) => footerResult = footerDialog.Result as string;

        footerDialog.Show();
        UpdateLayout();

        var buttonInFooter = FindVisualChildren<System.Windows.Controls.Button>(footerDialog)
            .FirstOrDefault(button => Equals(button.Content, "确定"))
            ?? throw new InvalidOperationException("Footer confirm button was not found");

        buttonInFooter.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        UpdateLayout();

        if (footerDialog.IsOpen)
            throw new InvalidOperationException("Footer confirm button did not close the dialog");

        if (footerResult != "确定")
            throw new InvalidOperationException($"Footer result was not captured: {footerResult}");
    }

    /// <summary>
    /// 判断元素是否已经挂在指定元素的视觉树里（对话框是挂在 Adorner 上的，不属于页面树）。
    /// </summary>
    /// <summary>
    /// 对话框嵌套：后打开的叠在上面；Esc 只关最上面一层；关掉内层后外层照常工作。
    /// </summary>
    private void VerifyNestedDialog()
    {
        var outer = new VDialog { Title = "外层", Content = new TextBlock { Text = "外层内容" } };
        var inner = new VDialog { Title = "内层", Content = new TextBlock { Text = "内层内容" } };
        try
        {
            outer.Show();
            inner.Show();
            UpdateLayout();

            if (!ReferenceEquals(VisualTreeHelper.GetParent(outer), VisualTreeHelper.GetParent(inner)))
                throw new InvalidOperationException("Nested dialogs should be mounted in the same host panel.");
            var siblings = ((Panel)VisualTreeHelper.GetParent(inner)).Children;
            if (siblings.IndexOf(inner) <= siblings.IndexOf(outer))
                throw new InvalidOperationException("The dialog opened later should be stacked on top.");

            RaisePreviewKey(inner, Key.Escape);
            if (inner.IsOpen || !outer.IsOpen)
                throw new InvalidOperationException(
                    $"Escape on the top-most dialog: inner open={inner.IsOpen}, outer open={outer.IsOpen}; expected inner closed and outer still open.");

            RaisePreviewKey(this, Key.Escape);
            if (outer.IsOpen)
                throw new InvalidOperationException("Escape did not close the outer dialog once the inner one was gone.");
        }
        finally
        {
            inner.Close();
            outer.Close();
        }
    }

    private static void RaisePreviewKey(UIElement target, Key key)
        => target.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(target),
            Environment.TickCount, key)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent
        });

    private static bool IsInVisualTreeOf(DependencyObject root, DependencyObject? target)
    {
        if (target is null)
            return false;

        if (ReferenceEquals(root, target))
            return true;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            if (IsInVisualTreeOf(VisualTreeHelper.GetChild(root, i), target))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 主窗口客户区左上角在屏幕坐标系中的位置（已换算成 DIP）。
    /// </summary>
    private Point GetWindowOriginDip()
    {
        var device = PointToScreen(new Point(0, 0));
        var matrix = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice
                     ?? System.Windows.Media.Matrix.Identity;
        return matrix.Transform(device);
    }

    /// <summary>
    /// 校验浮层：打开后气泡确实出现在目标的指定方位，关闭后收起。
    /// </summary>
    private void VerifyPopup()
    {
        var page = (TooltipPage)ContentHost.Content;
        var tooltip = FindVisualChild<VTooltip>(page);
        if (tooltip is null)
            throw new InvalidOperationException("No tooltip found on the page");

        // 第一个提示是 Placement=TopStart
        if (tooltip.Placement != VPopupPlacement.TopStart)
            throw new InvalidOperationException($"Tooltip placement mismatch: {tooltip.Placement}");

        tooltip.Open();
        UpdateLayout();

        if (!tooltip.IsOpen)
            throw new InvalidOperationException("Tooltip did not open");

        if (tooltip.Template.FindName("PART_Popup", tooltip) is not Popup { Child: FrameworkElement bubble })
            throw new InvalidOperationException("Tooltip popup was not created");

        var targetOrigin = tooltip.PointToScreen(new Point(0, 0));
        var bubbleOrigin = bubble.PointToScreen(new Point(0, 0));

        // 箭头必须被找到、有尺寸，并按方位贴在下边缘
        if (tooltip.Template.FindName("PART_Arrow", tooltip) is not System.Windows.Shapes.Path arrow)
            throw new InvalidOperationException("Tooltip arrow part was not found");

        if (arrow.ActualWidth <= 0 || arrow.VerticalAlignment != VerticalAlignment.Bottom)
            throw new InvalidOperationException(
                $"Tooltip arrow was not positioned. size={arrow.ActualWidth}x{arrow.ActualHeight}, align={arrow.VerticalAlignment}");

        // 箭头必须真的凸出在气泡本体下沿之外，否则等于没画
        // 箭头与气泡是兄弟节点，统一换算到共同父级（BubbleRoot）里比较
        if (tooltip.Template.FindName("Bubble", tooltip) is not FrameworkElement bubbleBox)
            throw new InvalidOperationException("Tooltip bubble part was not found");

        var arrowBounds = arrow.TransformToAncestor(bubble)
            .TransformBounds(new Rect(0, 0, arrow.ActualWidth, arrow.ActualHeight));
        var boxBounds = bubbleBox.TransformToAncestor(bubble)
            .TransformBounds(new Rect(0, 0, bubbleBox.ActualWidth, bubbleBox.ActualHeight));

        if (arrowBounds.Bottom < boxBounds.Bottom + 1)
            throw new InvalidOperationException(
                $"Tooltip arrow does not stick out below the bubble. arrowBottom={arrowBounds.Bottom}, bubbleBottom={boxBounds.Bottom}");

        // 气泡在上方：底边应落在目标顶边之上
        if (bubbleOrigin.Y + bubble.ActualHeight > targetOrigin.Y + 1)
            throw new InvalidOperationException(
                $"Tooltip was not placed above the target. bubbleBottom={bubbleOrigin.Y + bubble.ActualHeight}, targetTop={targetOrigin.Y}");

        // TopStart：气泡左边应与目标左边基本对齐
        if (Math.Abs(bubbleOrigin.X - targetOrigin.X) > 8)
            throw new InvalidOperationException(
                $"Tooltip TopStart alignment is off. bubbleLeft={bubbleOrigin.X}, targetLeft={targetOrigin.X}");

        SaveElementImage(bubble, "demo-tooltip-open.png");

        tooltip.Close();
        UpdateLayout();
        if (tooltip.IsOpen)
            throw new InvalidOperationException("Tooltip did not close");
    }

    /// <summary>
    /// 校验气泡确认框：点确定后回调收到 true 且自动收起。
    /// </summary>
    private void VerifyPopconfirm()
    {
        var page = (PopconfirmPage)ContentHost.Content;
        var popconfirm = FindVisualChild<VPopconfirm>(page);
        if (popconfirm is null)
            throw new InvalidOperationException("No popconfirm found on the page");

        bool? received = null;
        popconfirm.Confirmed += (_, confirmed) => received = confirmed;

        popconfirm.Open();
        UpdateLayout();

        if (!popconfirm.IsOpen)
            throw new InvalidOperationException("Popconfirm did not open");

        if (popconfirm.Template.FindName("PART_Popup", popconfirm) is not Popup { Child: FrameworkElement bubble })
            throw new InvalidOperationException("Popconfirm popup was not created");

        var confirmButton = FindVisualChildren<VButton>(bubble)
            .FirstOrDefault(button => Equals(button.Content, "确定"))
            ?? throw new InvalidOperationException("Popconfirm confirm button was not found");

        confirmButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        UpdateLayout();

        if (received != true)
            throw new InvalidOperationException($"Popconfirm callback did not receive true: {received}");

        if (popconfirm.IsOpen)
            throw new InvalidOperationException("Popconfirm did not close after confirming");
    }

    /// <summary>
    /// 在视觉树里找第一个指定类型的子元素。
    /// </summary>
    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        => FindVisualChildren<T>(parent).FirstOrDefault();

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
                yield return match;

            foreach (var nested in FindVisualChildren<T>(child))
                yield return nested;
        }
    }

    /// <summary>
    /// 全量遍历三个页面上的每一个浮层，按各自的触发方式打开，校验气泡出现在目标的正确一侧。
    /// </summary>
    private async Task VerifyAllPopups()
    {
        var total = 0;

        foreach (var pageKey in new[] { "tooltip", "popover", "popconfirm" })
        {
            SelectPage(pageKey);
            UpdateLayout();

            // Loaded 事件是异步派发的，等一拍再遍历，否则 IsLoaded 全是 false
            await Task.Delay(80);

            total += await VerifyPopupsOnCurrentPage(pageKey);
        }

        if (total < 15)
            throw new InvalidOperationException($"Too few popups were verified: {total}");
    }

    private async Task<int> VerifyPopupsOnCurrentPage(string pageKey)
    {
        var page = (ExamplePage)ContentHost.Content;
        var popups = FindVisualChildren<VPopupBase>(page).Where(popup => popup.IsLoaded).ToArray();
        var verified = 0;

        foreach (var popup in popups)
        {
            var index = verified;
            popup.BringIntoView();
            UpdateLayout();
            await Task.Delay(20);
            TriggerPopup(popup);
            UpdateLayout();
            await Task.Delay(40);

            if (!popup.IsOpen)
            {
                var hint = popup switch
                {
                    VPopconfirm confirm => confirm.Message,
                    VPopover popover => popover.Title,
                    VTooltip tooltip => tooltip.Text,
                    _ => string.Empty
                };

                // 二分定位：是交互路径没触发，还是 Popup 本身打不开
                popup.Open();
                UpdateLayout();

                var stage = popup.IsOpen ? "交互路径(Trigger)没有触发打开" : "直接调用 Open() 也打不开";
                throw new InvalidOperationException(
                    $"[{pageKey}#{index}] {stage}: {popup.GetType().Name}, " +
                    $"trigger={popup.Trigger}, placement={popup.Placement}, content=\"{hint}\"");
            }

            if (popup.Template.FindName("PART_Popup", popup) is not Popup { Child: FrameworkElement bubble })
                throw new InvalidOperationException($"[{pageKey}] popup child was not created");

            if (bubble.ActualWidth <= 0 || bubble.ActualHeight <= 0)
                throw new InvalidOperationException(
                    $"[{pageKey}] popup bubble has no size: {bubble.ActualWidth}x{bubble.ActualHeight}");

            // 气泡宽度必须贴合内容：一旦出现布局正反馈会被拉成屏宽
            if (bubble.ActualWidth > 700)
                throw new InvalidOperationException(
                    $"[{pageKey}] popup bubble is abnormally wide: {bubble.ActualWidth:F1}, placement={popup.Placement}");

            var effectivePlacement = AssertPopupSide(popup, bubble, pageKey);

            // 气泡不能跑出应用窗口：右侧方位最容易溢出
            var windowOrigin = GetWindowOriginDip();
            var matrix = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice
                         ?? Matrix.Identity;
            var bubbleOrigin = matrix.Transform(bubble.PointToScreen(new Point(0, 0)));
            if (bubbleOrigin.X < windowOrigin.X - 1 ||
                bubbleOrigin.Y < windowOrigin.Y - 1 ||
                bubbleOrigin.X + bubble.ActualWidth > windowOrigin.X + ActualWidth + 1 ||
                bubbleOrigin.Y + bubble.ActualHeight > windowOrigin.Y + ActualHeight + 1)
                throw new InvalidOperationException(
                    $"[{pageKey}] popup went outside the window: placement={popup.Placement}, " +
                    $"bubble=({bubbleOrigin.X:F1},{bubbleOrigin.Y:F1}) {bubble.ActualWidth:F1}x{bubble.ActualHeight:F1}, " +
                    $"window=({windowOrigin.X:F1},{windowOrigin.Y:F1}) {ActualWidth:F1}x{ActualHeight:F1}");

            // 右对齐方位曾出现气泡被拉成屏宽，留一张放大图便于回溯
            if (popup is VTooltip && popup.Placement == VPopupPlacement.TopEnd)
                SaveScaledImage(bubble, "demo-tooltip-topend.png", 2.5);

            // 右侧方位的确认框：曾出现按钮被压扁、箭头看不见、气泡跑出窗口
            if (popup is VPopconfirm && popup.Placement == VPopupPlacement.Right)
                SaveScaledImage(bubble, "demo-popconfirm-right.png", 2.5);

            // 箭头必须凸出气泡外沿，凸不出来等于没画
            if (popup.ShowArrow)
            {
                if (popup.Template.FindName("PART_Arrow", popup) is not System.Windows.Shapes.Path arrow ||
                    popup.Template.FindName("Bubble", popup) is not FrameworkElement box)
                    throw new InvalidOperationException($"[{pageKey}] popup arrow or bubble part is missing");

                var arrowRect = arrow.TransformToAncestor(bubble)
                    .TransformBounds(new Rect(0, 0, arrow.ActualWidth, arrow.ActualHeight));
                var boxRect = box.TransformToAncestor(bubble)
                    .TransformBounds(new Rect(0, 0, box.ActualWidth, box.ActualHeight));

                var protrudes = effectivePlacement switch
                {
                    VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd => arrowRect.Bottom >= boxRect.Bottom + 1,
                    VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd => arrowRect.Top <= boxRect.Top - 1,
                    VPopupPlacement.Left or VPopupPlacement.LeftStart or VPopupPlacement.LeftEnd => arrowRect.Right >= boxRect.Right + 1,
                    _ => arrowRect.Left <= boxRect.Left - 1
                };

                if (!protrudes)
                    throw new InvalidOperationException(
                        $"[{pageKey}] arrow does not stick out: placement={popup.Placement}, " +
                        $"arrow={arrowRect}, box={boxRect}, arrowSize={arrow.ActualWidth}x{arrow.ActualHeight}");
            }

            popup.Close();
            UpdateLayout();
            verified++;
        }

        return verified;
    }

    /// <summary>
    /// 按控件自身的触发方式打开，尽量走真实的交互路径而不是直接调 Open()。
    /// </summary>
    private static void TriggerPopup(VPopupBase popup)
    {
        switch (popup.Trigger)
        {
            case VPopupTrigger.Hover:
                popup.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseEnterEvent });
                break;

            case VPopupTrigger.Click:
                var clickArgs = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
                {
                    RoutedEvent = Mouse.PreviewMouseUpEvent
                };

                // 模拟鼠标点击内部按钮：这条路径正是之前断掉的地方
                var hit = (UIElement?)FindVisualChild<Button>(popup) ?? popup;
                hit.RaiseEvent(clickArgs);
                break;

            default:
                popup.Open();
                break;
        }
    }

    /// <summary>
    /// 气泡必须落在 placement 指定的一侧。
    /// </summary>
    private static VPopupPlacement AssertPopupSide(VPopupBase popup, FrameworkElement bubble, string pageKey)
    {
        var targetOrigin = popup.PointToScreen(new Point(0, 0));
        var targetRight = targetOrigin.X + popup.ActualWidth;
        var targetBottom = targetOrigin.Y + popup.ActualHeight;

        var bubbleOrigin = bubble.PointToScreen(new Point(0, 0));
        var centerX = bubbleOrigin.X + bubble.ActualWidth / 2;
        var centerY = bubbleOrigin.Y + bubble.ActualHeight / 2;

        if (IsOnSide(popup.Placement, targetOrigin, targetRight, targetBottom, centerX, centerY))
            return popup.Placement;

        var mirrored = MirrorPlacement(popup.Placement);
        var owner = Window.GetWindow(popup);
        if (owner is not null &&
            IsOnSide(mirrored, targetOrigin, targetRight, targetBottom, centerX, centerY) &&
            WouldOverflowDeclaredSide(owner, popup, bubble, targetOrigin))
            return mirrored;

        throw new InvalidOperationException(
            $"[{pageKey}] popup placed on the wrong side: {popup.Placement}, " +
            $"target=({targetOrigin.X:F1},{targetOrigin.Y:F1})-({targetRight:F1},{targetBottom:F1}), " +
            $"bubbleCenter=({centerX:F1},{centerY:F1})");
    }

    private static bool IsOnSide(
        VPopupPlacement placement,
        Point targetOrigin,
        double targetRight,
        double targetBottom,
        double centerX,
        double centerY) => placement switch
    {
        VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd => centerY < targetOrigin.Y,
        VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd => centerY > targetBottom,
        VPopupPlacement.Left or VPopupPlacement.LeftStart or VPopupPlacement.LeftEnd => centerX < targetOrigin.X,
        _ => centerX > targetRight
    };

    private static bool WouldOverflowDeclaredSide(
        Window owner,
        VPopupBase popup,
        FrameworkElement bubble,
        Point targetOrigin)
    {
        var matrix = PresentationSource.FromVisual(owner)?.CompositionTarget?.TransformFromDevice
                     ?? Matrix.Identity;
        var windowTopLeft = matrix.Transform(owner.PointToScreen(new Point(0, 0)));
        var windowBottomRight = matrix.Transform(owner.PointToScreen(new Point(owner.ActualWidth, owner.ActualHeight)));
        var targetOriginDip = matrix.Transform(targetOrigin);
        var targetRightDip = targetOriginDip.X + popup.ActualWidth;
        var targetBottomDip = targetOriginDip.Y + popup.ActualHeight;
        return popup.Placement switch
        {
            VPopupPlacement.Top or VPopupPlacement.TopStart or VPopupPlacement.TopEnd =>
                targetOriginDip.Y - bubble.ActualHeight < windowTopLeft.Y,
            VPopupPlacement.Bottom or VPopupPlacement.BottomStart or VPopupPlacement.BottomEnd =>
                targetBottomDip + bubble.ActualHeight > windowBottomRight.Y,
            VPopupPlacement.Left or VPopupPlacement.LeftStart or VPopupPlacement.LeftEnd =>
                targetOriginDip.X - bubble.ActualWidth < windowTopLeft.X,
            _ => targetRightDip + bubble.ActualWidth > windowBottomRight.X
        };
    }

    private static VPopupPlacement MirrorPlacement(VPopupPlacement placement) => placement switch
    {
        VPopupPlacement.Top => VPopupPlacement.Bottom,
        VPopupPlacement.TopStart => VPopupPlacement.BottomStart,
        VPopupPlacement.TopEnd => VPopupPlacement.BottomEnd,
        VPopupPlacement.Bottom => VPopupPlacement.Top,
        VPopupPlacement.BottomStart => VPopupPlacement.TopStart,
        VPopupPlacement.BottomEnd => VPopupPlacement.TopEnd,
        VPopupPlacement.Left => VPopupPlacement.Right,
        VPopupPlacement.LeftStart => VPopupPlacement.RightStart,
        VPopupPlacement.LeftEnd => VPopupPlacement.RightEnd,
        VPopupPlacement.Right => VPopupPlacement.Left,
        VPopupPlacement.RightStart => VPopupPlacement.LeftStart,
        _ => VPopupPlacement.LeftEnd
    };

    /// <summary>
    /// 内存泄漏检查：挂载 → 使用 → 卸载 → 强制回收，弱引用应失效。
    /// </summary>
    private async Task VerifyNoLeaks()
    {
        if (Content is not Panel root)
            return;

        var host = new Grid { Width = 400, Height = 300, Visibility = Visibility.Collapsed };
        root.Children.Add(host);

        var leaked = new List<string>();

        // 走马灯：自动播放会启动 DispatcherTimer
        await CheckReleased(host, "VCarousel", () =>
        {
            var carousel = new VCarousel { Autoplay = true, Interval = 200 };
            carousel.Items.Add(new VCarouselItem { Content = "1" });
            carousel.Items.Add(new VCarouselItem { Content = "2" });
            return carousel;
        }, null, leaked);

        // 浮层：打开后会产生定时器与弹出层
        await CheckReleased(host, "VTooltip",
            () => new VTooltip { Text = "泄漏检查", Content = new VButton { Content = "触发" } },
            element => (element as VTooltip)?.Open(), leaked);

        // 浮层打开期间被移出视觉树：气泡必须自己关掉，否则会吊住控件。
        // 宿主必须可见并等到 Loaded 真正派发过，否则 Unloaded 不会触发，测不到这条路径
        var visibleHost = new Border { Width = 400, Height = 300, Background = Brushes.White };
        root.Children.Add(visibleHost);
        await Task.Delay(120);
        MountOpenTooltip(visibleHost);
        await Task.Delay(400);
        var openTipWeak = ReleaseOpenTooltip(visibleHost);
        await Task.Delay(400);
        if (IsPopupStillOpen(openTipWeak))
            leaked.Add("VTooltip(popup still open after unload)");
        CollectAll();
        if (openTipWeak.IsAlive)
            leaked.Add("VTooltip(removed while open)");
        root.Children.Remove(visibleHost);

        // 消息卡片：静态宿主 + 自动关闭定时器
        VMessage.CloseAll();
        var cardWeak = ShowAndDismissMessage();
        await Task.Delay(60);
        CollectAll();
        if (cardWeak.IsAlive)
            leaked.Add("VMessageCard");

        // 宿主窗口被直接关闭时，也应释放卡片和宿主
        VMessage.CloseAll();
        var closedHostCardWeak = ShowMessageAndCloseHost();
        await Task.Delay(300);
        CollectAll();
        if (closedHostCardWeak.IsAlive)
            leaked.Add("VMessageCard(host closed)");
        VMessage.CloseAll();

        // 步骤从步骤条移除后，不得继续持有原步骤条
        var removedStep = RemoveStepAndReleaseOwner();
        await Task.Delay(60);
        CollectAll();
        if (removedStep.Owner.IsAlive)
            leaked.Add("VSteps(removed item)");
        GC.KeepAlive(removedStep.Step);

        // 对话框：挂到窗口根面板 + 窗口按键订阅
        var dialogWeak = ShowAndCloseDialog();
        await Task.Delay(200);
        CollectAll();
        if (dialogWeak.IsAlive)
            leaked.Add("VDialog");
        root.Children.Remove(host);

        if (leaked.Count > 0)
            throw new InvalidOperationException($"Memory leak detected: {string.Join(", ", leaked)}");
    }

    /// <summary>
    /// 弹出并关闭一条消息，返回其弱引用。放在独立方法里，保证栈帧退出后没有残留强引用。
    /// </summary>
    private WeakReference ShowAndDismissMessage()
    {
        var card = VMessage.Success("泄漏检查", 0);
        var weak = new WeakReference(card);
        VMessage.CloseAll();
        UpdateLayout();
        return weak;
    }

    private WeakReference ShowMessageAndCloseHost()
    {
        var card = VMessage.Info("宿主关闭检查", 0);
        var weak = new WeakReference(card);
        var hostWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(window =>
            window != this && window.Owner == this && window.Content is StackPanel);
        if (hostWindow is null)
            throw new InvalidOperationException("VToastHost window was not created");

        hostWindow.Close();
        return weak;
    }

    private static (WeakReference Owner, VStep Step) RemoveStepAndReleaseOwner()
    {
        var owner = new VSteps();
        var step = new VStep { Title = "已移除" };
        owner.Items.Add(step);
        owner.Items.Remove(step);
        return (new WeakReference(owner), step);
    }

    /// <summary>
    /// 打开并关闭一个对话框，返回其弱引用。
    /// </summary>
    private WeakReference ShowAndCloseDialog()
    {
        var dialog = new VDialog { Title = "泄漏检查", Content = new TextBlock { Text = "内容" } };
        var weak = new WeakReference(dialog);

        dialog.Show();
        UpdateLayout();

        // 关闭后必须从 Adorner 上摘干净，否则整条引用链都留着
        dialog.Close();
        UpdateLayout();

        if (VisualTreeHelper.GetParent(dialog) is not null)
            throw new InvalidOperationException("VDialog is still attached to the adorner after close");

        return weak;
    }

    /// <summary>
    /// 列被 Columns.Clear() 移走后，不得继续通知原表格；同一列换到新表格后只通知新表格一次。
    /// </summary>
    private static void VerifyColumnUnhookOnReset()
    {
        var column = new VTableColumn
        {
            Header = "名称",
            Binding = new Binding("Name"),
            Filters = new[] { new VTableFilterOption { Text = "甲", Value = "甲" } }
        };

        var first = new VTable();
        var firstCount = 0;
        first.FilterChanged += (_, _) => firstCount++;
        first.Columns.Add(column);
        first.Columns.Clear();

        var second = new VTable();
        var secondCount = 0;
        second.FilterChanged += (_, _) => secondCount++;
        second.Columns.Add(column);

        column.FilterSelections[0].IsChecked = true;

        if (firstCount != 0 || secondCount != 1)
            throw new InvalidOperationException(
                $"Column filter hook mismatch: old table notified {firstCount} time(s), new table {secondCount} time(s).");
    }

    /// <summary>
    /// 往宿主里挂一个已打开的提示，再原样移除，返回弱引用。创建与释放分在两个独立方法里，保证栈帧退出后没有残留强引用。
    /// </summary>
    private static void MountOpenTooltip(Border host)
    {
        var tooltip = new VTooltip { Text = "打开时卸载", Content = new VButton { Content = "触发" } };
        host.Child = tooltip;
        host.UpdateLayout();
        tooltip.Open();
    }

    private static WeakReference ReleaseOpenTooltip(Border host)
    {
        var tooltip = (VTooltip)host.Child;
        host.Child = null;
        host.UpdateLayout();
        return new WeakReference(tooltip);
    }

    private static bool IsPopupStillOpen(WeakReference reference)
        => reference.Target is VPopupBase { IsOpen: true };

    private static async Task CheckReleased(Panel host, string name, Func<FrameworkElement> factory,
        Action<FrameworkElement>? afterMount, IList<string> leaked)
    {
        var weak = MountAndRelease(host, factory, afterMount);
        await Task.Delay(60);
        CollectAll();

        if (weak.IsAlive)
            leaked.Add(name);
    }

    private static WeakReference MountAndRelease(Panel host, Func<FrameworkElement> factory,
        Action<FrameworkElement>? afterMount)
    {
        var element = factory();
        host.Children.Add(element);
        host.UpdateLayout();

        afterMount?.Invoke(element);

        host.Children.Remove(element);
        host.UpdateLayout();

        return new WeakReference(element);
    }

    private static void CollectAll()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>
    /// 取元素渲染结果中某个像素的亮度（0-255），用于判断遮罩是否真的生效。
    /// </summary>
    private static int GetLuminance(FrameworkElement root, int x, int y)
    {
        var width = Math.Max(1, (int)root.ActualWidth);
        var height = Math.Max(1, (int)root.ActualHeight);

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(root);

        var pixel = new byte[4];
        bitmap.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);

        return (pixel[0] + pixel[1] + pixel[2]) / 3;
    }

    private async Task VerifyWindowChrome()
    {
        var chrome = WindowChrome.GetWindowChrome(this);
        if (chrome is null || Math.Abs(chrome.CaptionHeight - CaptionHeight) > 0.01)
            throw new InvalidOperationException("WindowChrome caption height is not synchronized.");

        if (GetTemplateChild("PART_MinimizeButton") is not Button minimizeButton ||
            GetTemplateChild("PART_MaximizeButton") is not Button maximizeButton ||
            GetTemplateChild("PART_CloseButton") is not Button closeButton)
            throw new InvalidOperationException("Window caption buttons are missing.");

        if (!WindowChrome.GetIsHitTestVisibleInChrome(minimizeButton) ||
            !WindowChrome.GetIsHitTestVisibleInChrome(maximizeButton) ||
            !WindowChrome.GetIsHitTestVisibleInChrome(closeButton))
            throw new InvalidOperationException("Window caption buttons are not interactive in the chrome area.");

        await VerifyCaptionModeToggle();
        SaveElementImage(this, "demo-window-chrome.png");
        var originalState = WindowState;
        try
        {
            maximizeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await WaitForWindowState(WindowState.Maximized);
            maximizeButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await WaitForWindowState(WindowState.Normal);
        }
        finally
        {
            WindowState = originalState;
            UpdateLayout();
        }
    }

    /// <summary>
    /// 运行中切换「系统标题栏 / 自定义标题栏」：窗口样式位、自绘标题栏显隐、WindowChrome 都要跟着变。
    /// </summary>
    private static double ScrollProgress(ScrollViewer viewer)
        => viewer.ScrollableHeight > 0 ? viewer.VerticalOffset / viewer.ScrollableHeight : 0d;

    /// <summary>
    /// 卡片阴影开关：阴影是单独一层 ShadowBorder（模糊投影），Always 常显，Hover 只在鼠标悬停时显，Never 不显。
    /// </summary>
    private void VerifyCardShadow()
    {
        foreach (var (shadow, expectVisible) in new[]
                 {
                     (VCardShadow.Always, true),
                     (VCardShadow.Hover, false),
                     (VCardShadow.Never, false)
                 })
        {
            // 关掉命中测试：自动化环境里鼠标可能正好停在卡片上，Hover 那张必须按「没悬停」算
            var card = new VCard { Width = 240, Shadow = shadow, Content = "阴影检查", IsHitTestVisible = false };
            var host = FindVisualChild<UniformGrid>((DependencyObject)ContentHost.Content!, _ => true);
            if (host is null)
                throw new InvalidOperationException("Card page shadow examples were not rendered.");

            host.Children.Add(card);
            UpdateLayout();

            var shadowBorder = card.Template?.FindName("ShadowBorder", card) as Border;
            var visible = shadowBorder?.Visibility == Visibility.Visible;
            if (visible != expectVisible)
                throw new InvalidOperationException(
                    $"VCard Shadow={shadow} shadow layer mismatch: expected visible={expectVisible}, got {visible}.");

            host.Children.Remove(card);
        }

        // 页面里三张示例卡都在，并且各自带着对应的开关
        if (ContentHost.Content is not CardPage page)
            return;
        foreach (var shadow in new[] { VCardShadow.Always, VCardShadow.Hover, VCardShadow.Never })
        {
            if (FindVisualChild<VCard>(page, card => card.Shadow == shadow) is null)
                throw new InvalidOperationException($"Card page is missing the Shadow={shadow} example.");
        }
    }

    private async Task VerifyCaptionModeToggle()
    {
        const int GwlStyle = -16;
        const long WsCaption = 0x00C00000;
        var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;

        try
        {
            UseSystemCaption = true;
            await Task.Delay(150);
            UpdateLayout();
            var systemStyle = Native.GetWindowLong(handle, GwlStyle) & WsCaption;
            if (systemStyle != WsCaption)
                throw new InvalidOperationException($"System caption was not applied: WS_CAPTION={systemStyle}.");
            if (WindowChrome.GetWindowChrome(this) is not null)
                throw new InvalidOperationException("WindowChrome should be removed in system caption mode.");
            if (Template.FindName("CaptionBorder", this) is FrameworkElement { Visibility: not Visibility.Collapsed })
                throw new InvalidOperationException("Custom caption bar should be hidden in system caption mode.");

            UseSystemCaption = false;
            await Task.Delay(150);
            UpdateLayout();
            var customStyle = Native.GetWindowLong(handle, GwlStyle) & WsCaption;
            if (customStyle != 0)
                throw new InvalidOperationException($"Custom caption was not applied: WS_CAPTION={customStyle}.");
            if (WindowChrome.GetWindowChrome(this) is null)
                throw new InvalidOperationException("WindowChrome should be restored in custom caption mode.");
            if (Template.FindName("CaptionBorder", this) is not FrameworkElement { Visibility: Visibility.Visible })
                throw new InvalidOperationException("Custom caption bar should be visible in custom caption mode.");
        }
        finally
        {
            UseSystemCaption = false;
        }
    }

    /// <summary>
    /// 取已渲染位图上单个像素的 BGRA 值，越界时返回透明。
    /// </summary>
    private static byte[] SamplePixel(BitmapSource bitmap, double x, double y)
    {
        var pixel = new byte[4];
        var px = (int)Math.Round(x);
        var py = (int)Math.Round(y);
        if (px < 0 || py < 0 || px >= bitmap.PixelWidth || py >= bitmap.PixelHeight)
            return pixel;

        bitmap.CopyPixels(new Int32Rect(px, py, 1, 1), pixel, 4, 0);
        return pixel;
    }

    private static class Native
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    }

    private async Task WaitForWindowState(WindowState expected)
    {
        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (WindowState != expected && DateTime.UtcNow < deadline)
            await Task.Delay(20);
        if (WindowState != expected)
            throw new InvalidOperationException($"Window state did not become {expected}.");
    }

    /// <summary>
    /// 校验自定义标题栏窗口：最大化/还原/关闭三个按钮的行为，以及最大化后图标切换。
    /// </summary>
    private void VerifyChromeWindow()
    {
        var window = new CustomChromeWindow();
        window.Show();
        window.UpdateLayout();

        if (window.WindowState != WindowState.Normal)
            throw new InvalidOperationException($"Chrome window should start normal: {window.WindowState}");

        SaveElementImage(window, "demo-chrome-window.png");

        window.MaxButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        window.UpdateLayout();

        if (window.WindowState != WindowState.Maximized)
            throw new InvalidOperationException($"Maximize failed: {window.WindowState}");

        if (!Equals(window.MaxButton.ToolTip, "还原"))
            throw new InvalidOperationException($"Maximize icon did not switch: {window.MaxButton.ToolTip}");

        window.MaxButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        window.UpdateLayout();

        if (window.WindowState != WindowState.Normal)
            throw new InvalidOperationException($"Restore failed: {window.WindowState}");

        if (!Equals(window.MaxButton.ToolTip, "最大化"))
            throw new InvalidOperationException($"Restore icon did not switch back: {window.MaxButton.ToolTip}");

        window.CloseButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

        if (window.IsVisible)
            throw new InvalidOperationException("Chrome window did not close");
    }

    /// <summary>
    /// 校验下拉项的内边距真的生效：文字不能贴着高亮块边缘。
    /// </summary>
    private void VerifySelectItemPadding()
    {
        var page = (SelectPage)ContentHost.Content;
        var select = page.CitySelect;

        select.IsDropDownOpen = true;
        UpdateLayout();

        if (select.Template.FindName("Popup", select) is not Popup { Child: FrameworkElement dropDown })
            throw new InvalidOperationException("Select dropdown was not opened");

        var item = FindVisualChild<System.Windows.Controls.ComboBoxItem>(dropDown)
            ?? throw new InvalidOperationException("No dropdown item found");

        var contentPresenter = FindVisualChild<ContentPresenter>(item)
            ?? throw new InvalidOperationException("No item content presenter found");

        // 内容相对列表容器至少要有 10px 缩进（4px 外边距 + 14px 内边距）
        var offset = contentPresenter.TransformToAncestor(dropDown)
            .TransformBounds(new Rect(0, 0, contentPresenter.ActualWidth, 1)).Left;

        if (offset < 10)
            throw new InvalidOperationException(
                $"Select item text is not indented (padding ignored): offset={offset:F1}");

        SaveScaledImage(dropDown, "demo-select-open.png", 2);

        select.IsDropDownOpen = false;
        UpdateLayout();
    }

    /// <summary>
    /// 下拉必须虚拟化：5000 条选项时只应该生成视口里的那十几个容器。
    /// </summary>
    private async Task VerifySelectVirtualization()
    {
        var select = new VSelect { Width = 200 };
        for (var i = 0; i < 5000; i++)
            select.Items.Add(new VSelectItem { Label = $"选项 {i}", Value = i });

        var host = FindVisualChild<StackPanel>((DependencyObject)ContentHost.Content!, _ => true)
                   ?? throw new InvalidOperationException("No host panel for the virtualization check");
        host.Children.Add(select);
        UpdateLayout();

        select.IsDropDownOpen = true;
        UpdateLayout();
        // 弹层是独立窗口，布局要等它自己那一轮；虚拟化面板要有视口尺寸才会生成容器
        await Task.Delay(300);
        UpdateLayout();

        // 数一下下拉里真正生成了多少个容器：虚拟化后只会有视口里的十几个
        var dropDown = (select.Template.FindName("Popup", select) as Popup)?.Child as DependencyObject
                       ?? throw new InvalidOperationException("Select dropdown was not opened");
        var containers = FindVisualChildren<System.Windows.Controls.ComboBoxItem>(dropDown).Count();
        if (containers == 0)
            throw new InvalidOperationException("Dropdown did not render any item");
        if (containers > 200)
            throw new InvalidOperationException(
                $"Dropdown is not virtualized: {containers} containers were generated for {select.Items.Count} items");

        select.IsDropDownOpen = false;
        host.Children.Remove(select);
        UpdateLayout();
    }

    private void VerifyThemes()
    {
        var lightSurface = (Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush)?.Color;
        ThemeSelector.SelectedValue = "Dark";
        UpdateLayout();
        var darkSurface = (Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush)?.Color;
        if (ThemeManager.CurrentTheme != ThemeMode.Dark || darkSurface is null || darkSurface == lightSurface)
            throw new InvalidOperationException("Dark theme was not applied at runtime");
        SaveImage("demo-dark.png");

        SelectPage("table");
        UpdateLayout();
        ThemeSelector.SelectedValue = "HighContrast";
        UpdateLayout();
        if (ThemeManager.CurrentTheme != ThemeMode.HighContrast)
            throw new InvalidOperationException("High contrast theme was not applied at runtime");
        SaveImage("demo-high-contrast.png");

        // 新增的四套配色：切过去主色和填充色必须变（浅色配色的表面都是白的，不能拿表面判断）
        var lightPrimary = (Application.Current.TryFindResource("VicowayPrimaryBrush") as SolidColorBrush)?.Color;
        var lightFill = (Application.Current.TryFindResource("VicowayFillBrush") as SolidColorBrush)?.Color;
        foreach (var mode in new[] { ThemeMode.Warm, ThemeMode.Forest, ThemeMode.Nord, ThemeMode.Mono })
        {
            ThemeManager.ApplyTheme(mode);
            UpdateLayout();
            var primary = (Application.Current.TryFindResource("VicowayPrimaryBrush") as SolidColorBrush)?.Color;
            var fill = (Application.Current.TryFindResource("VicowayFillBrush") as SolidColorBrush)?.Color;
            if (ThemeManager.CurrentTheme != mode || primary is null || fill is null ||
                primary == lightPrimary || fill == lightFill)
                throw new InvalidOperationException($"{mode} palette was not applied at runtime");
        }

        ThemeSelector.SelectedValue = "Light";
        UpdateLayout();
        if (ThemeManager.CurrentTheme != ThemeMode.Light)
            throw new InvalidOperationException("Light theme was not restored");
        if ((Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush)?.Color != lightSurface)
            throw new InvalidOperationException("Light palette was not restored");

        // 玻璃质感：和配色正交，开关都要干净
        var before = Application.Current.Resources.MergedDictionaries.Count;
        ThemeManager.ApplyGlass(GlassOptions.Standard, GlassBackdrop.Aurora);
        UpdateLayout();
        if (ThemeManager.CurrentGlass is null)
            throw new InvalidOperationException("Glass was not applied");
        var glassSurface = Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush;
        if (glassSurface is null || glassSurface.Color.A == 255)
            throw new InvalidOperationException("Glass did not make the surface translucent");
        if (Application.Current.TryFindResource("VicowayGlassBackdropBrush") is not DrawingBrush)
            throw new InvalidOperationException("Glass backdrop brush was not provided");
        if (!HasMerged("/Themes/Glass.xaml"))
            throw new InvalidOperationException("Glass.xaml was not merged");
        SaveImage("demo-glass.png");

        // 深色配色 + 玻璃 = 深色玻璃：表面应当是半透明的深色
        ThemeManager.ApplyTheme(ThemeMode.Dark);
        UpdateLayout();
        var darkGlass = Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush;
        if (darkGlass is null || darkGlass.Color.A == 255 || Luminance(darkGlass.Color) > 0.6)
            throw new InvalidOperationException("Dark palette + glass did not produce a translucent dark surface");
        SaveImage("demo-glass-dark.png");

        ThemeManager.ApplyTheme(ThemeMode.Light);
        ThemeManager.ApplyGlass(null);
        UpdateLayout();
        if (ThemeManager.CurrentGlass is not null)
            throw new InvalidOperationException("Glass was not turned off");
        if (HasMerged("/Themes/Glass.xaml") || HasMerged("/Themes/Generic.xaml"))
            throw new InvalidOperationException("Glass dictionaries were not removed");
        if (Application.Current.Resources.MergedDictionaries.Count != before)
            throw new InvalidOperationException(
                $"Merged dictionary count did not return to the original: {before} -> {Application.Current.Resources.MergedDictionaries.Count}");
        if ((Application.Current.TryFindResource("VicowaySurfaceBrush") as SolidColorBrush)?.Color != lightSurface)
            throw new InvalidOperationException("Surface token was not restored after leaving glass");
    }

    private static bool HasMerged(string suffix)
        => Application.Current.Resources.MergedDictionaries.Any(dictionary =>
            dictionary.Source?.OriginalString.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) == true);

    private static double Luminance(Color color)
        => (color.R * 0.299 + color.G * 0.587 + color.B * 0.114) / 255;


    /// <summary>
    /// 新增控件（滑块 / 表单 / 树选择）与无障碍名字的回归。
    /// </summary>
    private void VerifyNewControls()
    {
        var host = FindVisualChild<StackPanel>((DependencyObject)ContentHost.Content!, _ => true)
                   ?? throw new InvalidOperationException("No host panel for the new control checks");

        // ---- 滑块：钳制、步长吸附、精度 ----
        var slider = new VSlider { Minimum = 0, Maximum = 100, Step = 10, Width = 200 };
        host.Children.Add(slider);
        UpdateLayout();
        slider.Value = 150;
        if (slider.Value != 100)
            throw new InvalidOperationException($"Slider did not clamp to Maximum: {slider.Value}");
        slider.Value = 44;
        if (slider.Value != 40)
            throw new InvalidOperationException($"Slider did not snap to Step: {slider.Value}");
        slider.Precision = 0;
        slider.Step = 1;
        slider.Value = 33.6;
        if (slider.Value != 34)
            throw new InvalidOperationException($"Slider did not round to Precision: {slider.Value}");
        if (AutomationProperties.GetName(slider) is not { Length: > 0 })
            throw new InvalidOperationException("Slider has no automation name");
        host.Children.Remove(slider);
        UpdateLayout();

        // ---- 表单：规则校验与错误提示 ----
        var form = new VForm { LabelWidth = 90 };
        var nameItem = new VFormItem { Label = "名称", IsRequired = true };
        nameItem.Rules.Add(new VRequiredRule());
        nameItem.Rules.Add(new VLengthRule { Min = 2, Max = 10 });
        var input = new VInput();
        nameItem.Content = input;
        form.Items.Add(nameItem);
        host.Children.Add(form);
        UpdateLayout();

        if (form.Validate() || string.IsNullOrEmpty(nameItem.Error))
            throw new InvalidOperationException("Form did not report the required error");
        if (form.Errors.Count != 1)
            throw new InvalidOperationException($"Form error list mismatch: {form.Errors.Count}");

        input.Text = "a";
        if (form.Validate() || !nameItem.Error.Contains("2"))
            throw new InvalidOperationException($"Form did not report the length error: {nameItem.Error}");

        input.Text = "abc";
        if (!form.Validate() || !string.IsNullOrEmpty(nameItem.Error))
            throw new InvalidOperationException("Form reported an error for a valid value");

        form.ClearErrors();
        if (!string.IsNullOrEmpty(nameItem.Error))
            throw new InvalidOperationException("Form.ClearErrors did not clear the error");
        host.Children.Remove(form);
        UpdateLayout();

        // ---- 树选择：选中节点回填值并收起下拉 ----
        var treeSelect = new VTreeSelect { Width = 240 };
        var root = new VTreeNode("总部", "hq") { IsExpanded = true };
        root.Children.Add(new VTreeNode("研发中心", "rd"));
        treeSelect.ItemsSource = new ObservableCollection<VTreeNode> { root };
        host.Children.Add(treeSelect);
        UpdateLayout();

        if (treeSelect.Template.FindName("PART_Tree", treeSelect) is not VTree tree)
            throw new InvalidOperationException("TreeSelect tree part was not found");
        if (tree.Items.Count != 1 || tree.Items[0] is not TreeViewItem rootItem)
            throw new InvalidOperationException("TreeSelect did not build the tree");
        if (rootItem.Items.Count != 1 || rootItem.Items[0] is not TreeViewItem childItem)
            throw new InvalidOperationException("TreeSelect did not build the child node");

        childItem.IsSelected = true;
        UpdateLayout();
        if (!Equals(treeSelect.SelectedValue, "rd"))
            throw new InvalidOperationException($"TreeSelect did not fill SelectedValue: {treeSelect.SelectedValue}");
        if (treeSelect.Template.FindName("PART_Toggle", treeSelect) is ToggleButton { IsChecked: true })
            throw new InvalidOperationException("TreeSelect did not close the dropdown after selecting");
        host.Children.Remove(treeSelect);
        UpdateLayout();

        // ---- 无障碍：纯图标按钮要有名字 ----
        var picker = ((DatePickerPage)_pages["date-picker"]).FindName("BasicDatePicker") as VDateTimePickerBase;
        if (picker?.Template.FindName("ClearButton", picker) is Button clearButton &&
            string.IsNullOrEmpty(AutomationProperties.GetName(clearButton)))
            throw new InvalidOperationException("Picker clear button has no automation name");

        var rate = ((RatePage)_pages["rate"]).FindName("BasicRate") as VRate;
        if (rate is not null && string.IsNullOrEmpty(AutomationProperties.GetName(rate)))
            throw new InvalidOperationException("Rate has no automation name");
    }

    private void VerifyPagination()
    {
        if (_pages["pagination"].FindName("BasicPagination") is not VPagination pagination)
            throw new InvalidOperationException("Pagination example was not rendered");
        if (pagination.PageCount != 6 || pagination.CurrentPage != 1)
            throw new InvalidOperationException("Pagination initial state is incorrect");

        var nextButton = FindPaginationButton(pagination, "›");
        if (nextButton is null)
            throw new InvalidOperationException("Pagination next button was not rendered");
        nextButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        if (pagination.CurrentPage != 2)
            throw new InvalidOperationException("Pagination next button did not advance the page");

        pagination.CurrentPage = 99;
        if (pagination.CurrentPage != 6)
            throw new InvalidOperationException("Pagination did not clamp CurrentPage");
        pagination.PageSize = 20;
        if (pagination.PageCount != 3 || pagination.CurrentPage > 3)
            throw new InvalidOperationException("Pagination did not recalculate after PageSize changed");
        pagination.CurrentPage = 1;

        if (_pages["pagination"].FindName("FullPagination") is not VPagination fullPagination)
            throw new InvalidOperationException("Full pagination example was not rendered");
        if (fullPagination.PageCount != 20 || !fullPagination.Layout.Contains("sizes") ||
            !fullPagination.Layout.Contains("jumper"))
            throw new InvalidOperationException("Full pagination layout was not applied");
        fullPagination.PageSize = 40;
        if (fullPagination.PageCount != 10)
            throw new InvalidOperationException("Pagination size-change did not recalculate pages");
        if (FindVisualChild<VSelect>(fullPagination, "SizeSelector") is VSelect sizeSelector)
        {
            sizeSelector.SelectedValue = 60;
            if (fullPagination.PageSize != 60 || fullPagination.PageCount != 7)
                throw new InvalidOperationException("Pagination page-size selector did not update PageSize");
        }

        fullPagination.PageSize = 20;
        if (FindVisualChild<TextBox>(fullPagination, "JumperInput") is TextBox jumperInput)
        {
            jumperInput.Text = "12";
            jumperInput.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this),
                Environment.TickCount, Key.Enter)
            {
                RoutedEvent = Keyboard.KeyDownEvent
            });
            if (fullPagination.CurrentPage != 12)
                throw new InvalidOperationException("Pagination jumper did not update CurrentPage");
        }

        fullPagination.CurrentPage = 4;

        VerifyPaginationAdditions();
    }

    /// <summary>
    /// 对齐 Element 新补的能力：直接指定总页数、三种尺寸、自定义翻页内容、layout 靠右与任意顺序。
    /// </summary>
    private void VerifyPaginationAdditions()
    {
        var page = _pages["pagination"];

        // PageCount：显式设置时直接采用，不靠 Total 算；改回 0 恢复自动
        if (page.FindName("PageCountPagination") is not VPagination byCount || byCount.PageCount != 8)
            throw new InvalidOperationException("Pagination PageCount was not applied directly.");
        byCount.CurrentPage = 8;
        byCount.CurrentPage = 99;
        if (byCount.CurrentPage != 8)
            throw new InvalidOperationException("Pagination did not clamp CurrentPage to the explicit PageCount.");
        byCount.Total = 95;
        if (byCount.PageCount != 8)
            throw new InvalidOperationException("Pagination Total should be ignored when PageCount is set explicitly.");
        byCount.PageCount = 0;
        if (byCount.PageCount != 10)
            throw new InvalidOperationException("Pagination did not fall back to Total / PageSize when PageCount was cleared.");
        byCount.PageCount = 8;
        byCount.CurrentPage = 2;

        // 三种尺寸：大号按钮 40，默认 32，小号 28
        var sizePanel = FindVisualChild<StackPanel>(page, panel => panel.Name == "SizeExamplesPanel");
        if (sizePanel is null || sizePanel.Children.Count != 3)
            throw new InvalidOperationException("Pagination size examples were not rendered.");
        var expectedHeights = new[] { 40, 32, 28 };
        for (var i = 0; i < 3; i++)
        {
            var sample = (VPagination)sizePanel.Children[i];
            var button = FindVisualChild<Button>(sample, candidate => candidate.Name == "NextButton");
            if (button is null || Math.Abs(button.ActualHeight - expectedHeights[i]) > 0.5)
                throw new InvalidOperationException(
                    $"Pagination Size={sample.Size} button height is {button?.ActualHeight}, expected {expectedHeights[i]}.");
        }

        // Small 是 Size=Small 的旧写法，两者等价
        var legacy = new VPagination { Total = 30, Layout = "prev, pager, next", Small = true };
        sizePanel.Children.Add(legacy);
        UpdateLayout();
        var legacyButton = FindVisualChild<Button>(legacy, candidate => candidate.Name == "NextButton");
        if (!legacy.IsCompact || legacyButton is null || Math.Abs(legacyButton.ActualHeight - 28) > 0.5)
            throw new InvalidOperationException("Pagination Small=True is no longer equivalent to Size=Small.");
        sizePanel.Children.Remove(legacy);

        // 自定义上一页 / 下一页内容
        if (page.FindName("SlotPagination") is not VPagination slot)
            throw new InvalidOperationException("Pagination slot example was not rendered.");
        if (FindPaginationButton(slot, "上一页") is null || FindPaginationButton(slot, "下一页") is null)
            throw new InvalidOperationException("Pagination PrevContent / NextContent were not applied.");

        // layout 靠右：-> 之后的部件在右侧面板，并且确实贴着右边缘
        if (page.FindName("RightAlignedPagination") is not VPagination rightAligned)
            throw new InvalidOperationException("Pagination right-aligned example was not rendered.");
        var rightPanel = FindVisualChild<StackPanel>(rightAligned, panel => panel.Name == "RightPanel");
        var leftPanel = FindVisualChild<StackPanel>(rightAligned, panel => panel.Name == "LeftPanel");
        var jumper = FindVisualChild<StackPanel>(rightAligned, panel => panel.Name == "JumperPanel");
        var totalText = FindVisualChild<TextBlock>(rightAligned, block => block.Name == "TotalText");
        if (rightPanel is null || leftPanel is null || jumper is null || totalText is null)
            throw new InvalidOperationException("Pagination layout panels were not rendered.");
        if (rightPanel.Children.Count != 1 || !rightPanel.Children.Contains(jumper))
            throw new InvalidOperationException("Pagination did not move the parts after '->' to the right.");
        if (leftPanel.Children.Count != 4 || !leftPanel.Children.Contains(totalText) || leftPanel.Children[0] != totalText)
            throw new InvalidOperationException("Pagination did not keep the declared part order on the left.");
        var rightEdge = rightAligned.TranslatePoint(new Point(rightAligned.ActualWidth, 0), this).X;
        var jumperEdge = jumper.TranslatePoint(new Point(jumper.ActualWidth, 0), this).X;
        if (Math.Abs(rightEdge - jumperEdge) > 1.5)
            throw new InvalidOperationException(
                $"Pagination parts after '->' are not right-aligned: control right={rightEdge}, part right={jumperEdge}.");
        UpdateLayout();
        SaveImage("demo-pagination-right-aligned.png");

        // 任意顺序 + 未在 layout 里出现的部件不显示
        rightAligned.Layout = "jumper, ->, total";
        UpdateLayout();
        if (!leftPanel.Children.Contains(jumper) || rightPanel.Children.Count != 1 || !rightPanel.Children.Contains(totalText))
            throw new InvalidOperationException("Pagination did not re-apply a reordered layout.");
        if (leftPanel.Children.Count != 1)
            throw new InvalidOperationException("Pagination showed parts that are not in the layout.");
        rightAligned.Layout = "total, prev, pager, next, ->, jumper";
        UpdateLayout();
    }

    private void VerifyTable()
    {
        if (_pages["table"].FindName("DemoTable") is not VTable table)
            throw new InvalidOperationException("Table example was not rendered");
        if (table.Items.Count != 5 || table.Columns.Count != 4)
            throw new InvalidOperationException("Table rows or columns were not rendered");
        if (table.GridLinesVisibility.ToString() != "None" || table.ColumnHeaderStyle is null || table.CellStyle is null)
            throw new InvalidOperationException("Table Element style was not applied");

        var page = (TablePage)_pages["table"];
        var styledTable = page.FindName("StyledTable") as VTable;
        if (styledTable is null || styledTable.Items.Count != 5 ||
            !ReferenceEquals(styledTable.HeaderStyle, page.FindResource("DemoTableHeaderStyle")) ||
            !ReferenceEquals(styledTable.ColumnStyle, page.FindResource("DemoColumnStyle")))
            throw new InvalidOperationException(
                $"Table global HeaderStyle or ColumnStyle was not applied: Items={styledTable?.Items.Count}, " +
                $"Header={ReferenceEquals(styledTable?.HeaderStyle, page.FindResource("DemoTableHeaderStyle"))}, " +
                $"Column={ReferenceEquals(styledTable?.ColumnStyle, page.FindResource("DemoColumnStyle"))}");

        var amountColumn = styledTable.Columns[2];
        if (!ReferenceEquals(amountColumn.HeaderStyle, page.FindResource("DemoAmountHeaderStyle")) ||
            !ReferenceEquals(amountColumn.CellStyle, page.FindResource("DemoAmountCellStyle")))
            throw new InvalidOperationException("Table per-column styles were not applied");

        var advanced = page.FindName("AdvancedTable") as VTable;
        if (advanced is null || !advanced.ShowSelectionColumn || !advanced.ShowExpandColumn ||
            !advanced.ShowPagination || !advanced.IsPaginationHostManaged || advanced.FrozenColumnCount != 3 ||
            advanced.TotalCount != 23 || advanced.Items.Count != 5)
            throw new InvalidOperationException("Advanced Table first-phase features were not initialized");

        advanced.SelectAll();
        if (advanced.SelectedItems.Count != 5 || advanced.Columns[0].Header is not VCheckBox { IsChecked: true })
            throw new InvalidOperationException("Table select-all did not synchronize row and header selection");
        advanced.UnselectAll();

        var amountSortColumn = advanced.Columns.OfType<VTableColumn>().Single(column => column.SortMemberPath == "Amount");
        amountSortColumn.SortDirection = ListSortDirection.Ascending;
        var sortHandler = typeof(TablePage).GetMethod("AdvancedTable_Sorting",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        sortHandler!.Invoke(page, new object[] { advanced, new DataGridSortingEventArgs(amountSortColumn) });
        if (advanced.Items[0] is not DemoTableRow firstRow || advanced.Items[1] is not DemoTableRow secondRow ||
            firstRow.Amount <= secondRow.Amount)
            throw new InvalidOperationException("Table sorting did not reorder the full data before paging");

        var cityColumn = advanced.Columns.OfType<VTableColumn>().Single(column => column.SortMemberPath == "City");
        var cityHeader = FindVisualChild<DataGridColumnHeader>(advanced, header => header.Column == cityColumn);
        var filterToggle = cityHeader is null ? null : FindVisualChild<ToggleButton>(cityHeader, toggle => Equals(toggle.ToolTip, "筛选"));
        if (filterToggle is null)
            throw new InvalidOperationException("Table filter header was not rendered");
        filterToggle.IsChecked = true;
        var filterPopup = FindVisualChild<Popup>(cityHeader!);
        if (filterPopup?.Child is not UIElement filterContent || !filterPopup.IsOpen)
            throw new InvalidOperationException($"Table filter popup did not open: Found={filterPopup is not null}");
        var filterItems = FindVisualChild<ItemsControl>(filterContent);
        if (filterItems is null || filterItems.Items.Count != cityColumn.FilterSelections.Count)
            throw new InvalidOperationException(
                $"Table filter options were not bound: Expected={cityColumn.FilterSelections.Count}, Actual={filterItems?.Items.Count ?? 0}");
        var firstFilter = FindVisualChild<VCheckBox>(filterItems);
        if (firstFilter is null)
            throw new InvalidOperationException("Table filter checkbox was not rendered");
        SaveElementImage(filterContent, "demo-table-filter.png");
        firstFilter.IsChecked = true;
        UpdateLayout();
        if (!cityColumn.FilterSelections[0].IsChecked)
            throw new InvalidOperationException("Table filter checkbox did not update FilterSelections");
        filterToggle.IsChecked = false;

        if (advanced.TotalCount != 8 || advanced.Items.Count != 5 ||
            advanced.Items.Cast<DemoTableRow>().Any(row => row.City != "北京"))
            throw new InvalidOperationException("Table header filter did not filter the full data before paging");

        filterToggle.IsChecked = true;
        UpdateLayout();
        var clearButton = FindVisualChild<Button>(filterPopup.Child, button => Equals(button.Content, "清空筛选"));
        if (clearButton?.Tag is not VTableColumn)
            throw new InvalidOperationException("Table filter clear button was not bound to its column");
        clearButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        if (cityColumn.FilterSelections.Any(selection => selection.IsChecked) || advanced.TotalCount != 23)
            throw new InvalidOperationException("Table filter clear button did not clear the active filter");
        filterToggle.IsChecked = false;
        advanced.ClearFilters();
        if (advanced.TotalCount != 23)
            throw new InvalidOperationException("Table ClearFilters did not restore TotalCount");

        advanced.CurrentPage = 2;
        if (advanced.CurrentPage != 2 || advanced.Items.Count != 5)
            throw new InvalidOperationException("Table pagination did not update the current page");
        advanced.CurrentPage = 1;

        var advancedScroll = FindScrollViewer(page);
        if (advanced.ItemContainerGenerator.ContainerFromItem(advanced.Items[0]) is DataGridRow row)
        {
            row.DetailsVisibility = Visibility.Visible;
            if (row.DetailsVisibility != Visibility.Visible)
                throw new InvalidOperationException("Table expandable row did not show details");
            advancedScroll?.ScrollToEnd();
            UpdateLayout();
            SaveImage("demo-table-expanded.png");
            row.DetailsVisibility = Visibility.Collapsed;
            advancedScroll?.ScrollToTop();
        }

        advanced.IsLoading = true;
        if (!advanced.IsLoading || string.IsNullOrEmpty(advanced.EmptyText))
            throw new InvalidOperationException("Table loading/empty state properties were not applied");
        advancedScroll?.ScrollToEnd();
        UpdateLayout();
        SaveImage("demo-table-loading.png");
        advanced.IsLoading = false;
        advancedScroll?.ScrollToTop();
        VerifyFixedActionTable(page);
    }

    private void VerifyFixedActionTable(TablePage page)
    {
        var table = page.FindName("FixedActionTable") as VTable;
        var actionRows = page.FindName("FixedActionRows") as ListBox;
        var amount = page.FindName("FixedAmountColumn") as VTableColumn;
        var precision = page.FindName("AmountPrecisionSelector") as VSelect;
        if (table is null || actionRows is null || amount is null || precision is null)
            throw new InvalidOperationException("Fixed action table was not rendered");
        if (table.ShowSelectionColumn || table.Columns.Count != 7)
            throw new InvalidOperationException("Fixed action table should contain seven data columns and no selection column");
        if (table.HorizontalScrollBarVisibility != ScrollBarVisibility.Auto || table.CanUserReorderColumns)
            throw new InvalidOperationException("Fixed action table was not horizontally scrollable");
        if (actionRows.Items.Count != table.Items.Count ||
            FindVisualChild<VButton>(actionRows, button => Equals(button.Content, "查看")) is null ||
            FindVisualChild<VButton>(actionRows, button => Equals(button.Content, "删除")) is null)
            throw new InvalidOperationException("Fixed action buttons were not rendered at the right edge");
        if (amount.SortDirection != ListSortDirection.Ascending)
            throw new InvalidOperationException("Amount column did not show its initial sort indicator");
        if (amount.ElementStyle?.Setters.OfType<Setter>().Any(setter =>
                setter.Property == TextBlock.TextAlignmentProperty && Equals(setter.Value, TextAlignment.Right)) != true)
            throw new InvalidOperationException("Amount column was not right-aligned");

        precision.SelectedValue = "3";
        UpdateLayout();
        if (amount.Binding is not Binding { StringFormat: "N3" })
            throw new InvalidOperationException("Amount precision selector did not update the column format");
        precision.SelectedValue = "2";
        UpdateLayout();

        table.BringIntoView();
        UpdateLayout();
        var tableScroll = FindVisualChild<ScrollViewer>(table, scroll => scroll.Name == "DG_ScrollViewer");
        var actionScroll = FindVisualChild<ScrollViewer>(actionRows);
        var scrollBar = page.FindName("FixedTableVerticalScrollBar") as ScrollBar;
        var amountHeader = FindVisualChild<DataGridColumnHeader>(table, header => header.Column == amount);
        var headerPresenter = FindVisualChild<DataGridColumnHeadersPresenter>(table, _ => true);
        if (tableScroll is null || actionScroll is null || scrollBar is null || amountHeader is null || headerPresenter is null)
            throw new InvalidOperationException("Fixed table scroll or header parts were not rendered");
        if (table.VerticalScrollBarVisibility != ScrollBarVisibility.Hidden)
            throw new InvalidOperationException("Main table scrollbar should be hidden before the fixed action panel");

        var headerY = amountHeader.TranslatePoint(new Point(), table).Y;
        tableScroll.ScrollToVerticalOffset(48);
        UpdateLayout();
        if (Math.Abs(amountHeader.TranslatePoint(new Point(), table).Y - headerY) > 0.5)
            throw new InvalidOperationException("Table header moved during vertical scrolling");
        // 表格按项滚动（CanContentScroll=True），操作列按像素滚动，偏移量不能直接比，按滚动比例比
        if (Math.Abs(ScrollProgress(actionScroll) - ScrollProgress(tableScroll)) > 0.01)
            throw new InvalidOperationException(
                $"Fixed action rows did not synchronize vertical scrolling: Table={tableScroll.VerticalOffset}/{tableScroll.ScrollableHeight}, Action={actionScroll.VerticalOffset}/{actionScroll.ScrollableHeight}, Rows={actionRows.Items.Count}");
        if (Math.Abs(scrollBar.Value - tableScroll.VerticalOffset) > 0.5)
            throw new InvalidOperationException("Far-right scrollbar did not synchronize with the table");
        scrollBar.Value = scrollBar.Maximum / 2;
        UpdateLayout();
        if (Math.Abs(ScrollProgress(tableScroll) - 0.5) > 0.02 || Math.Abs(ScrollProgress(actionScroll) - 0.5) > 0.02)
            throw new InvalidOperationException(
                $"Far-right scrollbar did not drive the table and action rows: Bar={scrollBar.Value}/{scrollBar.Maximum}, Table={tableScroll.VerticalOffset}/{tableScroll.ScrollableHeight}, Action={actionScroll.VerticalOffset}/{actionScroll.ScrollableHeight}");

        tableScroll.ScrollToHorizontalOffset(tableScroll.ScrollableWidth);
        UpdateLayout();

        // 横向滚动条：必须可见、有高度、滑块有尺寸
        var horizontalBar = FindVisualChild<ScrollBar>(table, bar => bar.Orientation == Orientation.Horizontal);
        var horizontalThumb = horizontalBar is null ? null : FindVisualChild<Thumb>(horizontalBar, _ => true);
        if (horizontalBar is null)
            throw new InvalidOperationException("Fixed table has no horizontal ScrollBar in its template.");
        if (horizontalBar.Visibility != Visibility.Visible || horizontalBar.ActualHeight < 8)
            throw new InvalidOperationException(
                $"Fixed table horizontal ScrollBar is not shown: visibility={horizontalBar.Visibility}, size={horizontalBar.ActualWidth}x{horizontalBar.ActualHeight}, scrollableWidth={tableScroll.ScrollableWidth}, viewport={tableScroll.ViewportWidth}, style={(horizontalBar.Style is null ? "null" : "set")}.");
        if (horizontalThumb is null || horizontalThumb.ActualHeight < 6 || horizontalThumb.ActualWidth <= 0)
            throw new InvalidOperationException(
                $"Fixed table horizontal thumb has no size: {(horizontalThumb is null ? "missing" : horizontalThumb.ActualWidth + "x" + horizontalThumb.ActualHeight)}.");
        SaveElementImage(table, "demo-table-horizontal-check.png");

        // 横向滑块：只画中间 6px 高的一条，必须有宽度；滑块正中画的是滑块颜色
        var horizontalVisual = VisualTreeHelper.GetChild(VisualTreeHelper.GetChild(horizontalThumb, 0), 0) as FrameworkElement;
        if (horizontalVisual is null || horizontalVisual.ActualWidth <= 0 || Math.Abs(horizontalVisual.ActualHeight - 6) > 0.5)
            throw new InvalidOperationException(
                $"Horizontal ScrollBar thumb visual is not painted: {(horizontalVisual is null ? "missing" : horizontalVisual.ActualWidth + "x" + horizontalVisual.ActualHeight)}.");
        var tableBitmap = new RenderTargetBitmap((int)Math.Ceiling(table.ActualWidth), (int)Math.Ceiling(table.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        tableBitmap.Render(table);
        var thumbOrigin = horizontalThumb.TranslatePoint(new Point(0, 0), table);
        var visualCenter = SamplePixel(tableBitmap, thumbOrigin.X + horizontalThumb.ActualWidth / 2, thumbOrigin.Y + horizontalThumb.ActualHeight / 2);
        var expectedThumb = horizontalVisual is Border { Background: SolidColorBrush horizontalBrush }
            ? horizontalBrush.Color
            : default;
        if (Math.Abs(visualCenter[2] - expectedThumb.R) + Math.Abs(visualCenter[1] - expectedThumb.G) + Math.Abs(visualCenter[0] - expectedThumb.B) > 40)
            throw new InvalidOperationException(
                $"Horizontal ScrollBar thumb is not painted in the table: pixel=({visualCenter[2]},{visualCenter[1]},{visualCenter[0]}), expected=({expectedThumb.R},{expectedThumb.G},{expectedThumb.B}).");

        // 行是虚拟化的：前面为了验滚动条把表格滚到了中间，先滚回顶部再取第一行
        tableScroll.ScrollToVerticalOffset(0);
        UpdateLayout();
        var firstRow = table.ItemContainerGenerator.ContainerFromItem(table.Items[0]) as DataGridRow;
        if (firstRow is null)
            throw new InvalidOperationException("Fixed table row was not realized");
        var comparedColumns = 0;
        foreach (var column in table.Columns)
        {
            var header = FindVisualChild<DataGridColumnHeader>(table, item => item.Column == column);
            var cell = FindVisualChild<DataGridCell>(firstRow, item => item.Column == column);
            if (header is null || cell is null)
                continue;
            comparedColumns++;
            if (Math.Abs(header.TranslatePoint(new Point(), table).X - cell.TranslatePoint(new Point(), table).X) > 1.5)
                throw new InvalidOperationException(
                    $"Table header and cells are misaligned for column {column.Header}: Header={header.TranslatePoint(new Point(), table).X}, Cell={cell.TranslatePoint(new Point(), table).X}");
        }
        if (comparedColumns == 0)
            throw new InvalidOperationException("Table header and cells could not be compared");
        SaveImage("demo-table-fixed-actions.png");

        // 全局细滚动条：轨道 12px 宽（点击热区），而不是系统默认的 17px
        var thinBar = FindVisualChild<ScrollBar>(page, bar => bar.Orientation == Orientation.Vertical && bar.IsVisible);
        if (thinBar is null)
            throw new InvalidOperationException("No visible vertical ScrollBar was found on the table page.");
        if (Math.Abs(thinBar.ActualWidth - 12) > 0.5)
            throw new InvalidOperationException($"ScrollBar is not using the thin style: width={thinBar.ActualWidth}.");

        // 滑块：热区占满整个轨道宽度（好点中），但只画中间 6px
        var thinThumb = FindVisualChild<Thumb>(thinBar, _ => true);
        if (thinThumb is null || thinThumb.ActualHeight <= 0)
            throw new InvalidOperationException("ScrollBar thumb is missing.");
        if (Math.Abs(thinThumb.ActualWidth - thinBar.ActualWidth) > 0.5)
            throw new InvalidOperationException(
                $"ScrollBar thumb hit area is narrower than the track: thumb={thinThumb.ActualWidth}, track={thinBar.ActualWidth}.");
        if (thinThumb.Template is null || VisualTreeHelper.GetChildrenCount(thinThumb) != 1 ||
            VisualTreeHelper.GetChild(thinThumb, 0) is not Grid { Background: SolidColorBrush { Color.A: 0 } } ||
            VisualTreeHelper.GetChildrenCount(VisualTreeHelper.GetChild(thinThumb, 0)) != 1 ||
            VisualTreeHelper.GetChild(VisualTreeHelper.GetChild(thinThumb, 0), 0) is not Border { Background: SolidColorBrush { Color.A: > 0 } thumbBrush } visual ||
            Math.Abs(visual.ActualWidth - 6) > 0.5)
            throw new InvalidOperationException(
                $"ScrollBar thumb should be a transparent hit area with a 6px visual: {(thinThumb.Template is null ? "no template" : "wrong template")}.");

        // 整页渲染后：滑块正中是滑块颜色，轨道边缘（热区里但细条外）透出的是页面底色而不是滑块色，说明只画了 6px
        var pageBitmap = new RenderTargetBitmap((int)Math.Ceiling(page.ActualWidth), (int)Math.Ceiling(page.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        pageBitmap.Render(page);
        var thumbCenterY = (int)Math.Ceiling(thinThumb.TranslatePoint(new Point(0, thinThumb.ActualHeight / 2), page).Y);
        var barLeft = (int)Math.Floor(thinBar.TranslatePoint(new Point(0, 0), page).X);
        var center = SamplePixel(pageBitmap, barLeft + thinBar.ActualWidth / 2, thumbCenterY);
        var edge = SamplePixel(pageBitmap, barLeft + 1, thumbCenterY);
        var expected = thumbBrush.Color;
        if (Math.Abs(center[2] - expected.R) + Math.Abs(center[1] - expected.G) + Math.Abs(center[0] - expected.B) > 24)
            throw new InvalidOperationException(
                $"ScrollBar thumb is not painted at its center: pixel=({center[2]},{center[1]},{center[0]}), expected=({expected.R},{expected.G},{expected.B}).");
        if (Math.Abs(edge[2] - expected.R) + Math.Abs(edge[1] - expected.G) + Math.Abs(edge[0] - expected.B) <= 24)
            throw new InvalidOperationException(
                $"ScrollBar track edge is painted in the thumb colour: the visual is wider than 6px (edge=({edge[2]},{edge[1]},{edge[0]})).");

        tableScroll.ScrollToHorizontalOffset(0);
        tableScroll.ScrollToVerticalOffset(0);
        UpdateLayout();
    }

    private static T? FindVisualChild<T>(DependencyObject parent, Func<T, bool> predicate) where T : FrameworkElement
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T result && predicate(result))
                return result;
            var nested = FindVisualChild(child, predicate);
            if (nested is not null)
                return nested;
        }

        return null;
    }

    private static ScrollViewer? FindScrollViewer(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is ScrollViewer scrollViewer)
                return scrollViewer;
            var result = FindScrollViewer(child);
            if (result is not null)
                return result;
        }

        return null;
    }

    private static Button? FindPaginationButton(DependencyObject parent, string content)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Button button && Equals(button.Content, content))
                return button;
            var result = FindPaginationButton(child, content);
            if (result is not null)
                return result;
        }

        return null;
    }

    private async Task VerifyNewComponents()
    {
        var tagPage = (TagPage)_pages["tag"];
        if (tagPage.FindName("ClosableTags") is WrapPanel { Children.Count: > 1 } tags &&
            tags.Children[0] is VTag tag && FindVisualChild<Button>(tag, "PART_CloseButton") is Button closeButton)
        {
            var count = tags.Children.Count;
            closeButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            if (tags.Children.Count != count - 1)
                throw new InvalidOperationException("Tag close button did not remove the tag");
        }
        else
        {
            throw new InvalidOperationException("Closable Tag was not rendered");
        }

        var numberPage = (InputNumberPage)_pages["input-number"];
        if (numberPage.FindName("BasicNumber") is not VInputNumber number ||
            FindVisualChild<Button>(number, "PART_IncreaseButton") is not Button increaseButton)
            throw new InvalidOperationException("InputNumber was not rendered");
        number.Step = 2;
        increaseButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        if (number.Value != 7)
            throw new InvalidOperationException("InputNumber increase button did not apply Step");
        number.Value = 5;
        number.Step = 1;
        var rangedNumber = new VInputNumber { Value = 5, Minimum = 0, Maximum = 10, Precision = 2 };
        rangedNumber.Value = 99;
        if (rangedNumber.Value != 10)
            throw new InvalidOperationException("InputNumber Maximum was not applied");
        rangedNumber.Minimum = 8;
        if (rangedNumber.Value != 8)
            throw new InvalidOperationException($"InputNumber Minimum did not coerce Value: {rangedNumber.Value}");

        SelectPage("time-picker");
        UpdateLayout();
        await VerifyPicker(_pages["time-picker"], "BasicTimePicker", new DateTime(2026, 11, 30, 9, 30, 0));
        SelectPage("date-picker");
        UpdateLayout();
        await VerifyPicker(_pages["date-picker"], "BasicDatePicker", new DateTime(2026, 11, 30));
        SelectPage("datetime-picker");
        UpdateLayout();
        await VerifyPicker(_pages["datetime-picker"], "BasicDateTimePicker", new DateTime(2026, 11, 30, 9, 30, 0));
        // 下面两个测试要点真实的下拉和日历格子，选择器必须在画面上
        SelectPage("time-picker");
        UpdateLayout();
        await VerifyTimePanel(_pages["time-picker"], "BasicTimePicker");
        await VerifyTimePickerAdditions();
        SelectPage("datetime-picker");
        UpdateLayout();
        await VerifyTimePanel(_pages["datetime-picker"], "BasicDateTimePicker");
        await VerifyPickerDateClickCloses(_pages["datetime-picker"], "BasicDateTimePicker", new DateTime(2026, 11, 30));
        SelectPage("date-picker");
        UpdateLayout();
        await VerifyPickerDateClickCloses(_pages["date-picker"], "BasicDatePicker", new DateTime(2026, 11, 30));
        await VerifyPickerUnits();
        SelectPage("date-range-picker");
        UpdateLayout();
        await VerifyRangePickers();
        SelectPage("upload");
        UpdateLayout();
        var uploadPage = (UploadPage)_pages["upload"];
        var upload = FindVisualChild<VUpload>(uploadPage);
        if (upload is null)
            throw new InvalidOperationException("Upload was not rendered");

        var tempDirectory = Path.Combine(Path.GetTempPath(), "element-ui-upload-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDirectory);
        try
        {
            var paths = Enumerable.Range(1, 4)
                .Select(index => Path.Combine(tempDirectory, $"demo-{index}.txt"))
                .Append(Path.Combine(tempDirectory, "demo.pdf"))
                .ToArray();
            foreach (var path in paths)
                File.WriteAllText(path, "demo");
            var addFiles = typeof(VUpload).GetMethod("AddFilesAndUpload",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            addFiles!.Invoke(upload, new object[] { paths });
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (upload.Files.Any(file => file.Status is VUploadFile.PendingStatus or VUploadFile.UploadingStatus) &&
                   DateTime.UtcNow < deadline)
                await Task.Delay(50);
            if (upload.Files.Count != 3 || upload.Files.Any(file => file.Status != VUploadFile.SuccessStatus))
            {
                var states = string.Join(", ", upload.Files.Select(file => $"{file.Name}:{file.Status}"));
                throw new InvalidOperationException(
                    $"Upload accept, limit or auto-upload behavior failed: Count={upload.Files.Count}, Files=[{states}]");
            }
            var file = upload.Files[0];
            upload.RemoveCommand.Execute(file);
            if (upload.Files.Contains(file))
                throw new InvalidOperationException("Upload remove command did not remove the file");
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    private static async Task VerifyPicker(ExamplePage page, string name, DateTime value)
    {
        if (page.FindName(name) is not VDateTimePickerBase picker ||
            FindVisualChild<TextBox>(picker, "Input") is not TextBox input ||
            FindVisualChild<Popup>(picker, "Popup") is not Popup popup)
            throw new InvalidOperationException($"{name} was not rendered");

        picker.SelectedDate = null;
        picker.SelectedDate = value;
        if (picker.SelectedDate != value || input.Text != value.ToString(picker.Format))
            throw new InvalidOperationException($"{name} did not separate SelectedDate from display Format");

        if (FindVisualChild<System.Windows.Controls.Calendar>(picker, "Calendar") is { } calendar &&
            picker is not VTimePicker)
        {
            var date = value.AddDays(1);
            calendar.SelectedDate = date;
            if (picker.SelectedDate?.Date != date.Date)
                throw new InvalidOperationException($"{name} calendar selection did not update SelectedDate");
        }

        if (FindVisualChild<Button>(picker, "ClearButton") is Button clearButton)
        {
            clearButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            if (picker.SelectedDate is not null)
                throw new InvalidOperationException($"{name} clear button did not clear SelectedDate");
        }

        picker.SelectedDate = value;

        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseDownEvent
        });
        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseUpEvent
        });
        await Task.Delay(50);
        if (!popup.IsOpen)
            throw new InvalidOperationException($"{name} input click did not keep the popup open");

        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseDownEvent
        });
        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseUpEvent
        });
        await Task.Delay(25);
        if (!popup.IsOpen)
            throw new InvalidOperationException($"{name} repeated input click toggled the popup closed");

        page.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseDownEvent
        });
        if (popup.IsOpen)
            throw new InvalidOperationException($"{name} outside click did not close the popup");

        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseDownEvent
        });
        input.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseUpEvent
        });
        await Task.Delay(25);
        if (!popup.IsOpen)
            throw new InvalidOperationException($"{name} input click did not reopen the popup");

        input.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(input),
            Environment.TickCount, Key.Escape)
        {
            RoutedEvent = Keyboard.KeyDownEvent
        });
        if (popup.IsOpen)
            throw new InvalidOperationException($"{name} Escape key did not close the popup");
    }

    /// <summary>
    /// 时间面板：滚动三列 → 点「确定」才落地 → 点「取消」丢弃。
    /// </summary>
    private static async Task VerifyTimePanel(ExamplePage page, string name)
    {
        if (page.FindName(name) is not VDateTimePickerBase picker ||
            FindVisualChild<Popup>(picker, "Popup") is not Popup popup ||
            FindVisualChild<ToggleButton>(picker, "Toggle") is not ToggleButton toggle)
            throw new InvalidOperationException($"{name} was not rendered");

        await OpenPickerPanelAsync(popup, toggle, name);

        if (picker.Template.FindName("TimeSpinner", picker) is null)
            throw new InvalidOperationException($"{name} picker.template cannot resolve TimeSpinner");

        if (TimeSpinnerOf(picker) is not { } spinner)
            throw new InvalidOperationException($"{name} time panel was not rendered");

        // 滚轮列就是 ListBox，设置选中项等价于用户滚动
        SelectTimeColumn(spinner, "PART_HourList", 13, name);
        SelectTimeColumn(spinner, "PART_MinuteList", 25, name);
        SelectTimeColumn(spinner, "PART_SecondList", 47, name);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (spinner.Time != new TimeSpan(13, 25, 47))
            throw new InvalidOperationException($"{name} spinner time mismatch: {spinner.Time}");

        // 滚动本身不该改值，点「确定」才落地
        if (picker.SelectedDate is { } live && live.TimeOfDay == new TimeSpan(13, 25, 47))
            throw new InvalidOperationException($"{name} spinner applied the value before confirm");

        if (spinner.Template.FindName("PART_Confirm", spinner) is not Button confirm)
            throw new InvalidOperationException($"{name} confirm button was not rendered");

        var confirmedFired = false;
        spinner.Confirmed += (_, _) => confirmedFired = true;

        // 模板里的 Button 用真实鼠标模拟点不动（ButtonState 取的是物理鼠标状态），直接触发 Click
        confirm.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        if (!confirmedFired)
            throw new InvalidOperationException($"{name} panel Confirmed event did not fire");

        for (var attempt = 0; attempt < 30 && popup.IsOpen; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (picker.SelectedDate is not { Hour: 13, Minute: 25, Second: 47 })
            throw new InvalidOperationException($"{name} confirm did not apply the time: {picker.SelectedDate:HH:mm:ss}");
        if (popup.IsOpen)
            throw new InvalidOperationException($"{name} confirm did not close the popup");

        // 取消：改完直接扔掉
        var before = picker.SelectedDate;
        await OpenPickerPanelAsync(popup, toggle, name);
        SelectTimeColumn(spinner, "PART_HourList", 8, name);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (spinner.Template.FindName("PART_Cancel", spinner) is not Button cancelButton)
            throw new InvalidOperationException($"{name} cancel button was not rendered");

        cancelButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        for (var attempt = 0; attempt < 30 && popup.IsOpen; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (popup.IsOpen)
            throw new InvalidOperationException($"{name} cancel did not close the popup");
        if (picker.SelectedDate != before)
            throw new InvalidOperationException($"{name} cancel still applied the change: {picker.SelectedDate:HH:mm:ss}");
    }

    private static async Task OpenPickerPanelAsync(Popup popup, ToggleButton toggle, string name)
    {
        // 上一个测试刚按 Esc 关了面板，淡出动画没放完时立刻再开会没反应
        for (var attempt = 0; attempt < 60 && (popup.IsOpen || toggle.IsChecked == true); attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (popup.IsOpen)
            toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

        for (var attempt = 0; attempt < 60 && !popup.IsOpen; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (!popup.IsOpen)
            throw new InvalidOperationException($"{name} popup did not open");
    }

    private static VTimePanel? TimeSpinnerOf(VDateTimePickerBase picker)
        => PickerPanelContent(picker) is DependencyObject panel
            ? FindVisualChild<VTimePanel>(panel, "TimeSpinner")
            : null;

    private static void SelectTimeColumn(VTimePanel panel, string part, int value, string name)
    {
        if (panel.Template.FindName(part, panel) is not ListBox list)
            throw new InvalidOperationException($"{name} {part} was not rendered");

        list.SelectedIndex = value;
    }

    /// <summary>
    /// 日期选择器点了一个日期之后下拉应该收起。
    /// </summary>
    private static async Task VerifyPickerDateClickCloses(ExamplePage page, string name, DateTime expected)
    {
        if (page.FindName(name) is not VDateTimePickerBase picker ||
            FindVisualChild<Popup>(picker, "Popup") is not Popup popup ||
            FindVisualChild<ToggleButton>(picker, "Toggle") is not ToggleButton toggle)
            throw new InvalidOperationException($"{name} was not rendered");

        picker.SelectedDate = expected.AddDays(-20);
        if (popup.IsOpen)
            toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        if (!popup.IsOpen || popup.Child is not DependencyObject panel)
            throw new InvalidOperationException($"{name} popup did not open");
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        // 面板内容挂在 Popup 的逻辑树下；日期格子的 DataContext 就是那一天
        if (FindVisualChild<CalendarDayButton>(panel, day => day.DataContext is DateTime date && date == expected.Date)
            is not CalendarDayButton day)
            throw new InvalidOperationException($"{name} month was not displayed");

        // 真实的点击：带隧道阶段（输入框和窗口都挂在 Preview 事件上），再冒泡到日历
        RaiseClick(day);
        for (var attempt = 0; attempt < 20 && popup.IsOpen; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (picker.SelectedDate?.Date != expected.Date)
            throw new InvalidOperationException($"{name} day click did not select {expected:yyyy-MM-dd}: {picker.SelectedDate}");
        if (popup.IsOpen)
            throw new InvalidOperationException($"{name} popup did not close after a day was picked");
    }

    /// <summary>
    /// 模拟一次完整的鼠标左键点击：先隧道（Preview）再冒泡。
    /// </summary>
    private static void RaiseClick(UIElement target)
    {
        target.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseDownEvent
        });
        target.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = Mouse.PreviewMouseUpEvent
        });
        target.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonDownEvent
        });
        target.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonUpEvent
        });
    }

    private void CapturePickerPopup(VDateTimePickerBase picker, string name)
    {
        if (FindVisualChild<ToggleButton>(picker, "Toggle") is not ToggleButton toggle ||
            FindVisualChild<Popup>(picker, "Popup") is not Popup popup)
            throw new InvalidOperationException("Picker popup parts were not rendered");

        if (popup.IsOpen)
            toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        UpdateLayout();
        if (!popup.IsOpen)
            throw new InvalidOperationException("Picker popup did not open");
        if (popup.Child is not UIElement content || content.RenderSize.Width <= 0)
            throw new InvalidOperationException("Picker popup content was not measured");
        SaveElementImage(content, name);
        SaveScaledImage(content, name.Replace(".png", "-zoom.png"), 2);
        if (popup.IsOpen)
            toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    /// <summary>
    /// 周 / 月 / 年选择，和默认显示日期。DatePicker 页已经在画面上。
    /// </summary>
    private async Task VerifyPickerUnits()
    {
        var page = _pages["date-picker"];

        // 周：点周六，值是这一周的第一天，整周都标出来
        var week = (VDatePicker)page.FindName("WeekDatePicker")!;
        var saturday = new DateTime(2026, 11, 28);
        var firstDay = (int)System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
        var weekStart = saturday.AddDays(-(((int)saturday.DayOfWeek - firstDay + 7) % 7));
        week.DefaultValue = new DateTime(2026, 11, 20);
        await OpenPickerPanel(week);
        await ClickPickerDay(week, saturday);
        if (week.SelectedDate != weekStart)
            throw new InvalidOperationException($"WeekPicker picked {week.SelectedDate:yyyy-MM-dd}, expected week start {weekStart:yyyy-MM-dd}");
        if (IsPickerPanelOpen(week))
            throw new InvalidOperationException("WeekPicker popup did not close after a week was picked");

        await OpenPickerPanel(week);
        var monday = FindPickerDay(week, weekStart);
        var middle = FindPickerDay(week, weekStart.AddDays(3));
        if (monday?.Tag as string == "Range" || middle?.Tag as string != "Range")
            throw new InvalidOperationException($"WeekPicker did not highlight the week: first=[{monday?.Tag}] middle=[{middle?.Tag}]");
        ClosePickerPanel(week);

        // 月：选中的是当月 1 号；翻一年再选
        var month = (VDatePicker)page.FindName("MonthDatePicker")!;
        month.SelectedDate = new DateTime(2026, 11, 15);
        await OpenPickerPanel(month);
        await ClickPickerUnit(month, "三月", UnitHost);
        if (month.SelectedDate != new DateTime(2026, 3, 1) || IsPickerPanelOpen(month))
            throw new InvalidOperationException($"MonthPicker picked {month.SelectedDate:yyyy-MM-dd} or did not close");

        await OpenPickerPanel(month);
        if (FindPickerUnitTitle(month, UnitHost) != "2026 年")
            throw new InvalidOperationException($"MonthPicker did not open on the selected year: {FindPickerUnitTitle(month, UnitHost)}");
        ClickPickerUnitNext(month);
        if (FindPickerUnitTitle(month, UnitHost) != "2027 年")
            throw new InvalidOperationException($"MonthPicker next-arrow did not change year: {FindPickerUnitTitle(month, UnitHost)}");
        await ClickPickerUnit(month, "一月", UnitHost);
        if (month.SelectedDate != new DateTime(2027, 1, 1))
            throw new InvalidOperationException($"MonthPicker pick after navigating picked {month.SelectedDate:yyyy-MM-dd}");

        // 年
        var year = (VDatePicker)page.FindName("YearDatePicker")!;
        year.SelectedDate = new DateTime(2026, 5, 20);
        await OpenPickerPanel(year);
        var yearTitle = FindPickerUnitTitle(year, UnitHost);
        if (yearTitle != "2020 年 - 2029 年")
            throw new InvalidOperationException($"YearPicker title was {yearTitle}");
        await ClickPickerUnit(year, "2024", UnitHost);
        if (year.SelectedDate != new DateTime(2024, 1, 1) || IsPickerPanelOpen(year))
            throw new InvalidOperationException($"YearPicker picked {year.SelectedDate:yyyy-MM-dd} or did not close");

        // 默认显示日期：只决定面板显示哪个月，不是选中值
        var defaultValue = (VDatePicker)page.FindName("DefaultDatePicker")!;
        defaultValue.SelectedDate = null;
        await OpenPickerPanel(defaultValue);
        var defaultCalendar = FindVisualChild<System.Windows.Controls.Calendar>(PickerPanelContent(defaultValue)!, "Calendar");
        if (defaultCalendar is null || defaultValue.SelectedDate is not null ||
            defaultCalendar.DisplayDate.Year != 2026 || defaultCalendar.DisplayDate.Month != 5)
            throw new InvalidOperationException("DefaultValue did not become the displayed month without becoming the value");
        await ClickPickerDay(defaultValue, new DateTime(2026, 5, 20));
        if (defaultValue.SelectedDate != new DateTime(2026, 5, 20))
            throw new InvalidOperationException($"DefaultValue picker picked {defaultValue.SelectedDate:yyyy-MM-dd}");

        var defaultTime = (VDateTimePicker)page.FindName("DefaultDateTimePicker")!;
        defaultTime.SelectedDate = null;
        await OpenPickerPanel(defaultTime);
        if (defaultTime.SelectedDate is not null ||
            TimeSpinnerOf(defaultTime)?.Time != new TimeSpan(8, 30, 0))
            throw new InvalidOperationException("DefaultValue time was not shown by the DateTimePicker");
        ClosePickerPanel(defaultTime);
    }

    /// <summary>
    /// 日期 / 日期时间 / 月份范围。DateRangePicker 页已经在画面上。
    /// </summary>
    private async Task VerifyRangePickers()
    {
        var page = _pages["date-range-picker"];

        // 默认显示的起止：标出来，但不是值
        var withDefault = (VDateRangePicker)page.FindName("DefaultDateRangePicker")!;
        var changes = 0;
        withDefault.RangeChanged += (_, _) => changes++;
        await OpenPickerPanel(withDefault);
        if (withDefault.StartDate is not null || withDefault.EndDate is not null)
            throw new InvalidOperationException("DefaultStart/DefaultEnd became the range value");
        if (RangeCalendarMonth(withDefault, right: false) != new DateTime(2026, 11, 1) ||
            RangeCalendarMonth(withDefault, right: true) != new DateTime(2026, 12, 1))
            throw new InvalidOperationException("DefaultStart/DefaultEnd did not set the displayed months");
        if (FindPickerDay(withDefault, new DateTime(2026, 11, 1), false)?.Tag as string == "Range" ||
            FindPickerDay(withDefault, new DateTime(2026, 11, 10), false)?.Tag as string != "Range")
            throw new InvalidOperationException("Default range was not highlighted (solid ends, light middle)");

        await ClickPickerDay(withDefault, new DateTime(2026, 11, 10));
        if (!IsPickerPanelOpen(withDefault) || withDefault.StartDate is not null)
            throw new InvalidOperationException("First range click closed the popup or committed a value");
        await ClickPickerDay(withDefault, new DateTime(2026, 12, 20), right: true);
        if (IsPickerPanelOpen(withDefault) || withDefault.StartDate != new DateTime(2026, 11, 10) ||
            withDefault.EndDate != new DateTime(2026, 12, 20) || changes != 1)
            throw new InvalidOperationException($"Range pick gave {withDefault.StartDate:yyyy-MM-dd}..{withDefault.EndDate:yyyy-MM-dd}, changes={changes}");
        var rangeInput = FindVisualChild<TextBox>(withDefault, "Input");
        if (rangeInput?.Text != "2026-11-10 至 2026-12-20")
            throw new InvalidOperationException($"Range text was [{rangeInput?.Text}]");

        // 从后往前点：先点右边的 12-05，再点左边的 11-20
        await OpenPickerPanel(withDefault);
        await ClickPickerDay(withDefault, new DateTime(2026, 12, 5), right: true);
        await ClickPickerDay(withDefault, new DateTime(2026, 11, 20));
        if (withDefault.StartDate != new DateTime(2026, 11, 20) || withDefault.EndDate != new DateTime(2026, 12, 5) || changes != 2)
            throw new InvalidOperationException($"Reverse range pick gave {withDefault.StartDate:yyyy-MM-dd}..{withDefault.EndDate:yyyy-MM-dd}");

        // 已有值的范围：两栏翻到各自的月份，左边那栏标出这一段
        var withValue = (VDateRangePicker)page.FindName("ValueDateRangePicker")!;
        await OpenPickerPanel(withValue);
        if (RangeCalendarMonth(withValue, right: false) != new DateTime(2026, 11, 1) ||
            RangeCalendarMonth(withValue, right: true) != new DateTime(2026, 12, 1))
            throw new InvalidOperationException("Range with a value did not display its months");
        if (FindPickerDay(withValue, new DateTime(2026, 11, 3), false)?.Tag as string == "Range" ||
            FindPickerDay(withValue, new DateTime(2026, 11, 28), false)?.Tag as string == "Range" ||
            FindPickerDay(withValue, new DateTime(2026, 11, 10), false)?.Tag as string != "Range")
            throw new InvalidOperationException("Range value was not highlighted (solid ends, light middle)");
        ClosePickerPanel(withValue);

        // 日期时间范围：时间带上，开始取左边一栏、结束取右边一栏
        var dateTimeRange = (VDateRangePicker)page.FindName("DateTimeRangePicker")!;
        var today = DateTime.Today;
        var startDay = new DateTime(today.Year, today.Month, 3);
        var endMonth = startDay.AddMonths(1);
        var endDay = new DateTime(endMonth.Year, endMonth.Month, 5);
        await OpenPickerPanel(dateTimeRange);
        SetRangeTime(dateTimeRange, right: false, 9, 30);
        await ClickPickerDay(dateTimeRange, startDay);
        if (!IsPickerPanelOpen(dateTimeRange))
            throw new InvalidOperationException("DateTimeRange first click closed the popup");
        await ClickPickerDay(dateTimeRange, endDay, right: true);
        if (IsPickerPanelOpen(dateTimeRange) || dateTimeRange.StartDate != startDay + new TimeSpan(9, 30, 0) ||
            dateTimeRange.EndDate != endDay)
            throw new InvalidOperationException($"DateTimeRange gave {dateTimeRange.StartDate}..{dateTimeRange.EndDate}");

        // 月份范围：左栏选今年 6 月，右栏选明年 9 月
        var monthRange = (VDateRangePicker)page.FindName("MonthRangePicker")!;
        await OpenPickerPanel(monthRange);
        if (FindPickerUnitTitle(monthRange, RangeStartUnitHost) != today.Year + " 年" ||
            FindPickerUnitTitle(monthRange, RangeEndUnitHost) != (today.Year + 1) + " 年")
            throw new InvalidOperationException($"MonthRange months were [{FindPickerUnitTitle(monthRange, RangeStartUnitHost)}] [{FindPickerUnitTitle(monthRange, RangeEndUnitHost)}]");
        await ClickPickerUnit(monthRange, "六月", RangeStartUnitHost);
        if (!IsPickerPanelOpen(monthRange) || monthRange.StartDate is not null)
            throw new InvalidOperationException("MonthRange first click closed the popup or committed a value");
        await ClickPickerUnit(monthRange, "九月", RangeEndUnitHost);
        if (IsPickerPanelOpen(monthRange) ||
            monthRange.StartDate != new DateTime(today.Year, 6, 1) ||
            monthRange.EndDate != new DateTime(today.Year + 1, 9, 1))
            throw new InvalidOperationException($"MonthRange gave {monthRange.StartDate:yyyy-MM}..{monthRange.EndDate:yyyy-MM}");

        var withYear = (VDateRangePicker)page.FindName("YearMonthRangePicker")!;
        await OpenPickerPanel(withYear);
        if (FindPickerUnitTitle(withYear, RangeStartUnitHost) != "2026 年" || FindPickerUnitTitle(withYear, RangeEndUnitHost) != "2027 年")
            throw new InvalidOperationException("MonthRange with a value did not display its years");
        if (FindPickerUnit(withYear, "五月", RangeStartUnitHost)?.Tag as string != "Selected" ||
            FindPickerUnit(withYear, "二月", RangeStartUnitHost)?.Tag as string == "Selected")
            throw new InvalidOperationException("MonthRange did not highlight the months inside the range");
        ClosePickerPanel(withYear);
    }

    private static async Task OpenPickerPanel(VDateTimePickerBase picker)
    {
        var popup = FindVisualChild<Popup>(picker, "Popup");
        var toggle = FindVisualChild<ToggleButton>(picker, "Toggle");
        if (popup is null || toggle is null)
            throw new InvalidOperationException($"{picker.Name} was not rendered");

        if (popup.IsOpen)
            toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        toggle.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        for (var attempt = 0; attempt < 60 && !popup.IsOpen; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        // 面板排版完才找得到日期格子
        for (var attempt = 0; attempt < 5; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        if (!popup.IsOpen)
            throw new InvalidOperationException($"{picker.Name} popup did not open");
    }

    private static bool IsPickerPanelOpen(VDateTimePickerBase picker)
        => FindVisualChild<Popup>(picker, "Popup")?.IsOpen == true;

    private static void ClosePickerPanel(VDateTimePickerBase picker)
    {
        if (IsPickerPanelOpen(picker))
            FindVisualChild<ToggleButton>(picker, "Toggle")?.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    private static DependencyObject? PickerPanelContent(VDateTimePickerBase picker)
        => FindVisualChild<Popup>(picker, "Popup")?.Child as DependencyObject;

    private static CalendarDayButton? FindPickerDay(VDateTimePickerBase picker, DateTime date, bool right = false)
        => FindVisualChild<CalendarDayButton>(RangeCalendarRoot(picker, right)!, day => day.DataContext is DateTime value && value == date);

    private static DependencyObject? RangeCalendarRoot(VDateTimePickerBase picker, bool right)
    {
        var panel = PickerPanelContent(picker);
        if (panel is null)
            return null;
        // 范围选择器在左右两栏里找；其它类型（包括周选择）在主日历里找
        var calendarName = picker is VDateRangePicker
            ? (right ? "RangeEndCalendar" : "RangeStartCalendar")
            : "Calendar";
        return FindVisualChild<System.Windows.Controls.Calendar>(panel, calendar => calendar.Name == calendarName);
    }

    private static DateTime RangeCalendarMonth(VDateTimePickerBase picker, bool right)
        => FindVisualChild<System.Windows.Controls.Calendar>(PickerPanelContent(picker)!,
            calendar => calendar.Name == (right ? "RangeEndCalendar" : "RangeStartCalendar"))?.DisplayDate
           ?? DateTime.MinValue;

    private static async Task ClickPickerDay(VDateTimePickerBase picker, DateTime date, bool right = false)
    {
        if (FindPickerDay(picker, date, right) is not { } day)
            throw new InvalidOperationException($"{picker.Name}: day {date:yyyy-MM-dd} was not displayed");
        RaiseClick(day);
        // 范围选择推迟一拍才处理点击
        for (var attempt = 0; attempt < 5; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    }

    private const string UnitHost = "UnitHost";
    private const string RangeStartUnitHost = "RangeStartUnitHost";
    private const string RangeEndUnitHost = "RangeEndUnitHost";

    private static Button? FindPickerUnit(VDateTimePickerBase picker, string text, string hostName)
        => FindVisualChild<Button>(UnitHostContent(picker, hostName)!, button => Equals(button.Content, text));

    private static DependencyObject? UnitHostContent(VDateTimePickerBase picker, string hostName)
        => FindVisualChild<ContentControl>(PickerPanelContent(picker)!, control => control.Name == hostName)?.Content as DependencyObject;

    private static string? FindPickerUnitTitle(VDateTimePickerBase picker, string hostName)
        => UnitHostContent(picker, hostName) is { } unit
            ? FindVisualChild<TextBlock>(unit, block => block.FontWeight == FontWeights.SemiBold)?.Text
            : null;

    private static async Task ClickPickerUnit(VDateTimePickerBase picker, string text, string hostName)
    {
        if (FindPickerUnit(picker, text, hostName) is not { } button)
            throw new InvalidOperationException($"{picker.Name}: unit [{text}] was not displayed");
        // 普通按钮的 Click 只认 ClickEvent，模拟鼠标事件不会触发
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        for (var attempt = 0; attempt < 5; attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    }

    /// <summary>点面板右上角的“下一年 / 下一个十年”箭头。</summary>
    private static void ClickPickerUnitNext(VDateTimePickerBase picker)
    {
        var arrows = new List<Button>();
        CollectButtonsWithPath(PickerPanelContent(picker)!, arrows);
        if (arrows.Count < 2)
            throw new InvalidOperationException($"{picker.Name}: navigation arrows were not rendered");
        arrows[1].RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    private static void CollectButtonsWithPath(DependencyObject parent, List<Button> result)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Button { Content: System.Windows.Shapes.Path } button)
                result.Add(button);
            CollectButtonsWithPath(child, result);
        }
    }

    private static void SetRangeTime(VDateTimePickerBase picker, bool right, int hour, int minute)
    {
        // 时间范围用自己那两栏；日期时间范围用日历下面那两行
        var name = picker is VTimeRangePicker
            ? (right ? "TimeRangeEndPanel" : "TimeRangeStartPanel")
            : (right ? "RangeEndTimePanel" : "RangeStartTimePanel");
        var panel = FindVisualChild<StackPanel>(PickerPanelContent(picker)!, row => row.Name == name);
        if (panel is null)
            throw new InvalidOperationException($"{picker.Name}: time row was not rendered");
        var combos = panel.Children.OfType<ComboBox>().ToList();
        // 选项是补零字符串，用索引设置（索引即数值）
        combos[0].SelectedIndex = hour;
        combos[1].SelectedIndex = minute;
    }

    /// <summary>
    /// 时间范围、固定时间点、Format 隐藏单位、默认值。TimePicker 页已经在画面上。
    /// </summary>
    private async Task VerifyTimePickerAdditions()
    {
        var page = _pages["time-picker"];

        // HH:mm 不显示秒和第二个冒号
        var shortPicker = (VTimePicker)page.FindName("ShortTimePicker")!;
        await OpenPickerPanel(shortPicker);
        if (TimeSpinnerOf(shortPicker) is not { ShowHour: true, ShowMinute: true, ShowSecond: false })
            throw new InvalidOperationException("TimePicker Format=HH:mm still shows seconds");
        ClosePickerPanel(shortPicker);

        // 时间范围：改左边的小时直接提交；默认显示的起止只是显示
        var withDefault = (VTimeRangePicker)page.FindName("DefaultTimeRangePicker")!;
        var changes = 0;
        withDefault.RangeChanged += (_, _) => changes++;
        await OpenPickerPanel(withDefault);
        if (withDefault.StartDate is not null || withDefault.EndDate is not null || changes != 0)
            throw new InvalidOperationException("DefaultStart/DefaultEnd became the time range value");
        SetRangeTime(withDefault, right: false, 10, 0);
        if (withDefault.StartDate?.TimeOfDay != new TimeSpan(10, 0, 0) ||
            withDefault.EndDate?.TimeOfDay != new TimeSpan(18, 0, 0) || changes != 1)
            throw new InvalidOperationException($"TimeRange start change gave {withDefault.StartDate:T}..{withDefault.EndDate:T}, changes={changes}");
        SetRangeTime(withDefault, right: true, 12, 30);
        if (withDefault.StartDate?.TimeOfDay != new TimeSpan(10, 0, 0) ||
            withDefault.EndDate?.TimeOfDay != new TimeSpan(12, 30, 0) || changes < 2)
            throw new InvalidOperationException($"TimeRange end change gave {withDefault.StartDate:T}..{withDefault.EndDate:T}");
        var input = FindVisualChild<TextBox>(withDefault, "Input");
        if (input?.Text != "10:00:00 至 12:30:00")
            throw new InvalidOperationException($"TimeRange text was [{input?.Text}]");
        ClosePickerPanel(withDefault);

        var basic = (VTimeRangePicker)page.FindName("BasicTimeRangePicker")!;
        if (basic.StartDate is not null || basic.EndDate is not null || FindVisualChild<TextBox>(basic, "Input")?.Text != "")
            throw new InvalidOperationException("Empty TimeRange is not empty");

        // 固定时间点：默认 08:30 起每 30 分钟到 18:00
        var select = (VTimeSelect)page.FindName("BasicTimeSelect")!;
        var points = select.Items.OfType<ComboBoxItem>().Select(item => item.Content as string).ToList();
        if (points.Count != 20 || points[0] != "08:30" || points[1] != "09:00" || points[19] != "18:00")
            throw new InvalidOperationException($"VTimeSelect points were {points.Count}: [{string.Join(",", points.Take(4))}]..[{points.LastOrDefault()}]");
        select.Value = "09:30";
        if (select.Value != "09:30" || (select.SelectedItem as ComboBoxItem)?.Content as string != "09:30")
            throw new InvalidOperationException("VTimeSelect Value did not select the point");
        select.SelectedIndex = -1;
        if (select.Value is not null || select.SelectedItem is not null)
            throw new InvalidOperationException("VTimeSelect Clear did not clear the value");

        // 限制范围：08:00 之前、20:00 之后的点不可选
        var limited = (VTimeSelect)page.FindName("LimitedTimeSelect")!;
        var disabled = limited.Items.OfType<ComboBoxItem>().Where(item => !item.IsEnabled).Select(item => item.Content as string).ToList();
        var enabledLast = limited.Items.OfType<ComboBoxItem>().Last(item => item.IsEnabled).Content as string;
        // 00:00 到 23:59 每两小时一个：00~06 和 22 不可选，共 5 个
        if (disabled.Count != 5 || disabled[0] != "00:00" || disabled[3] != "06:00" ||
            enabledLast != "20:00" || disabled[4] != "22:00")
            throw new InvalidOperationException($"VTimeSelect MinTime/MaxTime disabled [{string.Join(",", disabled)}], last enabled [{enabledLast}]");

        // 时间选择器的默认值：只决定打开时显示的时间，不是值；只点小时也能得到值
        var withDefaultTime = (VTimePicker)page.FindName("DefaultTimePicker")!;
        await OpenPickerPanel(withDefaultTime);
        if (withDefaultTime.SelectedDate is not null ||
            TimeSpinnerOf(withDefaultTime)?.Time != new TimeSpan(8, 30, 0))
            throw new InvalidOperationException("TimePicker DefaultValue was not shown / became the value");

        // 只改小时，分秒沿用默认值，点确定后落地
        var defaultSpinner = TimeSpinnerOf(withDefaultTime)!;
        SelectTimeColumn(defaultSpinner, "PART_HourList", 14, "DefaultTimePicker");
        if (defaultSpinner.Template.FindName("PART_Confirm", defaultSpinner) is Button defaultConfirm)
            defaultConfirm.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        for (var attempt = 0; attempt < 30 && withDefaultTime.SelectedDate?.TimeOfDay != new TimeSpan(14, 30, 0); attempt++)
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

        if (withDefaultTime.SelectedDate?.TimeOfDay != new TimeSpan(14, 30, 0))
            throw new InvalidOperationException($"TimePicker hour-only pick gave {withDefaultTime.SelectedDate:T}");
        ClosePickerPanel(withDefaultTime);
    }

    private static T? FindVisualChild<T>(DependencyObject parent, string? name = null) where T : FrameworkElement
        => FindVisualChild<T>(parent, child => name is null || child.Name == name);

    private static void VerifyLinkColors(ButtonPage page)
    {
        VerifyLinkColor(page, "PrimaryLink", 0x40, 0x9E, 0xFF);
        VerifyLinkColor(page, "SuccessLink", 0x67, 0xC2, 0x3A);
        VerifyLinkColor(page, "WarningLink", 0xE6, 0xA2, 0x3C);
        VerifyLinkColor(page, "DangerLink", 0xF5, 0x6C, 0x6C);
        VerifyLinkColor(page, "InfoLink", 0x90, 0x93, 0x99);
    }

    private static void VerifyLinkColor(ButtonPage page, string name, byte red, byte green, byte blue)
    {
        var expected = Color.FromRgb(red, green, blue);
        var actual = (page.FindName(name) as VButton)?.Foreground as SolidColorBrush;
        if (actual?.Color == expected)
            return;

        throw new InvalidOperationException(
            $"{name} did not apply its LinkColor: Expected={expected}, Actual={actual?.Color.ToString() ?? "null"}");
    }

    private void VerifyButtonLoading()
    {
        if (ContentHost.Content is not ButtonPage buttonPage ||
            buttonPage.FindName("LoadingDemoButton") is not VButton loadingButton)
            throw new InvalidOperationException("Loading button example was not rendered");
        if (!loadingButton.IsLoading)
            throw new InvalidOperationException("Loading button did not start in the loading state");

        var clicks = 0;
        void CountClick(object sender, RoutedEventArgs e) => clicks++;
        loadingButton.Click += CountClick;
        try
        {
            var onClick = typeof(VButton).GetMethod("OnClick",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (onClick is null)
                throw new InvalidOperationException("Button OnClick override was not found");
            onClick.Invoke(loadingButton, null);
            if (clicks != 0)
                throw new InvalidOperationException("Loading button still raised Click while loading");

            var border = FindVisualChild<Border>(loadingButton, item => item.Name == "Bd");
            if (border is null || border.IsHitTestVisible)
                throw new InvalidOperationException("Loading button did not disable hit testing");

            loadingButton.IsLoading = false;
            if (!border.IsHitTestVisible)
                throw new InvalidOperationException("Loading button did not restore hit testing");
            onClick.Invoke(loadingButton, null);
            if (clicks != 1)
                throw new InvalidOperationException("Restored button did not raise Click");
        }
        finally
        {
            loadingButton.Click -= CountClick;
            loadingButton.IsLoading = true;
        }
    }

    private void VerifyAvatar()
    {
        if (_pages["avatar"] is not AvatarPage avatarPage)
            throw new InvalidOperationException("Avatar page was not created");

        if (avatarPage.FindName("ImageAvatar") is not VAvatar imageAvatar || imageAvatar.Source is null)
            throw new InvalidOperationException("Avatar image example was not rendered");

        if (avatarPage.FindName("TextAvatar") is not VAvatar textAvatar || !Equals(textAvatar.Content, "USER"))
            throw new InvalidOperationException("Avatar text example was not rendered");

        if (avatarPage.FindName("SmallAvatar") is not VAvatar small || small.Size != VSize.Small)
            throw new InvalidOperationException("Avatar small size example was not rendered");
        var smallRoot = FindVisualChild<Border>(small, "PART_Root");
        if (smallRoot is null || Math.Abs(smallRoot.ActualWidth - 24) > 0.01)
            throw new InvalidOperationException("Avatar small size was incorrect");

        if (avatarPage.FindName("SquareAvatar") is not VAvatar square || square.Shape != VAvatarShape.Square)
            throw new InvalidOperationException("Avatar square example was not rendered");
        var squareRoot = FindVisualChild<Border>(square, "PART_Root");
        if (squareRoot?.Clip is not RectangleGeometry squareClip || Math.Abs(squareClip.RadiusX - 4) > 0.01)
            throw new InvalidOperationException("Avatar square clip was incorrect");

        var errorText = avatarPage.FindName("ErrorText") as TextBlock;
        if (errorText is null || errorText.Text != "图片加载失败，已回退到文字")
            throw new InvalidOperationException($"Avatar image failure fallback was incorrect: {errorText?.Text}");
    }

    private void VerifyBadge()
    {
        if (_pages["badge"] is not BadgePage badgePage)
            throw new InvalidOperationException("Badge page was not created");

        if (badgePage.FindName("MaxBadge") is not VBadge maxBadge)
            throw new InvalidOperationException("Badge max example was not rendered");
        var maxText = FindVisualChild<TextBlock>(maxBadge, "PART_Text");
        if (maxText?.Text != "99+")
            throw new InvalidOperationException($"Badge max text was incorrect: {maxText?.Text}");

        if (badgePage.FindName("DotBadge") is not VBadge dotBadge || !dotBadge.IsDot)
            throw new InvalidOperationException("Badge dot example was not rendered");
        var dotBorder = FindVisualChild<Border>(dotBadge, "PART_Badge");
        if (dotBorder is null || dotBorder.Width != 8 || dotBorder.Height != 8)
            throw new InvalidOperationException("Badge dot size was incorrect");

        if (badgePage.FindName("HiddenBadge") is not VBadge hiddenBadge ||
            badgePage.FindName("HiddenSwitch") is not VSwitch hiddenSwitch)
            throw new InvalidOperationException("Badge hidden example was not rendered");
        if (hiddenBadge.Hidden)
            throw new InvalidOperationException("Badge hidden example started hidden");
        hiddenSwitch.IsChecked = false;
        if (!hiddenBadge.Hidden)
            throw new InvalidOperationException("Badge Hidden did not update");
        hiddenSwitch.IsChecked = true;
        if (hiddenBadge.Hidden)
            throw new InvalidOperationException("Badge Hidden did not restore");

        if (badgePage.FindName("StandaloneBadge") is not VBadge standalone || standalone.Content is not null)
            throw new InvalidOperationException("Badge standalone example was not rendered");
        var standaloneBorder = FindVisualChild<Border>(standalone, "PART_Badge");
        if (standaloneBorder is null || standaloneBorder.Visibility != Visibility.Visible || standaloneBorder.ActualWidth <= 0)
            throw new InvalidOperationException("Badge standalone example was not visible");
    }

    private void VerifyRate()
    {
        if (_pages["rate"].FindName("BasicRate") is not VRate basic || basic.Max != 5)
            throw new InvalidOperationException("Rate basic example was not rendered");
        basic.Value = 3;
        if (basic.Value != 3)
            throw new InvalidOperationException("Rate Value was not applied");

        if (_pages["rate"].FindName("HalfRate") is not VRate half || !half.AllowHalf)
            throw new InvalidOperationException("Rate half example was not rendered");
        half.Value = 3.7;
        if (Math.Abs(half.Value - 3.5) > 0.001)
            throw new InvalidOperationException($"Rate AllowHalf did not round to half star: {half.Value}");
        half.Value = 2.5;
        if (Math.Abs(half.Value - 2.5) > 0.001)
            throw new InvalidOperationException("Rate half value was not preserved");

        var pointer = typeof(VRate).GetMethod("PointerToValue",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (pointer is null)
            throw new InvalidOperationException("Rate pointer mapping was not found");
        if (pointer.Invoke(basic, new object[] { 12d }) is not double basicPointer ||
            pointer.Invoke(half, new object[] { 6d }) is not double halfPointer)
            throw new InvalidOperationException("Rate pointer mapping returned no value");
        if (Math.Abs(basicPointer - 1d) > 0.001)
            throw new InvalidOperationException($"Rate integer mapping was incorrect: {basicPointer}");
        if (Math.Abs(halfPointer - 0.5d) > 0.001)
            throw new InvalidOperationException($"Rate half mapping was incorrect: {halfPointer}");

        if (_pages["rate"].FindName("SizeSmall") is not VRate small || small.StarSize != 14)
            throw new InvalidOperationException("Rate small size was not applied");

        if (_pages["rate"].FindName("DisabledRate") is not VRate disabled || !disabled.Disabled || disabled.Value != 3.5)
            throw new InvalidOperationException("Rate disabled example was not rendered");

        if (_pages["rate"].FindName("FaceRate") is not VRate face ||
            face.LowIcon != VRateIconKind.Sad || face.MidIcon != VRateIconKind.Neutral ||
            face.HighIcon != VRateIconKind.Happy || face.VoidIcon != VRateIconKind.Neutral)
            throw new InvalidOperationException("Rate face icons were not applied");
        face.Value = 5;
        var resolveIcon = typeof(VRate).GetMethod("ResolveIcon",
            System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        if (resolveIcon is null)
            throw new InvalidOperationException("Rate icon resolver was not found");
        var voidGeometry = resolveIcon.Invoke(null, new object[] { face.VoidIcon });
        var happyGeometry = resolveIcon.Invoke(null, new object[] { VRateIconKind.Happy });
        if (FindVisualChild<System.Windows.Shapes.Path>(face, path =>
                path.Visibility == Visibility.Visible && path.Data != voidGeometry)?.Data != happyGeometry)
            throw new InvalidOperationException("Rate face icon geometry was not applied for high score");
        face.Value = 2;
        var sadGeometry = resolveIcon.Invoke(null, new object[] { VRateIconKind.Sad });
        if (FindVisualChild<System.Windows.Shapes.Path>(face, path =>
                path.Visibility == Visibility.Visible && path.Data != voidGeometry)?.Data != sadGeometry)
            throw new InvalidOperationException("Rate face icon geometry was not applied for low score");
        face.Value = 5;

        basic.Value = 4;
    }

    private void VerifyValueControls()
    {
        if (_pages["select"].FindName("CitySelect") is VSelect citySelect)
        {
            if (!Equals(citySelect.SelectedValue, "1") || !Equals(citySelect.SelectionBoxItem, "北京"))
                throw new InvalidOperationException(
                    $"Select initial Value/Label selection was not applied: Value={citySelect.SelectedValue}, " +
                    $"Item={citySelect.SelectionBoxItem}, Path={citySelect.SelectedValuePath}, Index={citySelect.SelectedIndex}");
            citySelect.SelectedValue = "2";
            if (!Equals(citySelect.SelectedValue, "2") || !Equals(citySelect.SelectionBoxItem, "上海"))
                throw new InvalidOperationException("Select did not separate Value from Label");
            citySelect.SelectedValue = "1";
        }

        if (_pages["checkbox"].FindName("BeijingCheckbox") is VCheckBox checkBox)
        {
            checkBox.IsChecked = false;
            if (!Equals(checkBox.Value, "1"))
                throw new InvalidOperationException("Checkbox Value changed with IsChecked");
            checkBox.IsChecked = true;
        }

        if (_pages["radio"].FindName("CityRadioGroup") is VRadioGroup radioGroup)
        {
            var shanghai = radioGroup.Children.OfType<VRadioButton>()
                .Single(radio => Equals(radio.Value, "2"));
            shanghai.SetCurrentValue(RadioButton.IsCheckedProperty, true);
            if (!Equals(radioGroup.SelectedValue, "2") || shanghai.IsChecked != true ||
                radioGroup.Children.OfType<VRadioButton>().Count(radio => radio.IsChecked == true) != 1)
                throw new InvalidOperationException(
                    $"Radio click did not select immediately: Value={radioGroup.SelectedValue}, Checked={shanghai.IsChecked}");
            radioGroup.SelectedValue = "1";
            var beijing = radioGroup.Children.OfType<VRadioButton>()
                .Single(radio => Equals(radio.Value, "1"));
            if (beijing.IsChecked != true || shanghai.IsChecked == true)
                throw new InvalidOperationException("RadioGroup SelectedValue did not select its radio");
        }
    }

    private static void VerifySourceButtons(ExamplePage page)
    {
        var buttons = FindSourceButtons(page).ToArray();
        if (buttons.Length == 0)
            throw new InvalidOperationException("Source buttons were not rendered");

        foreach (var button in buttons)
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    private static IEnumerable<Button> FindSourceButtons(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Button button && button.Style == Application.Current.FindResource("SourceCodeButtonStyle"))
                yield return button;
            else
                foreach (var result in FindSourceButtons(child))
                    yield return result;
        }
    }

    private void SaveImage(string name) => SaveElementImage(Content as UIElement ?? this, name);

    /// <summary>
    /// 放大渲染，便于核对小尺寸控件的细节。
    /// </summary>
    private static void SaveScaledImage(UIElement root, string name, double scale)
    {
        var width = Math.Max(1, (int)Math.Ceiling(root.RenderSize.Width * scale));
        var height = Math.Max(1, (int)Math.Ceiling(root.RenderSize.Height * scale));

        var bitmap = new RenderTargetBitmap(width, height, 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        bitmap.Render(root);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, name));
        encoder.Save(stream);
    }

    private static void SaveElementImage(UIElement root, string name)
    {
        var width = (int)Math.Ceiling(root.RenderSize.Width);
        var height = (int)Math.Ceiling(root.RenderSize.Height);
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(root);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, name));
        encoder.Save(stream);
    }
}
