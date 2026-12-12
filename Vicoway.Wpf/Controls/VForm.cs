using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Vicoway.Wpf.Controls;

/// <summary>表单项标题的位置。</summary>
public enum VFormLabelPosition
{
    /// <summary>标题在控件左侧。</summary>
    Left,
    /// <summary>标题在控件上方。</summary>
    Top
}

/// <summary>校验规则。返回值 true 表示通过；不通过时给出提示文案。</summary>
public abstract class VFormRule
{
    /// <summary>不通过时的提示；不填就用规则自带的默认文案。</summary>
    public string? Message { get; set; }

    public abstract bool Validate(object? value, out string? message);

    protected static bool IsEmpty(object? value) => value switch
    {
        null => true,
        string text => string.IsNullOrWhiteSpace(text),
        _ => false
    };
}

/// <summary>必填。</summary>
public sealed class VRequiredRule : VFormRule
{
    public override bool Validate(object? value, out string? message)
    {
        if (!IsEmpty(value))
        {
            message = null;
            return true;
        }

        message = Message ?? "此项为必填";
        return false;
    }
}

/// <summary>字符串长度范围（闭区间）。</summary>
public sealed class VLengthRule : VFormRule
{
    public int Min { get; set; }

    public int Max { get; set; } = int.MaxValue;

    public override bool Validate(object? value, out string? message)
    {
        var length = value?.ToString()?.Length ?? 0;
        if (length >= Min && length <= Max)
        {
            message = null;
            return true;
        }

        message = Message ?? (Max == int.MaxValue
            ? $"长度不能少于 {Min} 个字符"
            : $"长度需在 {Min} 到 {Max} 个字符之间");
        return false;
    }
}

/// <summary>数值范围（闭区间）。</summary>
public sealed class VRangeRule : VFormRule
{
    public double Min { get; set; } = double.MinValue;

    public double Max { get; set; } = double.MaxValue;

    public override bool Validate(object? value, out string? message)
    {
        if (IsEmpty(value))
        {
            message = null;
            return true;
        }

        if (TryToDouble(value, out var number) && number >= Min && number <= Max)
        {
            message = null;
            return true;
        }

        message = Message ?? $"取值需在 {Min} 到 {Max} 之间";
        return false;
    }

    private static bool TryToDouble(object? value, out double number)
    {
        switch (value)
        {
            case double d:
                number = d;
                return true;
            case int i:
                number = i;
                return true;
            case long l:
                number = l;
                return true;
            case decimal m:
                number = (double)m;
                return true;
            case string text when double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out number):
                return true;
            default:
                number = 0;
                return false;
        }
    }
}

/// <summary>正则匹配。</summary>
public sealed class VPatternRule : VFormRule
{
    public string Pattern { get; set; } = string.Empty;

    public override bool Validate(object? value, out string? message)
    {
        if (IsEmpty(value) || string.IsNullOrEmpty(Pattern))
        {
            message = null;
            return true;
        }

        if (Regex.IsMatch(value!.ToString() ?? string.Empty, Pattern))
        {
            message = null;
            return true;
        }

        message = Message ?? "格式不正确";
        return false;
    }
}

/// <summary>自定义校验：返回 null 表示通过，否则是提示文案。</summary>
public sealed class VCustomRule : VFormRule
{
    public Func<object?, string?>? Validator { get; set; }

    public override bool Validate(object? value, out string? message)
    {
        var result = Validator?.Invoke(value);
        message = result is null ? null : Message ?? result;
        return result is null;
    }
}

