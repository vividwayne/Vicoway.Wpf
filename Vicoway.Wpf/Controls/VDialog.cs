using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 模态对话框。用代码创建后调用 Show()，会叠到窗口的内容区上（标题栏保持可见可点）。
/// 窗口模板或内容里名为 PART_DialogHost 的 Panel 是承载位置；没有则退回到 PART_WindowRoot，
/// 再没有就要求窗口 Content 本身是 Panel。需在 Owner 窗口完成加载之后再显示。
/// </summary>
public class VDialog : ContentControl
{
    public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
        nameof(IsOpen), typeof(bool), typeof(VDialog),
        new PropertyMetadata(false, OnIsOpenChanged));

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(VDialog), new PropertyMetadata(string.Empty));


    public static readonly DependencyProperty FooterProperty = DependencyProperty.Register(
        nameof(Footer), typeof(object), typeof(VDialog), new PropertyMetadata(null));

    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose), typeof(bool), typeof(VDialog), new PropertyMetadata(true));

    public static readonly DependencyProperty CloseOnClickModalProperty = DependencyProperty.Register(
        nameof(CloseOnClickModal), typeof(bool), typeof(VDialog), new PropertyMetadata(true));

    public static readonly DependencyProperty CloseOnPressEscapeProperty = DependencyProperty.Register(
        nameof(CloseOnPressEscape), typeof(bool), typeof(VDialog), new PropertyMetadata(true));

    public static readonly DependencyProperty IsCenteredProperty = DependencyProperty.Register(
        nameof(IsCentered), typeof(bool), typeof(VDialog), new PropertyMetadata(false));

    public static readonly DependencyProperty DialogWidthProperty = DependencyProperty.Register(
        nameof(DialogWidth), typeof(double), typeof(VDialog), new PropertyMetadata(480d));

    private static readonly DependencyPropertyKey ResultPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Result), typeof(object), typeof(VDialog), new PropertyMetadata(null));

    public static readonly DependencyProperty ResultProperty = ResultPropertyKey.DependencyProperty;

    private Panel? _hostPanel;
    private Window? _owner;
    private Button? _closeButton;
    private Border? _mask;

    static VDialog()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VDialog),
            new FrameworkPropertyMetadata(typeof(VDialog)));
    }

    public VDialog()
    {
        Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// 是否处于打开状态。置为 false 等价于调用 Close()。
    /// </summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// 页脚内容，通常放按钮，右对齐显示。
    /// </summary>
    public object? Footer
    {
        get => GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    public bool ShowClose
    {
        get => (bool)GetValue(ShowCloseProperty);
        set => SetValue(ShowCloseProperty, value);
    }

    /// <summary>
    /// 点击遮罩是否关闭。
    /// </summary>
    public bool CloseOnClickModal
    {
        get => (bool)GetValue(CloseOnClickModalProperty);
        set => SetValue(CloseOnClickModalProperty, value);
    }

    /// <summary>
    /// 按 Esc 是否关闭。
    /// </summary>
    public bool CloseOnPressEscape
    {
        get => (bool)GetValue(CloseOnPressEscapeProperty);
        set => SetValue(CloseOnPressEscapeProperty, value);
    }

    public bool IsCentered
    {
        get => (bool)GetValue(IsCenteredProperty);
        set => SetValue(IsCenteredProperty, value);
    }

    public double DialogWidth
    {
        get => (double)GetValue(DialogWidthProperty);
        set => SetValue(DialogWidthProperty, value);
    }

    /// <summary>
    /// 关闭时携带的结果，由 Close(result) 传入。
    /// </summary>
    public object? Result => GetValue(ResultProperty);

    /// <summary>
    /// 已经显示出来。
    /// </summary>
    public event EventHandler? Opened;

    /// <summary>
    /// 已经关闭，此时 Result 可用。
    /// </summary>
    public event EventHandler? Closed;

    public void Show() => SetCurrentValue(IsOpenProperty, true);

    public void Close() => Close(null);

    public void Close(object? result)
    {
        SetValue(ResultPropertyKey, result);
        // 用 SetCurrentValue 而不是 CLR 属性：IsOpen 被外部 TwoWay 绑定时，
        // 程序化开关要能把值同步回绑定源，不能把绑定表达式切掉
        SetCurrentValue(IsOpenProperty, false);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (_closeButton is not null)
            _closeButton.Click -= OnCloseClick;

        _closeButton = GetTemplateChild("PART_Close") as Button;
        if (_closeButton is not null)
            _closeButton.Click += OnCloseClick;

        if (_mask is not null)
            _mask.MouseLeftButtonDown -= OnMaskClick;

        _mask = GetTemplateChild("PART_Mask") as Border;
        if (_mask is not null)
            _mask.MouseLeftButtonDown += OnMaskClick;
    }

    private void OnCloseClick(object sender, RoutedEventArgs e) => Close();

    private void OnMaskClick(object sender, MouseButtonEventArgs e)
    {
        if (!CloseOnClickModal)
            return;

        e.Handled = true;
        Close();
    }

    private void OnOwnerKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || !CloseOnPressEscape)
            return;

        // 嵌套时每个对话框都挂了窗口按键：只有叠在最上面的那个才响应，
        // 否则最先订阅的外层会先关掉自己，并把事件标成已处理
        if (!IsTopMost)
            return;

        e.Handled = true;
        Close();
    }

    /// <summary>
    /// 本对话框是否是承载面板里最后一个（即最上层）对话框。
    /// </summary>
    private bool IsTopMost
        => _hostPanel is null || _hostPanel.Children.OfType<VDialog>().LastOrDefault() == this;

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not VDialog dialog)
            return;

        if ((bool)e.NewValue)
        {
            // 挂载失败（还没有可用窗口）时把 IsOpen 回滚为 false，
            // 不能留下一个既看不见又关不掉的“打开”状态
            if (!dialog.Attach())
                dialog.SetCurrentValue(IsOpenProperty, false);
        }
        else
            dialog.Detach();
    }

    private void OnOwnerClosed(object? sender, EventArgs e) => Close();

    private Window? ResolveOwnerWindow()
    {
        var owner = Window.GetWindow(this);
        if (owner is not null)
            return owner;

        var application = Application.Current;
        if (application is null)
            return null;

        if (application.MainWindow is { } main && main.IsVisible && !VToastHost.IsHostWindow(main))
            return main;

        // 首个窗口关闭后 MainWindow 会变 null（登录页关闭进主界面的流程），
        // 这时找当前实际可见的窗口，而不是认那个已经没了的 MainWindow
        var visible = application.Windows.OfType<Window>()
            .LastOrDefault(window => window.IsVisible && window.IsLoaded && !VToastHost.IsHostWindow(window));
        if (visible is not null)
            return visible;

        return application.MainWindow is { } fallback && !VToastHost.IsHostWindow(fallback) ? fallback : null;
    }

    private bool Attach()
    {
        if (_hostPanel is not null)
            return true;

        var owner = ResolveOwnerWindow();
        if (owner is null)
            return false;

        // 优先叠在内容区（标题栏之下）；窗口没有标出内容区时才退回到整个根面板
        var root = FindHostPart(owner, "PART_DialogHost")
            ?? FindHostPart(owner, "PART_WindowRoot")
            ?? owner.Content as FrameworkElement;
        if (root is null)
            return false;

        // 直接叠到窗口根面板上。
        // 不用 Adorner 承载：实测 AdornerLayer 在 Remove 之后仍会滞留装饰器对象，
        // 而模板化控件（如本对话框）一旦在 Adorner 里真正渲染过就无法回收，关闭后仍被吊住。
        if (root is not Panel panel)
            throw new InvalidOperationException(
                "VDialog 需要窗口根元素是 Panel（如 Grid / DockPanel）。" +
                "请把窗口内容包一层 Grid，或改用带 Panel 根的自定义模板。");

        // 跨满根 Grid 的所有行列，否则会挤进第一个单元格
        if (panel is Grid grid)
        {
            Grid.SetRow(this, 0);
            Grid.SetColumn(this, 0);
            Grid.SetRowSpan(this, Math.Max(1, grid.RowDefinitions.Count));
            Grid.SetColumnSpan(this, Math.Max(1, grid.ColumnDefinitions.Count));
        }

        Panel.SetZIndex(this, 1000);
        if (!panel.Children.Contains(this))
            panel.Children.Add(this);

        _owner = owner;
        _owner.PreviewKeyDown += OnOwnerKeyDown;
        _owner.Closed += OnOwnerClosed;
        _hostPanel = panel;
        Visibility = Visibility.Visible;

        Opened?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>
    /// 在窗口模板或窗口自身的名称域里找承载面板。
    /// </summary>
    private static Panel? FindHostPart(Window owner, string name)
        => owner.Template?.FindName(name, owner) as Panel ?? owner.FindName(name) as Panel;

    private void Detach()
    {
        if (_hostPanel is null && _owner is null)
        {
            Visibility = Visibility.Collapsed;
            return;
        }

        var wasAttached = _hostPanel is not null;
        if (_hostPanel is not null)
        {
            // 焦点如果还停在对话框里，键盘焦点是个全局静态引用，会把它吊住
            if (IsKeyboardFocusWithin)
                Keyboard.ClearFocus();

            _hostPanel.Children.Remove(this);
            _hostPanel = null;
        }

        Visibility = Visibility.Collapsed;

        if (_owner is not null)
        {
            _owner.PreviewKeyDown -= OnOwnerKeyDown;
            _owner.Closed -= OnOwnerClosed;
            _owner = null;
        }

        if (wasAttached)
            Closed?.Invoke(this, EventArgs.Empty);
    }
}
