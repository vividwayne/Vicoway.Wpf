using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Demo.Models;

namespace Vicoway.Wpf.Demo.Views;

public partial class TablePage : ExamplePage
{
    private readonly List<DemoTableRow> _allRows = CreateRows();
    private List<DemoTableRow> _advancedRows = new();
    private List<DemoTableRow> _fixedActionRows = new();
    private string? _sortPath;
    private bool _sortAscending = true;
    private bool _reloadingAdvanced;

    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础表格"] = @"<co:VTable ItemsSource=""{Binding Orders}"" AutoGenerateColumns=""False"" IsReadOnly=""True"">
    <co:VTable.Columns>
        <DataGridTextColumn Header=""波次号"" Binding=""{Binding OrderId}"" Width=""150"" />
        <DataGridTextColumn Header=""城市"" Binding=""{Binding City}"" Width=""130"" />
        <DataGridTextColumn Header=""金额"" Binding=""{Binding Amount, StringFormat=N2}"" Width=""130"" />
        <DataGridTextColumn Header=""状态"" Binding=""{Binding Status}"" Width=""*"" MinWidth=""120"" />
    </co:VTable.Columns>
</co:VTable>",
        ["自定义表头与列样式"] = @"<co:VTable ItemsSource=""{Binding Orders}""
          HeaderStyle=""{StaticResource DemoTableHeaderStyle}""
          ColumnStyle=""{StaticResource DemoColumnStyle}"">
    <co:VTable.Columns>
        <co:VTableColumn Header=""波次号"" Binding=""{Binding OrderId}"" Width=""150"" />
        <co:VTableColumn Header=""城市"" Binding=""{Binding City}"" Width=""130"" />
        <co:VTableColumn Header=""金额"" Binding=""{Binding Amount, StringFormat=N2}"" Width=""140""
                        HeaderStyle=""{StaticResource DemoAmountHeaderStyle}""
                        CellStyle=""{StaticResource DemoAmountCellStyle}"" />
        <co:VTableColumn Header=""状态"" Binding=""{Binding Status}"" Width=""*""
                        CellStyle=""{StaticResource DemoStatusCellStyle}"" />
    </co:VTable.Columns>
</co:VTable>",
        ["功能联动"] = @"<co:VTable ShowSelectionColumn=""True"" ShowExpandColumn=""True""
          ShowPagination=""True"" FrozenColumnCount=""3"" PageSize=""5""
          Sorting=""Table_Sorting"" PaginationChanged=""Table_PaginationChanged""
          FilterChanged=""Table_FilterChanged"">
    <co:VTable.Columns>
        <co:VTableColumn Header=""波次号"" Binding=""{Binding OrderId}"" Width=""180"" />
        <co:VTableColumn Header=""城市"" Binding=""{Binding City}"" Width=""140""
                        Filters=""{StaticResource DemoCityFilters}"" />
        <co:VTableColumn Header=""金额"" Binding=""{Binding Amount, StringFormat=N2}"" Width=""150"" />
        <co:VTableColumn Header=""状态"" Binding=""{Binding Status}"" Width=""130""
                        Filters=""{StaticResource DemoStatusFilters}"" />
        <co:VTableColumn Header=""备注"" Binding=""{Binding Remark}"" Width=""200"" />
        <co:VTableColumn Header=""创建时间"" Binding=""{Binding CreatedAt, StringFormat=yyyy-MM-dd HH:mm}"" Width=""190"" />
        <co:VTableColumn Header=""负责人"" Binding=""{Binding Owner}"" Width=""140"" />
    </co:VTable.Columns>
</co:VTable>",
        ["右侧固定操作列"] = @"<co:VTable x:Name=""FixedActionTable"" AutoGenerateColumns=""False"" IsReadOnly=""True""
          CanUserReorderColumns=""False"" HorizontalScrollBarVisibility=""Disabled""
          HeaderStyle=""{StaticResource FixedTableHeaderStyle}"">
    <co:VTable.Columns>
        <co:VTableColumn Header=""波次号"" Binding=""{Binding OrderId}"" Width=""150"" />
        <co:VTableColumn Header=""城市"" Binding=""{Binding City}"" Width=""120"" />
        <co:VTableColumn Header=""金额"" Binding=""{Binding Amount, StringFormat=N2}"" Width=""140""
                        SortMemberPath=""Amount"" SortDirection=""Ascending""
                        ElementStyle=""{StaticResource FixedAmountTextStyle}"" />
        <co:VTableColumn Header=""状态"" Binding=""{Binding Status}"" Width=""*"" MinWidth=""120"" />
        <DataGridTemplateColumn Header=""查看"" Width=""80"" CanUserSort=""False"">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate><co:VButton Content=""查看"" Type=""Link"" Size=""Small"" /></DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
        <DataGridTemplateColumn Header=""删除"" Width=""80"" CanUserSort=""False"">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate><co:VButton Content=""删除"" Type=""Link"" LinkColor=""Danger"" Size=""Small"" /></DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
    </co:VTable.Columns>
</co:VTable>"
    };

    public TablePage()
    {
        InitializeComponent();
        AmountPrecisionSelector.SelectedIndex = 2;
        AdvancedTable.FrozenColumnCount = 3;
        DemoTable.ItemsSource = _allRows.Take(5).ToArray();
        _fixedActionRows = _allRows.OrderBy(row => row.Amount).ToList();
        FixedActionTable.ItemsSource = _fixedActionRows;
        ReloadAdvancedRows(resetPage: false);
    }

    private static List<DemoTableRow> CreateRows()
    {
        var cities = new[] { "北京", "上海", "广州" };
        var statuses = new[] { "待复核", "复核中", "已复核" };
        var remarks = new[] { "普通订单", "加急订单", "批量采购", "门店补货" };
        var owners = new[] { "林晓", "陈宇", "周宁", "许安" };
        return Enumerable.Range(1, 23).Select(index => new DemoTableRow
        {
            OrderId = $"W2026{index:000000}",
            City = cities[(index - 1) % cities.Length],
            Amount = 300m + index * 137.25m,
            Status = statuses[(index - 1) % statuses.Length],
            Remark = remarks[(index - 1) % remarks.Length],
            CreatedAt = new DateTime(2026, 11, 1).AddDays(index - 1).AddHours(9 + index % 8),
            Owner = owners[(index - 1) % owners.Length]
        }).ToList();
    }

    private void ReloadAdvancedRows(bool resetPage)
    {
        if (_reloadingAdvanced)
            return;
        _reloadingAdvanced = true;
        try
        {
            if (resetPage)
                AdvancedTable.CurrentPage = 1;
            var rows = AdvancedTable.GetFilteredRows(_allRows).Cast<DemoTableRow>().AsEnumerable();
            if (!string.IsNullOrEmpty(_sortPath))
            {
                if (_sortPath == nameof(DemoTableRow.Amount))
                    rows = _sortAscending ? rows.OrderBy(row => row.Amount) : rows.OrderByDescending(row => row.Amount);
                else
                    rows = _sortAscending ? rows.OrderBy(row => GetSortValue(row, _sortPath)) : rows.OrderByDescending(row => GetSortValue(row, _sortPath));
            }

            _advancedRows = rows.ToList();
            AdvancedTable.TotalCount = _advancedRows.Count;
            AdvancedTable.ItemsSource = _advancedRows
                .Skip((AdvancedTable.CurrentPage - 1) * AdvancedTable.PageSize)
                .Take(AdvancedTable.PageSize)
                .ToArray();
            AdvancedTable.EmptyText = _advancedRows.Count == 0 ? "没有符合筛选条件的数据" : "暂无数据";
            UpdateSelectedCount();
        }
        finally
        {
            _reloadingAdvanced = false;
        }
    }

    private static object GetSortValue(DemoTableRow row, string path) => path switch
    {
        nameof(DemoTableRow.OrderId) => row.OrderId,
        nameof(DemoTableRow.City) => row.City,
        nameof(DemoTableRow.Amount) => row.Amount,
        nameof(DemoTableRow.Status) => row.Status,
        nameof(DemoTableRow.Remark) => row.Remark,
        nameof(DemoTableRow.CreatedAt) => row.CreatedAt,
        nameof(DemoTableRow.Owner) => row.Owner,
        _ => row.OrderId
    };

    private void AdvancedTable_Sorting(object sender, DataGridSortingEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Column.SortMemberPath))
            return;
        e.Handled = true;
        var direction = e.Column.SortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;
        _sortPath = e.Column.SortMemberPath;
        _sortAscending = direction == ListSortDirection.Ascending;
        e.Column.SortDirection = direction;
        ReloadAdvancedRows(resetPage: false);
    }

    private void AdvancedTable_PaginationChanged(object? sender, VTablePageChangedEventArgs e)
        => ReloadAdvancedRows(resetPage: false);

    private void AdvancedTable_FilterChanged(object? sender, EventArgs e)
        => ReloadAdvancedRows(resetPage: true);

    private void AdvancedTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => UpdateSelectedCount();

    private void UpdateSelectedCount()
        => SelectedCountText.Text = $"已选择 {AdvancedTable.SelectedItems.Count} 项";

    private void AmountPrecisionSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is not VSelect { SelectedValue: string value } ||
            !int.TryParse(value, out var precision))
            return;
        FixedAmountColumn.Binding = new Binding(nameof(DemoTableRow.Amount))
        {
            StringFormat = "N" + precision
        };
        FixedActionStatusText.Text = $"金额保留 {precision} 位小数";
    }

    private void FixedTableView_Click(object sender, RoutedEventArgs e)
    {
        if (sender is VButton { Tag: DemoTableRow row })
            FixedActionStatusText.Text = $"查看：{row.OrderId}";
    }

    private void FixedTableDelete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not VButton { Tag: DemoTableRow row })
            return;
        _fixedActionRows.Remove(row);
        FixedActionTable.ItemsSource = _fixedActionRows.ToArray();
        FixedActionStatusText.Text = $"已删除：{row.OrderId}";
    }

    private async void Reload_Click(object sender, RoutedEventArgs e)
    {
        AdvancedTable.IsLoading = true;
        await Task.Delay(450);
        ReloadAdvancedRows(resetPage: false);
        AdvancedTable.IsLoading = false;
    }

    private void ClearFilters_Click(object sender, RoutedEventArgs e) => AdvancedTable.ClearFilters();
}
