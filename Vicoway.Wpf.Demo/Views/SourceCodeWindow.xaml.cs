using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Vicoway.Wpf.Demo.Views;

public partial class SourceCodeWindow : Window
{
    public SourceCodeWindow(string title, string code)
    {
        InitializeComponent();
        SourceTitle.Text = title;
        SourceCode.Text = code;
        Owner = Application.Current.MainWindow;
        if (Environment.GetEnvironmentVariable("AUTOTEST") == "1")
            Loaded += (_, _) => RunAutotest();
    }

    private void RunAutotest()
    {
        UpdateLayout();
        if (string.IsNullOrWhiteSpace(SourceCode.Text))
            throw new InvalidOperationException("Source code is empty");

        var bitmap = new RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(this);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(Path.Combine(AppContext.BaseDirectory, "demo-source.png"));
        encoder.Save(stream);
        Close();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