/// <summary>
/// 表单项：标题 + 控件 + 校验提示。校验值直接从内容控件上读（输入框、下拉、数字框、开关、日期、滑块等），
/// 也可以用 <see cref="ValueMember"/> 指定要读的属性名。
/// </summary>
public class VFormItem : ContentControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(string), typeof(VFormItem), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsRequiredProperty = DependencyProperty.Register(
        nameof(IsRequired), typeof(bool), typeof(VFormItem), new PropertyMetadata(false));

    public static readonly DependencyProperty ErrorProperty = DependencyProperty.Register(
        nameof(Error), typeof(string), typeof(VFormItem), new PropertyMetadata(string.Empty, OnErrorChanged));

    /// <summary>不填就从内容控件上按类型读；填了就按属性名反射读。</summary>
    public static readonly DependencyProperty ValueMemberProperty = DependencyProperty.Register(
        nameof(ValueMember), typeof(string), typeof(VFormItem), new PropertyMetadata(null));

    private Grid? _root;
    private FrameworkElement? _label;
    private FrameworkElement? _required;
    private FrameworkElement? _content;
    private FrameworkElement? _error;
    private bool _validatedOnce;

    static VFormItem()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VFormItem),
            new FrameworkPropertyMetadata(typeof(VFormItem)));
    }

    public VFormItem()
    {
        // 失焦时复校：已经报过错的项在用户改完之后立刻消掉红字
        LostKeyboardFocus += (_, _) =>
        {
            if (_validatedOnce)
                Validate();
        };
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>当前校验提示；通过时为空串。</summary>
    public string Error
    {
        get => (string)GetValue(ErrorProperty);
        private set => SetValue(ErrorProperty, value);
    }

    public string? ValueMember
    {
        get => (string?)GetValue(ValueMemberProperty);
        set => SetValue(ValueMemberProperty, value);
    }

    /// <summary>校验规则，XAML 里直接往里加。</summary>
    public ObservableCollection<VFormRule> Rules { get; } = new();

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _root = GetTemplateChild("PART_Root") as Grid;
        _label = GetTemplateChild("PART_Label") as FrameworkElement;
        _required = GetTemplateChild("PART_Required") as FrameworkElement;
        _content = GetTemplateChild("PART_Content") as FrameworkElement;
        _error = GetTemplateChild("PART_Error") as FrameworkElement;
        UpdateLayoutMode();
    }

    private static void OnErrorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VFormItem)sender).UpdateErrorVisibility();

    private void UpdateErrorVisibility()
    {
        if (_error is not null)
            _error.Visibility = string.IsNullOrEmpty(Error) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// 标题位置和标题宽度来自 <see cref="VForm"/> 的可继承附加属性，这里只负责把部件摆到位。
    /// </summary>
    internal void UpdateLayoutMode()
    {
        if (_root is null || _label is null || _content is null || _error is null)
            return;

        var top = VForm.GetLabelPosition(this) == VFormLabelPosition.Top;
        var width = VForm.GetLabelWidth(this);

        // 三列：必填星号 / 标题 / 控件。标题在左时第二列是固定宽度，在上时自适应。
        if (_root.ColumnDefinitions.Count >= 3)
            _root.ColumnDefinitions[1].Width = top || double.IsNaN(width)
                ? GridLength.Auto
                : new GridLength(width);

        Place(_required, 0, 0, 1);
        if (_required is not null)
            _required.Margin = new Thickness(0, 0, 4, 0);

        if (top)
        {
            Place(_label, 0, 1, 2);
            Place(_content, 1, 0, 3);
            Place(_error, 2, 0, 3);
        }
        else
        {
            Place(_label, 0, 1, 1);
            Place(_content, 0, 2, 1);
            Place(_error, 1, 2, 1);
        }

        UpdateErrorVisibility();
    }

    private static void Place(FrameworkElement? element, int row, int column, int columnSpan)
    {
        if (element is null)
            return;

        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetColumnSpan(element, columnSpan);
    }

    /// <summary>读出当前值：优先 <see cref="ValueMember"/>，否则按内容控件的类型读。</summary>
    public object? ReadValue()
    {
        if (Content is not DependencyObject content)
            return null;

        if (!string.IsNullOrEmpty(ValueMember))
            return content.GetType().GetProperty(ValueMember)?.GetValue(content);

        return content switch
        {
            VInput input => input.Text,
            TextBox textBox => textBox.Text,
            PasswordBox passwordBox => passwordBox.Password,
            VSelect select => select.SelectedValue,
            VInputNumber number => number.Value,
            VCheckBox check => check.IsChecked,
            VRadioButton radio => radio.IsChecked,
            VSwitch toggle => toggle.IsChecked,
            VSlider slider => slider.Value,
            VTreeSelect treeSelect => treeSelect.SelectedValue,
            VDateTimePickerBase picker => picker.SelectedDate,
            ComboBox combo => combo.SelectedValue,
            ToggleButton toggleButton => toggleButton.IsChecked,
            _ => null
        };
    }

    /// <summary>跑一遍规则；返回是否通过。</summary>
    public bool Validate()
    {
        _validatedOnce = true;
        var value = ReadValue();
        foreach (var rule in Rules)
        {
            if (rule.Validate(value, out var message))
                continue;

            Error = message ?? "校验未通过";
            return false;
        }

        Error = string.Empty;
        return true;
    }

    /// <summary>清掉错误提示（下次提交前不再显示）。</summary>
    public void ClearError()
    {
        _validatedOnce = false;
        Error = string.Empty;
    }
}

