using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Charts;

/// <summary>
/// 图表基类：OnRender 里取的画刷是按当次取到的资源快照，主题切换后要主动重绘一次，
/// 否则网格线、刻度文字会停留在旧主题的颜色上。
/// </summary>
public abstract class ChartBase : FrameworkElement
{
    protected ChartBase()
    {
        Loaded += (_, _) =>
        {
            ThemeManager.ThemeChanged -= OnThemeChanged;
            ThemeManager.ThemeChanged += OnThemeChanged;
        };
        Unloaded += (_, _) => ThemeManager.ThemeChanged -= OnThemeChanged;
    }

    private void OnThemeChanged(object? sender, EventArgs e) => InvalidateVisual();
}

/// <summary>
/// 手写的折线图：一条主线加渐变填充，带横轴标签。数据用 <see cref="Values"/> 传入。
/// 没有第三个依赖，够后台首页用；需要更复杂的图表时再换专门的图表库。
/// </summary>
public sealed class LineChart : ChartBase
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(IReadOnlyList<double>), typeof(LineChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty LabelsProperty = DependencyProperty.Register(
        nameof(Labels), typeof(IReadOnlyList<string>), typeof(LineChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public IReadOnlyList<double>? Values
    {
        get => (IReadOnlyList<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public IReadOnlyList<string>? Labels
    {
        get => (IReadOnlyList<string>?)GetValue(LabelsProperty);
        set => SetValue(LabelsProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (Values is not { Count: > 1 } values)
            return;

        // 四周留白：左边放刻度文字，下面放日期标签
        var width = ActualWidth;
        var height = ActualHeight;
        var left = 36d;
        var right = width - 12;
        var top = 16d;
        var bottom = height - 24;
        var plotWidth = Math.Max(1, right - left);
        var plotHeight = Math.Max(1, bottom - top);

        var max = values.Max();
        var min = values.Min();
        if (max - min < 1)
            max = min + 1;
        var upper = Math.Ceiling(max / 50) * 50;
        var lower = Math.Floor(min / 50) * 50;
        var range = Math.Max(1, upper - lower);

        // 网格线 + 刻度
        var gridPen = new Pen(ThemeColors.BorderLighter, 1);
        gridPen.Freeze();
        var labelBrush = ThemeColors.SecondaryText;
        for (var i = 0; i <= 4; i++)
        {
            var y = bottom - plotHeight * i / 4;
            dc.DrawLine(gridPen, new Point(left, y), new Point(right, y));
            var text = new FormattedText(
                (lower + range * i / 4).ToString("0", CultureInfo.InvariantCulture),
                CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface("Microsoft YaHei UI"), 11, labelBrush, 1.0);
            dc.DrawText(text, new Point(0, y - text.Height / 2));
        }

        var points = new Point[values.Count];
        for (var i = 0; i < values.Count; i++)
        {
            points[i] = new Point(
                left + plotWidth * i / (values.Count - 1),
                bottom - plotHeight * (values[i] - lower) / range);
        }

        // 折线下方的渐变填充
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(points[0], true, false);
            for (var i = 1; i < points.Length; i++)
                context.LineTo(points[i], true, false);
            context.LineTo(new Point(points[^1].X, bottom), true, false);
            context.LineTo(new Point(points[0].X, bottom), true, false);
        }

        var gradient = new LinearGradientBrush(ThemeColors.Primary.Color, Colors.Transparent, new Point(0, 0), new Point(0, 1))
        {
            Opacity = 0.18
        };
        gradient.Freeze();
        dc.DrawGeometry(gradient, null, geometry);

        // 线只沿数据点走，不带底边
        var lineGeometry = new StreamGeometry();
        using (var lineContext = lineGeometry.Open())
        {
            lineContext.BeginFigure(points[0], false, false);
            for (var i = 1; i < points.Length; i++)
                lineContext.LineTo(points[i], true, false);
        }

        var linePen = new Pen(ThemeColors.Primary, 2)
        {
            LineJoin = PenLineJoin.Round,
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        linePen.Freeze();
        dc.DrawGeometry(null, linePen, lineGeometry);

        // 最后一个点画个实心圆，突出当前值
        dc.DrawEllipse(ThemeColors.Primary, null, points[^1], 3.5, 3.5);

        // 横轴只标头、中、尾三个，太密看不清
        if (Labels is { Count: > 0 } labels)
        {
            foreach (var index in new[] { 0, labels.Count / 2, labels.Count - 1 })
            {
                var x = left + plotWidth * index / (labels.Count - 1);
                var text = new FormattedText(
                    labels[index], CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface("Microsoft YaHei UI"), 11, labelBrush, 1.0);
                dc.DrawText(text, new Point(x - text.Width / 2, bottom + 6));
            }
        }
    }
}

/// <summary>
/// 手写的柱状图，柱顶是圆角。
/// </summary>
public sealed class BarChart : ChartBase
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(IReadOnlyList<double>), typeof(BarChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty LabelsProperty = DependencyProperty.Register(
        nameof(Labels), typeof(IReadOnlyList<string>), typeof(BarChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public IReadOnlyList<double>? Values
    {
        get => (IReadOnlyList<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    public IReadOnlyList<string>? Labels
    {
        get => (IReadOnlyList<string>?)GetValue(LabelsProperty);
        set => SetValue(LabelsProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if (Values is not { Count: > 0 } values)
            return;

        var width = ActualWidth;
        var height = ActualHeight;
        var left = 12d;
        var bottom = height - 24;
        var plotHeight = Math.Max(1, bottom - 16);
        var max = Math.Max(1, values.Max());
        var slot = (width - left - 12) / values.Count;
        var barWidth = Math.Max(6, Math.Min(28, slot * 0.45));

        var axisPen = new Pen(ThemeColors.BorderLight, 1);
        axisPen.Freeze();
        dc.DrawLine(axisPen, new Point(left, bottom), new Point(width - 12, bottom));

        var brush = ThemeColors.Primary;
        var labelBrush = ThemeColors.SecondaryText;
        for (var i = 0; i < values.Count; i++)
        {
            var barHeight = plotHeight * values[i] / max;
            var x = left + slot * i + (slot - barWidth) / 2;
            var rect = new Rect(x, bottom - barHeight, barWidth, barHeight);
            dc.DrawRoundedRectangle(brush, null, rect, 3, 3);

            if (Labels is { } labels && i < labels.Count)
            {
                var text = new FormattedText(
                    labels[i], CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    new Typeface("Microsoft YaHei UI"), 11, labelBrush, 1.0);
                dc.DrawText(text, new Point(left + slot * i + (slot - text.Width) / 2, bottom + 6));
            }
        }
    }
}

/// <summary>
/// 手写的环形进度。
/// </summary>
public sealed class RingChart : ChartBase
{
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(RingChart),
        new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(RingChart),
        new FrameworkPropertyMetadata(100d, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty RingBrushProperty = DependencyProperty.Register(
        nameof(RingBrush), typeof(Brush), typeof(RingChart),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public Brush? RingBrush
    {
        get => (Brush?)GetValue(RingBrushProperty);
        set => SetValue(RingBrushProperty, value);
    }

    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);

        var size = Math.Min(ActualWidth, ActualHeight);
        if (size <= 8)
            return;

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        var radius = (size - 8) / 2;
        var trackPen = new Pen(ThemeColors.Fill, 8);
        trackPen.Freeze();
        dc.DrawEllipse(null, trackPen, center, radius, radius);

        var ratio = Math.Clamp(Value / Math.Max(1, Maximum), 0, 1);
        if (ratio <= 0)
            return;

        var brush = RingBrush ?? ThemeColors.Primary;
        var arc = new StreamGeometry();
        using (var context = arc.Open())
        {
            context.BeginFigure(new Point(center.X, center.Y - radius), false, false);
            context.ArcTo(
                new Point(center.X + Math.Sin(ratio * 2 * Math.PI) * radius, center.Y - Math.Cos(ratio * 2 * Math.PI) * radius),
                new Size(radius, radius), 0, ratio > 0.5, SweepDirection.Clockwise, true, false);
        }

        var ringPen = new Pen(brush, 8)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        ringPen.Freeze();
        dc.DrawGeometry(null, ringPen, arc);
    }
}
