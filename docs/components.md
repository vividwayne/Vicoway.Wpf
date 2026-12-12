# 组件说明

命名空间：

- 控件：`Vicoway.Wpf.Controls`
- 枚举：`Vicoway.Wpf.Enums`

XAML 前缀：

```xml
xmlns:co="clr-namespace:Vicoway.Wpf.Controls;assembly=Vicoway.Wpf"
xmlns:enums="clr-namespace:Vicoway.Wpf.Enums;assembly=Vicoway.Wpf"
```

多数控件都有 `Size`（`Small` / `Default` / `Large`）或语义色（`Primary` / `Success` / `Warning` / `Danger` / `Info`）。下面只列各控件自己的关键成员，完整行为以源码和 `Vicoway.Wpf.Demo` 为准。

## 按钮与基础

### VButton

继承 `Button`。

| 成员 | 说明 |
| --- | --- |
| `Type` | `Default`、`Primary`、`Success`、`Warning`、`Danger`、`Info`、`Text`、`Link` |
| `LinkColor` | `Type="Link"` 时的链接色 |
| `Size` | 尺寸 |
| `Round` / `CornerRadius` | 圆角 |
| `Icon` / `IconOnly` | 图标，或只显示图标 |
| `IsLoading` | 加载态 |

### VDivider

水平或垂直分割线，文案可放左、中、右。`Direction`、`ContentPosition`。

## 表单

### VInput / VPasswordBox

`VInput` 继承 `TextBox`，带占位符、清除按钮、前后缀。

| 成员 | 说明 |
| --- | --- |
| `Placeholder` | 占位文本 |
| `Clearable` | 有内容时显示清除 |
| `Prefix` / `Suffix` | 前缀、后缀内容 |
| `Size` | 尺寸 |

`VPasswordBox` 提供 `Password` 和 `Placeholder`。

### VInputNumber

数字输入。`Value`、`Minimum`、`Maximum`、`Step`、`Precision`、`Controls`、`Disabled`。值变化走 `ValueChanged`。

### VSelect

继承 `ComboBox`。子项用 `VSelectItem`，可设 `Label` 和 `Value`。自身有 `Placeholder`、`Clearable`、`Size`。

### VCheckBox / VRadioButton / VRadioGroup

- `VCheckBox`、`VRadioButton` 增加 `Value`，方便成组取值。
- `VRadioButton` 另有 `IsBordered`、`IsButton`。
- `VRadioGroup` 用 `SelectedValue` 取当前选中项的 `Value`。

### VSwitch

继承 `ToggleButton`，用 `IsChecked` 绑定开关状态。

### VRate

评分。`Value`、`Max`、`AllowHalf`、`Clearable`、`Disabled`、`ShowText`、`ShowScore`、`Texts`。低 / 中 / 高分段可换成不同图标（`VRateIconKind`：`Star`、`Sad`、`Neutral`、`Happy`）。

### VUpload

选择或拖入文件，并维护 `Files`。

| 成员 | 说明 |
| --- | --- |
| `Multiple` / `Limit` / `Accept` | 多选、数量上限、扩展名过滤 |
| `Drag` | 拖拽上传 |
| `AutoUpload` | 加入列表后是否立刻调用 `UploadHandler` |
| `ShowFileList` | 是否显示文件列表 |
| `UploadHandler` | `Func<VUploadFile, Task>`，接入真实上传 |
| `FileAdded` / `FileRemoved` | 列表变化 |

`VUploadFile` 有 `Name`、`Length`、`FilePath`、`Status`、`Progress`、`Error`。状态常量是 `Pending`、`Uploading`、`Success`、`Failed`。

### VSlider

继承 `Control`。在最小值和最大值之间拖动取值。

| 成员 | 说明 |
| --- | --- |
| `Value` | 当前值，双向绑定 |
| `Minimum` / `Maximum` | 范围 |
| `Step` | 步长：拖动时按它吸附 |
| `Precision` | 小数位数；`-1` 不取整 |
| `ShowValue` | 一直显示数值气泡；不设时只在悬停 / 拖动 / 聚焦时显示 |
| `ValueChanged` | 值变化（路由事件） |

键盘：`←` `→` 步进，`PageUp` / `PageDown` 十个步长，`Home` / `End` 到两端。

### VForm / VFormItem

