using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

/// <summary>
/// 走马灯。子项为 VCarouselItem，支持自动播放、循环、卡片模式与横竖两个方向。
/// </summary>
public class VCarousel : ItemsControl
{
    private const int AnimationMilliseconds = 320;

    private readonly DispatcherTimer _timer;
    private FrameworkElement? _host;
    private StackPanel? _indicators;
    private Button? _prevButton;
    private Button? _nextButton;
    private int _currentIndex;
    private int _pendingDirection = 1;
    private bool _initialIndexApplied;

    public static readonly DependencyProperty InitialIndexProperty = DependencyProperty.Register(
        nameof(InitialIndex), typeof(int), typeof(VCarousel), new PropertyMetadata(0));

    public static readonly DependencyProperty TriggerProperty = DependencyProperty.Register(
        nameof(Trigger), typeof(VCarouselTrigger), typeof(VCarousel),
        new PropertyMetadata(VCarouselTrigger.Hover, OnIndicatorSettingChanged));

    public static readonly DependencyProperty AutoplayProperty = DependencyProperty.Register(
        nameof(Autoplay), typeof(bool), typeof(VCarousel), new PropertyMetadata(true, OnAutoplayChanged));

    public static readonly DependencyProperty IntervalProperty = DependencyProperty.Register(
        nameof(Interval), typeof(int), typeof(VCarousel), new PropertyMetadata(3000, OnIntervalChanged));

    public static readonly DependencyProperty IndicatorPositionProperty = DependencyProperty.Register(
        nameof(IndicatorPosition), typeof(VCarouselIndicatorPosition), typeof(VCarousel),
        new PropertyMetadata(VCarouselIndicatorPosition.Inside, OnIndicatorSettingChanged));

    public static readonly DependencyProperty ArrowProperty = DependencyProperty.Register(
        nameof(Arrow), typeof(VCarouselArrow), typeof(VCarousel), new PropertyMetadata(VCarouselArrow.Hover));

    public static readonly DependencyProperty TypeProperty = DependencyProperty.Register(
        nameof(Type), typeof(VCarouselType), typeof(VCarousel),
        new PropertyMetadata(VCarouselType.Default, OnLayoutSettingChanged));

    public static readonly DependencyProperty LoopProperty = DependencyProperty.Register(
        nameof(Loop), typeof(bool), typeof(VCarousel), new PropertyMetadata(true));

    public static readonly DependencyProperty DirectionProperty = DependencyProperty.Register(
        nameof(Direction), typeof(VCarouselDirection), typeof(VCarousel),
        new PropertyMetadata(VCarouselDirection.Horizontal, OnLayoutSettingChanged));