/// <summary>
/// 表单：纵向排列表单项，统一标题宽度和标题位置，提交前 <see cref="Validate"/> 一次校验全部。
/// </summary>
public class VForm : ItemsControl
{
    /// <summary>标题宽度（像素）。可继承：表单项上不单独设就跟着表单走。</summary>
    public static readonly DependencyProperty LabelWidthProperty = DependencyProperty.RegisterAttached(
        "LabelWidth", typeof(double), typeof(VForm),
        new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.Inherits, OnLabelWidthChanged));

    /// <summary>标题位置。可继承。</summary>
    public static readonly DependencyProperty LabelPositionProperty = DependencyProperty.RegisterAttached(
        "LabelPosition", typeof(VFormLabelPosition), typeof(VForm),
        new FrameworkPropertyMetadata(VFormLabelPosition.Left, FrameworkPropertyMetadataOptions.Inherits, OnLabelPositionChanged));

    static VForm()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VForm),
            new FrameworkPropertyMetadata(typeof(VForm)));
    }

    public double LabelWidth
    {
        get => (double)GetValue(LabelWidthProperty);
        set => SetValue(LabelWidthProperty, value);
    }

    public VFormLabelPosition LabelPosition
    {
        get => (VFormLabelPosition)GetValue(LabelPositionProperty);
        set => SetValue(LabelPositionProperty, value);
    }

    public static double GetLabelWidth(DependencyObject obj) => (double)obj.GetValue(LabelWidthProperty);

    public static void SetLabelWidth(DependencyObject obj, double value) => obj.SetValue(LabelWidthProperty, value);

    public static VFormLabelPosition GetLabelPosition(DependencyObject obj)
        => (VFormLabelPosition)obj.GetValue(LabelPositionProperty);

    public static void SetLabelPosition(DependencyObject obj, VFormLabelPosition value)
        => obj.SetValue(LabelPositionProperty, value);

    protected override bool IsItemItsOwnContainerOverride(object item) => item is VFormItem;

    protected override DependencyObject GetContainerForItemOverride() => new VFormItem();

    private static void OnLabelWidthChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => RefreshItems(sender);

    private static void OnLabelPositionChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => RefreshItems(sender);

    /// <summary>可继承属性变了，通知所有表单项重排（它们只在套模板时摆一次位）。</summary>
    private static void RefreshItems(DependencyObject sender)
    {
        if (sender is not VForm form)
            return;

        foreach (var item in form.Items.OfType<VFormItem>())
            item.UpdateLayoutMode();
    }

    /// <summary>校验全部表单项；全部通过返回 true。</summary>
    public bool Validate()
    {
        var passed = true;
        foreach (var item in Items.OfType<VFormItem>())
            passed &= item.Validate();

        return passed;
    }

    /// <summary>清掉所有错误提示。</summary>
    public void ClearErrors()
    {
        foreach (var item in Items.OfType<VFormItem>())
            item.ClearError();
    }

    /// <summary>当前所有错误提示。</summary>
    public IReadOnlyList<string> Errors
        => Items.OfType<VFormItem>()
            .Where(item => !string.IsNullOrEmpty(item.Error))
            .Select(item => $"{item.Label}：{item.Error}")
            .ToArray();
}
