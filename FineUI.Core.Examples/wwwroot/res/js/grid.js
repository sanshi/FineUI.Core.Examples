/**
 * 表格示例共用的显示与选择函数，包括学生信息渲染、行扩展、选择结果通知。
 * 由各表格示例按需引入 res/js/grid.js，加载时同时登记本文件使用的中英文资源键。
 * 列通过 RendererFunction 或 renderer 引用对应函数，选择按钮通过点击回调调用 notifySelectedRows(gridId)。
 * 渲染函数要求页面提供相应的数据字段；表格 ID 作为参数传入，Pro 使用服务器输出的 ClientID。
 */

// 多语言支持
window._R = F.getResource;

// 编辑窗体关闭时，回调先回到打开窗体的表格页，再由首页关闭该页签。
function closeOwnerTab() {
    if (typeof parent.removeActiveTab === 'function') {
        parent.removeActiveTab();
    }
}

// 初始化多语言资源
F.setResources({
    "Male": "男",
    "Female": "女",
    "NamePrefix": "姓名：",
    "IntroPrefix": "简介：",
    "NoSelectionMessage": "没有选中项！",
    "GridRowId": "行标识",
    "GridRowText": "行文本",
    "GridGender": "性别",
    "GridMajor": "专业"
});

/**
 * 资料列和头像卡片共用同一组状态。样式名来自固定选项，避免把行数据直接拼进 class。
 * 例如状态 3 显示“补考”，只有优秀和重修需要动画。
 */
function getStudentStatus(value) {
    switch (parseInt(value, 10)) {
        case 1:
            return { type: 'success', text: '优秀', animation: ' f-badge-animation-processing' };
        case 2:
            return { type: 'processing', text: '良好', animation: '' };
        case 3:
            return { type: 'warning', text: '补考', animation: '' };
        case 4:
            return { type: 'error', text: '重修', animation: ' f-badge-animation-fade' };
        default:
            return { type: 'default', text: '', animation: '' };
    }
}

/**
 * 状态列使用 renderer: renderStatus，传入 1 时显示带动画的“优秀”徽章。
 */
function renderStatus(value) {
    const status = getStudentStatus(value);
    return `<div class="f-badge-tag f-badge-type-${status.type}">
        <div class="f-badge${status.animation}"></div>
        <span>${status.text}</span>
    </div>`;
}

/**
 * 资料列和响应式卡片共用头像及姓名，卡片还可以在简介中标出离校状态。
 * descriptionHtml 由调用方生成，里面的业务文字须先编码。
 */
function studentProfileHtml(attrs, descriptionHtml) {
    const avatar = F.htmlEncode(F.resolveUrl(attrs.Avatar));
    return `<div class="user-profile">
        <div class="avatar"><img src="${avatar}"></div>
        <div class="name-desc">
            <div class="name">${F.htmlEncode(attrs.Name)}</div>
            <div class="desc">${descriptionHtml}</div>
        </div>
    </div>`;
}

/**
 * 资料列使用 renderer: renderUserProfile，从行属性读取头像、姓名、性别和入学年份。
 */
function renderUserProfile(value, params) {
    const attrs = params.rowData.attrs;
    const description = `${renderGender(attrs.Gender)} · 入学年份：${F.htmlEncode(attrs.EntranceYear)}`;
    return studentProfileHtml(attrs, description);
}

/**
 * 评分列使用 renderer: renderRate1，按当前分数显示只读的点赞图标。
 */
function renderRate1(value) {
    return F.rateHtml(value, {
        readonly: true,
        iconFont: 'f-iconfont-thumbs-up'
    });
}

// 选中行通知用 textContent 写入原文，表格列则需要把相同的多语言文字编码后再插入 HTML。
function getGenderText(value) {
    return (value == 1 || value === '男') ? _R('Male') : _R('Female');
}

/**
 * 性别列使用 renderer: renderGender，数值 1 或“男”按当前语言显示为男性，其余显示为女性。
 */
function renderGender(value) {
    return F.htmlEncode(getGenderText(value));
}

/**
 * 专业列使用 renderer: renderMajor，空专业不显示链接。
 * 例如 A&B 作为查询参数要写成 A%26B，作为链接文字和普通提示属性则写成 A&amp;B。
 */
function renderMajor(value) {
    if (value == null || value === '') {
        return '';
    }

    const url = 'http://gsa.ustc.edu.cn/search?q=' + F.urlEncode(value);
    const text = F.htmlEncode(value);
    return `<a href="${F.htmlEncode(url)}" target="_blank" data-qtip="${text}">${text}</a>`;
}

/**
 * 分组列使用 renderer: renderGroup，值 1 显示 1.png，空值不显示图片。
 */
function renderGroup(value) {
    if (value == null || value === '') {
        return '';
    }

    const url = F.resolveUrl('/res/images/16/' + F.urlEncode(value) + '.png');
    return `<img class="f-grid-imagefield" alt="Group" src="${F.htmlEncode(url)}">`;
}

/**
 * 行展开列使用 renderer: renderExpander。姓名和简介都按文字展示，保留简介中的标签原文。
 */
