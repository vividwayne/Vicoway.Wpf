using System.Windows;
using System.Windows.Controls.Primitives;

namespace Vicoway.Wpf.Controls;

public class VSwitch : ToggleButton
{
    static VSwitch()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VSwitch),
            new FrameworkPropertyMetadata(typeof(VSwitch)));
    }
}
