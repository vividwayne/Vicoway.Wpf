# Vicoway.Wpf

A WPF control library with an Element UI look: buttons, forms, tables, date pickers, dialogs, and light / dark / high-contrast themes.

Element UI 风格的 WPF 控件库。用熟悉的按钮、表单、表格、日期时间和消息弹层，搭 Windows 桌面界面；自带浅色、深色、高对比度三套主题，并附带组件演示和后台管理模板。

这是一套独立实现的 WPF 控件，视觉语言参考 [Element UI / Element Plus](https://element-plus.org/)，不是 Element 源码的移植，也与 Element 项目没有从属关系。

## 预览

下面是组件演示 `Vicoway.Wpf.Demo` 的界面。

<p align="center">
  <img src="docs/images/overview.png" alt="概览" width="900">
</p>

<p align="center">
  <img src="docs/images/button.png" alt="按钮" width="440">
  <img src="docs/images/input.png" alt="输入" width="440">
</p>

<p align="center">
  <img src="docs/images/table.png" alt="表格" width="440">
  <img src="docs/images/dialog.png" alt="对话框" width="440">
</p>

<p align="center">
  <img src="docs/images/dark.png" alt="深色主题" width="900">
</p>

## 特性

- 覆盖日常后台界面常用控件：按钮、输入、选择、表格、分页、日期时间、上传、步骤、走马灯、对话框和消息通知。
- 颜色、圆角、字号走同一套设计令牌，业务样式用 `DynamicResource` 即可跟着主题变。
- `ThemeManager` 运行时切换浅色、深色、高对比度，不必重启。
- 控件库同时面向 `net6.0-windows` 和 `net8.0-windows`，消费项目可以按自己的运行时引用。
- 附带两个可运行示例：组件画廊 `Vicoway.Wpf.Demo`，后台模板 `Vicoway.Wpf.Admin`。

## 控件一览

| 分类 | 控件 |
| --- | --- |
| 基础 | `VButton`、`VDivider` |
| 表单 | `VInput`、`VPasswordBox`、`VInputNumber`、`VSelect`、`VCheckBox`、`VRadioButton`、`VRadioGroup`、`VSwitch`、`VRate`、`VUpload` |
| 日期时间 | `VDatePicker`、`VDateTimePicker`、`VDateRangePicker`、`VTimePicker`、`VTimeRangePicker`、`VTimeSelect`、`VTimePanel` |
| 数据展示 | `VTable`、`VPagination`、`VTag`、`VBadge`、`VAvatar`、`VProgressBar`、`VCard`、`VCollapse`、`VCarousel`、`VSteps` |
| 反馈 | `VDialog`、`VMessage`、`VNotification`、`VMessageBox`、`VTooltip`、`VPopover`、`VPopconfirm` |
| 窗口与主题 | `VWindow`、`ThemeManager`、`ThemeColors` |

属性、事件和调用方式见 [组件说明](docs/components.md)。

## 项目结构

```text
Vicoway.Wpf.sln
├── Vicoway.Wpf/            控件库。主题、控件和设计令牌都在这里
│   ├── Controls/
│   ├── Enums/
│   └── Themes/
├── Vicoway.Wpf.Demo/       组件演示。每个控件一页，可查看示例源码
└── Vicoway.Wpf.Admin/      后台模板。登录、侧边栏、标签页、仪表盘、表格和表单
```

`Vicoway.Wpf.Admin` 里的侧边栏、标签页、滑块验证码和折线 / 柱状 / 环形图是模板自带的示例代码，不属于控件库的公开 API。

## 环境

- Windows
- [.NET SDK](https://dotnet.microsoft.com/download) 8 或更高版本（当前仓库用 SDK 9 验证过构建）
- 演示程序和后台模板的目标框架是 `net6.0-windows`，本机需要安装 .NET 6 目标包才能直接运行它们
- 控件库同时输出 `net6.0-windows` 和 `net8.0-windows`。新项目建议直接引用 `net8.0-windows`

.NET 6 已停止支持。库保留 `net6.0-windows` 只是为了兼容还没升级的消费项目。

## 快速开始

克隆后在仓库根目录：

```powershell
dotnet build Vicoway.Wpf.sln
dotnet run --project Vicoway.Wpf.Demo
dotnet run --project Vicoway.Wpf.Admin
```

在自己的 WPF 项目里引用控件库：

```xml
<ItemGroup>
  <ProjectReference Include="..\Vicoway.Wpf\Vicoway.Wpf\Vicoway.Wpf.csproj" />
</ItemGroup>
```

`App.xaml` 合并设计令牌。控件模板由库的 `ThemeInfo` 自动加载，一般不用再合并 `Generic.xaml`。

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceDictionary Source="pack://application:,,,/Vicoway.Wpf;component/Themes/DesignTokens.xaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

页面里：

```xml
<Window xmlns:co="clr-namespace:Vicoway.Wpf.Controls;assembly=Vicoway.Wpf"
        FontFamily="Microsoft YaHei UI, 微软雅黑">
  <StackPanel Margin="24">
    <co:VInput Placeholder="请输入名称" Clearable="True" Margin="0,0,0,12" />
    <co:VButton Content="保存" Type="Primary" Click="Save_Click" />
  </StackPanel>
</Window>
```

```csharp
using Vicoway.Wpf.Controls;
using Vicoway.Wpf.Enums;

private void Save_Click(object sender, RoutedEventArgs e)
{
    VMessage.Success("保存成功");
    VNotification.Info("系统通知", "资料已更新");
}
```

业务界面里的颜色请用 `DynamicResource`，例如 `{DynamicResource VicowayTextBrush}`。`StaticResource` 不会在切换主题后更新。

## 主题

```csharp
ThemeManager.ApplyTheme(ThemeMode.Light);
ThemeManager.ApplyTheme(ThemeMode.Dark);
ThemeManager.ApplyTheme(ThemeMode.HighContrast);
```

- `Light` 使用 `Themes/DesignTokens.xaml`，主色 `#409EFF`。
- `Dark` 和 `HighContrast` 是覆盖在浅色令牌之上的资源字典，键名相同。
- 高对比度主题跟随系统高亮色。
- `ThemeManager.ThemeChanged` 可在切换后刷新自己绘制的内容。
- `ThemeColors` 提供同一套颜色的代码访问入口，找不到资源时回退到浅色默认值。

要改品牌色，覆盖同名画刷即可，例如在应用资源里重新定义 `VicowayPrimaryBrush`。

## 示例程序

### 组件演示

`Vicoway.Wpf.Demo` 按控件分页，覆盖按钮、输入、选择、表格、日期、上传、步骤、走马灯、对话框、消息和自定义标题栏。多数示例卡片可以打开对应 XAML，方便对照。

### 后台模板

`Vicoway.Wpf.Admin` 是一个轻量后台壳：

- 登录页带滑块验证。演示项目不校验密码，输入账号并完成验证即可进入。
- 主界面包含可折叠侧边栏、顶部栏、多标签页和按菜单 key 路由的内容区。
- 内置首页仪表盘、订单表格、表单、基础组件、反馈组件、个人中心和 404 页。

菜单定义在 `Vicoway.Wpf.Admin/MenuItemDef.cs`，页面路由在 `ShellWindow`。加页面时两处一起改。

## 使用时要注意

- `VMessageBox` 是回调式 API，不是阻塞的 `ShowDialog`。结果通过 `closed` 回调返回。
- `VTable` 打开分页后只渲染页脚，不会自动切开 `ItemsSource`。翻页时在 `PaginationChanged` 里换数据，并维护 `CurrentPage`、`PageSize`、`TotalCount`。
- 上传控件默认只维护文件列表。真正的上传逻辑通过 `UploadHandler` 接入。
- 库尚未发布到 NuGet。当前通过项目引用使用；若要打包，可在 `Vicoway.Wpf` 上执行 `dotnet pack`。

## 许可证

仓库还没有选定许可证。公开到 GitHub 之前，请先补上 `LICENSE`。如果希望别人可以自由使用和修改，常见选择是 MIT。

## GitHub 简介

可直接粘贴到仓库 About：

> 一套写给 WPF 的界面控件。视觉语言参考 Element，交互按桌面应用重做；设计令牌统一，浅色、深色与高对比度可随时切换。

建议 Topics：`wpf` `csharp` `dotnet` `xaml` `ui-components` `element-ui` `windows` `desktop`