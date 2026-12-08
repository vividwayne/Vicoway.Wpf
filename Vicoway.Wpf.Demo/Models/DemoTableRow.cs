namespace Vicoway.Wpf.Demo.Models;

public sealed class DemoTableRow
{
    public string OrderId { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Remark { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public string Owner { get; init; } = string.Empty;
}
