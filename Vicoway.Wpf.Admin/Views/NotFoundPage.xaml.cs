using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Admin.Views;

namespace Vicoway.Wpf.Admin.Views;

public partial class NotFoundPage : UserControl
{
    public NotFoundPage() => InitializeComponent();

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is ShellWindow shell)
            shell.Navigate("dashboard");
    }
}
