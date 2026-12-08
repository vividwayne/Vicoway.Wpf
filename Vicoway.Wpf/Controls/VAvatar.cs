using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VAvatar : ContentControl
{
    public static readonly DependencyProperty SourceProperty = DependencyProperty.Register(
        nameof(Source), typeof(ImageSource), typeof(VAvatar),
        new PropertyMetadata(null, OnSourceChanged));

    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon), typeof(object), typeof(VAvatar),
        new PropertyMetadata(null, OnAppearanceChanged));

    public static readonly DependencyProperty ShapeProperty = DependencyProperty.Register(
        nameof(Shape), typeof(VAvatarShape), typeof(VAvatar),
        new PropertyMetadata(VAvatarShape.Circle, OnShapeChanged));

    public static readonly DependencyProperty SizeProperty = DependencyProperty.Register(
        nameof(Size), typeof(VSize), typeof(VAvatar),
        new PropertyMetadata(VSize.Default));

    public static readonly DependencyProperty FitProperty = DependencyProperty.Register(
        nameof(Fit), typeof(Stretch), typeof(VAvatar),
        new PropertyMetadata(Stretch.UniformToFill));

    private Border? _root;
    private Image? _image;
    private ContentPresenter? _icon;
    private ContentPresenter? _content;
    private bool _imageFailed;

    static VAvatar()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VAvatar),
            new FrameworkPropertyMetadata(typeof(VAvatar)));
    }

    public event EventHandler? ImageFailed;

    public ImageSource? Source
    {
        get => (ImageSource?)GetValue(SourceProperty);
        set => SetCurrentValue(SourceProperty, value);
    }

    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetCurrentValue(IconProperty, value);
    }

    public VAvatarShape Shape
    {
        get => (VAvatarShape)GetValue(ShapeProperty);
        set => SetCurrentValue(ShapeProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetCurrentValue(SizeProperty, value);
    }

    public Stretch Fit
    {
        get => (Stretch)GetValue(FitProperty);
        set => SetCurrentValue(FitProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_root != null)
            _root.SizeChanged -= Root_SizeChanged;
        if (_image != null)
            _image.ImageFailed -= Image_ImageFailed;

        _root = GetTemplateChild("PART_Root") as Border;
        _image = GetTemplateChild("PART_Image") as Image;
        _icon = GetTemplateChild("PART_Icon") as ContentPresenter;
        _content = GetTemplateChild("PART_Content") as ContentPresenter;

        if (_root != null)
            _root.SizeChanged += Root_SizeChanged;
        if (_image != null)
            _image.ImageFailed += Image_ImageFailed;

        UpdateContent();
        UpdateClip();
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        UpdateContent();
    }

    private static void OnSourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var avatar = (VAvatar)sender;
        avatar._imageFailed = false;
        avatar.UpdateContent();
    }

    private static void OnAppearanceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VAvatar)sender).UpdateContent();

    private static void OnShapeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        => ((VAvatar)sender).UpdateClip();

    private void Image_ImageFailed(object? sender, ExceptionRoutedEventArgs e)
    {
        _imageFailed = true;
        UpdateContent();
        ImageFailed?.Invoke(this, EventArgs.Empty);
    }

    private void Root_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateClip();

    private void UpdateContent()
    {
        if (_image is null || _icon is null || _content is null)
            return;

        var hasImage = Source is not null && !_imageFailed;
        var hasIcon = Icon is not null;
        var hasContent = Content switch
        {
            null => false,
            string text => text.Length > 0,
            _ => true
        };

        _image.Visibility = hasImage ? Visibility.Visible : Visibility.Collapsed;
        _icon.Visibility = !hasImage && hasIcon ? Visibility.Visible : Visibility.Collapsed;
        _content.Visibility = !hasImage && !hasIcon && hasContent ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateClip()
    {
        if (_root is null)
            return;

        var width = _root.ActualWidth;
        var height = _root.ActualHeight;
        if (width <= 0 || height <= 0)
        {
            _root.Clip = null;
            return;
        }

        var radius = Shape == VAvatarShape.Circle ? Math.Min(width, height) / 2 : 4d;
        _root.Clip = new RectangleGeometry(new Rect(0, 0, width, height), radius, radius);
    }
}
