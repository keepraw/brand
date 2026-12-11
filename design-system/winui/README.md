# Keepraw WinUI 3 设计规范

Windows 桌面项目与网页版共用界面底色、五组状态色和中文排版。主按钮和开关的「开」在浅色、深色下都用中灰 `#4a4e47`、文字 `#f5f4ef`，与网页版不同；链接、选中文字和进度仍用 `KrPrimary`。纸白 Paper 是品牌色，用于标志和主色上的文字；浅色界面底色为中性灰 `#f3f4f6`。打开组件画廊，右上角「外观」可切换浅色、深色或跟随系统。画廊使用本机字体。[网页版规范](../README.md) · [示例项目](gallery/Keepraw.Gallery.csproj)

## 接入项目

从 `keepraw/brand` 的一个 Git 提交复制 `KeeprawTheme.xaml`，放进应用的 `Styles/`，生成操作选 `Page`。在项目的依赖说明里记下提交 SHA 或包含此文件的版本标签，升级时替换这一份文件。[主题样式表](KeeprawTheme.xaml)

在 `App.xaml` 的 `Application.Resources` 中，先合并 Windows App SDK 的控件资源，再合并主题字典。标准控件会读取其中的资源和隐式样式。

```xml
<Application.Resources>
    <ResourceDictionary xmlns:controls="using:Microsoft.UI.Xaml.Controls">
        <ResourceDictionary.MergedDictionaries>
            <controls:XamlControlsResources />
            <ResourceDictionary Source="ms-appx:///Styles/KeeprawTheme.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

窗口使用实色背景，根元素设置 `Background="{ThemeResource KrSurfaceBrush}"`，`Window.SystemBackdrop` 留空。应用中选择外观时，在根元素设置 `RequestedTheme`。`Default` 跟随系统。用代码打开 `ContentDialog` 时，把所属页面的 `XamlRoot` 和 `ActualTheme` 分别传给弹窗的 `XamlRoot` 和 `RequestedTheme`。

组合标志高至少 24 个有效像素。浅底用 `logo/svg/keepraw-lockup-light.svg`，深底用 `logo/svg/keepraw-lockup-dark.svg`，随实际主题切换。火芯的赭红仅用于正式 Logo。示例通过项目链接读取两个 SVG。[浅底标志](../../logo/svg/keepraw-lockup-light.svg) · [深底标志](../../logo/svg/keepraw-lockup-dark.svg)

## 使用资源

颜色、圆角、字号引用 `Kr` 资源。背景、文字和边线用 `{ThemeResource …Brush}`，主题切换时会重新取值。字体、间距、圆角和文字样式用 `{StaticResource …}`。XAML 的尺寸单位是有效像素，Windows 按显示缩放比例绘制。默认字体顺序为 Inter、MiSans、Microsoft YaHei UI、Microsoft YaHei，等宽字体为 JetBrains Mono、Consolas。

```xml
<Border Style="{StaticResource KrCardStyle}">
    <StackPanel Spacing="{StaticResource KrSpace3}">
        <TextBlock Text="账单核验" Style="{StaticResource KrCardTitleStyle}" />
        <ContentControl Content="已核验" Style="{StaticResource KrSuccessBadgeStyle}" />
        <Button Content="应用筛选" Style="{StaticResource KrPrimaryButtonStyle}" />
    </StackPanel>
