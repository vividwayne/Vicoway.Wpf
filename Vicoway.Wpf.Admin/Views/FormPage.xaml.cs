using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Views;

/// <summary>
/// 表单页：字段用代码加到「基础信息」里，提交时做必填校验。
/// </summary>
public partial class FormPage : UserControl
{
    private readonly List<(string Label, Func<bool> Valid)> _validators = new();

    public FormPage()
    {
        InitializeComponent();

        var name = new VInput { Placeholder = "请输入名称", Clearable = true };
        var type = new VSelect { SelectedIndex = 0 };
        foreach (var option in new[] { "实物商品", "虚拟商品", "服务" })
            type.Items.Add(new VSelectItem { Label = option, Value = option });
        var date = new VDatePicker();
        var count = new VInputNumber { Value = 1, Minimum = 1, Maximum = 999, Step = 1 };
        var remark = new VInput { Placeholder = "选填", Clearable = true };

        AddField("名称", name, () => !string.IsNullOrWhiteSpace(name.Text), "名称不能为空");
        AddField("类型", type);
        AddField("生效日期", date);
        AddField("数量", count);
        AddField("备注", remark);

        Reset(false);
    }

    private void AddField(string label, FrameworkElement control, Func<bool>? valid = null, string message = "")
    {
        var row = new Grid { Margin = new Thickness(0, 0, 0, 18) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        var labelText = new TextBlock { Text = label, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        labelText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        row.Children.Add(labelText);
        control.HorizontalAlignment = HorizontalAlignment.Left;
        control.MinWidth = 260;
        Grid.SetColumn(control, 1);
        row.Children.Add(control);
        Fields.Children.Add(row);

        if (valid is not null)
            _validators.Add((label, valid));
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        var missing = _validators.Where(item => !item.Valid()).Select(item => item.Label).ToList();
        if (missing.Count > 0)
        {
            VMessage.Warning($"{string.Join("、", missing)}不能为空");
            return;
        }

        VMessageBox.Confirm("提交后进入审核流程，确认创建？", "确认", confirmed =>
        {
            if (confirmed)
                VMessage.Success("创建成功");
        });
    }

    private void Reset_Click(object sender, RoutedEventArgs e) => Reset(true);

    private void Reset(bool notify)
    {
        foreach (var child in Fields.Children)
        {
            if (child is not Grid row)
                continue;

            var control = row.Children[1];
            switch (control)
            {
                case VInput input:
                    input.Clear();
                    break;
                case VSelect select:
                    select.SelectedIndex = 0;
                    break;
                case VDatePicker picker:
                    picker.SelectedDate = null;
                    break;
                case VInputNumber number:
                    number.Value = 1;
                    break;
            }
        }

        ExpressSwitch.IsChecked = true;
        PublicSwitch.IsChecked = false;
        Rate.Value = 4;
        if (notify)
            VMessage.Info("表单已重置");
    }
}
