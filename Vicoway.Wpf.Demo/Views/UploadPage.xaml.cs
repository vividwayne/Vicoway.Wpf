namespace Vicoway.Wpf.Demo.Views;

public partial class UploadPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["按钮上传"] = @"<co:VUpload Multiple=""True"" Limit=""3"" Accept="".txt,.pdf"" Width=""520"" />",
        ["拖拽上传"] = @"<co:VUpload Drag=""True"" Multiple=""True"" Accept=""image/*"" Width=""520"" MinHeight=""220"" />"
    };

    public UploadPage() => InitializeComponent();
}
