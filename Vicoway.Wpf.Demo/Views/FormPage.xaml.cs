using System.Windows;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Demo.Views;

public partial class FormPage : ExamplePage
{
    protected override IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>
    {
        ["基础用法"] = @"<co:VForm LabelWidth=""90"">
    <co:VFormItem Label=""项目名称"" IsRequired=""True"">
        <co:VFormItem.Rules>
            <co:VRequiredRule />
            <co:VLengthRule Min=""2"" Max=""20"" />
        </co:VFormItem.Rules>
        <co:VInput Placeholder=""2 ~ 20 个字符"" />
    </co:VFormItem>
    <co:VFormItem Label=""年龄"">
        <co:VFormItem.Rules>
            <co:VRangeRule Min=""18"" Max=""60"" />
        </co:VFormItem.Rules>
        <co:VInputNumber Minimum=""0"" Maximum=""120"" />
    </co:VFormItem>
</co:VForm>

// 提交时整体校验
if (BasicForm.Validate())
    VMessage.Success(""校验通过"");",
        ["标题在上"] = @"<co:VForm LabelPosition=""Top"">
    <co:VFormItem Label=""密码"" IsRequired=""True"">
        <co:VFormItem.Rules>
            <co:VRequiredRule />
            <co:VLengthRule Min=""6"" />
        </co:VFormItem.Rules>
        <co:VPasswordBox />
    </co:VFormItem>
</co:VForm>

// 自定义规则：返回 null 表示通过
ConfirmRule.Validator = value => value?.ToString() == Password ? null : ""两次输入不一致"";"
    };

    public FormPage()
    {
        InitializeComponent();

        // 自定义规则：确认密码要和密码一致。规则拿不到别的控件，这里用闭包读另一个表单项
        var passwordItem = TopForm.Items.OfType<VFormItem>().First();
        var confirmItem = TopForm.Items.OfType<VFormItem>().Last();
        ConfirmRule.Validator = value =>
        {
            var password = passwordItem.ReadValue() as string;
            var confirm = value as string;
            return string.IsNullOrEmpty(confirm) || password == confirm ? null : "两次输入不一致";
        };
        _ = confirmItem;
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        if (BasicForm.Validate())
        {
            ResultText.Text = "校验通过，可以提交。";
            return;
        }

        ResultText.Text = "校验未通过：" + string.Join("；", BasicForm.Errors);
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        BasicForm.ClearErrors();
        ResultText.Text = string.Empty;
    }

    private void TopSubmit_Click(object sender, RoutedEventArgs e)
    {
        TopResultText.Text = TopForm.Validate()
            ? "校验通过。"
            : "校验未通过：" + string.Join("；", TopForm.Errors);
    }
}
