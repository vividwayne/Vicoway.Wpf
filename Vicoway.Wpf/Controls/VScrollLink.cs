using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 纵向滚动联动，两个附加属性，都按「控件」而不是 ScrollViewer 来指定，内部的 ScrollViewer 会在加载后自动查找。
/// <list type="bullet">
/// <item><see cref="SetDriverSource"/> 设在独立的 <see cref="ScrollBar"/> 上：用这根滚动条驱动某个控件的纵向滚动，
/// 滚动条的取值范围也来自它，源控件不需要滚动时可自动隐藏。</item>
/// <item><see cref="SetMaster"/> 设在一个可滚动控件上：让它与另一个控件的纵向滚动互相跟随。</item>
/// </list>
/// 典型用法是「表格右侧贴一列固定操作按钮，最外面一根滚动条」：滚动条驱动表格，操作列跟随表格。
/// </summary>
public static class VScrollLink
{
    /// <summary>
    /// 独立滚动条 → 控件内部的 ScrollViewer。
    /// </summary>
    private sealed class DriverLink
    {
        private readonly ScrollBar _bar;
        private FrameworkElement? _source;
        private ScrollViewer? _viewer;
        private bool _updatingBar;

        public DriverLink(ScrollBar bar)
        {
            _bar = bar;
            _bar.Loaded += OnBarLoaded;
            _bar.Unloaded += OnBarUnloaded;
            _bar.ValueChanged += OnBarValueChanged;
        }

        public void SetSource(FrameworkElement? source)
        {
            UnsubscribeSource();
            Disconnect();
            _source = source;
            if (_source is null || !_bar.IsLoaded)
                return;

            _source.Loaded += OnSourceLoaded;
            Connect();
        }

        private void OnBarLoaded(object sender, RoutedEventArgs e)
        {
            // 只在滚动条自己加载期间订阅源控件：源控件的 Loaded 会一直吊着本链接，
            // 而本链接又抓着滚动条——滚动条从视觉树移除后就没法回收了
            if (_source is not null)
                _source.Loaded += OnSourceLoaded;
            Connect();
        }

        private void OnBarUnloaded(object sender, RoutedEventArgs e)
        {
            UnsubscribeSource();
            Disconnect();
        }

        private void UnsubscribeSource()
        {
            if (_source is not null)
                _source.Loaded -= OnSourceLoaded;
        }

        private void OnSourceLoaded(object sender, RoutedEventArgs e)
        {
            // 源控件的模板这时才应用完，重新找一次内部的 ScrollViewer
            Disconnect();
            if (_bar.IsLoaded)
                Connect();
        }

        private void Connect()
        {
            if (_source is null)
                return;

            var viewer = FindScrollViewer(_source);
            if (viewer is null)
                return;

            _viewer = viewer;
            viewer.ScrollChanged += OnViewerScrollChanged;
            UpdateBar();
        }

        private void Disconnect()
        {
            if (_viewer is not null)
                _viewer.ScrollChanged -= OnViewerScrollChanged;

            _viewer = null;
            _updatingBar = false;
        }

        private void OnViewerScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateBar();

        private void OnBarValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_updatingBar || _viewer is null)
                return;

