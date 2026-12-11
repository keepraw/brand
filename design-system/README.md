# Keepraw Web 设计规范

Keepraw-Ledger、Keepraw Credit Card、Hostloc Archive 和 Loon VPS Cleaner 共用这套颜色、中文排版和组件样式。各项目按自己的任务组织导航和页面。Keepraw Fly 的航空视觉规范单独维护。[Fly 品牌规范](../products/fly/README.md)
Windows 桌面项目可接入同一套[WinUI 3 设计规范](winui/README.md)。

在本地仓库中用浏览器打开 `design-system/gallery.html`，右上角「外观」可以切换主题。试着筛选记录、选择表格行或打开确认框，即可查看组件的实际状态。画廊使用仓库内的 CSS 和正式 SVG，可以离线打开。[组件画廊](gallery.html)

## 接入项目

从 `keepraw/brand` 的同一 Git 提交或版本标签复制 `theme.css` 和 `components.css`，在项目中记录这个版本。把它们随应用打包，先加载主题，再加载组件。页面或局部容器加上 `kr-ui`，文档声明 `lang="zh-CN"`。共用样式在品牌仓库维护，项目升级时一起更新两个文件。[主题变量](theme.css) · [组件样式](components.css)

### 普通 HTML 或服务端模板

把两个文件放进站点的 `static/keepraw/`。下例页面与 `static/` 同级。使用 Jinja 等模板时，可以在基础模板中用项目的静态资源路径生成这两个地址。

```html
<!doctype html>
<html lang="zh-CN">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>账单核验</title>
  <link rel="stylesheet" href="./static/keepraw/theme.css">
  <link rel="stylesheet" href="./static/keepraw/components.css">
</head>
<body class="kr-ui">
  <main>
    <h1 class="kr-page-title">账单核验</h1>
    <span class="kr-badge" data-tone="success">已核验</span>
  </main>
</body>
</html>
```

### React

例如把两个文件放进 `src/keepraw/`，在 `src/main.tsx` 中导入。下面的入口适用于已有 `id="root"` 容器和 JSX 构建配置的应用。

```tsx
import { createRoot } from 'react-dom/client'
import './keepraw/theme.css'
import './keepraw/components.css'

function ReviewStatus({ verified }: { verified: boolean }) {
  return (
    <span className="kr-badge" data-tone={verified ? 'success' : 'pending'}>
      {verified ? '已核验' : '待复核'}
    </span>
  )
}

createRoot(document.getElementById('root')!).render(
  <main className="kr-ui" lang="zh-CN">
    <h1 className="kr-page-title">账单核验</h1>
    <ReviewStatus verified />
  </main>
)
```

### 明暗主题与现有样式

默认是浅色。将 `<html>` 的 `data-theme` 设为 `dark` 切换到深色，设为 `light` 切回浅色。已有“跟随系统”设置的项目把当前解析出的主题写到同一属性。对局部预览，也可以在一个 `kr-ui` 容器上设置该属性。

迁移已有项目时，把页面正在使用的变量映射到共用颜色。下面的映射适合页面底色和正文，放在设置主题的同一个元素上。卡片和输入框分别使用 `--kr-color-surface-elevated` 和 `--kr-color-surface-input`。

```css
:root, [data-theme] {
  --bg: var(--kr-color-surface);
  --text: var(--kr-color-on-surface);
}
```

## 品牌与界面

| 用途 | 规则 |
| --- | --- |
| 品牌标志 | 在浅底和深底分别使用 `logo/svg/keepraw-lockup-light.svg` 和 `keepraw-lockup-dark.svg`。组合标志至少高 24px，四周留出一个火芯直径的空间。 |
| 品牌色 | 墨黑 Ink `#20231f` 和纸白 Paper `#f5f4ef` 构成基础色。纸白是品牌色，用于标志和主色上的文字；浅色界面底色为中性灰 `#f3f4f6`。赭红 Raw sienna `#c8553d` 专用于正式标志的火芯。 |
| 选中与焦点 | 当前导航使用中性底色和 2px 墨色或浅色边线。键盘焦点使用同主题的高对比轮廓，保留 2px 外间距。 |
| 业务状态 | 成功、警告、错误、信息和待处理各有一对明暗主题前景色与背景色。标明状态文字，错误和危险操作使用独立的错误色。 |
| 层级与形状 | 用底色色阶、1px 分隔线和留白组织高密度信息。标签用 4px 圆角，控件 6px，卡片、表格和弹窗 8px。阴影用于浮层与弹窗。 |
| 排版与间距 | 默认正文字号 14px、行高 22px。间距采用 4、8、12、16、20、24、32、40、48px。界面字号随浏览器默认字体大小缩放。 |
| 视口与动效 | 从 1440px 桌面布局检查到 1024px，再到 390px 窄屏。按钮组可换行，宽表在独立容器内横向滚动。状态变化 100ms，浮层进入 180ms、退出 120ms，并响应减少动态效果的偏好。 |

Logo 几何、字标和留白以仓库的品牌规范为准。页面验收时，在两种主题中分别检查普通文字 4.5∶1 的对比度、键盘焦点和完整的中文标签与金额。[官方品牌规范](../README.md) · [组件规范](components.md) · [中文排版](typography.md)
