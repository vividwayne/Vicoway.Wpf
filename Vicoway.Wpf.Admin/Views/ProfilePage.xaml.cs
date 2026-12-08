using System.Windows;
using System.Windows.Controls;
using Vicoway.Wpf.Admin.Charts;
using Vicoway.Wpf.Admin.Services;
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

namespace Vicoway.Wpf.Admin.Views;

public partial class ProfilePage : UserControl
{
    public ProfilePage()
    {
        InitializeComponent();

        var session = App.CurrentSession ?? new Session("访客", "游客");
        Avatar.Content = session.Initial;
        NameText.Text = session.Name;

        foreach (var (text, type) in new[]
                 {
                     (session.Role, VTagType.Primary), ("资深成员", VTagType.Success), ("乐观积极", VTagType.Warning)
                 })
        {
            TagPanel.Children.Add(new VTag
            {
                Content = text, Type = type, Size = VSize.Small, Margin = new Thickness(4, 0, 4, 0)
            });
        }

        // 技能：左边名字和进度条，右边一个环形百分比
        foreach (var (skill, percent) in MockData.Skills)
        {
            var row = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            row.ColumnDefinitions.Add(new ColumnDefinition());
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var skillText = new TextBlock { Text = skill, FontSize = 14 };
            skillText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayTextBrush");
            row.Children.Add(new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    skillText,
                    new VProgressBar { Value = percent, Maximum = 100, Height = 6, Margin = new Thickness(0, 8, 16, 0) }
                }
            });
            var ringChart = new RingChart { Value = percent, Maximum = 100 };
            ringChart.SetResourceReference(RingChart.RingBrushProperty, "VicowayPrimaryBrush");
            var percentText = new TextBlock
            {
                Text = percent + "%", FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            percentText.SetResourceReference(TextBlock.ForegroundProperty, "VicowayRegularTextBrush");
            var ring = new Grid
            {
                Width = 52, Height = 52,
                Children = { ringChart, percentText }
            };
            Grid.SetColumn(ring, 1);
            row.Children.Add(ring);
            SkillPanel.Children.Add(row);
        }

        AddInfo("用户名", session.Name);
        AddInfo("角色", session.Role);
        AddInfo("登录状态", "在线");
        AddInfo("上次登录", "2026-12-05 09:12");
        AddInfo("所属部门", "平台研发部");
    }

    private void AddInfo(string label, string value)
    {
        var row = new Grid { Margin = new Thickness(0, 0, 0, 14) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
        row.ColumnDefinitions.Add(new ColumnDefinition());
        var labelText = new TextBlock { Text = label, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        labelText.SetResourceReference(TextBlock.ForegroundProperty, "VicowaySecondaryTextBrush");
        row.Children.Add(labelText);
        var text = new TextBlock { Text = value, FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
        text.SetResourceReference(TextBlock.ForegroundProperty, "VicowayTextBrush");
        Grid.SetColumn(text, 1);
        row.Children.Add(text);
        InfoPanel.Children.Add(row);
    }
}
