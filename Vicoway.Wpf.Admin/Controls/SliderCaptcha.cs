using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Vicoway.Wpf.Controls;

namespace Vicoway.Wpf.Admin.Controls;

/// <summary>
/// 滑块拼图验证码：拖动下方的滑块，把拼图小块拖到背景图的缺口上。
/// 背景图是随机生成的（渐变 + 随机色块 + 线条），不依赖任何图片素材。
/// 对上缺口触发 <see cref="Verified"/>；没对上触发 <see cref="Failed"/> 并自动换一张图。
/// </summary>
public sealed class SliderCaptcha : UserControl
{
    public const double ImageWidth = 348;
    public const double ImageHeight = 160;
    public const double PieceSize = 50;

    private const double BumpRadius = 9;
    private const double PieceBox = PieceSize + 2 * BumpRadius;
    private const double Tolerance = 4;
    private const double TrackHeight = 40;
    private const double ThumbSize = 36;
    private const double ThumbInset = 2;

    // 小块最多能走的距离 / 滑块最多能走的距离
    private static readonly double PieceTravel = ImageWidth - PieceSize - BumpRadius;
    private static readonly double ThumbTravel = ImageWidth - 2 * ThumbInset - ThumbSize;

    private static readonly Brush SuccessBrush = Freeze("#67C23A");
    private static readonly Brush DangerBrush = Freeze("#F56C6C");
    private static readonly Brush ThumbBrush = Freeze("#FFFFFF");
    private static readonly Brush HoleFill = Freeze("#7A000000");
    private static readonly Brush HoleStroke = Freeze("#DEFFFFFF");
    private static readonly Brush PieceShade = Freeze("#26FFFFFF");

    private readonly Image _background = new();
    private readonly Path _hole = new();
    private readonly Canvas _piece = new();
    private readonly Image _pieceImage = new();
    private readonly Grid _track = new();
    private readonly Border _thumb = new();
    private readonly Path _thumbIcon = new();
    private readonly TextBlock _hint = new();

    private readonly Random _random = new();
    private readonly Geometry _pieceShape = CreatePieceGeometry();

    private double _targetX;
    private double _targetY;
    private double _pieceX;
    private double _dragOriginX;
    private bool _dragging;
    private bool _verified;
    private DispatcherTimer? _failTimer;

    public SliderCaptcha()
    {
        Width = ImageWidth;
        IsTabStop = false;
        Content = BuildLayout();
        Regenerate();
    }

    /// <summary>验证通过。</summary>
    public event EventHandler? Verified;

    /// <summary>验证失败；随后会自动换一张新的背景图。</summary>
    public event EventHandler? Failed;

    /// <summary>是否已通过验证。</summary>
    public bool IsVerified => _verified;

    /// <summary>
    /// 换一张新的背景图并回到初始状态。
    /// </summary>
    public void Reset() => Regenerate();

    /// <summary>
    /// 给自测用：直接把小块拖到指定位置并松手。
    /// </summary>
    internal void DebugDragTo(double pieceX)
    {
        MovePiece(pieceX);
        Verify();
    }

    /// <summary>
    /// 给自测用：缺口的目标位置。
    /// </summary>
    internal double TargetX => _targetX;

    /// <summary>
    /// 给自测用：缺口和小块在画面上的实际左边界。对齐时两者应该相等。
    /// </summary>
    internal (double HoleLeft, double PieceLeft) VisualLefts
    {
        get
        {
            // Geometry.Bounds 已经含了平移；小块的方块从盒子左缘往右一个凸起半径处开始
            return (_hole.Data.Bounds.Left, Canvas.GetLeft(_piece) + BumpRadius);
        }
    }

