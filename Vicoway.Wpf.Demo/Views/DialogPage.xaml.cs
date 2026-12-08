using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Demo.Views;

public partial class DialogPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"// 对话框用代码创建：它叠在窗口的内容区上（VWindow 自动提供，标题栏不被遮挡）
var dialog = new VDialog
{
    Title = ""提示"",
    Content = new TextBlock { Text = ""这是一段对话框内容"", TextWrapping = TextWrapping.Wrap }
};
dialog.Footer = BuildFooter(dialog);

dialog.Closed += (_, _) => VMessage.Info($""结果：{dialog.Result}"");
dialog.Show();

// 居中显示
dialog.IsCentered = true;

// 禁止点遮罩关闭
dialog.CloseOnClickModal = false;",
        ["自定义页脚与宽内容"] = @"// Footer 是任意内容，通常放一排右对齐的按钮
var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
footer.Children.Add(new VButton { Content = ""稍后处理"" });
footer.Children.Add(new VButton { Content = ""取消"" });
footer.Children.Add(new VButton { Content = ""确定"", Type = VButtonType.Primary });
dialog.Footer = footer;

// 内容超长时不用自己套 ScrollViewer：
// 对话框会自动限制高度到窗口内，中间区域滚动，页头页脚固定
var body = new StackPanel();
for (var i = 1; i <= 30; i++)
    body.Children.Add(new TextBlock { Text = $""第 {i} 段..."", TextWrapping = TextWrapping.Wrap });
dialog.Content = body;",
        ["嵌套对话框"] = @"// 嵌套不需要特殊处理：内层对话框照常 new + Show()，它会叠在外层上面
var inner = new VDialog
{
    Title = ""确认删除"",
    Content = new TextBlock { Text = ""删除后无法恢复，确定吗？"", TextWrapping = TextWrapping.Wrap }
};
var confirm = new VButton { Content = ""确定"" , Type = VButtonType.Primary };
confirm.Click += (_, _) => inner.Close(true);
inner.Footer = confirm;
inner.Closed += (_, _) =>
{
    if (inner.Result is true)
        outer.Close(""deleted"");   // 把内层的结果带回外层
};
inner.Show();

// 遮罩会叠加：内层可以在外层的 Closed 里读 Result，
// 也可以直接引用外层对话框（上面代码里的 outer）
// Esc 只关最上面一层，点遮罩也只关最上面一层",
        ["头 + 内容 + 页脚"] = @"// Title = 头部，Content = 中间区域（任意控件），Footer = 页脚
var nameInput = new VInput { Placeholder = ""请输入项目名称"" };
var enabledSwitch = new VSwitch { IsChecked = true, Content = ""创建后立即启用"" };

var body = new StackPanel();
body.Children.Add(new TextBlock { Text = ""项目名称"", Margin = new Thickness(0, 0, 0, 6) });
body.Children.Add(nameInput);
body.Children.Add(enabledSwitch);   // Margin 自行按需设置

var dialog = new VDialog
{
    Title = ""新建项目"",
    DialogWidth = 420,
    Content = body
};

var cancel = new VButton { Content = ""取消"", Margin = new Thickness(0, 0, 10, 0) };
var confirm = new VButton { Content = ""确定"", Type = VButtonType.Primary };
cancel.Click += (_, _) => dialog.Close(null);
confirm.Click += (_, _) => dialog.Close(nameInput.Text);

var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
footer.Children.Add(cancel);
footer.Children.Add(confirm);
dialog.Footer = footer;

dialog.Show();",
        ["页脚按钮组"] = @"// 关键：先 new 出对话框，再组装页脚 —— 否则闭包里拿不到 dialog（CS0165）
var input = new VInput { Placeholder = ""请输入新名称"" };
var dialog = new VDialog { Title = ""重命名"", DialogWidth = 420, Content = input };

var cancel = new VButton { Content = ""取消"", Margin = new Thickness(0, 0, 10, 0) };
var confirm = new VButton { Content = ""确定"", Type = VButtonType.Primary };