`VForm` 继承 `ItemsControl`，纵向排列表单项；`VFormItem` 继承 `ContentControl`，内容就是输入控件。

| 成员 | 说明 |
| --- | --- |
| `VForm.LabelWidth` | 标题列宽（可继承附加属性，表单项可单独覆盖） |
| `VForm.LabelPosition` | `Left` / `Top`（可继承附加属性） |
| `VForm.Validate()` | 校验全部表单项，全部通过返回 `true` |
| `VForm.ClearErrors()` | 清掉所有提示 |
| `VForm.Errors` | 当前所有「标题：提示」 |
| `VFormItem.Label` / `IsRequired` | 标题与必填星号 |
| `VFormItem.Rules` | 校验规则集合 |
| `VFormItem.Error` | 当前提示 |
| `VFormItem.ValueMember` | 指定从内容控件上读哪个属性；不填就按控件类型自动读 |
| `VFormItem.ReadValue()` / `Validate()` | 读当前值 / 单独校验 |

内置规则：`VRequiredRule`、`VLengthRule`（`Min` / `Max`）、`VRangeRule`（`Min` / `Max`）、`VPatternRule`（`Pattern`）、`VCustomRule`（`Validator` 委托，返回 `null` 表示通过）。失焦时会对报过错的项复校。

```xml
<co:VForm LabelWidth="90">
    <co:VFormItem Label="名称" IsRequired="True">
        <co:VFormItem.Rules>
            <co:VRequiredRule />
            <co:VLengthRule Min="2" Max="20" />
        </co:VFormItem.Rules>
        <co:VInput />
    </co:VFormItem>
</co:VForm>
```

### VTree / VTreeSelect

`VTree` 继承 `TreeView`，带展开箭头、悬停和选中态；`VTreeSelect` 是下拉里放一棵树的树选择。

| 成员 | 说明 |
| --- | --- |
| `VTreeSelect.ItemsSource` | `VTreeNode` 层级 |
| `VTreeSelect.SelectedValue` | 选中节点的 `Value`，双向绑定 |
| `VTreeSelect.SelectedNode` | 当前节点 |
| `VTreeSelect.Placeholder` | 未选择时的占位文字 |
| `VTreeNode.Header` / `Value` / `Children` / `IsExpanded` | 节点数据 |

选中后显示标题路径（如「总部 / 研发中心 / 前端组」）并自动收起下拉。键盘：`←` `→` 收起 / 展开，`↑` `↓` 移动。

## 日期与时间

日期类控件都支持占位符、清除、是否可手输、最小 / 最大日期。

| 控件 | 用途 | 关键成员 |
| --- | --- | --- |
| `VDatePicker` | 日期。可按日、周、月、年 | `PickerType`（`Date` / `Week` / `Month` / `Year`），`SelectedDate` |
| `VDateTimePicker` | 日期 + 时间 | `SelectedDate` |
| `VTimePicker` | 时间 | `SelectedDate`（时间部分） |
| `VDateRangePicker` | 日期范围 | `RangeType`（`Date` / `DateTime` / `Month`），`StartDate`，`EndDate`，`RangeChanged` |
| `VTimeRangePicker` | 时间范围 | 继承范围选择器 |
| `VTimeSelect` | 固定步长的时间下拉 | `StartTime`、`EndTime`、`Step`、`MinTime`、`MaxTime`、`Value` |
| `VTimePanel` | 时分秒滚轮面板 | `Time`，`ShowHour` / `ShowMinute` / `ShowSecond`，`Confirmed` / `Cancelled` |

## 数据展示

### VTable

继承 `DataGrid`。列类型是 `VTableColumn`，可带筛选选项。

| 成员 | 说明 |
| --- | --- |
| `ShowSelectionColumn` | 选择列 |
| `ShowExpandColumn` | 展开列 |
| `IsLoading` / `EmptyText` | 加载遮罩、空数据文案 |
| `ShowPagination` | 显示分页页脚。不会自动切片 `ItemsSource` |
| `CurrentPage` / `PageSize` / `TotalCount` | 由宿主维护 |
| `PaginationChanged` | 翻页或改每页条数时触发，参数含当前页、页大小、总数 |
| `FilterChanged` | 列筛选变化 |
| `GetFilteredRows` | 按当前列筛选过滤一批数据 |
| `ClearFilters` | 清除一列或全部筛选 |

