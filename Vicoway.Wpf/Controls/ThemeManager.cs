using System.Windows;

namespace Vicoway.Wpf.Controls;

public enum ThemeMode
{
    Light,
    Dark,
    HighContrast
}

public static class ThemeManager
{
    private static readonly object SyncRoot = new();
    private static ResourceDictionary? _lightTokens;
    private static ResourceDictionary? _activeThemeTokens;

    public static ThemeMode CurrentTheme { get; private set; } = ThemeMode.Light;

    public static event EventHandler? ThemeChanged;

    public static void ApplyTheme(ThemeMode theme)
    {
        var application = Application.Current;
        if (application is null)
            return;

        lock (SyncRoot)
        {
            EnsureInitialized();
            if (_activeThemeTokens is not null)
                application.Resources.MergedDictionaries.Remove(_activeThemeTokens);
            _activeThemeTokens = theme switch
            {
                ThemeMode.Dark => LoadTheme("Theme.Dark.xaml"),
                ThemeMode.HighContrast => LoadTheme("Theme.HighContrast.xaml"),
                _ => null
            };
            if (_activeThemeTokens is not null)
                application.Resources.MergedDictionaries.Add(_activeThemeTokens);
            CurrentTheme = theme;
        }

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void EnsureInitialized()
    {
        var application = Application.Current;
        if (application is null)
            return;

        lock (SyncRoot)
        {
            if (_lightTokens is not null)
                return;
            _lightTokens = application.Resources.MergedDictionaries.FirstOrDefault(dictionary =>
                dictionary.Source?.OriginalString.EndsWith("/Themes/DesignTokens.xaml", StringComparison.OrdinalIgnoreCase) == true)
                ?? LoadTheme("DesignTokens.xaml");
            if (!application.Resources.MergedDictionaries.Contains(_lightTokens))
                application.Resources.MergedDictionaries.Add(_lightTokens);

            // 细滚动条的隐式样式只有合并进应用资源才会作用于整个应用
            //（Generic.xaml 里的隐式样式只对本程序集的控件生效，覆盖不到系统控件的滚动条）
            var scrollBars = application.Resources.MergedDictionaries.FirstOrDefault(dictionary =>
                dictionary.Source?.OriginalString.EndsWith("/Themes/VScrollBar.xaml", StringComparison.OrdinalIgnoreCase) == true);
            if (scrollBars is null)
            {
                scrollBars = LoadTheme("VScrollBar.xaml");
                var index = application.Resources.MergedDictionaries.IndexOf(_lightTokens) + 1;
                application.Resources.MergedDictionaries.Insert(index, scrollBars);
            }
        }
    }

    private static ResourceDictionary LoadTheme(string fileName)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri(
                $"pack://application:,,,/Vicoway.Wpf;component/Themes/{fileName}",
                UriKind.Absolute)
        };
        return dictionary;
    }
}
