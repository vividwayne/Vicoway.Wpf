using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Services;

/// <summary>
/// 表格里的一行。只用于演示，真实项目里换成你的数据模型。
/// </summary>
public sealed class OrderRow
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public decimal Amount { get; init; }
    public string Owner { get; init; } = string.Empty;
    public bool Enabled { get; set; }

    public VTagType StatusType => Status switch
    {
        "已发布" => VTagType.Success,
        "待审核" => VTagType.Warning,
        "已下架" => VTagType.Danger,
        _ => VTagType.Info
    };
}

/// <summary>
/// 演示用的假数据。没有后端，所有页面从这里取数。
/// </summary>
public static class MockData
{
    public const string AnyStatus = "全部状态";
    public static readonly string[] Statuses = { "已发布", "待审核", "草稿", "已下架" };

    private static readonly string[] Names =
    {
        "智能手表 Pro", "无线耳机", "便携充电宝", "机械键盘", "人体工学椅", "4K 显示器",
        "降噪头戴耳机", "迷你投影仪", "电动升降桌", "桌面收纳架", "USB-C 扩展坞", "阅读台灯"
    };

    private static readonly string[] Cities = { "北京", "上海", "广州", "深圳", "杭州", "成都" };
    private static readonly string[] Owners = { "林晓", "陈宇", "周宁", "许安" };

    public static readonly double[] Visits =
    {
        120, 132, 101, 134, 90, 230, 210, 182, 191, 234, 290, 330, 310, 265, 240,
        280, 310, 340, 300, 250, 220, 260, 300, 350, 380, 340, 290, 330, 360, 400
    };

    public static readonly string[] WeekDays = { "周一", "周二", "周三", "周四", "周五", "周六", "周日" };
    public static readonly double[] WeekTasks = { 32, 48, 40, 62, 55, 20, 14 };

    public static readonly (string Title, int Percent)[] Todos =
    {
        ("季度报表审核", 100), ("新版首页设计稿评审", 80), ("供应商合同续签", 60),
        ("仓库盘点", 35), ("客服培训材料", 10)
    };

    public static readonly (string Name, string Role)[] Team =
    {
        ("林晓", "产品"), ("陈宇", "前端"), ("周宁", "后端"), ("许安", "测试")
    };

    public static readonly (string Skill, int Percent)[] Skills =
    {
        ("Vue", 85), ("React", 70), ("WPF", 90), ("SQL", 60)
    };

    /// <summary>
    /// 生成订单数据，顺序固定，刷新页面不会变。
    /// </summary>
    public static List<OrderRow> Orders(int count = 57)
    {
        var rows = new List<OrderRow>(count);
        for (var i = 1; i <= count; i++)
        {
            rows.Add(new OrderRow
            {
                Id = i,
                Name = Names[(i - 1) % Names.Length],
                City = Cities[(i * 5) % Cities.Length],
                Status = Statuses[(i * 7) % Statuses.Length],
                CreatedAt = new DateTime(2026, 11, 1).AddDays((i - 1) % 28).AddHours(9 + i % 9),
                Amount = 99m + (i * 137) % 900 + ((i * 37) % 100) * 0.25m,
                Owner = Owners[(i * 3) % Owners.Length],
                Enabled = i % 4 != 0
            });
        }

        return rows;
    }

    /// <summary>
    /// 按关键字和状态过滤。关键字匹配名称、城市或负责人。
    /// </summary>
    public static IEnumerable<OrderRow> Filter(IEnumerable<OrderRow> rows, string keyword, string status)
    {
        keyword = keyword.Trim();
        foreach (var row in rows)
        {
            if (status != AnyStatus && status.Length > 0 && row.Status != status)
                continue;
            if (keyword.Length > 0 &&
                !(row.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                  row.City.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                  row.Owner.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                continue;

            yield return row;
        }
    }

    public static (string Name, int Count, string Delta, VTagType Type)[] Stats() => new[]
    {
        ("今日订单", 4826, "+12.4%", VTagType.Primary),
        ("新增用户", 1293, "+3.1%", VTagType.Success),
        ("待处理消息", 317, "-2.8%", VTagType.Warning),
        ("库存预警", 98, "-1.2%", VTagType.Danger)
    };
}
