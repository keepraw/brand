# Keepraw 共用组件

加载 `theme.css` 和 `components.css`，在 `kr-ui` 容器中给原生元素添加下列类。样式以 HTML 属性表达状态，提交、数据读取、分页和焦点恢复由使用组件的页面处理。画廊里的表单、表格和弹窗给出了可操作的示例。[组件画廊](gallery.html)

| 组件 | 标记与使用约定 |
| --- | --- |
| 按钮 | `<button class="kr-button">` 默认是次要按钮。`data-variant="primary"`、`tertiary`、`danger` 对应主要、文字和危险操作。默认高 36px，`data-size="compact"` 的按钮高 28px，`data-size="icon"` 为 32px 方形并需要可访问名称。用 `kr-actions` 排列可换行的按钮组。 |
| 输入框 | `kr-field` 组合 `kr-label`、`kr-input` 和说明。通过 `for` 与 `id` 或包裹式 `label` 关联输入。默认高 36px，值为日期或数值时使用等宽数字。 |
| 下拉选择 | 在原生 `select` 上加 `kr-select`。表格工具栏可加 `data-size="compact"`。给最长的中文选项留出文字及箭头的空间。 |
| 导航 | `nav.kr-nav` 用于顶部导航，`data-layout="rail"` 在桌面显示为 240px 侧栏。为当前页面的链接设置 `aria-current="page"`，页内锚点用 `location`。窄屏可换行，产品需要抽屉时自行控制开合与焦点。 |
| 表格 | 用 `kr-table-wrap` 包裹 `table.kr-table`。表头用 `scope="col"`，金额及日期列加 `kr-number`。默认表头约 40px、数据行约 44px，紧凑表格可加 `data-density="compact"`。可选行用带名称的复选框或单选框，网格角色的选择状态可用 `aria-selected`。排序列在表头标明 `aria-sort`。 |
| 分页 | `nav.kr-pagination` 放在表格下方。左侧给出当前记录范围和总数，右侧使用紧凑按钮。首尾页禁用相应按钮，直接页码使用 `aria-current="page"`。 |
| 状态标签 | `kr-badge` 与 `data-tone="success"`、`warning`、`error`、`info` 或 `pending` 配合使用。显示「待复核」等具体文字。需要播报变化的位置使用 `role="status"`。 |
| 提示条 | `kr-alert` 接受同一组 `data-tone`。说明事件和可执行的动作，必要时提供有名称的链接。新出现且需要立即处理的消息可用 `role="alert"`。 |
| 确认框 | `dialog.kr-dialog` 最大宽度 480px，使用 `showModal()` 打开。以 `aria-labelledby` 关联标题，写明对记录的影响。使用原生取消和确认按钮，危险操作使用 `data-variant="danger"`。 |
| 详情面板 | `aside.kr-detail` 可与表格并排，窄屏时移至表格下方。给面板一个实体名称或编号，选中对象变化时同步更新内容和操作。 |
| 原始凭证 | `pre.kr-evidence` 显示只读 CSV、日志或 HTML 原文。静态 HTML 转义内容，动态数据用 `textContent` 或 React 文本子节点写入。 |
| 空状态 | `kr-empty` 包含一句具体原因和一个恢复操作，例如「没有符合筛选条件的记录」和「清除筛选」。 |
| 加载状态 | `kr-loading` 搭配可读文字和 `role="status"`。按钮执行中同时设置 `disabled` 和 `aria-busy="true"`。减少动态效果时，加载文字和静态图形仍可辨认。 |
| 表单校验 | 在控件上设置 `aria-invalid="true"`，以 `aria-describedby` 关联其下方的 `.kr-validation` 文字。提交失败时将焦点移到首个无效控件，修正后移除错误状态。 |

## 表格与键盘

宽表滚动容器使用可辨认的名称和 `tabindex="0"`，键盘可以进入容器横向滚动。行内控件仍然使用原生输入或按钮。当前行同时有选中控件和中性背景，数值列的标题与内容都向右对齐。

```html
<div class="kr-table-wrap" role="region" aria-label="交易明细" tabindex="0">
  <table class="kr-table" aria-label="交易明细">
    <thead><tr><th scope="col">原始记录</th><th scope="col" class="kr-number">原币金额</th></tr></thead>
    <tbody><tr><td>账单 KR-001</td><td class="kr-number">CNY 268.00</td></tr></tbody>
  </table>
</div>
```

## 反馈与确认

为按钮写动宾短语，例如「应用筛选」「标记排除」。详情面板先给出当前对象，确认框再说明操作后原始凭证的去向。取消、按 Escape 或确认后，将焦点放回触发按钮或下一个可操作的对象。画廊中的「标记排除」可以用于核对这些状态。[表格与详情示例](gallery.html#records)
