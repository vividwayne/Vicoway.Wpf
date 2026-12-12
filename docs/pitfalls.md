# 控件开发踩坑记录

改 `Vicoway.Wpf` 的控件时先看这一页。下面每一条都是实际踩过的坑，症状都是「界面看着正常，就是点不动 / 对不齐 / 内存涨」，排查成本很高。写新控件或改模板时按这些规则自查。

## 1. 鼠标捕获必须落在挂 MouseUp 处理器的那个元素上

**症状**：点一下控件之后，整个窗口的鼠标都没反应了（点按钮、点下拉、点菜单全失效），但界面还能重绘、窗口「未响应」不提示，看着像卡死。

**根因**：`CaptureMouse()` 抓在 A 元素上，而 `MouseUp` 处理器挂在 A 的**子元素** B 上。鼠标捕获后，事件路由从捕获元素开始向上走，**不包含子元素**，B 永远收不到 `MouseUp` → `ReleaseMouseCapture()` 永远不执行 → 捕获一直留着，所有鼠标消息都发给 A。

```csharp
// ✗ 错：抓在 this，处理器挂在 _starsHost
_captured = CaptureMouse();
_starsHost.MouseLeftButtonUp += StarsHost_MouseUp;   // 永远不触发

// ✓ 对：抓在同一个元素上
_captured = _starsHost.CaptureMouse();
_starsHost.MouseLeftButtonUp += StarsHost_MouseUp;
```

**规则**

- `CaptureMouse()` / `ReleaseMouseCapture()` 的对象，必须和订阅 `MouseLeftButtonUp` / `MouseMove` 的是同一个元素。
- 要抓父级，就用 `Mouse.Capture(this, CaptureMode.SubTree)`，或者把处理器改挂到父级。
- 另外挂一个 `LostMouseCapture` 兜底，捕获被别的控件抢走时把状态复位。
- `ButtonBase` 自己用的是 `CaptureMode.SubTree`，所以它的子元素仍能收到事件；`CaptureMouse()`（`CaptureMode.Element`）不行。

## 2. 别在 Preview 鼠标事件里把事件标记成已处理

**症状**：点输入框打开弹出层后，弹出层和整个页面都点不动。

**根因**：`TextBox` 在 `MouseDown` 时抓了鼠标，靠它自己处理 `MouseUp` 才放得掉。隧道事件里 `e.Handled = true` 会**吃掉冒泡事件**，TextBox 收不到 `MouseUp` → 捕获不释放。

```csharp
// ✗ 错
private void Input_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
{
    OpenPopup();
    e.Handled = true;          // TextBox 的 MouseUp 没了，鼠标捕获卡死
}

// ✓ 对：先手动放掉捕获，并且不标记已处理
if (ReferenceEquals(Mouse.Captured, _input))
    Mouse.Capture(null);
OpenPopup();
```

**规则**：在 `PreviewMouseLeftButtonUp` / `PreviewMouseUp` 里，如果目标元素自己会抓鼠标（`TextBox`、`Thumb`、`Slider`、`ListBox`、`ComboBox`），要么别标记 `Handled`，要么显式 `Mouse.Capture(null)`。真的需要吞事件时，先确认目标没有抓鼠标。

## 3. `GetTemplateChild` 只能找到本控件模板里的部件

**症状**：模板里两个元素叠在一起画（日历图标上叠着时钟指针），或者某个功能静默不生效。

**根因**：`GetTemplateChild(name)` 只在**本控件应用的模板**里按 `x:Name` 找。写在嵌套模板里的部件（`ToggleButton` / `ComboBox` / `ScrollViewer` 自己的模板）它找不到，返回 `null`，后面的 `if (part != null)` 就全都不执行了。

```csharp
// ✗ 错：CalendarIcon 写在 ToggleButton 的模板里，这里永远是 null
_calendarIcon = GetTemplateChild("CalendarIcon") as FrameworkElement;

// ✓ 对：让宿主把模板套上，再按名字到它的模板里取
_toggle.ApplyTemplate();
_calendarIcon = _toggle.Template?.FindName("CalendarIcon", _toggle) as FrameworkElement;
```