</Border>
```

### 网页变量与 XAML 资源

颜色一栏列出键名前缀。加 `Color` 得到 `Windows.UI.Color`，加 `Brush` 得到可直接用于控件的画刷。例如 `KrPrimaryColor` 与 `KrPrimaryBrush`。高对比度主题中的颜色取自 Windows 的窗口、文字、选中背景和选中文字。[网页变量](../theme.css)

| theme.css 变量 | WinUI 资源 |
| --- | --- |
| `--kr-brand-ink` | `KrBrandInk` |
| `--kr-brand-paper` | `KrBrandPaper` |
| `--kr-brand-raw-sienna` | 仅正式 SVG 火芯使用，无界面资源 |
| `--kr-font-sans-sc` | `KrFontUi` |
| `--kr-font-sans-tc` | 本版沿用 `KrFontUi`，未做繁体专用字体栈 |
| `--kr-font-mono` | `KrFontMono` |
| `--kr-font-ui` | `KrFontUi` |
| `--kr-type-page-title` | `KrPageTitleStyle` |
| `--kr-type-section-heading` | `KrSectionHeadingStyle` |
| `--kr-type-card-title` | `KrCardTitleStyle` |
| `--kr-type-body` | `KrBodyStyle` |
| `--kr-type-table-cell` | `KrTableCellStyle` |
| `--kr-type-caption` | `KrCaptionStyle` |
| `--kr-type-label` | `KrLabelStyle` |
| `--kr-type-label-sm` | `KrLabelSmStyle` |
| `--kr-type-metric-lg` | `KrMetricLgStyle` |
| `--kr-type-metric-md` | `KrMetricMdStyle` |
| `--kr-type-mono` | `KrMonoStyle` |
| `--kr-space-1` | `KrSpace1` |
| `--kr-space-2` | `KrSpace2` |
| `--kr-space-3` | `KrSpace3` |
| `--kr-space-4` | `KrSpace4` |
| `--kr-space-5` | `KrSpace5` |
| `--kr-space-6` | `KrSpace6` |
| `--kr-space-8` | `KrSpace8` |
| `--kr-space-10` | `KrSpace10` |
| `--kr-space-12` | `KrSpace12` |
| `--kr-radius-sm` | `KrRadiusSm` |
| `--kr-radius-default` | `KrRadiusDefault` |
| `--kr-radius-md` | `KrRadiusMd` |
| `--kr-radius-lg` | `KrRadiusLg` |
| `--kr-control-height` | `KrControlHeight` |
| `--kr-control-compact` | `KrControlCompact` |
| `--kr-motion-state` | `KrMotionState` |
| `--kr-motion-enter` | `KrMotionEnter` |
| `--kr-motion-exit` | `KrMotionExit` |
| `--kr-color-primary` | `KrPrimary` |
| `--kr-color-on-primary` | `KrOnPrimary` |
| 无，WinUI 专用 | `KrPrimaryFill`、`KrOnPrimaryFill`：主按钮和开关「开」的底色与文字，另有 `KrPrimaryFillHoverBrush`、`KrPrimaryFillPressedBrush` |
| `--kr-color-surface` | `KrSurface` |
| `--kr-color-on-surface` | `KrOnSurface` |
| `--kr-color-surface-elevated` | `KrSurfaceElevated` |
| `--kr-color-surface-secondary` | `KrSurfaceSecondary` |
| `--kr-color-surface-input` | `KrSurfaceInput` |
| `--kr-color-text-secondary` | `KrTextSecondary` |
| `--kr-color-border` | `KrBorder` |
| `--kr-color-divider` | `KrDivider` |
| `--kr-color-control-border` | `KrControlBorder` |
| `--kr-color-success-bg` | `KrSuccessBg` |
| `--kr-color-on-success-bg` | `KrOnSuccessBg` |
| `--kr-color-warning-bg` | `KrWarningBg` |
| `--kr-color-on-warning-bg` | `KrOnWarningBg` |
| `--kr-color-error` | `KrError` |
| `--kr-color-on-error` | `KrOnError` |
| `--kr-color-error-bg` | `KrErrorBg` |
| `--kr-color-on-error-bg` | `KrOnErrorBg` |
| `--kr-color-info-bg` | `KrInfoBg` |
| `--kr-color-on-info-bg` | `KrOnInfoBg` |
| `--kr-color-pending-bg` | `KrPendingBg` |
| `--kr-color-on-pending-bg` | `KrOnPendingBg` |
| `--kr-shadow-overlay` | Windows 浮层阴影，由原生控件合成 |
| `--kr-shadow-dialog` | Windows 模态阴影，由原生控件合成 |

### 网页组件与 WinUI 控件

| 网页组件 | WinUI 用法与范围 |
| --- | --- |
| `.kr-ui`、标题、说明、数字、等宽 | 根元素用 `KrSurfaceBrush`，文字用上表各 `Style`。指标样式使用等宽数字。 |
| `.kr-button`、`.kr-actions` | `Button`、`KrPrimaryButtonStyle`、`KrDangerButtonStyle`、`KrCompactButtonStyle`。主要和危险按钮的悬停不透明度为 90%，危险按钮按下时同为 90%。按钮组用布局面板。无边框的工具栏按钮用 `KrToolbarButtonStyle`，32px 图标按钮用 `KrToolbarIconButtonStyle`，行内次要文字按钮用 `KrRowTextButtonStyle`，等宽分段筛选用 `KrSegmentButtonStyle`。 |
| `.kr-field`、`.kr-label`、`.kr-input` | `TextBox`、`PasswordBox`、`NumberBox`、`AutoSuggestBox`，多行用 `AcceptsReturn`。无边框输入见下方「平铺行与无边框输入」。控件旁用 `KrLabelStyle` 和 `KrCaptionStyle` 标记名称与说明，辅助技术可读 `AutomationProperties.Name`、`HelpText`。 |
| `.kr-select` | `ComboBox` 和 `ComboBoxItem`。标准高度 36，悬停时底色与输入框相同。网页版的紧凑下拉框未做专用样式。 |
| `.kr-nav` | `NavigationView` 左侧导航，顶部页签用 `TabView`。选中标记沿用 Windows 控件的形状。 |
| `.kr-table`、`.kr-table-wrap` | 画廊用单选 `ListView` 展示记录、选中行和标记。跨列表头、排序、紧凑表格和横向滚动表格未做。 |
| `.kr-pagination` | 可用 `KrCompactButtonStyle` 组合翻页按钮，记录范围与翻页逻辑由业务页面提供。未做分页控件。 |
| `.kr-badge` | 文本放进 `ContentControl.Content`。中性用 `KrBadgeStyle`，五种状态分别用 `KrSuccessBadgeStyle`、`KrWarningBadgeStyle`、`KrErrorBadgeStyle`、`KrInfoBadgeStyle`、`KrPendingBadgeStyle`。 |
| `.kr-alert` | `InfoBar` 的 Informational、Success、Warning、Error 各用自己的文字和底色。待处理提示条未做。 |
| `.kr-dialog` | `ContentDialog`，危险操作指定 `PrimaryButtonStyle="{StaticResource KrDangerButtonStyle}"`。弹窗圆角与网页版一致，为 8（`KrRadiusMd`）。 |
| `.kr-detail` | `Border` 配 `KrCardStyle`，内边距 16，自行放入详情。网页详情的 20px 内边距、表格联动与窄屏重排由页面布局处理。 |
| `.kr-evidence` | 只读原文用 `KrMonoStyle`。未做带独立滚动容器的凭证面板。 |
| `.kr-empty` | `StackPanel` 配 `KrEmptyStateStyle`，将原因和恢复操作居中排列。 |
| `.kr-loading`、忙碌按钮 | `ProgressRing` 配状态文字，确定进度用 `ProgressBar`。按钮内的忙碌状态由调用方设置。 |
| `.kr-validation` | 可用 `KrErrorBrush` 和 `KrCaptionStyle` 显示错误。未做自动校验、错误边线切换和焦点转移。 |

### 平铺行与无边框输入

设置页、写信页这类页面不套卡片：每项一行，行下一条分隔线。行用 `Grid` 配 `KrFlushRowStyle`（最小高度 40）或 `KrSettingsRowStyle`（最小高度 48，带上下内边距）；分组标题用 `Border` 配 `KrGroupHeaderStyle`，里面放 `KrCaptionStyle` 的文字；说明文字用 `KrSecondaryTextStyle`；附件一类的小标签用 `Border` 配 `KrChipStyle`。

行内的输入框去掉边框和底色时，把 `KeeprawFlushInput.xaml` 合并到这一块容器的 `Resources`，不要合并到 `Application.Resources`。它和 `KeeprawTheme.xaml` 一起复制，生成操作同为 `Page`。[无边框输入资源](KeeprawFlushInput.xaml)

```xml
<StackPanel>
    <StackPanel.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="ms-appx:///Styles/KeeprawFlushInput.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </StackPanel.Resources>
    <Grid Style="{StaticResource KrFlushRowStyle}">
        <TextBox PlaceholderText="主题" />
    </Grid>