分页数据应在 `PaginationChanged` 中重新查询或切片，再赋给 `ItemsSource`。

### VPagination

独立分页条。`CurrentPage`、`PageSize`、`Total`、`PageCount`、`PageSizes`、`PagerCount`、`Layout`、`HideOnSinglePage`。事件有 `CurrentPageChanged`、`PageSizeChanged`、`PrevClick`、`NextClick`。

### VTag

语义色标签。`Type`、`Size`、`Closable`，关闭时触发 `Closed`。

### VBadge

包住任意内容。`Value` 是数字，超过 `Max` 显示为 `Max+`；`IsDot` 只显示圆点；`Hidden` 隐藏徽标；`Type` 控制颜色。

### VAvatar

`Source` 显示图片，没有图片时可用 `Icon` 或内容。`Shape` 为 `Circle` / `Square`，`Size` 控制尺寸，`Fit` 对应图片拉伸。图片失败触发 `ImageFailed`。

### VProgressBar

继承 `ProgressBar`，使用库内样式。绑定 `Value`、`Maximum`。

### VCard

`Header`、`BodyPadding`、`Shadow`（`Always` / `Hover` / `Never`）。

### VCollapse / VCollapseItem

`VCollapse.Accordion` 为 true 时同时只展开一项。`ActiveNames` 是当前展开项名称，变化走 `Change`。

`VCollapseItem` 用 `ItemName` 标识，`IsExpanded` 控制展开，也可用 `Expand()`、`Collapse()`、`Toggle()`。

### VCarousel / VCarouselItem

走马灯。每一页是一个 `VCarouselItem`。

| 成员 | 说明 |
| --- | --- |
| `Direction` | `Horizontal` / `Vertical` |
| `Type` | `Default` / `Card` |
| `IndicatorPosition` | `Inside` / `Outside` / `None` |
| `Arrow` | `Hover` / `Always` / `Never` |
| `Trigger` | 指示器触发方式：`Hover` / `Click` |
| `Autoplay` / `Interval` | 自动切换及间隔 |
| `Loop` | 是否循环 |
| `InitialIndex` / `CurrentIndex` | 初始页和当前页 |

### VSteps / VStep

`VSteps` 控制整条步骤：`Active`、`Direction`（`Horizontal` / `Vertical`）、`AlignCenter`、`Simple`、`ProcessStatus`、`FinishStatus`、`Space`。

每个 `VStep` 有 `Title`、`Description`、`Icon`、`Status`。状态为 `Wait`、`Process`、`Finish`、`Success`、`Error`。

## 反馈

消息和通知到时间后自动关闭。对话框和消息框不会阻塞等待用户操作，结果通过事件或回调返回。

### VMessage

顶部短暂消息。

```csharp
VMessage.Success("保存成功");
VMessage.Warning("请先完成验证");
VMessage.Error("保存失败");
VMessage.Info("已复制");
VMessage.Show("处理中", VToastType.Info, duration: 3000, showClose: true);
VMessage.CloseAll();
```

`VToastType`：`Info`、`Success`、`Warning`、`Error`。

### VNotification

带标题的通知，默认为右上角，停留 4.5 秒。

```csharp
VNotification.Success("发布成功", "新版本已上线");
VNotification.Show("提醒", "有一条待办", position: VNotificationPosition.BottomRight);
VNotification.CloseAll();
```

`VNotificationPosition`：`TopRight`、`TopLeft`、`BottomRight`、`BottomLeft`。

### VDialog

页面内对话框，不是独立 `Window`。

| 成员 | 说明 |
| --- | --- |
| `IsOpen` / `Show()` / `Close()` | 打开和关闭。`Close(result)` 可带回结果 |
| `Title` / `Footer` | 标题和页脚。页脚通常放按钮 |
| `DialogWidth` / `IsCentered` | 宽度、是否居中 |
| `ShowClose` | 右上角关闭按钮 |
| `CloseOnClickModal` / `CloseOnPressEscape` | 点遮罩或按 Esc 关闭 |
| `Opened` / `Closed` | 打开、关闭事件 |
| `Result` | 最近一次 `Close(result)` 传入的值 |

### VMessageBox