// 取消：传 null 表示未确认
cancel.Click += (_, _) => dialog.Close(null);
// 确定：把输入值带回
confirm.Click += (_, _) => dialog.Close(input.Text);

var footer = new StackPanel
{
    Orientation = Orientation.Horizontal,
    HorizontalAlignment = HorizontalAlignment.Right
};
footer.Children.Add(cancel);
footer.Children.Add(confirm);
dialog.Footer = footer;

// 关闭后从 Result 取结果
dialog.Closed += (_, _) =>
{
    if (dialog.Result is string text)
        VMessage.Success($""新名称：{text}"");
};

dialog.Show();


// —— 变体 1：校验不通过就不关闭 ——
confirm.Click += (_, _) =>
{
    if (string.IsNullOrWhiteSpace(input.Text))
    {
        VMessage.Warning(""内容不能为空"");
        return;                  // 不调 Close，对话框保持打开
    }
    dialog.Close(input.Text);
};


// —— 变体 2：异步操作期间禁用按钮 ——
confirm.Click += async (_, _) =>
{
    confirm.IsEnabled = false;
    confirm.Content = ""保存中…"";
    try
    {
        await Task.Delay(800);   // 换成真实的保存调用
        dialog.Close(""保存成功"");
    }
    finally
    {
        confirm.IsEnabled = true;
        confirm.Content = ""保存"";
    }
};


// —— 如果页脚写在 XAML 里，从按钮反查对话框 ——
private void Confirm_Click(object sender, RoutedEventArgs e)
{
    var dialog = FindParent<VDialog>(sender as DependencyObject);
    dialog?.Close(""确定"");
}

private static T? FindParent<T>(DependencyObject? node) where T : DependencyObject
{
    while (node is not null)
    {
        if (node is T match) return match;
        node = VisualTreeHelper.GetParent(node);
    }
    return null;
}",
        ["打开与关闭事件"] = @"// Close(result) 会把结果带到 Closed 事件