    private static readonly DependencyPropertyKey CurrentIndexPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(CurrentIndex), typeof(int), typeof(VCarousel), new PropertyMetadata(0));

    public static readonly DependencyProperty CurrentIndexProperty = CurrentIndexPropertyKey.DependencyProperty;

    /// <summary>
    /// 幻灯片切换后触发，参数为新索引与原索引。
    /// </summary>
    public event EventHandler<VCarouselChangeEventArgs>? Change;

    public VCarousel()
    {
        _timer = new DispatcherTimer();
        _timer.Tick += (_, _) => Next();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        MouseEnter += (_, _) => StopTimer();
        MouseLeave += (_, _) => StartTimer();
    }

    static VCarousel()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VCarousel),
            new FrameworkPropertyMetadata(typeof(VCarousel)));
    }

    public int InitialIndex
    {
        get => (int)GetValue(InitialIndexProperty);
        set => SetValue(InitialIndexProperty, value);
    }

    public VCarouselTrigger Trigger
    {
        get => (VCarouselTrigger)GetValue(TriggerProperty);
        set => SetValue(TriggerProperty, value);
    }

    public bool Autoplay
    {
        get => (bool)GetValue(AutoplayProperty);
        set => SetValue(AutoplayProperty, value);
    }

    public int Interval
    {
        get => (int)GetValue(IntervalProperty);
        set => SetValue(IntervalProperty, value);
    }

    public VCarouselIndicatorPosition IndicatorPosition
    {
        get => (VCarouselIndicatorPosition)GetValue(IndicatorPositionProperty);
        set => SetValue(IndicatorPositionProperty, value);
    }

    public VCarouselArrow Arrow
    {
        get => (VCarouselArrow)GetValue(ArrowProperty);
        set => SetValue(ArrowProperty, value);
    }

    public VCarouselType Type
    {
        get => (VCarouselType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    public bool Loop
    {
        get => (bool)GetValue(LoopProperty);
        set => SetValue(LoopProperty, value);
    }

    public VCarouselDirection Direction
    {
        get => (VCarouselDirection)GetValue(DirectionProperty);
        set => SetValue(DirectionProperty, value);
    }

    /// <summary>
    /// 当前激活的幻灯片索引。
    /// </summary>
    public int CurrentIndex => (int)GetValue(CurrentIndexProperty);

    /// <summary>
    /// 切换到下一张。
    /// </summary>
    public void Next() => Move(1);

    /// <summary>
    /// 切换到上一张。
    /// </summary>
    public void Prev() => Move(-1);

    /// <summary>
    /// 按索引切换。
    /// </summary>
    public void SetActiveItem(int index)
    {
        var slides = Slides;
        if (slides.Length == 0)
            return;

        var target = Normalize(index, slides.Length);
        if (target == _currentIndex && _initialIndexApplied)
            return;

        _pendingDirection = target >= _currentIndex ? 1 : -1;
        SwitchTo(target);
    }

    /// <summary>
    /// 按 VCarouselItem.SlideName 切换。
    /// </summary>
    public void SetActiveItem(string slideName)
    {
        var slides = Slides;
        for (var i = 0; i < slides.Length; i++)
        {
            if (string.Equals(slides[i].SlideName, slideName, StringComparison.Ordinal))
            {
                SetActiveItem(i);
                return;
            }
        }
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        DetachTemplateParts();

        _host = GetTemplateChild("PART_Host") as FrameworkElement;
        _indicators = GetTemplateChild("PART_Indicators") as StackPanel;

        if (GetTemplateChild("PART_Prev") is Button prev)
        {
            _prevButton = prev;
            prev.Click += OnPrevClick;
        }

        if (GetTemplateChild("PART_Next") is Button next)
        {
            _nextButton = next;
            next.Click += OnNextClick;
        }

        if (_host is not null)
            _host.SizeChanged += OnHostSizeChanged;

        BuildIndicators();

        if (IsLoaded)
            InitializeCurrent();
    }

    protected override DependencyObject GetContainerForItemOverride() => new VCarouselItem();

    protected override bool IsItemItsOwnContainerOverride(object item) => item is VCarouselItem;

    protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);

        var count = Slides.Length;
        if (count == 0)
        {
            _currentIndex = 0;
            UpdateCurrentIndexProperty();
            BuildIndicators();
            return;
        }

        if (_currentIndex >= count)
            _currentIndex = count - 1;

        BuildIndicators();
        LayoutSlides(_currentIndex, -1, false);
        UpdateCurrentIndexProperty();
    }

    private VCarouselItem[] Slides => Items.OfType<VCarouselItem>().ToArray();

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        InitializeCurrent();
        StartTimer();
    }

    /// <summary>键盘翻页：横向用左右键，竖向用上下键。</summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEnabled || Slides.Length <= 1)
            return;

        var horizontal = Direction == VCarouselDirection.Horizontal;
        var previous = horizontal ? Key.Left : Key.Up;
        var next = horizontal ? Key.Right : Key.Down;

        if (e.Key == previous)
        {
            Prev();
            e.Handled = true;
        }
        else if (e.Key == next)
        {
            Next();
            e.Handled = true;
        }
    }

    private void OnUnloaded(object sender, RoutedEventArgs e) => StopTimer();

    private void InitializeCurrent()
    {
        var slides = Slides;
        if (slides.Length == 0)
            return;

        // InitialIndex 只在第一次显示时生效；之后 Loaded/模板重套都是恢复现场，
        // 不能每次都把用户已经翻到的页重置回去
        if (!_initialIndexApplied)
        {
            _currentIndex = Normalize(InitialIndex, slides.Length);
            _initialIndexApplied = true;
        }
        else
        {
            _currentIndex = Math.Max(0, Math.Min(_currentIndex, slides.Length - 1));
        }
        UpdateCurrentIndexProperty();
        LayoutSlides(_currentIndex, -1, false);
        UpdateIndicatorState();
    }

    private void Move(int delta)
    {
        var slides = Slides;
        if (slides.Length == 0)
            return;

        if (!Loop)
        {
            var next = _currentIndex + delta;
            if (next < 0 || next >= slides.Length)
                return;
        }

        _pendingDirection = delta;
        SwitchTo(Normalize(_currentIndex + delta, slides.Length));
    }

    private void SwitchTo(int target)
    {
        var slides = Slides;
        if (slides.Length == 0 || target == _currentIndex)
            return;

        var old = _currentIndex;
        _currentIndex = target;
        _initialIndexApplied = true;
        UpdateCurrentIndexProperty();
        LayoutSlides(target, old, true);
        UpdateIndicatorState();
        Change?.Invoke(this, new VCarouselChangeEventArgs(target, old));
        RestartTimer();
    }

    private void UpdateCurrentIndexProperty() => SetValue(CurrentIndexPropertyKey, _currentIndex);

    private int Normalize(int index, int count)
    {
        if (count <= 0)
            return 0;

        if (!Loop)
            return Math.Max(0, Math.Min(index, count - 1));

        return ((index % count) + count) % count;
    }

    /// <summary>
    /// 重新摆放所有幻灯片。animate 为 true 时新幻灯片滑入。
    /// </summary>
    private void LayoutSlides(int activeIndex, int previousIndex, bool animate)
    {
        var slides = Slides;
        if (slides.Length == 0)
            return;

        var width = _host?.ActualWidth ?? ActualWidth;
        var height = _host?.ActualHeight ?? ActualHeight;
        if (width <= 0 || height <= 0)
            return;

        var card = Type == VCarouselType.Card;
        var itemWidth = card ? width * 0.5 : width;
        var itemHeight = height;
        var centerLeft = (width - itemWidth) / 2;
        var sideOffset = itemWidth * 0.86;

        for (var i = 0; i < slides.Length; i++)
        {
            var slide = slides[i];
            slide.Width = itemWidth;
            slide.Height = itemHeight;
            slide.RenderTransformOrigin = new Point(0.5, 0.5);

            if (!card)
            {
                Canvas.SetLeft(slide, 0);
                Canvas.SetTop(slide, 0);
                slide.Visibility = i == activeIndex || (animate && i == previousIndex)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                Panel.SetZIndex(slide, i == activeIndex ? 2 : 1);
                continue;
            }

            // 卡片模式：当前张居中，左右各露一半，其余隐藏
            var isPrev = i == Normalize(activeIndex - 1, slides.Length);
            var isNext = i == Normalize(activeIndex + 1, slides.Length);
            var isActive = i == activeIndex;

            if (!isActive && !isPrev && !isNext)
            {
                slide.Visibility = Visibility.Collapsed;
                continue;
            }

            slide.Visibility = Visibility.Visible;
            Canvas.SetLeft(slide, isActive ? centerLeft : isPrev ? centerLeft - sideOffset : centerLeft + sideOffset);
            Canvas.SetTop(slide, 0);
            slide.Opacity = isActive ? 1 : 0.4;
            slide.RenderTransform = new ScaleTransform(isActive ? 1 : 0.85, 1);
            Panel.SetZIndex(slide, isActive ? 3 : 1);
        }

        if (animate)
            AnimateIn(slides[activeIndex], width, height);
    }

    private void AnimateIn(VCarouselItem slide, double width, double height)
    {
        var duration = TimeSpan.FromMilliseconds(AnimationMilliseconds);
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };

        if (Type == VCarouselType.Card)
        {
            // 卡片模式位置由 Canvas 决定，只做淡入
            slide.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0.4, 1, duration) { EasingFunction = ease });
            return;
        }

        var horizontal = Direction == VCarouselDirection.Horizontal;
        var translate = new TranslateTransform();
        slide.RenderTransform = translate;

        var from = _pendingDirection * (horizontal ? width : height) * 0.18;
        var property = horizontal ? TranslateTransform.XProperty : TranslateTransform.YProperty;

        translate.BeginAnimation(property, new DoubleAnimation(from, 0, duration) { EasingFunction = ease });
        slide.BeginAnimation(OpacityProperty,
            new DoubleAnimation(0.55, 1, duration) { EasingFunction = ease });
    }

    private void OnHostSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.WidthChanged || e.HeightChanged)
            LayoutSlides(_currentIndex, -1, false);
    }

    private void OnPrevClick(object sender, RoutedEventArgs e)
    {
        Prev();
        RestartTimer();
    }

    private void OnNextClick(object sender, RoutedEventArgs e)
    {
        Next();
        RestartTimer();
    }

    private void BuildIndicators()
    {
        if (_indicators is null)
            return;

        _indicators.Children.Clear();

        var vertical = Direction == VCarouselDirection.Vertical;
        var slides = Slides;

        for (var i = 0; i < slides.Length; i++)
        {
            // 用 Button 而不是 Border：指示器要能用 Tab 走焦点、用回车 / 空格触发，
            // Border 不参与焦点，键盘用户根本够不到
            var bar = new Button
            {
                Tag = i,
                Cursor = Cursors.Hand,
                Margin = vertical ? new Thickness(0, 4, 0, 4) : new Thickness(4, 0, 4, 0),
                Width = vertical ? 3 : 24,
                Height = vertical ? 20 : 3,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                Template = IndicatorTemplate
            };
            AutomationProperties.SetName(bar, $"第 {i + 1} 页");

            bar.Click += OnIndicatorClick;
            bar.MouseEnter += OnIndicatorEnter;
            _indicators.Children.Add(bar);
        }

        UpdateIndicatorState();
    }

    /// <summary>指示器的模板：只画一块带圆角的底色，尺寸和颜色都跟着按钮本身走。</summary>
    private static ControlTemplate CreateIndicatorTemplate()
    {
        var template = new ControlTemplate(typeof(Button));
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(2));
        border.SetBinding(Border.BackgroundProperty, new Binding(nameof(Button.Background))
        {
            RelativeSource = RelativeSource.TemplatedParent
        });
        template.VisualTree = border;
        return template;
    }

    private static readonly ControlTemplate IndicatorTemplate = CreateIndicatorTemplate();

    private void OnIndicatorClick(object sender, RoutedEventArgs e)
    {
        if (Trigger != VCarouselTrigger.Click || sender is not Button { Tag: int index })
            return;

        SetActiveItem(index);
        RestartTimer();
    }

    private void OnIndicatorEnter(object sender, MouseEventArgs e)
    {
        if (Trigger != VCarouselTrigger.Hover || sender is not Button { Tag: int index })
            return;

        SetActiveItem(index);
        RestartTimer();
    }

    private void UpdateIndicatorState()
    {
        if (_indicators is null)
            return;

        var inside = IndicatorPosition != VCarouselIndicatorPosition.Outside;
        var activeKey = inside ? "VicowayOnPrimaryBrush" : "VicowayPrimaryBrush";
        var idleKey = inside ? "VicowayOnPrimaryBrush" : "VicowayDisabledBrush";

        for (var i = 0; i < _indicators.Children.Count; i++)
        {
            if (_indicators.Children[i] is not Button bar)
                continue;

            var active = i == _currentIndex;
            bar.SetResourceReference(BackgroundProperty, active ? activeKey : idleKey);

            // 容器内部叠在内容上，白色用透明度拉开层次；外部在白底上保持不透明，否则浅灰几乎看不见
            bar.Opacity = active || !inside ? 1 : 0.45;
        }
    }

    private void StartTimer()
    {
        // 鼠标悬停时暂停自动播放（与 Element 行为一致）
        if (!Autoplay || !IsLoaded || IsMouseOver || Slides.Length <= 1)
            return;

        _timer.Interval = TimeSpan.FromMilliseconds(Math.Max(200, Interval));
        _timer.Start();
    }

    private void StopTimer() => _timer.Stop();

    private void RestartTimer()
    {
        _timer.Stop();
        StartTimer();
    }

    private void DetachTemplateParts()
    {
        if (_prevButton is not null)
            _prevButton.Click -= OnPrevClick;
        if (_nextButton is not null)
            _nextButton.Click -= OnNextClick;
        if (_host is not null)
            _host.SizeChanged -= OnHostSizeChanged;

        _prevButton = null;
        _nextButton = null;
        _host = null;
    }

    private static void OnAutoplayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not VCarousel carousel)
            return;

        if ((bool)e.NewValue)
            carousel.StartTimer();
        else
            carousel.StopTimer();
    }

    private static void OnIntervalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is VCarousel carousel && carousel.Autoplay)
        {
            carousel.StopTimer();
            carousel.StartTimer();
        }
    }

    private static void OnIndicatorSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as VCarousel)?.BuildIndicators();
    }

    private static void OnLayoutSettingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not VCarousel carousel)
            return;

        carousel.BuildIndicators();
        carousel.LayoutSlides(carousel._currentIndex, -1, false);
    }
}

/// <summary>
/// 走马灯切换事件的参数。
/// </summary>
public sealed class VCarouselChangeEventArgs : EventArgs
{
    public VCarouselChangeEventArgs(int newIndex, int oldIndex)
    {
        NewIndex = newIndex;
        OldIndex = oldIndex;
    }

    /// <summary>
    /// 切换后的索引。
    /// </summary>
    public int NewIndex { get; }

    /// <summary>
    /// 切换前的索引。
    /// </summary>
    public int OldIndex { get; }
}
