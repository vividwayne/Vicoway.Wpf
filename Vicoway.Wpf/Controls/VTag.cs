using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Controls;

public class VTag : ContentControl
{
    public static readonly DependencyProperty TypeProperty =
        DependencyProperty.Register(nameof(Type), typeof(VTagType), typeof(VTag),
            new FrameworkPropertyMetadata(VTagType.Primary));

    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(VSize), typeof(VTag),
            new FrameworkPropertyMetadata(VSize.Default));

    public static readonly DependencyProperty ClosableProperty =
        DependencyProperty.Register(nameof(Closable), typeof(bool), typeof(VTag),
            new FrameworkPropertyMetadata(false));

    public static readonly RoutedEvent ClosedEvent = EventManager.RegisterRoutedEvent(
        nameof(Closed), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(VTag));

    private Button? _closeButton;

    public VTagType Type
    {
        get => (VTagType)GetValue(TypeProperty);
        set => SetCurrentValue(TypeProperty, value);
    }

    public VSize Size
    {
        get => (VSize)GetValue(SizeProperty);
        set => SetCurrentValue(SizeProperty, value);
    }

    public bool Closable
    {
        get => (bool)GetValue(ClosableProperty);
        set => SetCurrentValue(ClosableProperty, value);
    }

    public event RoutedEventHandler Closed
    {
        add => AddHandler(ClosedEvent, value);
        remove => RemoveHandler(ClosedEvent, value);
    }

    static VTag()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VTag), new FrameworkPropertyMetadata(typeof(VTag)));
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_closeButton != null)
            _closeButton.Click -= CloseButton_Click;
        _closeButton = GetTemplateChild("PART_CloseButton") as Button;
        if (_closeButton != null)
            _closeButton.Click += CloseButton_Click;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (!Closable || !IsEnabled)
            return;

        var args = new RoutedEventArgs(ClosedEvent, this);
        RaiseEvent(args);
        if (!args.Handled)
            Visibility = Visibility.Collapsed;
        e.Handled = true;
    }
}