function renderExpander(value, params) {
    const name = F.htmlEncode(params.rowData.values.Name);
    return `<div class="expander">
        <p><strong>${F.htmlEncode(_R('NamePrefix'))}</strong>${name}</p>
        <p><strong>${F.htmlEncode(_R('IntroPrefix'))}</strong>${F.htmlEncode(value)}</p>
    </div>`;
}

/**
 * 操作列使用 renderer: renderDeleteAction。页面的点击处理器负责取消默认跳转、确认和删除。
 */
function renderDeleteAction() {
    const icon = F.htmlEncode(F.resolveUrl('/res/icon/delete.png'));
    return `<a class="action-btn delete" href="#"><img class="f-grid-cell-icon" src="${icon}" alt="Delete"></a>`;
}


/**
 * 在顶层页面上方显示选择结果等长消息，不额外占用图标空间。
 * 由本文件的选择结果函数调用，也可调用 showNotify(content)；要显示已生成的表格 HTML 时传入 F.rawHtml(html)。
 */
function showNotify(content) {
    // 长消息需要更多正文空间，这里不使用类别配色和内置图标。
    F.notify({
        message: content,
        target: '_top',
        header: false,
        messageKind: 'none',
        positionX: 'center',
        positionY: 'top'
    });
}

/**
 * 为客户端 ID 恰好是 Grid1 的单表格页面显示当前选择。
 * 按钮可声明 ClickHandler="onNotifySelectedRowsClick"；其他 ID 请在页面回调中调用 notifySelectedRows(actualClientId)。
 * Pro 的嵌套控件应使用服务器输出的 ClientID，不拼接面板或表单前缀。
 */
function onNotifySelectedRowsClick(event) {
    notifySelectedRows('Grid1');
}

/**
 * 读取表格当前选中行，用通知表格显示主键、文字及已存在的性别、专业列；未选择时给出提示。
 * 调用 notifySelectedRows(gridId, additionalColumns)；gridId 为实际客户端 ID，additionalColumns 可省略。
 * 附加列示例：[{ columnId: 'AtSchool', text: '是否在校' }]；读取当前行数据，不向后台提交或保存。
 */
function notifySelectedRows(gridId, additionalColumns) {
    var grid = F(gridId);
    additionalColumns = additionalColumns || [];

    if (!grid.hasSelection()) {
        F.alert(_R('NoSelectionMessage'));
        return;
    }

    var genderColumn = grid.getColumn('Gender') || grid.getColumn('gender');
    var majorColumn = grid.getColumn('Major') || grid.getColumn('major');

    const table = document.createElement('table');
    table.className = 'result';
    const header = table.createTHead().insertRow();
    function appendHeading(text) {
        const cell = document.createElement('th');
        cell.textContent = text;
        header.append(cell);
    }
    if (grid.idField) {
        appendHeading(_R('GridRowId'));
    }
    if (grid.textField) {
        appendHeading(_R('GridRowText'));
    }
    if (genderColumn) {
        appendHeading(_R('GridGender'));
    }
    if (majorColumn) {
        appendHeading(_R('GridMajor'));
    }
    additionalColumns.forEach(function (column) {
        appendHeading(column.text);
    });

    const body = table.createTBody();
    (grid.getSelectedRows(true) || []).forEach(function (row, index) {
        const tr = body.insertRow();
        if (grid.idField) {
            tr.insertCell().textContent = row.id;
        }
        if (grid.textField) {
            tr.insertCell().textContent = row.text;
        }
        if (genderColumn) {
            // 单元格值键 = 列 columnId（Java 数据注解版为小写字段名，Core/Pro 版为 PascalCase 字段名）
            var genderValue = row.values[genderColumn.columnId] !== undefined ? row.values[genderColumn.columnId] : row.values['Gender'];
            // 专属示例仍可能保存旧模板的 HTML；普通渲染列保存 0/1，直接转换成男/女。
            if (typeof genderValue === 'string' && /^\s*</.test(genderValue)) {
                genderValue = new DOMParser().parseFromString(genderValue, 'text/html').body.textContent;
            } else {
                genderValue = getGenderText(genderValue);
            }
            tr.insertCell().textContent = genderValue;
        }
        if (majorColumn) {
            var majorValue = row.values[majorColumn.columnId] !== undefined ? row.values[majorColumn.columnId] : row.values['Major'];
            // 仅解析旧列生成的 HTML，专业名称本身不能当作 jQuery 选择器。
            if (typeof majorValue === 'string' && /^\s*</.test(majorValue)) {
                majorValue = new DOMParser().parseFromString(majorValue, 'text/html').body.textContent;
            }
            tr.insertCell().textContent = majorValue;
        }
        // 复选框示例可以附加自己的列；读取当前数据，勾选与取消后的结果都及时显示。
        additionalColumns.forEach(function (column) {
            var value = row.values[column.columnId];
            tr.insertCell().textContent = value == null ? '' : String(value);
        });
    });

    showNotify(F.rawHtml(table.outerHTML));
}
