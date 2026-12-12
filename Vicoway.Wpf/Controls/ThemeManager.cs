using System.Windows;

namespace Vicoway.Wpf.Controls;

/// <summary>配色主题（都不透明）。玻璃质感是另一个维度，见 <see cref="ThemeManager.ApplyGlass"/>。</summary>
public enum ThemeMode
{
    /// <summary>默认浅色。</summary>
    Light,
    /// <summary>深色。</summary>
    Dark,
    /// <summary>高对比度，跟随系统高亮色。</summary>
    HighContrast,
    /// <summary>暖色：橙调主色 + 米白底。</summary>
    Warm,
    /// <summary>护眼绿。</summary>
    Forest,
    /// <summary>冷蓝灰（Nord 风格）。</summary>
    Nord,
    /// <summary>极简灰。</summary>
    Mono
}

public static class ThemeManager
{
    private static readonly object SyncRoot = new();
    private static ResourceDictionary? _lightTokens;
    private static ResourceDictionary? _genericTokens;
    private static ResourceDictionary? _paletteDictionary;
    private static ResourceDictionary? _glassStyles;
    private static ResourceDictionary? _glassTuned;
    private static bool _genericAddedByThemeManager;
    private static GlassOptions? _glass;
    private static GlassBackdrop _backdrop;

    public static ThemeMode CurrentTheme { get; private set; } = ThemeMode.Light;

    /// <summary>当前玻璃参数；没开玻璃时为 null。</summary>
    public static GlassOptions? CurrentGlass => _glass;

    /// <summary>当前窗口背景氛围。</summary>
    public static GlassBackdrop CurrentBackdrop => _backdrop;

    public static event EventHandler? ThemeChanged;

    /// <summary>切换配色主题。开着的玻璃会按新配色重算表面色。</summary>
    public static void ApplyTheme(ThemeMode theme)
    {
        var application = Application.Current;
        if (application is null)
            return;

        lock (SyncRoot)
        {
            EnsureInitialized();

            if (_paletteDictionary is not null)
                application.Resources.MergedDictionaries.Remove(_paletteDictionary);

            _paletteDictionary = theme switch
            {
                ThemeMode.Dark => LoadTheme("Theme.Dark.xaml"),
                ThemeMode.HighContrast => LoadTheme("Theme.HighContrast.xaml"),
                ThemeMode.Warm => LoadTheme("Theme.Warm.xaml"),
                ThemeMode.Forest => LoadTheme("Theme.Forest.xaml"),
                ThemeMode.Nord => LoadTheme("Theme.Nord.xaml"),
                ThemeMode.Mono => LoadTheme("Theme.Mono.xaml"),
                _ => null
            };
            if (_paletteDictionary is not null)
                application.Resources.MergedDictionaries.Add(_paletteDictionary);

            CurrentTheme = theme;

            // 玻璃画刷是按当前配色的表面色算出来的，换配色要重算
            if (_glass is not null)
                RebuildGlass(application);
        }

        ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    /// <summary>
    /// 开 / 关玻璃磨砂质感，并指定窗口背景氛围。传 null 关闭玻璃（背景也跟着关）。
    /// 参数随时可以再调：再调一次就是替换画刷，控件立即生效。
    /// </summary>
    public static void ApplyGlass(GlassOptions? options, GlassBackdrop backdrop = GlassBackdrop.None)
    {
        var application = Application.Current;
        if (application is null)
            return;

        lock (SyncRoot)
        {
            EnsureInitialized();
            _glass = options;
            _backdrop = options is null ? GlassBackdrop.None : backdrop;

            RemoveGlass(application);
            if (options is not null)
                RebuildGlass(application);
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

    /// <summary>
    /// Glass.xaml 里的控件样式是「重新声明同名样式 + BasedOn 原样式」，BasedOn 走 StaticResource，
    /// 原样式必须在解析时就可见，所以玻璃要求把 Generic.xaml 也合并到应用级。
    /// 插到最前面：应用自己的样式仍然优先（合并字典逆序查找，后合并的先命中）。
    /// </summary>
    private static void EnsureGenericAtAppLevel(Application application)
    {
        if (_genericTokens is not null &&
            application.Resources.MergedDictionaries.Contains(_genericTokens))
            return;

        var existing = application.Resources.MergedDictionaries.FirstOrDefault(dictionary =>
            dictionary.Source?.OriginalString.EndsWith("/Themes/Generic.xaml", StringComparison.OrdinalIgnoreCase) == true);
        if (existing is not null)
        {
            _genericTokens = existing;
            _genericAddedByThemeManager = false;
            return;
        }

        _genericTokens = LoadTheme("Generic.xaml");
        application.Resources.MergedDictionaries.Insert(0, _genericTokens);
        _genericAddedByThemeManager = true;
    }

    private static void RebuildGlass(Application application)
    {
        EnsureGenericAtAppLevel(application);

        // 算出来的画刷要排在 Glass.xaml 后面：后合并的先命中
        if (_glassTuned is not null)
            application.Resources.MergedDictionaries.Remove(_glassTuned);

        _glassStyles ??= LoadTheme("Glass.xaml");
        if (!application.Resources.MergedDictionaries.Contains(_glassStyles))
            application.Resources.MergedDictionaries.Add(_glassStyles);

        _glassTuned = GlassTuner.Create(_glass!, _backdrop);
        application.Resources.MergedDictionaries.Add(_glassTuned);
    }

    private static void RemoveGlass(Application application)
    {
        if (_glassTuned is not null)
        {
            application.Resources.MergedDictionaries.Remove(_glassTuned);
            _glassTuned = null;
        }

        if (_glassStyles is not null)
            application.Resources.MergedDictionaries.Remove(_glassStyles);

        // Generic 只有是我们自己加的才摘掉；应用本来自己合并过的不动
        if (_genericAddedByThemeManager && _genericTokens is not null)
        {
            application.Resources.MergedDictionaries.Remove(_genericTokens);
            _genericAddedByThemeManager = false;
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
