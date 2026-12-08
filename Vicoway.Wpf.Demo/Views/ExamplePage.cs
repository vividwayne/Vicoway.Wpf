using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Vicoway.Wpf.Demo.Views;

public class ExamplePage : UserControl
{
    protected virtual IReadOnlyDictionary<string, string> SourceCodes { get; } = new Dictionary<string, string>();

    protected void ShowSource_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
            return;

        var key = button.Tag as string ?? FindSectionTitle(button);
        if (key is not null && SourceCodes.TryGetValue(key, out var code))
            new SourceCodeWindow(key, code).ShowDialog();
    }

    private static string? FindSectionTitle(DependencyObject current)
    {
        while (current is not null)
        {
            if (current is Border)
            {
                var grid = VisualTreeHelper.GetChild(current, 0);
                var panel = VisualTreeHelper.GetChild(grid, 0);
                if (VisualTreeHelper.GetChild(panel, 0) is TextBlock title)
                    return title.Text;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }
}
