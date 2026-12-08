using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Layout;

public sealed record TagItem(string Key, string Title);

/// <summary>
/// 标签页栏：每个打开过的页面一个标签，点标签切换，点 × 关闭。
/// 对应 vue-element-admin 的 tags-view。首页标签不可关闭。
/// </summary>
public sealed class TagsView : Border
{
    public const string HomeKey = "dashboard";

    private readonly StackPanel _panel = new();
    private readonly List<TagItem> _tags = new();

    public TagsView()
    {
        // 代码创建的元素要挂资源引用而不是直接赋快照画刷，切换主题时才能自动跟着变
        SetResourceReference(BackgroundProperty, "VicowaySurfaceBrush");
        SetResourceReference(BorderBrushProperty, "VicowayBorderLightBrush");
        BorderThickness = new Thickness(0, 0, 0, 1);
        Padding = new Thickness(8, 4, 8, 4);

        var scroll = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            Content = _panel
        };
        _panel.Orientation = Orientation.Horizontal;
        Child = scroll;
    }

    public event Action<string>? NavigateRequested;

    public string ActiveKey { get; private set; } = string.Empty;

    /// <summary>
    /// 打开或激活一个标签。
    /// </summary>
    public void Open(string key, string title)
    {
        var existing = _tags.FirstOrDefault(tag => tag.Key == key);
        if (existing is null)
        {
            // 首页始终排在第一个
            var index = key == HomeKey ? 0 : _tags.Count;
            _tags.Insert(index, new TagItem(key, title));
        }

        ActiveKey = key;
        Rebuild();
    }

    /// <summary>
    /// 关闭标签；关掉的是当前标签时切到相邻的那个，并返回要切换到的 key。
    /// </summary>
    public string? Close(string key)
    {
        if (key == HomeKey)
        {
            VMessage.Info("首页标签不能关闭");
            return null;
        }

        var index = _tags.FindIndex(tag => tag.Key == key);
        if (index < 0)
            return null;

        _tags.RemoveAt(index);
        if (_tags.Count == 0)
        {
            ActiveKey = string.Empty;
            Rebuild();
            return null;
        }

        if (ActiveKey != key)
        {
            Rebuild();
            return null;
        }

        var next = _tags[Math.Max(0, index - 1)];
        ActiveKey = next.Key;
        Rebuild();
        return next.Key;
    }

    public void Refresh()
    {
        if (_tags.Count > 0 && _tags.All(tag => tag.Key != ActiveKey))
            ActiveKey = _tags[0].Key;
        Rebuild();
    }

    private void Rebuild()
    {
        _panel.Children.Clear();
        foreach (var tag in _tags)
        {
            var active = tag.Key == ActiveKey;
            var titleText = new TextBlock
            {
                Text = tag.Title,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleText.SetResourceReference(TextBlock.ForegroundProperty,
                active ? "VicowayOnPrimaryBrush" : "VicowayRegularTextBrush");
            var chip = new Border
            {
                Height = 26,
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(10, 0, 6, 0),
                Margin = new Thickness(4, 0, 0, 0),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                Tag = tag.Key,
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Children =
                    {
                        titleText,
                        BuildCloseButton(tag, active)
                    }
                }
            };
            chip.SetResourceReference(BackgroundProperty, active ? "VicowayPrimaryBrush" : "VicowaySurfaceBrush");
            chip.SetResourceReference(BorderBrushProperty, active ? "VicowayPrimaryBrush" : "VicowayBorderLightBrush");

            chip.MouseLeftButtonUp += (_, _) =>
            {
                if (ActiveKey != tag.Key)
                    NavigateRequested?.Invoke(tag.Key);
            };
            _panel.Children.Add(chip);
        }
    }

    private FrameworkElement BuildCloseButton(TagItem tag, bool active)
    {
        if (tag.Key == HomeKey)
            return new Border { Width = 4 };

        var cross = new TextBlock
        {
            Text = "×",
            FontSize = 14,
            Margin = new Thickness(6, 0, 2, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        cross.SetResourceReference(TextBlock.ForegroundProperty,
            active ? "VicowayOnPrimaryBrush" : "VicowaySecondaryTextBrush");
        cross.MouseLeftButtonUp += (_, e) =>
        {
            e.Handled = true;
            CloseRequested?.Invoke(tag.Key);
        };
        cross.Cursor = Cursors.Hand;
        return cross;
    }

    /// <summary>
    /// 关闭某个标签后通知外壳切换页面。
    /// </summary>
    public event Action<string>? CloseRequested;
}
