using System.Windows;
using System.Windows.Controls;

namespace Vicoway.Wpf.Controls;

public class VRadioButton : RadioButton
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(object), typeof(VRadioButton), new PropertyMetadata(null));

    public object Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty IsBorderedProperty = DependencyProperty.Register(
        nameof(IsBordered), typeof(bool), typeof(VRadioButton), new PropertyMetadata(false));

    public static readonly DependencyProperty IsButtonProperty = DependencyProperty.Register(
        nameof(IsButton), typeof(bool), typeof(VRadioButton), new PropertyMetadata(false));

    public bool IsBordered
    {
        get => (bool)GetValue(IsBorderedProperty);
        set => SetValue(IsBorderedProperty, value);
    }

    public bool IsButton
    {
        get => (bool)GetValue(IsButtonProperty);
        set => SetValue(IsButtonProperty, value);
    }

    static VRadioButton()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VRadioButton),
            new FrameworkPropertyMetadata(typeof(VRadioButton)));
    }
}

/// <summary>
/// 单选组：把子级 VRadioButton 的 Value 与 SelectedValue 双向同步。
/// </summary>
public class VRadioGroup : StackPanel
{
    public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register(
        nameof(SelectedValue), typeof(object), typeof(VRadioGroup),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedValueChanged));

    private bool _syncing;

    public object SelectedValue
    {
        get => GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    private static void OnSelectedValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var group = (VRadioGroup)sender;
        if (group._syncing)
            return;

        group._syncing = true;
        foreach (var radio in group.Children.OfType<VRadioButton>())
            radio.SetCurrentValue(RadioButton.IsCheckedProperty, e.NewValue is not null && Equals(radio.Value, e.NewValue));
        group._syncing = false;
    }

    protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        if (visualRemoved is VRadioButton removed)
        {
            removed.Loaded -= Radio_Loaded;
            removed.Checked -= Radio_Checked;
            removed.Unchecked -= Radio_Unchecked;
        }

        if (visualAdded is VRadioButton added)
        {
            added.Loaded += Radio_Loaded;
            added.Checked += Radio_Checked;
            added.Unchecked += Radio_Unchecked;
            if (added.IsChecked == true)
                SynchronizeFromChildren();
            else if (SelectedValue is not null && Equals(added.Value, SelectedValue))
                added.SetCurrentValue(RadioButton.IsCheckedProperty, true);
        }
    }

    private void Radio_Loaded(object sender, RoutedEventArgs e) => SynchronizeFromChildren();

    private void Radio_Checked(object sender, RoutedEventArgs e)
    {
        if (!_syncing && sender is VRadioButton selected)
            SetCurrentValue(SelectedValueProperty, selected.Value);
    }

    private void Radio_Unchecked(object sender, RoutedEventArgs e)
    {
        if (_syncing || sender is not VRadioButton)
            return;

        var selected = Children.OfType<VRadioButton>().FirstOrDefault(radio => radio.IsChecked == true);
        SetCurrentValue(SelectedValueProperty, selected?.Value);
    }

    private void SynchronizeFromChildren()
    {
        if (_syncing)
            return;

        var selected = Children.OfType<VRadioButton>().FirstOrDefault(radio => radio.IsChecked == true);
        if (selected is not null)
            SetCurrentValue(SelectedValueProperty, selected.Value);
    }
}
