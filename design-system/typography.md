# Keepraw 中文排版与本地化

默认语言为简体中文。设置 `<html lang="zh-CN">`，繁体页面可使用 `zh-TW` 或 `zh-Hant`。`theme.css` 按语言选择字体栈，`kr-ui` 将它应用到页面或局部界面。系统优先使用已安装的字体，画廊和组件均可离线使用。[字体变量](theme.css)

| 字体变量 | 使用顺序 |
| --- | --- |
| `--kr-font-sans-sc` | Inter、MiSans、苹方 SC、Microsoft YaHei UI、微软雅黑、Noto Sans SC、Noto Sans CJK SC、思源黑体 SC、系统无衬线 |
| `--kr-font-sans-tc` | Inter、MiSans TC、苹方 TC、微软正黑体、Noto Sans TC、Noto Sans CJK TC、系统无衬线 |
| `--kr-font-mono` | JetBrains Mono、SFMono-Regular、Consolas、Liberation Mono、Menlo、系统等宽 |

## 字号与行高

下表列出根字号 16px 时的像素值。`--kr-type-*` 变量存放相对字号和行高，可直接用于 CSS `font` 简写，例如 `font: 600 var(--kr-type-section-heading) var(--kr-font-ui)`。

| 用途 | 变量 | 字号 / 行高 | 字重 |
| --- | --- | --- | --- |
| 页面标题 | `--kr-type-page-title` | 24 / 34 | 600 |
| 区块标题 | `--kr-type-section-heading` | 18 / 26 | 600 |
| 面板标题 | `--kr-type-card-title` | 15 / 22 | 600 |
| 正文 | `--kr-type-body` | 14 / 22 | 400 |
| 表格内容 | `--kr-type-table-cell` | 13 / 20 | 400 |
| 说明和时间戳 | `--kr-type-caption` | 12 / 18 | 400 |
| 按钮和表单标签 | `--kr-type-label` | 13 / 18 | 500 |
| 状态标签 | `--kr-type-label-sm` | 12 / 16 | 500 |
| 主要指标 | `--kr-type-metric-lg` | 24 / 30 | 600 |
| 次要指标 | `--kr-type-metric-md` | 18 / 24 | 600 |
| 编号、原文与代码 | `--kr-type-mono` | 12 / 18 | 400 |

## 中文与数据的排布

- 中文正文行高取字号的 1.5–1.7 倍，汉字使用正常字距。长篇阅读区域可将行宽控制在约 `65ch`。只有大型纯数字指标可单独收紧字距至 `-0.25px`。
- 按钮、表头和表单标签按照内容分配空间。窄屏优先换行，密集表格独立横向滚动，重要标签和金额完整显示。
- 金额、日期和计量值使用 `kr-number`。它启用等宽数字，在表格中向右对齐。编号、正则表达式和原始凭证使用等宽字体。
- 日期使用 `YYYY-MM-DD`，精确到秒时使用 `YYYY-MM-DD HH:mm:ss`。保留原币种代码，如 `CNY 268.00` 或 `HKD 1,280.00`。邮箱、交易编号和其他原始标识按原文显示。
- 界面文案写明动作和对象，如「复核记录」「导出账单」「刷新订阅源」。错误信息给出可执行的修正方式，如「请输入 KR- 加三位数字，例如 KR-001」。