在 `VDialog` 上组合出三种常用形态，关闭后走回调，不会卡住调用线程。

```csharp
VMessageBox.Alert("资料已保存");

VMessageBox.Confirm("确定删除这条记录？", closed: ok =>
{
    if (ok)
    {
        // 删除
    }
});

VMessageBox.Prompt("请输入备注", closed: text =>
{
    if (text is not null)
    {
        // text 为输入内容；取消时为 null
    }
});
```

### VTooltip / VPopover / VPopconfirm

三者都基于 `VPopupBase`。

| 成员 | 说明 |
| --- | --- |
| `Placement` | 十二个方位：`Top`、`Bottom`、`Left`、`Right` 及其 `Start` / `End` |
| `Trigger` | `Hover`、`Click`、`Focus`、`Manual` |
| `IsOpen` / `Open()` / `Close()` | 手动控制 |
| `ShowArrow` / `PopupEffect` / `Offset` | 箭头、深浅配色、间距 |
| `OpenDelay` / `CloseDelay` | 悬停延迟，毫秒 |

- `VTooltip`：`Text` 或 `TipContent`
- `VPopover`：`Title`、`Body`、`BoxWidth`
- `VPopconfirm`：`Message`、`ConfirmText`、`CancelText`，用户选择后触发 `Confirmed`，参数为是否确认

## 窗口与主题

### VWindow

继承 `Window`，用于自定义标题栏。`CaptionIcon`、`CaptionHeight`、`UseSystemCaption`。演示里的完全自定义标题栏见 `Vicoway.Wpf.Demo/Samples/CustomChromeWindow.xaml`，那里用 `WindowChrome` 自己实现拖动、双击最大化和缩放边。

### ThemeManager

```csharp
ThemeManager.ApplyTheme(ThemeMode.Dark);
var mode = ThemeManager.CurrentTheme;
ThemeManager.ThemeChanged += (_, _) => { /* 自绘内容在这里刷新 */ };
```

`ApplyTheme` 需要 `Application.Current` 已经存在。浅色是默认令牌；深色和高对比度是后叠加的资源字典，切回浅色时会移除覆盖层。

第一次使用控件时，库会确保应用资源里有 `DesignTokens.xaml`，并把细滚动条样式合并进应用资源。系统控件上的滚动条只有合并进应用资源才会换肤，只放在 `Generic.xaml` 里盖不到它们。

### ThemeColors

按当前资源解析画刷，例如 `ThemeColors.Primary`、`ThemeColors.Text`、`ThemeColors.Surface`。资源还没加载时使用浅色回退色。XAML 里优先写 `DynamicResource`，不要把 `ThemeColors` 的画刷当成会自动变色的动态资源。

常用资源键：

| 用途 | 键 |
| --- | --- |
| 主色及状态 | `VicowayPrimaryBrush`、`VicowayPrimaryHoverBrush`、`VicowayPrimaryPressedBrush`、`VicowayPrimaryLightBrush` |
| 语义色 | `VicowaySuccessBrush`、`VicowayWarningBrush`、`VicowayDangerBrush`、`VicowayInfoBrush`，以及对应的 `Hover` / `Pressed` / `Light` |
| 文字 | `VicowayTextBrush`、`VicowayRegularTextBrush`、`VicowaySecondaryTextBrush`、`VicowayPlaceholderBrush` |
| 表面与填充 | `VicowaySurfaceBrush`、`VicowayFillBrush`、`VicowayFillLightBrush` |
| 边框 | `VicowayBorderBrush`、`VicowayBorderLightBrush`、`VicowayBorderLighterBrush` |
| 主色上的文字 | `VicowayOnPrimaryBrush` |

## 后台模板里的示例控件

这些类型在 `Vicoway.Wpf.Admin`，不是控件库的一部分：

| 类型 | 说明 |
| --- | --- |
| `SidebarMenu` | 可折叠侧边栏，数据来自 `MenuItemDef` |
| `TagsView` | 已打开页面的标签条 |
| `SliderCaptcha` | 登录页滑块验证 |
| `LineChart` / `BarChart` / `RingChart` | 仪表盘用的轻量绑图，绑定 `Values`、`Labels` 或 `Value` |

要复用它们，直接参考 `Vicoway.Wpf.Admin` 的源码，或把需要的文件拷进自己的项目。