</StackPanel>
```

### 标准控件读取的资源

对应 Windows App SDK 1.8 的 `Microsoft.WinUI/Themes/generic.xaml`。颜色需覆盖到模板最终读取的资源，例如选中复选框读取 `CheckBoxCheckBackgroundFillChecked`。下表列出样式表覆盖的键，花括号内每个后缀各代表一个键，`∅` 表示无后缀。高对比度下，标准控件使用 SDK 的系统画刷。

| 用途 | 资源键 |
| --- | --- |
| 页面、文字与焦点 | `ApplicationPageBackgroundThemeBrush`、`SolidBackgroundFillColorBaseBrush`、`DefaultTextForegroundThemeBrush`、`TextFillColorPrimaryBrush`、`SystemControlPageTextBaseHighBrush`、`FocusStrokeColorOuterBrush`、`SystemControlFocusVisualPrimaryBrush`、`ListViewItemFocusVisualPrimaryBrush`、`TextFillColorSecondaryBrush`、`TextFillColorTertiaryBrush`、`TextFillColorDisabledBrush`、`SystemControlPageTextBaseMediumBrush`、`FocusStrokeColorInnerBrush`、`SystemControlFocusVisualSecondaryBrush`、`ListViewItemFocusVisualSecondaryBrush`、`CardStrokeColorDefaultBrush`、`CardStrokeColorDefaultSolidBrush`、`DividerStrokeColorDefaultBrush` |
| 系统强调色、超链接与进度 | `AccentFillColorDefaultBrush`、`AccentTextFillColorPrimaryBrush`、`SystemControlHighlightAccentBrush`、`AccentFillColorSelectedTextBackgroundBrush`、`TextControlSelectionHighlightColor`、`TextSelectionHighlightColorThemeBrush`、`ProgressBarForeground`、`ProgressRingForegroundThemeBrush`、`HyperlinkForeground{∅, PointerOver, Pressed}`、`HyperlinkButtonForeground{∅, PointerOver, Pressed, Disabled}`、`HyperlinkForegroundThemeBrush`、`AccentFillColorSecondaryBrush`、`AccentTextFillColorSecondaryBrush`、`HyperlinkPointerOverForegroundThemeBrush`、`AccentFillColorTertiaryBrush`、`AccentTextFillColorTertiaryBrush`、`HyperlinkPressedForegroundThemeBrush`、`AccentFillColorDisabledBrush`、`ProgressBarBackground`、`TextOnAccentFillColorPrimaryBrush`、`TextOnAccentFillColorSecondaryBrush`、`TextOnAccentFillColorDisabledBrush`、`AccentTextFillColorDisabledBrush` |
| 按钮 | `ButtonBackground{∅, PointerOver, Pressed, Disabled}`、`ButtonBorderBrush{∅, PointerOver, Pressed, Disabled}`、`ButtonForeground{∅, PointerOver, Pressed, Disabled}`、`AccentButtonBackground{∅, PointerOver, Pressed, Disabled}`、`AccentButtonForeground{∅, PointerOver, Pressed, Disabled}`、`AccentButtonBorderBrush{∅, PointerOver, Pressed, Disabled}` |
| 文本、密码、数字与搜索框 | `TextControlBackground{∅, PointerOver, Focused, Disabled}`、`TextControlBorderBrush{∅, PointerOver, Focused, Disabled}`、`TextControlForeground{∅, PointerOver, Focused, Disabled}`、`TextControlPlaceholderForeground{∅, PointerOver, Focused, Disabled}`、`AutoSuggestBoxSuggestionsListBackground`、`AutoSuggestBoxSuggestionsListBorderBrush` |
| 下拉框与弹出列表 | `ComboBoxBackground{∅, PointerOver, Pressed, Disabled, Focused, Unfocused}`、`ComboBoxBorderBrush{∅, PointerOver, Pressed, Disabled}`、`ComboBoxForeground{∅, PointerOver, Pressed, Disabled, Focused}`、`ComboBoxBackgroundBorderBrushFocused`、`ComboBoxForegroundFocusedPressed`、`ComboBoxDropDownForeground`、`ComboBoxPlaceHolderForeground`、`ComboBoxDropDownGlyphForeground`、`ComboBoxDropDownBackground`、`ComboBoxItemPillFillBrush`、`ComboBoxDropDownBorderBrush`、`ComboBoxItemBackgroundSelected{∅, Unfocused, PointerOver, Pressed}` |
| 复选框、单选与开关 | `ToggleSwitchFillOn{∅, PointerOver, Pressed, Disabled}`、`ToggleSwitchStrokeOn{∅, PointerOver, Pressed, Disabled}`、`RadioButtonOuterEllipseCheckedFill{∅, PointerOver, Pressed, Disabled}`、`RadioButtonOuterEllipseCheckedStroke{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckBackgroundFillChecked{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckBackgroundFillIndeterminate{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckBackgroundStrokeChecked{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckBackgroundStrokeIndeterminate{∅, PointerOver, Pressed, Disabled}`、`ToggleSwitchKnobFillOn{∅, PointerOver, Pressed, Disabled}`、`RadioButtonCheckGlyphFill{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckGlyphForegroundChecked{∅, PointerOver, Pressed, Disabled}`、`CheckBoxCheckGlyphForegroundIndeterminate{∅, PointerOver, Pressed, Disabled}`、`ToggleSwitchContentForeground`、`RadioButtonForeground`、`CheckBoxForegroundChecked`、`CheckBoxForegroundUnchecked`、`CheckBoxForegroundIndeterminate` |
| 列表、选项卡与导航 | `NavigationViewSelectionIndicatorForeground`、`ListViewItemSelectionIndicatorBrush`、`ListViewItemSelectionIndicatorPointerOverBrush`、`ListViewItemSelectionIndicatorPressedBrush`、`ListViewItemBackgroundSelected{∅, PointerOver, Pressed}`、`NavigationViewItemBackgroundSelected{∅, PointerOver, Pressed}`、`TabViewItemHeaderBackgroundPointerOver`、`ListViewItemForeground`、`ListViewItemForegroundSelected`、`NavigationViewItemForegroundSelected`、`TabViewItemHeaderForegroundSelected`、`TabViewItemHeaderForeground`、`NavigationViewContentBackground`、`NavigationViewDefaultPaneBackground`、`NavigationViewExpandedPaneBackground`、`TabViewItemHeaderBackgroundSelected` |
| 浮层、命令栏与对话框 | `FlyoutPresenterBackground`、`ToolTipBackgroundBrush`、`MenuFlyoutPresenterBackground`、`CommandBarOverflowPresenterBackground`、`CommandBarBackgroundOpen`、`ContentDialogBackground`、`CommandBarBackground`、`ContentDialogTopOverlay`、`ToolTipForegroundBrush`、`MenuFlyoutItemForeground`、`ContentDialogForeground`、`ToolTipBorderBrush`、`FlyoutBorderThemeBrush`、`MenuFlyoutPresenterBorderBrush`、`CommandBarOverflowPresenterBorderBrush`、`ContentDialogBorderBrush`、`AppBarSeparatorForeground`、`MenuFlyoutSeparatorBackground`、`ContentDialogSeparatorBorderBrush` |
| 状态提示 | `InfoBarBorderBrush`、`InfoBarSuccessSeverityBackgroundBrush`、`InfoBarSuccessSeverityIconForeground`、`InfoBarSuccessSeverityIconBackground`、`InfoBarWarningSeverityBackgroundBrush`、`InfoBarWarningSeverityIconForeground`、`InfoBarWarningSeverityIconBackground`、`InfoBarErrorSeverityBackgroundBrush`、`InfoBarErrorSeverityIconForeground`、`InfoBarErrorSeverityIconBackground`、`InfoBarInformationalSeverityBackgroundBrush`、`InfoBarInformationalSeverityIconForeground`、`InfoBarInformationalSeverityIconBackground` |
| 系统强调色阶 | `SystemAccentColor{∅, Light1, Light2, Light3, Dark1, Dark2, Dark3}` |
| 默认字体和尺寸 | `ContentControlThemeFontFamily`、`ControlContentThemeFontSize`、`ControlCornerRadius`、`OverlayCornerRadius`、`TextControlThemeMinHeight`、`ComboBoxMinHeight`、`ComboBoxBorderThemeThickness` |
| 组合输入框的键盘焦点 | 数字框模板中的 `InputBox` 引用 `NumberBoxTextBoxStyle`。`AutoSuggestBox.TextBoxStyle` 使用继承自 `AutoSuggestBoxTextBoxStyle` 的 `KrAutoSuggestBoxTextBoxStyle`。 |

控件模板沿用 Windows 的输入、选择和键盘交互。危险按钮单独定义按下、悬停和禁用状态。`InfoBar` 的 `SeverityLevels` 同步切换图标、背景及正文。键盘焦点使用 2px 外框并留 2px 间隔，列表、组合输入和浮层的焦点位置受各自的内部模板和裁剪区域影响。

WinUI 的原生编辑器将选中文字绘成白色。深色主题的 `TextControlSelectionHighlightColor` 采用网页版的中性灰 `#5C5F5A`，让反白数字和文字都清楚。高对比度下，文字选区使用 Windows 的配色。

## 构建和运行画廊

画廊面向 .NET 9、Windows x64，固定使用 Windows App SDK `1.8.251106002`。实测环境为 Windows 11、.NET SDK `9.0.321`。调试运行需要 Windows App Runtime 1.8 x64；Native AOT 自包含发布还需要 Visual Studio C++ x64 构建工具和 Windows SDK。在本目录打开 PowerShell。

```powershell
cd gallery
dotnet build -c Debug -p:Platform=x64
& .\bin\x64\Debug\net9.0-windows10.0.19041.0\win-x64\Keepraw.Gallery.exe

dotnet publish -c Release -r win-x64 -p:Platform=x64 -p:PublishAot=true -p:WindowsAppSDKSelfContained=true
& .\bin\x64\Release\net9.0-windows10.0.19041.0\win-x64\publish\Keepraw.Gallery.exe
```

两种构建都通过 `Page` 链接编译上一级的主题字典。发布目录包含运行时、编译后的 XAML、资源索引和 Logo，运行时保留整个目录。[项目文件](gallery/Keepraw.Gallery.csproj) · [应用资源](gallery/App.xaml)
