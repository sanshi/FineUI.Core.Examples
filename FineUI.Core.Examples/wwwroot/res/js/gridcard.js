/**
 * 表格卡片模式示例的共用渲染函数，把同一行记录显示为字段卡片，或带头像、状态和成绩的资料卡片。
 * 由 GridCard 下的示例按需引入，并配合页面中的卡片样式。
 * 通过 CardRendererFunction="renderCard"、CardRendererFunction="renderCardWithAvatar" 或对应的 cardRenderer 配置使用，框架逐行传入 params。
 * 头像卡片的查看详情链接仅演示携带用户编号，示例项目没有提供对应的业务详情页。
 */

/**
 * 为卡片示例的性别列把数值 1 显示为男，其余显示为女。
 * 配置为该列的渲染函数，renderCard 可通过 params.renderer 取得这个显示结果。
 */
function renderGender(value) {
    return value == 1 ? '男' : '女';
}

/**
 * 按表格现有列定义生成编号、姓名、日期等字段卡片，复用各列已配置的格式化结果。
 * 作为 cardRenderer 或 CardRendererFunction 使用；params.rowData 是当前行，params.renderer(columnId) 取得对应列显示内容。
 * 参数参考：https://fineui.com/js/api/global.html##F_Grid_cardRenderer
 */
function renderCard(params) {
    const table = document.createElement('table');
    const fields = [
        ['编号：', params.rowData.id],
        ['姓名：', params.renderer('Name')],
        ['性别：', params.renderer('Gender')],
        ['入学年份：', params.renderer('EntranceYear')],
        ['入学日期：', params.renderer('EntranceDate')]
    ];
    for (const [label, value] of fields) {
        const row = table.insertRow();
        row.insertCell().textContent = label;
        row.insertCell().textContent = value;
    }
    const school = table.insertRow();
    school.insertCell().textContent = '是否在校：';
    const icon = document.createElement('i');
    icon.className = 'f-icon f-iconfont f-grid-static-checkbox';
    icon.classList.toggle('f-checked', Boolean(params.rowData.values.AtSchool));
    school.insertCell().append(icon);

    // 专业列的渲染器返回含链接的单元格内容，卡片也要保留这个链接。
    const major = table.insertRow();
    major.insertCell().textContent = '所学专业：';
    major.insertCell().innerHTML = params.renderer('Major') ?? '';
    return table;
}


/**
 * 生成包含头像、状态徽章、语文、数学和总分的学生资料卡片。
 * 作为卡片渲染函数；行 attrs 提供 Avatar、Name、Status、EntranceYear，values 提供 Major、ChineseScore、MathScore、TotalScore。
 */
function renderCardWithAvatar(params) {
    var rowId = params.rowData.id;

    var rowAttrs = params.rowData.attrs;
    var rowValues = params.rowData.values;

    // 根据状态值获取徽章类型和文本
    var badgeType, badgeText;
    switch (rowAttrs['Status']) {
        case 1:
            badgeType = 'success';
            badgeText = '优秀';
            break;
        case 2:
            badgeType = 'processing';
            badgeText = '良好';
            break;
        case 3:
            badgeType = 'warning';
            badgeText = '补考';
            break;
        case 4:
            badgeType = 'error';
            badgeText = '重修';
            break;
    }

    // 添加动画效果
    var badgeEl = document.createElement('div');
    badgeEl.className = 'f-badge';
    if (badgeType === 'success') {
        badgeEl.classList.add('f-badge-animation-processing');
    } else if (badgeType === 'error') {
        badgeEl.classList.add('f-badge-animation-fade');
    }

    // 创建头像元素
    var avatarEl = document.createElement('div');
    avatarEl.className = 'avatar';
    const image = document.createElement('img');
    image.src = F.resolveUrl(rowAttrs['Avatar']);
    avatarEl.append(image);
    const container = document.createElement('div');
    container.className = 'f-badge-ct f-badge-type-' + badgeType;
    container.append(badgeEl);
    avatarEl.append(container);


    /**
     * 为当前卡片生成一个带科目样式的成绩块。
     * 仅在头像卡片内部调用，例如 createScoreEl(rowValues.ChineseScore, 'chinese')；scoreType 同时决定样式与标题。
     */
    function createScoreEl(scoreValue, scoreType) {
        var scoreTitle = '';
        if (scoreType === 'chinese') {
            scoreTitle = '语文';
        } else if (scoreType === 'math') {
            scoreTitle = '数学';
        } else {
            scoreTitle = '总分';
        }

        const container = document.createElement('div');
        container.className = 'score-item';
        container.classList.add(scoreType.toLowerCase());
        const label = document.createElement('span');
        label.className = 'score-value';
        label.textContent = scoreValue;
        container.append(label);
        const scoreCaption = document.createElement('span');
        scoreCaption.className = 'score-title';
        scoreCaption.textContent = scoreTitle;
        container.append(scoreCaption);
        return container;
    }

    // 创建用户卡片元素
    var userProfileEl = document.createElement('div');
    userProfileEl.className = 'user-profile';
    userProfileEl.append(avatarEl);
    const name = document.createElement('div');
    name.className = 'name';
    name.textContent = rowAttrs['Name'];
    userProfileEl.append(name);
    const description = document.createElement('div');
    description.className = 'desc';
    description.textContent = rowValues['Major'] + ' · ' + rowAttrs['EntranceYear'] + '级' + ' · ' + badgeText;
    userProfileEl.append(description);
    const scores = document.createElement('div');
    scores.className = 'score';
    scores.append(createScoreEl(rowValues['ChineseScore'], 'chinese'));
    scores.append(createScoreEl(rowValues['MathScore'], 'math'));
    scores.append(createScoreEl(rowValues['TotalScore'], 'total'));
    userProfileEl.append(scores);

    // 示例只展示携带用户编号的详情链接，不提供对应页面。
    var detailsUrl = F.resolveUrl('/user-details?id=' + encodeURIComponent(rowId));
    var detailsLinkEl = document.createElement('a');
    detailsLinkEl.className = 'user-details-link';
    detailsLinkEl.href = detailsUrl;
    detailsLinkEl.textContent = '查看详情';
    var userActionsEl = document.createElement('div');
    userActionsEl.className = 'user-actions';
    userActionsEl.append(detailsLinkEl);

    const card = document.createElement('div');
    card.className = 'user-card';
    card.append(userProfileEl);
    card.append(userActionsEl);
    return card;
}