    private FrameworkElement BuildLayout()
    {
        // —— 背景图区 ——
        _background.Width = ImageWidth;
        _background.Height = ImageHeight;
        _background.Stretch = Stretch.Fill;

        _hole.Fill = HoleFill;
        _hole.Stroke = HoleStroke;
        _hole.StrokeThickness = 1.5;

        _piece.Width = PieceBox;
        _piece.Height = PieceBox;
        _piece.Clip = _pieceShape;
        _piece.Effect = new DropShadowEffect { BlurRadius = 6, ShadowDepth = 1, Opacity = 0.35 };
        _pieceImage.Width = ImageWidth;
        _pieceImage.Height = ImageHeight;
        _pieceImage.Stretch = Stretch.Fill;
        _piece.Children.Add(_pieceImage);
        _piece.Children.Add(new Path
        {
            Data = _pieceShape,
            Fill = PieceShade,
            Stroke = HoleStroke,
            StrokeThickness = 1.5,
            IsHitTestVisible = false
        });

        var imageHost = new Border
        {
            Height = ImageHeight,
            CornerRadius = new CornerRadius(4),
            ClipToBounds = true,
            Child = new Canvas
            {
                Width = ImageWidth,
                Height = ImageHeight,
                Children = { _background, _hole, _piece }
            }
        };

        // —— 滑轨 ——
        _hint.Text = "按住滑块拖动，对齐缺口";
        _hint.FontSize = 13;
        _hint.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        _hint.HorizontalAlignment = HorizontalAlignment.Center;
        _hint.VerticalAlignment = VerticalAlignment.Center;
        _hint.IsHitTestVisible = false;

        _thumbIcon.Data = Geometry.Parse("M 9,4 L 4,9 L 9,14 M 15,4 L 20,9 L 15,14");
        _thumbIcon.Width = 18;
        _thumbIcon.Height = 18;
        _thumbIcon.Stretch = Stretch.Uniform;
        _thumbIcon.SetResourceReference(Shape.StrokeProperty, "VicowayRegularTextBrush");
        _thumbIcon.StrokeThickness = 1.8;
        _thumbIcon.StrokeLineJoin = PenLineJoin.Round;
        _thumbIcon.StrokeStartLineCap = PenLineCap.Round;
        _thumbIcon.StrokeEndLineCap = PenLineCap.Round;

        _thumb.Width = ThumbSize;
        _thumb.Height = ThumbSize;
        _thumb.CornerRadius = new CornerRadius(ThumbSize / 2);
        _thumb.Background = ThumbBrush;
        _thumb.Cursor = Cursors.Hand;
        _thumb.Effect = new DropShadowEffect { BlurRadius = 4, ShadowDepth = 1, Opacity = 0.25 };
        _thumb.Child = _thumbIcon;
        // 宽度是固定的，不写 Left 的话会被当成居中排布
        _thumb.HorizontalAlignment = HorizontalAlignment.Left;
        _thumb.VerticalAlignment = VerticalAlignment.Center;
        _thumb.MouseLeftButtonDown += Thumb_MouseLeftButtonDown;

        _track.Height = TrackHeight;
        _track.Children.Add(_hint);
        _track.Children.Add(_thumb);

        var trackHost = new Border
        {
            Height = TrackHeight,
            Margin = new Thickness(0, 10, 0, 0),
            CornerRadius = new CornerRadius(TrackHeight / 2),
            Child = _track
        };
        trackHost.SetResourceReference(Border.BackgroundProperty, "VicowayFillBrush");

        var layout = new StackPanel();
        layout.Children.Add(imageHost);
        layout.Children.Add(trackHost);
        return layout;
    }

