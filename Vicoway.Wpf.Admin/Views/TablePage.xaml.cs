using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Views;

/// <summary>
/// 表格页：搜索 / 筛选 / 分页 / 行内操作。数据来自 <see cref="MockData"/>。
/// </summary>
public partial class TablePage : UserControl
{
    private readonly List<OrderRow> _rows = MockData.Orders();

    public TablePage()
    {
        InitializeComponent();
        BuildTemplateColumns();
        StatusSelect.SelectedIndex = 0;
        Reload();
    }

    /// <summary>
    /// 状态用标签、启用用开关、操作用链接按钮：这些文字列放不下，所以用模板列。
    /// </summary>
    private void BuildTemplateColumns()
    {
        var status = new DataGridTemplateColumn { Header = "状态", Width = new DataGridLength(100) };
        status.CellTemplate = CellTemplate(factory =>
        {
            factory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
            factory.SetBinding(ContentControl.ContentProperty, new Binding(nameof(OrderRow.Status)));
            factory.SetBinding(VTag.TypeProperty, new Binding(nameof(OrderRow.StatusType)));
        }, typeof(VTag));

        var enabled = new DataGridTemplateColumn { Header = "启用", Width = new DataGridLength(70) };
        enabled.CellTemplate = CellTemplate(factory =>
        {
            factory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            factory.SetBinding(ToggleButton.IsCheckedProperty, new Binding(nameof(OrderRow.Enabled))
            {
                Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
        }, typeof(VSwitch));

        var actions = new DataGridTemplateColumn { Header = "操作", Width = new DataGridLength(130) };
        actions.CellTemplate = CellTemplate(factory =>
        {
            factory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
            AppendLinkButton(factory, "编辑", VLinkColor.Primary, "Edit");
            AppendLinkButton(factory, "删除", VLinkColor.Danger, "Delete");
        }, typeof(StackPanel));

        // 放在「城市」后面：选择列、展开列在运行时才插到最前面，所以按表头找位置而不是写死下标
        var cityIndex = Grid.Columns.TakeWhile(column => !Equals(column.Header, "城市")).Count();
        Grid.Columns.Insert(cityIndex + 1, status);
        Grid.Columns.Add(enabled);
        Grid.Columns.Add(actions);
        Grid.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(RowAction_Click));
    }

    private static DataTemplate CellTemplate(Action<FrameworkElementFactory> build, Type rootType)
    {
        var factory = new FrameworkElementFactory(rootType);
        build(factory);
        return new DataTemplate { VisualTree = factory };
    }

    private static void AppendLinkButton(FrameworkElementFactory parent, string text, VLinkColor color, string tag)
    {
        var button = new FrameworkElementFactory(typeof(VButton));
        button.SetValue(ContentControl.ContentProperty, text);
        button.SetValue(VButton.TypeProperty, VButtonType.Link);
        button.SetValue(VButton.LinkColorProperty, color);
        button.SetValue(VButton.SizeProperty, VSize.Small);
        button.SetValue(FrameworkElement.TagProperty, tag);
        parent.AppendChild(button);
    }

    /// <summary>
    /// 按当前的关键字、状态和分页重新取数。真实项目里这里就是调接口。
    /// </summary>
    public void Reload()
    {
        var filtered = MockData.Filter(_rows, KeywordInput.Text, StatusSelect.SelectedValue as string ?? MockData.AnyStatus).ToList();

        Grid.TotalCount = filtered.Count;
        var page = Math.Max(1, Grid.CurrentPage);
        Grid.ItemsSource = filtered
            .Skip((page - 1) * Grid.PageSize)
            .Take(Grid.PageSize)
            .ToList();
    }

    private void Grid_PaginationChanged(object? sender, VTablePageChangedEventArgs e)
    {
        // 每页条数变了之后当前页可能越界，先按新页数收回来再取数
        var pageCount = Math.Max(1, (Grid.TotalCount + Grid.PageSize - 1) / Grid.PageSize);
        if (pageCount < Grid.CurrentPage)
        {
            Grid.SetCurrentValue(VTable.CurrentPageProperty, pageCount);
            return;
        }

        Reload();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        Grid.CurrentPage = 1;
        Reload();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        KeywordInput.Clear();
        StatusSelect.SelectedIndex = 0;
        Search_Click(sender, e);
    }

    private void Add_Click(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void RowAction_Click(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not VButton { Tag: string action } button)
            return;

        var row = FindParent<DataGridRow>(button)?.Item as OrderRow;
        switch (action)
        {
            case "Edit" when row is not null:
                OpenEditor(row);
                break;
            case "Delete" when row is not null:
                ConfirmDelete(row);
                break;
        }
    }

    private void ConfirmDelete(OrderRow row)
    {
        var dialog = new VDialog
        {
            Title = "确认删除",
            DialogWidth = 380,
            Content = new TextBlock
            {
                Text = $"删除「{row.Name}」（编号 {row.Id}）后无法恢复，确定吗？",
                TextWrapping = TextWrapping.Wrap
            }
        };
        var confirm = new VButton { Content = "确定", Type = VButtonType.Danger };
        var cancel = new VButton { Content = "取消", Margin = new Thickness(8, 0, 0, 0) };
        confirm.Click += (_, _) => dialog.Close(true);
        cancel.Click += (_, _) => dialog.Close();
        dialog.Footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children = { cancel, confirm }
        };
        dialog.Closed += (_, _) =>
        {
            if (dialog.Result is not true)
                return;

            _rows.RemoveAll(item => item.Id == row.Id);
            Reload();
            VMessage.Success("删除成功");
        };
        dialog.Show();
    }

