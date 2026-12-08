namespace Vicoway.Wpf.Admin.Services;

/// <summary>
/// 当前登录用户。
/// </summary>
public sealed record Session(string Name, string Role)
{
    public string Initial => string.IsNullOrEmpty(Name) ? "?" : Name[..1];
}
