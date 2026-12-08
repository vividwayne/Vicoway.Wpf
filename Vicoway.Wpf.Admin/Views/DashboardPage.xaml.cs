using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Vicoway.Wpf.Admin.Charts;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Views;

public partial class DashboardPage : UserControl
{
    public DashboardPage()
    {
        InitializeComponent();

        foreach (var (title, count, delta, type) in MockData.Stats())
            StatPanel.Children.Add(BuildStatCard(title, count, delta, type));

        foreach (var (title, percent) in MockData.Todos)
            TodoPanel.Children.Add(BuildTodoRow(title, percent));

        foreach (var (name, role) in MockData.Team)
            TeamPanel.Children.Add(BuildMemberRow(name, role));

        RecentOrders.ItemsSource = MockData.Orders(5);
    }

    /// <summary>
    /// 统计卡片：标题、数字、较上周的变化，右边一个环形图。
    /// </summary>
    private Border BuildStatCard(string title, int count, string delta, VTagType type)
    {
        // 代码创建的元素要用资源引用挂画刷，直接赋 ThemeColors 的快照在切换主题后不会跟着变
        var accentKey = type switch
        {
            VTagType.Success => "VicowaySuccessBrush",
            VTagType.Warning => "VicowayWarningBrush",
            VTagType.Danger => "VicowayDangerBrush",
            _ => "VicowayPrimaryBrush"
        };
        var lightKey = type switch
        {
            VTagType.Success => "VicowaySuccessLightBrush",
            VTagType.Warning => "VicowayWarningLightBrush",
            VTagType.Danger => "VicowayDangerLightBrush",
            _ => "VicowayPrimaryLightBrush"
        };

        var titleText = new TextBlock { Text = title, FontSize = 14 };
        titleText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        var countText = new TextBlock
        {
            Text = count.ToString("N0"), FontSize = 26, FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 8, 0, 0)
        };
        countText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayTextBrush");
        var deltaText = new TextBlock
        {
            Text = "较上周 " + delta, FontSize = 12,
            Margin = new Thickness(0, 6, 0, 0)
        };
        deltaText.SetResourceReference(TextBlock.ForegroundProperty,
            delta.StartsWith('+') ? "VicowaySuccessBrush" : "VicowayDangerBrush");

        var text = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Children = { titleText, countText, deltaText }
        };

        var ringChart = new RingChart { Value = 68, Maximum = 100 };
        ringChart.SetResourceReference(RingChart.RingBrushProperty, accentKey);
        var ringText = new TextBlock
        {
            Text = "68%", FontSize = 12,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        ringText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        var ring = new Grid
        {
            Width = 52, Height = 52,
            Children = { ringChart, ringText }
        };
        var icon = new Border
        {
            Width = 56, Height = 56, CornerRadius = new CornerRadius(10),
            Child = ring,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center
        };
        icon.SetResourceReference(Border.BackgroundProperty, lightKey);
        Grid.SetColumn(icon, 1);

        return new Border
        {
            Style = (Style)FindResource("AdminCardStyle"),
            Margin = new Thickness(0, 0, 10, 0),
            Child = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Children = { text, icon }
            }
        };
    }

    private static StackPanel BuildTodoRow(string title, int percent)
    {
        var row = new Grid { Margin = new Thickness(0, 0, 0, 8) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var titleText = new TextBlock { Text = title, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        titleText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
        row.Children.Add(titleText);
        var percentText = new TextBlock
        {
            Text = percent + "%", FontSize = 13,
            VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0)
        };
        percentText.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        Grid.SetColumn(percentText, 1);
        row.Children.Add(percentText);

        return new StackPanel
        {
            Margin = new Thickness(0, 0, 0, 18),
            Children =
            {
                row,
                new VProgressBar { Value = percent, Maximum = 100, Height = 6 }
            }
        };
    }

    private static StackPanel BuildMemberRow(string name, string role)
    {
        var nameText = new TextBlock { Text = name, FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
        nameText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayTextBrush");
        var roleText = new TextBlock { Text = role, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
        roleText.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 14),
            Children =
            {
                new VAvatar
                {
                    Content = name[..1], Shape = VAvatarShape.Circle, Width = 36, Height = 36,
                    VerticalAlignment = VerticalAlignment.Center
                },
                nameText,
                roleText
            }
        };
    }
}