VMessageBox.Confirm(""确认删除该记录吗？"", ""提示"", confirmed =>
{
    VMessage.Info(confirmed ? ""已确认删除"" : ""已取消"");
});"
    };

    public DialogPage() => InitializeComponent();

    private void Basic_Click(object sender, RoutedEventArgs e)
        => Open("提示", "这是一段对话框内容，遮罩会挡住下层操作。Esc、点遮罩或右上角 × 都能关闭。");

    private void Center_Click(object sender, RoutedEventArgs e)
        => Open("提示", "这个对话框垂直居中显示。", centered: true);

    private void NoMaskClose_Click(object sender, RoutedEventArgs e)
        => Open("提示", "这个对话框点击遮罩不会关闭，只能用按钮或 Esc。", closeOnClickModal: false);

    private void CustomFooter_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new VDialog
        {
            Title = "自定义页脚",
            Content = new TextBlock
            {
                Text = "页脚可以放任意按钮组合，比如「稍后处理 / 取消 / 确定」。",
                TextWrapping = TextWrapping.Wrap
            }
        };

        var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var later = new VButton { Content = "稍后处理", Margin = new Thickness(0, 0, 10, 0) };
        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "确定", Type = VButtonType.Primary };

        later.Click += (_, _) => dialog.Close("稍后处理");
        cancel.Click += (_, _) => dialog.Close("取消");
        confirm.Click += (_, _) => dialog.Close("确定");

        footer.Children.Add(later);
        footer.Children.Add(cancel);
        footer.Children.Add(confirm);

        dialog.Footer = footer;
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    private void LongContent_Click(object sender, RoutedEventArgs e)
    {
        // 不用自己套 ScrollViewer：内容超长时对话框自动限高并滚动，页头页脚固定
        var body = new StackPanel();
        for (var i = 1; i <= 30; i++)
        {
            body.Children.Add(new TextBlock
            {
                Text = $"第 {i} 段：这里是较长的说明文字，用于演示内容超出高度时的滚动行为。",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            });
        }

        var dialog = new VDialog
        {
            Title = "长内容",
            Content = body
        };

        dialog.Footer = BuildFooter(dialog);
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    private void Callback_Click(object sender, RoutedEventArgs e)
        => VMessageBox.Confirm("确认删除该记录吗？", "提示", confirmed =>
            VMessage.Info(confirmed ? "已确认删除" : "已取消"));

    /// <summary>
    /// 两层对话框：外层的按钮打开内层，内层的结果带回外层。
    /// </summary>
    private void Nested_Click(object sender, RoutedEventArgs e)
    {
        var outer = new VDialog
        {
            Title = "选择操作",
            Content = new TextBlock
            {
                Text = "这是外层对话框。点下面的按钮会在它上面再弹出一层。",
                TextWrapping = TextWrapping.Wrap
            }
        };

        var openInner = new VButton { Content = "删除这条记录", Type = VButtonType.Danger };
        var cancelOuter = new VButton { Content = "取消", Margin = new Thickness(8, 0, 0, 0) };
        openInner.Click += (_, _) => OpenNestedInner(outer);
        cancelOuter.Click += (_, _) => outer.Close();
        outer.Footer = BuildFooter(openInner, cancelOuter);
        outer.Closed += (_, _) => VMessage.Info($"外层结果：{outer.Result ?? "取消"}");
        outer.Show();
    }

    private static void OpenNestedInner(VDialog outer)
    {
        var inner = new VDialog
        {
            Title = "确认删除",
            DialogWidth = 380,
            Content = new TextBlock
            {
                Text = "删除后无法恢复，确定要删除吗？",
                TextWrapping = TextWrapping.Wrap
            }
        };

        var confirm = new VButton { Content = "确定", Type = VButtonType.Danger };
        var cancel = new VButton { Content = "再想想", Margin = new Thickness(8, 0, 0, 0) };
        confirm.Click += (_, _) => inner.Close(true);
        cancel.Click += (_, _) => inner.Close();
        inner.Footer = BuildFooter(confirm, cancel);
        inner.Closed += (_, _) =>
        {
            if (inner.Result is true)
                outer.Close("deleted");
        };
        inner.Show();
    }

    /// <summary>
    /// 头部 + 中间控件 + 页脚：三段各归各的属性，互不影响。
    /// </summary>
    private void FormDialog_Click(object sender, RoutedEventArgs e)
    {
        var nameInput = new VInput { Placeholder = "请输入项目名称" };
        var ownerInput = new VInput { Placeholder = "负责人" };

        var switchRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 14, 0, 0) };
        switchRow.Children.Add(new VSwitch { IsChecked = true, VerticalAlignment = VerticalAlignment.Center });
        var switchLabel = new TextBlock
        {
            Text = "创建后立即启用",
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        switchLabel.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        switchRow.Children.Add(switchLabel);

        // 中间区域：放什么由你决定，这里是一个两字段 + 开关的小表单
        var body = new StackPanel();
        body.Children.Add(FieldLabel("项目名称"));
        body.Children.Add(nameInput);
        body.Children.Add(FieldLabel("负责人", 14));
        body.Children.Add(ownerInput);
        body.Children.Add(switchRow);

        var dialog = new VDialog
        {
            Title = "新建项目",
            DialogWidth = 420,
            Content = body
        };

        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "确定", Type = VButtonType.Primary };

        cancel.Click += (_, _) => dialog.Close("取消");
        confirm.Click += (_, _) => dialog.Close(
            string.IsNullOrWhiteSpace(nameInput.Text) ? "（未填写项目名称）" : nameInput.Text);

        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        footer.Children.Add(cancel);
        footer.Children.Add(confirm);

        dialog.Footer = footer;
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    /// <summary>
    /// 页脚按钮：基本确认。点确定把输入值带回，点取消返回 null。
    /// </summary>
    private void FooterBasic_Click(object sender, RoutedEventArgs e)
    {
        var input = new VInput { Placeholder = "请输入新名称" };

        // 先建对话框，页脚里的闭包才能引用到它
        var dialog = new VDialog { Title = "重命名", DialogWidth = 420, Content = input };

        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "确定", Type = VButtonType.Primary };

        cancel.Click += (_, _) => dialog.Close(null);
        confirm.Click += (_, _) => dialog.Close(input.Text);

        dialog.Footer = BuildFooter(cancel, confirm);
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    /// <summary>
    /// 页脚按钮：校验不通过时不关闭对话框。
    /// </summary>
    private void FooterValidate_Click(object sender, RoutedEventArgs e)
    {
        var input = new VInput { Placeholder = "必填，留空试试" };
        var dialog = new VDialog { Title = "校验拦截", DialogWidth = 420, Content = input };

        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "提交", Type = VButtonType.Primary };

        cancel.Click += (_, _) => dialog.Close(null);

        confirm.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(input.Text))
            {
                VMessage.Warning("内容不能为空");
                return;   // 不调用 Close，对话框保持打开
            }

            dialog.Close(input.Text);
        };

        dialog.Footer = BuildFooter(cancel, confirm);
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    /// <summary>
    /// 页脚按钮：异步操作期间禁用按钮，完成后再关闭。
    /// </summary>
    private void FooterAsync_Click(object sender, RoutedEventArgs e)
    {
        var status = new TextBlock
        {
            Text = "点击「保存」后会模拟一次耗时操作，期间按钮被禁用。",
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 22
        };
        status.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");

        var dialog = new VDialog { Title = "异步保存", DialogWidth = 420, Content = status };

        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "保存", Type = VButtonType.Primary };

        cancel.Click += (_, _) => dialog.Close(null);

        confirm.Click += async (_, _) =>
        {
            confirm.IsEnabled = false;
            confirm.Content = "保存中…";

            try
            {
                await Task.Delay(800);   // 这里换成真实的保存调用
                dialog.Close("保存成功");
            }
            finally
            {
                confirm.IsEnabled = true;
                confirm.Content = "保存";
            }
        };

        dialog.Footer = BuildFooter(cancel, confirm);
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    /// <summary>
    /// 组装右对齐的页脚按钮组。
    /// </summary>
    private static StackPanel BuildFooter(params UIElement[] buttons)
    {
        var footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right
        };

        foreach (var button in buttons)
            footer.Children.Add(button);

        return footer;
    }

    private static TextBlock FieldLabel(string text, double topMargin = 0)
    {
        var block = new TextBlock
        {
            Text = text,
            FontSize = 13,
            Margin = new Thickness(0, topMargin, 0, 6)
        };

        block.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        return block;
    }

    private void Open(string title, string message, bool centered = false, bool closeOnClickModal = true)
    {
        var dialog = new VDialog
        {
            Title = title,
            IsCentered = centered,
            CloseOnClickModal = closeOnClickModal,
            Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }
        };

        dialog.Footer = BuildFooter(dialog);
        dialog.Closed += (_, _) => Report(dialog);
        dialog.Show();
    }

    /// <summary>
    /// 标准的「取消 / 确定」页脚。
    /// </summary>
    private static StackPanel BuildFooter(VDialog dialog)
    {
        var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        var cancel = new VButton { Content = "取消", Margin = new Thickness(0, 0, 10, 0) };
        var confirm = new VButton { Content = "确定", Type = VButtonType.Primary };

        cancel.Click += (_, _) => dialog.Close("取消");
        confirm.Click += (_, _) => dialog.Close("确定");

        footer.Children.Add(cancel);
        footer.Children.Add(confirm);
        return footer;
    }

    private static void Report(VDialog dialog)
    {
        if (dialog.Result is string result)
            VMessage.Info($"对话框已关闭，结果：{result}");
    }
}