**规则**

- 部件要放在会被 `GetTemplateChild` 的那一层模板里；要放在子控件的模板里，就得走 `子控件.Template.FindName(name, 子控件)`，并且先 `ApplyTemplate()`（子控件的模板通常晚一拍才套上）。
- 拿到 `null` 不要静默跳过：要么保证不会叠画，要么明确失败。
- 新增部件后，把 `.cs` 里的 `GetTemplateChild("X")` 和 XAML 里的 `x:Name="X"` 对一遍，确认在同一层模板。

## 4. ScrollViewer 的偏移量单位可能不同，别直接搬

**症状**：跟随滚动的区域和主区域对不上（表格滚了一整屏，跟随列只挪了一点）。

**根因**：`CanContentScroll=True` 时 `VerticalOffset` / `ScrollableHeight` / `ViewportHeight` 是**项数**；`False` 时是**像素**。两边单位不同还直接拷偏移量，就会差出一个数量级。

```csharp
// ✗ 错
to.ScrollToVerticalOffset(from.VerticalOffset);

// ✓ 对：按滚动比例换算，单位无关
var target = from.VerticalOffset / from.ScrollableHeight * to.ScrollableHeight;
to.ScrollToVerticalOffset(target);
```

**规则**

- 在两个 `ScrollViewer` 之间同步位置，一律用「滚到了多少比例」，不要搬偏移量。
- 给外部滚动条喂值时，滚动条的 `Maximum` / `ViewportSize` / `LargeChange` / `SmallChange` 都要用 `ScrollViewer` 自己的单位（别写死 16 像素这种）。
- 自测里比较滚动位置也要比比例，不然改成按项滚动后断言就全错。

## 5. 订阅长命对象的事件会把短命对象吊住

**症状**：页面反复打开关闭，内存只涨不降。

**根因**：`A.事件 += 处理器`，而处理器是 B 的实例方法 → A 一直引用 B。哪怕 B 已经从视觉树移除、代码里也再没引用，只要 A 还活着，B 就回收不掉。

```csharp
// ✗ 错：源控件（长命）一直吊着链接，链接又抓着滚动条（短命）
_source.Loaded += OnSourceLoaded;

// ✓ 对：只在滚动条自己加载期间订阅，Unloaded 时退订
private void OnBarLoaded(...)   { _source.Loaded += OnSourceLoaded; Connect(); }
private void OnBarUnloaded(...) { _source.Loaded -= OnSourceLoaded; Disconnect(); }
```

**规则**

- 订阅外部对象（别的控件、`Window`、`Application`、静态事件）时，必须有配对的退订点：`Unloaded` / `OnApplyTemplate` 开头 / 集合变更时。
- 模板部件的订阅在 `OnApplyTemplate` 开头先退订再重新挂，避免模板重套后重复触发。
- 长期存活的辅助对象（链接、ViewModel）持有短命控件时，用 `WeakEventManager` 或在控件 `Unloaded` 时断开。
- 验证方法：`WeakReference` + `GC.Collect()`，看移除后还能不能回收。

## 6. 图标几何要在自己的盒子里居中，尺寸尽量取偶数

**症状**：文字、清除按钮、图标三者看着不在一条水平线上（各差 1 像素左右）。

**根因**有两个：

- Path 的 `Data` 画在 `Width`/`Height` 的盒子里，图形中心不等于盒子中心（例如 16×16 盒子里画 `3..15`，中心在 9）。居中的是盒子，不是图形。
- 控件高度和子元素高度在当前 DPI 下是奇数像素时，居中会差半个像素，布局取整后整体偏上或偏下。

**规则**

- 手写 Path 时，让图形的包围盒中心落在盒子中心（16×16 盒子就画 `2..14`）。
- 需要严格对齐的几个元素（文字 / 按钮 / 图标），尺寸都取偶数 DIP，让居中不产生半像素。
- 改完用像素测量核对，别靠肉眼：把控件区域截出来，按列区间找最暗像素的上下沿，比较各元素的垂直中心。

