using System.Windows;
using System.Windows.Controls;

namespace Vicoway.Wpf.Controls;

public class VCheckBox : CheckBox
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(object), typeof(VCheckBox), new PropertyMetadata(null));

    public object Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    static VCheckBox()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCheckBox),
            new FrameworkPropertyMetadata(typeof(VCheckBox)));
    }
}
