using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// Popup 内容的滚轮处理。Popup 窗口从不激活，Windows 会把滚轮消息发给前台的主窗口，
/// WPF 在 Popup 里也建立不起鼠标悬停状态，ScrollViewer 因此不响应滚轮、页面外层反而滚起来。
/// 这里在 Popup 内容根节点上拦截 PreviewMouseWheel，找到光标下的 ScrollViewer 手动滚动并标记已处理，
/// 外层页面就不会跟着滚了。
/// </summary>
internal static class PopupWheelHelper
{
    public static void Attach(UIElement? element)
    {
        if (element is not null)
            element.PreviewMouseWheel += OnPreviewMouseWheel;
    }

    public static void Detach(UIElement? element)
    {
        if (element is not null)
            element.PreviewMouseWheel -= OnPreviewMouseWheel;
    }

    private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is UIElement root && !e.Handled && TryScrollAt(root, e.GetPosition(root), e.Delta))
            e.Handled = true;
    }

    /// <summary>
    /// 在指定根节点坐标处找到光标下的 ScrollViewer 并滚动一位，滚了返回 true。
    /// 滚轮实际被路由到主窗口时（Popup 窗口从不激活，Windows 把滚轮发给前台窗口），
    /// 持有 Popup 的控件在窗口层拦截后调用这个方法，效果一致。
    /// </summary>
    internal static bool TryScrollAt(UIElement root, Point position, int delta)
    {
        if (delta == 0)
            return false;

        // 用 InputHitTest 而不是 VisualTreeHelper.HitTest：后者会返回 IsHitTestVisible=false 的装饰层
        // （时分秒中间的高亮带），InputHitTest 会跳过它、命中下面真正的列表项
        var hit = root.InputHitTest(position) as DependencyObject;

        ScrollViewer? scrollViewer = null;
        for (var current = hit; current is not null; current = GetParent(current))
        {
            if (current is ScrollViewer viewer)
            {
                scrollViewer = viewer;
                break;
            }
            // 只在 Popup 内容内部找，不越出根节点跑到外层页面去
            if (ReferenceEquals(current, root))
                break;
        }

        if (scrollViewer is null)
            return false;

        if (SystemParameters.WheelScrollLines == -1)
        {
            var pages = Math.Max(1, Math.Abs(delta) / 120);
            for (var i = 0; i < pages; i++)
            {
                if (delta < 0)
                    scrollViewer.PageDown();
                else
                    scrollViewer.PageUp();
            }
        }
        else if (scrollViewer.CanContentScroll)
        {
            var steps = Math.Max(1, Math.Abs(delta) * SystemParameters.WheelScrollLines / 120);
            for (var i = 0; i < steps; i++)
            {
                if (delta < 0)
                    scrollViewer.LineDown();
                else
                    scrollViewer.LineUp();
            }
        }
        else
        {
            // 像素滚动模式（时分秒三列就是这种）：与主窗口内 ScrollViewer 自身的处理一致，每格滚 16px
            var amount = -delta / 120.0 * 16;
            scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + amount);
        }

        return true;
    }

    /// <summary>
    /// 取父级：优先可视父级；Popup 这类视觉上没有父级的元素退回逻辑父级，
    /// 这样从嵌套 Popup 的内容往上走能走回外层 Popup / 宿主控件。
    /// </summary>
    internal static DependencyObject? GetParent(DependencyObject? node)
    {
        if (node is null)
            return null;
        if (node is Visual visual && VisualTreeHelper.GetParent(visual) is { } parent)
            return parent;
        return LogicalTreeHelper.GetParent(node);
    }
}
