using System.Windows;
using System.Windows.Controls;

namespace Vicoway.Wpf.Controls;

public class VProgressBar : ProgressBar
{
    static VProgressBar()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VProgressBar),
            new FrameworkPropertyMetadata(typeof(VProgressBar)));
    }
}
