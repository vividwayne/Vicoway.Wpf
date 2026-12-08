using System.Windows;
using Vicoway.Wpf.Demo.Samples;

namespace Vicoway.Wpf.Demo.Views;

public partial class OverviewPage : ExamplePage
{
    public OverviewPage()
    {
        InitializeComponent();
        QuickStartCode.Text = @"<Window
    xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
    xmlns:co=""clr-namespace:Vicoway.Wpf.Controls;assembly=Vicoway.Wpf""
    xmlns:enums=""clr-namespace:Vicoway.Wpf.Enums;assembly=Vicoway.Wpf"">

    <StackPanel Margin=""24"">
        <co:VButton Content=""主要按钮"" Type=""Primary"" Margin=""0,0,10,0"" />
        <co:VButton Content=""链接按钮"" Type=""Link"" />
    </StackPanel>
</Window>";
    }

    private void OpenChromeSample_Click(object sender, RoutedEventArgs e)
    {
        var window = new CustomChromeWindow
        {
            Owner = Window.GetWindow(this)
        };

        window.Show();
    }
}
