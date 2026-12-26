/**
 * GridCard 示例共用的卡片渲染函数。grid.js 提供学生状态以及性别、专业等列渲染函数。
 * 页面通过 cardRenderer 或 CardRendererFunction 选择卡片样式，框架逐行传入 params。
 * 头像卡片的查看详情链接仅演示携带用户编号，示例项目没有提供对应的业务详情页。
 */

/**
 * 使用 cardRenderer: renderCard 显示字段卡片。renderer 返回可直接放入单元格的 HTML，
 * 例如姓名 A&B 会显示为 A&B，专业列的链接也能保留。判断是否在校时要读取原始布尔值。
 */
function renderCard(params) {
    const { rowData, renderer } = params;
    const checkedClass = rowData.values.AtSchool ? ' f-checked' : '';
    const schoolIcon = `<i class="f-icon f-iconfont f-grid-static-checkbox${checkedClass}"></i>`;

    return `<table>
        <tr><td>编号：</td><td>${F.htmlEncode(rowData.id)}</td></tr>
        <tr><td>姓名：</td><td>${renderer('Name')}</td></tr>
        <tr><td>性别：</td><td>${renderer('Gender')}</td></tr>
        <tr><td>入学年份：</td><td>${renderer('EntranceYear')}</td></tr>
        <tr><td>入学日期：</td><td>${renderer('EntranceDate')}</td></tr>
        <tr><td>是否在校：</td><td>${schoolIcon}</td></tr>
        <tr><td>所学专业：</td><td>${renderer('Major')}</td></tr>
    </table>`;
}

/**
 * 使用 cardRenderer: renderCardWithAvatar 显示头像、状态和成绩。
 * 姓名、头像、入学年份和状态来自行属性，专业和分数来自原始列值。这里的专业只显示文字。
 */
function renderCardWithAvatar(params) {
    const { id, attrs, values } = params.rowData;
    const status = getStudentStatus(attrs.Status);
    const avatar = F.htmlEncode(F.resolveUrl(attrs.Avatar));
    const description = `${values.Major} · ${attrs.EntranceYear}级 · ${status.text}`;
    const detailsUrl = F.resolveUrl('/user-details?id=' + F.urlEncode(id));

    // 科目和样式由下方固定的三项指定。成绩可能为 0，应原样显示。
    function scoreHtml(type, title, score) {
        return `<div class="score-item ${type}">
            <span class="score-value">${F.htmlEncode(score)}</span>
            <span class="score-title">${title}</span>
        </div>`;
    }

    return `<div class="user-card">
        <div class="user-profile">
            <div class="avatar">
                <img src="${avatar}">
                <div class="f-badge-ct f-badge-type-${status.type}">
                    <div class="f-badge${status.animation}"></div>
                </div>
            </div>
            <div class="name">${F.htmlEncode(attrs.Name)}</div>
            <div class="desc">${F.htmlEncode(description)}</div>
            <div class="score">
                ${scoreHtml('chinese', '语文', values.ChineseScore)}
                ${scoreHtml('math', '数学', values.MathScore)}
                ${scoreHtml('total', '总分', values.TotalScore)}
            </div>
        </div>
        <div class="user-actions">
            <a class="user-details-link" href="${F.htmlEncode(detailsUrl)}">查看详情</a>
        </div>
    </div>`;
}
