/**
 * 仪表盘和响应式表格示例共用的卡片排版，在窄屏卡片模式中显示头像、在校状态、专业、评分与简介。
 * 由 dashboard、block/grid_responsive 等页面引入，须先加载 grid.js，并配合 responsive-card.css。
 * 把 renderResponsiveCard 配置为 CardRendererFunction 或 cardRenderer；何时切换卡片模式由页面的响应式配置决定，本文件只负责内容。
 */

/**
 * 把一行学生数据组合为适合窄屏阅读的卡片，并复用表格的头像、状态、评分及专业渲染函数。
 * 作为 cardRenderer 使用；params.rowData.attrs 提供个人资料和简介，values 提供 AtSchool、Major、Rate1。
 */
function renderResponsiveCard(params) {
    const { attrs, values } = params.rowData;
    const school = values.AtSchool ? '<span>在校</span>' : '<span class="is-leave">离校</span>';
    const description = `${renderGender(attrs.Gender)} · ${school} · 入学年份：${F.htmlEncode(attrs.EntranceYear)}`;

    // 专业和评分已经是 HTML，简介是原始文字，要先编码再和链接、图标一起放入卡片。
    function fieldRow(label, valueHtml) {
        return `<div class="responsive-card-row">
            <span class="responsive-card-label">${label}</span>
            <span class="responsive-card-value">${valueHtml}</span>
        </div>`;
    }

    return `<div class="responsive-card">
        <div class="responsive-card-top">
            ${studentProfileHtml(attrs, description)}
            ${renderStatus(attrs.Status)}
        </div>
        <div class="responsive-card-fields">
            ${fieldRow('所学专业：', renderMajor(values.Major))}
            ${fieldRow('评分：', renderRate1(values.Rate1))}
            ${fieldRow('简介：', F.htmlEncode(attrs.Desc))}
        </div>
    </div>`;
}