## 7. 不要无上限地把自己重新投递回 Dispatcher

**症状**：某个面板打开后 CPU 飙满，鼠标键盘全失灵（输入事件排在渲染后面，被饿死）。

**根因**：`Dispatcher.BeginInvoke` 里又调用自己，只要条件一直成立就会无限重投递，Dispatcher 队列永远有活干。

```csharp
// ✗ 危险：视口一直是 0 就永远重投
if (scroll.ViewportHeight <= 0)
{
    Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => CenterSelected(list)));
    return;
}
```

**规则**：等待布局用「重投递 + 条件」时，必须带重试上限（例如 3~5 次），超了就不再投递。当前 `VTimePanel.CenterSelected` 靠模板里固定行高（`Height="190"`）和 Collapsed 列不生成模板才没触发，一旦模板改成 Auto 高度就会踩到，改模板时注意。

## 8. DrawingBrush 要显式给 Viewbox

**症状**：把一张画刷铺到窗口 / 大面板上，只在中间一块出图，四周是透明的，直接透出桌面。

**根因**：`DrawingBrush` 默认按「画出来的包围盒」做映射。图形一旦溢出你心里想的那个范围（比如半径 42 的色球从 -24 开始画），包围盒就变大了，底色矩形只铺到目标的一部分。

```csharp
// ✗ 错：色球溢出 0~100，底色矩形只铺到中间
var brush = new DrawingBrush { Drawing = group, Stretch = Stretch.Fill };

// ✓ 对：显式声明「我要把 0~100 这块映射到整个目标」，溢出的部分按 Viewbox 裁掉
var brush = new DrawingBrush
{
    Drawing = group,
    Stretch = Stretch.Fill,
    Viewbox = new Rect(0, 0, 100, 100),
    ViewboxUnits = BrushMappingMode.Absolute,
    Viewport = new Rect(0, 0, 1, 1),
    ViewportUnits = BrushMappingMode.RelativeToBoundingBox
};
```

**规则**：用 `DrawingBrush` 画「铺满某个区域」的图（背景、磨砂纹理）时，一定要显式给 `Viewbox` + `ViewboxUnits="Absolute"`；平铺纹理还要给 `Viewport` + `ViewportUnits="Absolute"`。判断有没有漏：截图看四角是不是透明的。

## 9. 改了实现就同步改自测断言

`Vicoway.Wpf.Demo` 的 `AUTOTEST=1` 是唯一的回归网。改控件实现时如果断言还查旧结构，自测会红，但红的原因和真问题无关，白白浪费时间排查。

- 阴影从 `CardBorder.Effect` 改成独立 `ShadowBorder` 层 → 断言要查 `ShadowBorder.Visibility`。
- 表格改成按项滚动 → 断言要比滚动比例，且取行容器前要先滚回顶部（行是虚拟化的）。

跑法：`AUTOTEST=1` 启动 `Vicoway.Wpf.Demo.exe`，`exit=0` 且没有 `demo-check-failed.txt` 才算全过。

## 自查清单

改动提交前过一遍：

- [ ] 有没有在 Preview 鼠标事件里 `e.Handled = true`，而目标自己会抓鼠标？
- [ ] `CaptureMouse()` 的对象和 `MouseUp` 处理器是不是同一个元素？
- [ ] 新加的 `GetTemplateChild("X")` 里的 `X`，是不是在本控件这一层模板里？
- [ ] 两个 `ScrollViewer` 之间同步位置，是按比例还是直接搬偏移量？
- [ ] 订阅的外部事件，有没有配对的退订点？
- [ ] 图标几何在盒子里居中吗？需要严格对齐的元素尺寸是偶数吗？
- [ ] `BeginInvoke` 里有没有可能无限重投递自己？
- [ ] 新写的 `DrawingBrush` 显式给 `Viewbox` 了吗？铺满的区域四角是不是都出图？
- [ ] 改完实现，自测断言跟着改了吗？`AUTOTEST=1` 跑通了吗？