    private void OpenEditor(OrderRow? row)
    {
        var isEdit = row is not null;
        var nameInput = new VInput { Placeholder = "请输入名称", Text = row?.Name ?? string.Empty, Clearable = true };
        var cityInput = new VInput { Placeholder = "请输入城市", Text = row?.City ?? string.Empty, Clearable = true };
        var form = new StackPanel();
        form.Children.Add(new TextBlock { Text = "名称", FontSize = 14, Margin = new Thickness(0, 0, 0, 8) });
        form.Children.Add(nameInput);
        form.Children.Add(new TextBlock { Text = "城市", FontSize = 14, Margin = new Thickness(0, 16, 0, 8) });
        form.Children.Add(cityInput);

        var dialog = new VDialog
        {
            Title = isEdit ? "编辑订单" : "新增订单",
            DialogWidth = 420,
            Content = form
        };
        var save = new VButton { Content = "保存", Type = VButtonType.Primary };
        var cancel = new VButton { Content = "取消", Margin = new Thickness(8, 0, 0, 0) };
        cancel.Click += (_, _) => dialog.Close();
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(nameInput.Text))
            {
                VMessage.Warning("名称不能为空");
                return;
            }

            dialog.Close((nameInput.Text.Trim(), cityInput.Text.Trim()));
        };
        dialog.Footer = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Children = { cancel, save }
        };
        dialog.Closed += (_, _) =>
        {
            if (dialog.Result is not ValueTuple<string, string> value)
                return;

            if (row is not null)
            {
                var index = _rows.FindIndex(item => item.Id == row.Id);
                _rows[index] = new OrderRow
                {
                    Id = row.Id, Name = value.Item1, City = value.Item2, Status = row.Status,
                    CreatedAt = row.CreatedAt, Amount = row.Amount, Owner = row.Owner, Enabled = row.Enabled
                };
            }
            else
            {
                _rows.Insert(0, new OrderRow
                {
                    Id = _rows.Count == 0 ? 1 : _rows.Max(item => item.Id) + 1,
                    Name = value.Item1, City = value.Item2, Status = "草稿",
                    CreatedAt = DateTime.Now, Amount = 0m, Owner = "我", Enabled = true
                });
                Grid.CurrentPage = 1;
            }

            Reload();
            VMessage.Success(isEdit ? "保存成功" : "新增成功");
        };
        dialog.Show();
    }

    private static T? FindParent<T>(DependencyObject? node) where T : DependencyObject
    {
        while (node is not null)
        {
            if (node is T match)
                return match;
            node = node is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(node)
                : LogicalTreeHelper.GetParent(node);
        }

        return null;
    }
}