            _viewer.ScrollToVerticalOffset(e.NewValue);
        }

        private void UpdateBar()
        {
            if (_updatingBar || _viewer is null)
                return;

            _updatingBar = true;
            try
            {
                _bar.Maximum = Math.Max(0, _viewer.ScrollableHeight);
                _bar.ViewportSize = Math.Max(0, _viewer.ViewportHeight);
                _bar.LargeChange = Math.Max(1, _viewer.ViewportHeight);
                // 滚动条的取值范围就是 ScrollViewer 自己的单位（按像素或按项），
                // 步长也按同一单位取：按像素时约为一屏的八分之一，按项时就是一项
                _bar.SmallChange = Math.Max(1, _viewer.ViewportHeight / 8);
                _bar.Value = _viewer.VerticalOffset;

                if (GetDriverAutoHide(_bar))
                {
                    _bar.Visibility = _viewer.ScrollableHeight > 0
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                }
            }
            finally
            {
                _updatingBar = false;
            }
        }
    }

    /// <summary>
    /// 跟随控件 ⇄ 主控件的 ScrollViewer，双向。
    /// </summary>
    private sealed class FollowerLink
    {
        private readonly FrameworkElement _follower;
        private FrameworkElement? _master;
        private ScrollViewer? _viewer;
        private ScrollViewer? _masterViewer;
        private bool _syncing;

        public FollowerLink(FrameworkElement follower)
        {
            _follower = follower;
            _follower.Loaded += OnLoaded;
            _follower.Unloaded += OnUnloaded;
        }

        public void SetMaster(FrameworkElement? master)
        {
            UnsubscribeMaster();
            Disconnect();
            _master = master;
            if (_master is null || !_follower.IsLoaded)
                return;

            _master.Loaded += OnMasterLoaded;
            Connect();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            // 同 DriverLink：只在跟随控件自己加载期间订阅主控件，否则主控件会吊住跟随控件
            if (_master is not null)
                _master.Loaded += OnMasterLoaded;
            Connect();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            UnsubscribeMaster();
            Disconnect();
        }

        private void UnsubscribeMaster()
        {
            if (_master is not null)
                _master.Loaded -= OnMasterLoaded;
        }

        private void OnMasterLoaded(object sender, RoutedEventArgs e)
        {
            Disconnect();
            if (_follower.IsLoaded)
                Connect();
        }

        private void Connect()
        {
            if (_master is null)
                return;

            var viewer = FindScrollViewer(_follower);
            var masterViewer = FindScrollViewer(_master);
            if (viewer is null || masterViewer is null)
                return;

            _viewer = viewer;
            _masterViewer = masterViewer;
            viewer.ScrollChanged += OnFollowerScrollChanged;
            masterViewer.ScrollChanged += OnMasterScrollChanged;
            Follow(masterViewer, viewer);
        }

        private void Disconnect()
        {
            if (_viewer is not null)
                _viewer.ScrollChanged -= OnFollowerScrollChanged;

            if (_masterViewer is not null)
                _masterViewer.ScrollChanged -= OnMasterScrollChanged;

            _viewer = null;
            _masterViewer = null;
            _syncing = false;
        }

        private void OnMasterScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (_viewer is not null && _masterViewer is not null)
                Follow(_masterViewer, _viewer);
        }

        private void OnFollowerScrollChanged(object? sender, ScrollChangedEventArgs e)
        {
            if (e.VerticalChange != 0 && _viewer is not null && _masterViewer is not null)
                Follow(_viewer, _masterViewer);
        }

        private void Follow(ScrollViewer from, ScrollViewer to)
        {
            if (_syncing)
                return;

            // 两边的滚动单位可能不同（一个 CanContentScroll 按项、一个按像素），
            // 直接搬偏移量会让跟随方滚错距离；按「滚到了多少比例」换算才通用
            var fromRange = from.ScrollableHeight;
            var toRange = to.ScrollableHeight;
            if (fromRange <= 0 || toRange <= 0)
                return;

            var target = from.VerticalOffset / fromRange * toRange;
            if (Math.Abs(target - to.VerticalOffset) < 0.1)
                return;

            _syncing = true;
            try
            {
                to.ScrollToVerticalOffset(target);
            }
            finally
            {
                _syncing = false;
            }
        }
    }

    private static readonly DependencyProperty DriverLinkProperty = DependencyProperty.RegisterAttached(
        "DriverLink", typeof(DriverLink), typeof(VScrollLink), new PropertyMetadata(null));

    private static readonly DependencyProperty FollowerLinkProperty = DependencyProperty.RegisterAttached(
        "FollowerLink", typeof(FollowerLink), typeof(VScrollLink), new PropertyMetadata(null));

    public static readonly DependencyProperty DriverSourceProperty = DependencyProperty.RegisterAttached(
        "DriverSource", typeof(FrameworkElement), typeof(VScrollLink),
        new PropertyMetadata(null, OnDriverSourceChanged));

    public static readonly DependencyProperty DriverAutoHideProperty = DependencyProperty.RegisterAttached(
        "DriverAutoHide", typeof(bool), typeof(VScrollLink), new PropertyMetadata(true));

    public static readonly DependencyProperty MasterProperty = DependencyProperty.RegisterAttached(
        "Master", typeof(FrameworkElement), typeof(VScrollLink),
        new PropertyMetadata(null, OnMasterChanged));

    /// <summary>
    /// 这根滚动条驱动的控件：它内部的 ScrollViewer 跟着滚动条的值走，滚动条的取值范围也来自它。
    /// </summary>
    public static FrameworkElement? GetDriverSource(DependencyObject obj)
        => (FrameworkElement?)obj.GetValue(DriverSourceProperty);

    public static void SetDriverSource(DependencyObject obj, FrameworkElement? value)
        => obj.SetValue(DriverSourceProperty, value);

    /// <summary>
    /// 源控件不需要纵向滚动时，是否隐藏这根滚动条。默认 true。
    /// </summary>
    public static bool GetDriverAutoHide(DependencyObject obj)
        => (bool)obj.GetValue(DriverAutoHideProperty);

    public static void SetDriverAutoHide(DependencyObject obj, bool value)
        => obj.SetValue(DriverAutoHideProperty, value);

    /// <summary>
    /// 要跟随的控件：它纵向滚动时本控件跟着滚，反之亦然。
    /// </summary>
    public static FrameworkElement? GetMaster(DependencyObject obj)
        => (FrameworkElement?)obj.GetValue(MasterProperty);

    public static void SetMaster(DependencyObject obj, FrameworkElement? value)
        => obj.SetValue(MasterProperty, value);

    private static void OnDriverSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not ScrollBar bar)
            return;

        if (bar.GetValue(DriverLinkProperty) is not DriverLink link)
        {
            link = new DriverLink(bar);
            bar.SetValue(DriverLinkProperty, link);
        }

        link.SetSource(e.NewValue as FrameworkElement);
    }

    private static void OnMasterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement follower)
            return;

        if (follower.GetValue(FollowerLinkProperty) is not FollowerLink link)
        {
            link = new FollowerLink(follower);
            follower.SetValue(FollowerLinkProperty, link);
        }

        link.SetMaster(e.NewValue as FrameworkElement);
    }

    /// <summary>
    /// 找控件内部的 ScrollViewer：控件本身就是 ScrollViewer 时直接返回，否则在可视树里找第一个。
    /// </summary>
    private static ScrollViewer? FindScrollViewer(DependencyObject? root)
    {
        if (root is null)
            return null;

        if (root is ScrollViewer viewer)
            return viewer;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var nested = FindScrollViewer(VisualTreeHelper.GetChild(root, i));
            if (nested is not null)
                return nested;
        }

        return null;
    }
}