    private void Thumb_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_verified)
            return;

        // 失败后 700ms 内重新抓住滑块就取消待执行的换图，继续用这一张重试
        _failTimer?.Stop();
        _dragging = true;
        _dragOriginX = e.GetPosition(_track).X;
        _thumb.CaptureMouse();
        e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragging)
            return;

        var delta = e.GetPosition(_track).X - _dragOriginX;
        var thumbLeft = Math.Clamp(ThumbInset + delta, ThumbInset, ThumbInset + ThumbTravel);
        MovePiece((thumbLeft - ThumbInset) / ThumbTravel * PieceTravel);
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (!_dragging)
            return;

        _dragging = false;
        _thumb.ReleaseMouseCapture();
        Verify();
    }

    private void MovePiece(double pieceX)
    {
        _pieceX = Math.Clamp(pieceX, 0, PieceTravel);

        // 小块的盒子比方块大一圈（放凸起），所以左上角要往回退一个凸起半径
        Canvas.SetLeft(_piece, _pieceX - BumpRadius);
        Canvas.SetTop(_piece, _targetY - BumpRadius);
        Canvas.SetLeft(_pieceImage, -(_pieceX - BumpRadius));
        Canvas.SetTop(_pieceImage, -(_targetY - BumpRadius));

        _thumb.Margin = new Thickness(ThumbInset + _pieceX / PieceTravel * ThumbTravel, 0, 0, 0);
        _hint.Visibility = _pieceX > 2 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Verify()
    {
        if (_verified)
            return;

        if (Math.Abs(_pieceX - _targetX) <= Tolerance)
        {
            _failTimer?.Stop();
            _failTimer = null;
            // 吸到缺口上，看起来严丝合缝
            MovePiece(_targetX);
            _verified = true;
            _hole.Visibility = Visibility.Collapsed;
            _piece.Effect = null;
            _thumb.Background = SuccessBrush;
            _thumbIcon.Data = Geometry.Parse("M 4,9.5 L 8,13.5 L 15,5");
            _thumbIcon.Stroke = Brushes.White;
            _thumb.Cursor = Cursors.Arrow;
            SetHint("验证通过", SuccessBrush);
            Verified?.Invoke(this, EventArgs.Empty);
            return;
        }

        _thumb.Background = DangerBrush;
        _thumbIcon.Data = Geometry.Parse("M 5,5 L 14,14 M 14,5 L 5,14");
        _thumbIcon.Stroke = Brushes.White;
        SetHint("没有对上，再试一次", DangerBrush);
        Failed?.Invoke(this, EventArgs.Empty);

        // 停一小会儿让用户看到失败，然后换一张新的
        _failTimer?.Stop();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
        _failTimer = timer;
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            if (ReferenceEquals(_failTimer, timer))
                _failTimer = null;
            Regenerate();
        };
        timer.Start();
    }

    private void SetHint(string text, Brush foreground)
    {
        _hint.Text = text;
        _hint.Foreground = foreground;
        _hint.Visibility = Visibility.Visible;
    }

    private void Regenerate()
    {
        _failTimer?.Stop();
        _failTimer = null;
        var source = CreateBackground();
        _verified = false;
        _targetX = 60 + _random.NextDouble() * (PieceTravel - 60);
        _targetY = BumpRadius + 6 + _random.NextDouble() * (ImageHeight - PieceSize - 2 * BumpRadius - 12);

        _background.Source = source;
        _pieceImage.Source = source;

        // 缺口用和小块一样的形状，平移到目标位置
        var hole = _pieceShape.Clone();
        // 小块的盒子外扩了一个凸起半径、左上角回退了 9px，缺口也要做同样的回退，两者才会在同一位置重合
        hole.Transform = new TranslateTransform(_targetX - BumpRadius, _targetY - BumpRadius);
        _hole.Data = hole;
        _hole.Visibility = Visibility.Visible;

        _thumb.Background = ThumbBrush;
        _thumb.Cursor = Cursors.Hand;
        _thumbIcon.Data = Geometry.Parse("M 9,4 L 4,9 L 9,14 M 15,4 L 20,9 L 15,14");
        _thumbIcon.SetResourceReference(Shape.StrokeProperty, "VicowayRegularTextBrush");
        SetHint("按住滑块拖动，对齐缺口", ThemeColors.SecondaryText);
        _hint.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        MovePiece(0);
    }

    /// <summary>
    /// 拼图小块的轮廓：一个正方形，上方和右侧各带一个半圆凸起。
    /// 画在 (BumpRadius, BumpRadius) 起、边长 PieceSize 的方块上，凸起伸到方块外面。
    /// </summary>
    private static Geometry CreatePieceGeometry()
    {
        var left = BumpRadius;
        var top = BumpRadius;
        var right = BumpRadius + PieceSize;
        var bottom = BumpRadius + PieceSize;
        var middle = BumpRadius + PieceSize / 2;
        var r = BumpRadius;

        var figure = new PathFigure { StartPoint = new Point(left, top), IsClosed = true };
        figure.Segments.Add(new LineSegment(new Point(middle - r, top), true));
        // 上凸起：从左往右顺时针画，弧线在方块上方
        figure.Segments.Add(new ArcSegment(new Point(middle + r, top), new Size(r, r), 0, false, SweepDirection.Clockwise, true));
        figure.Segments.Add(new LineSegment(new Point(right, top), true));
        figure.Segments.Add(new LineSegment(new Point(right, middle - r), true));
        // 右凸起：从上往下顺时针画，弧线在方块右侧
        figure.Segments.Add(new ArcSegment(new Point(right, middle + r), new Size(r, r), 0, false, SweepDirection.Clockwise, true));
        figure.Segments.Add(new LineSegment(new Point(right, bottom), true));
        figure.Segments.Add(new LineSegment(new Point(left, bottom), true));

        var geometry = new PathGeometry(new[] { figure });
        geometry.Freeze();
        return geometry;
    }

    /// <summary>
    /// 随机生成一张背景图：同一色系的渐变打底，叠一些半透明色块和线条。
    /// 按 2 倍尺寸渲染，缩回去显示时边缘更清晰。
    /// </summary>
    private ImageSource CreateBackground()
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            var hue = _random.NextDouble() * 360;
            var first = FromHsl(hue, 0.55, 0.55);
            var second = FromHsl(hue + 40 + _random.NextDouble() * 60, 0.6, 0.42);
            var gradient = new LinearGradientBrush(first.Color, second.Color, new Point(0, 0), new Point(1, 1));
            gradient.Freeze();
            dc.DrawRectangle(gradient, null, new Rect(0, 0, ImageWidth, ImageHeight));

            for (var i = 0; i < 22; i++)
            {
                var brush = FromHsl(hue + _random.NextDouble() * 80 - 40, 0.7, 0.5, 0.10 + _random.NextDouble() * 0.18);
                dc.DrawEllipse(
                    brush, null,
                    new Point(_random.NextDouble() * ImageWidth, _random.NextDouble() * ImageHeight),
                    14 + _random.NextDouble() * 46, 14 + _random.NextDouble() * 46);
            }

            for (var i = 0; i < 6; i++)
            {
                var pen = new Pen(FromHsl(hue + _random.NextDouble() * 120 - 60, 0.7, 0.7, 0.16), 4 + _random.NextDouble() * 9);
                pen.Freeze();
                var start = new Point(_random.NextDouble() * ImageWidth, _random.NextDouble() * ImageHeight);
                dc.DrawLine(pen, start, new Point(_random.NextDouble() * ImageWidth, _random.NextDouble() * ImageHeight));
            }
        }

        var bitmap = new RenderTargetBitmap((int)(ImageWidth * 2), (int)(ImageHeight * 2), 192, 192, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }

    private static SolidColorBrush FromHsl(double hue, double saturation, double lightness, double alpha = 1)
    {
        hue = (hue % 360 + 360) % 360;
        var chroma = (1 - Math.Abs(2 * lightness - 1)) * saturation;
        var x = chroma * (1 - Math.Abs(hue / 60 % 2 - 1));
        var (r, g, b) = hue switch
        {
            < 60 => (chroma, x, 0.0),
            < 120 => (x, chroma, 0.0),
            < 180 => (0.0, chroma, x),
            < 240 => (0.0, x, chroma),
            < 300 => (x, 0.0, chroma),
            _ => (chroma, 0.0, x)
        };
        var m = lightness - chroma / 2;
        var brush = new SolidColorBrush(Color.FromArgb(
            (byte)(alpha * 255), (byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255)));
        brush.Freeze();
        return brush;
    }

    private static SolidColorBrush Freeze(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }
}
