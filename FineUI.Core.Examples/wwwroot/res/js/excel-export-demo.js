function visibleExportColumns(grid, candidates) {
    const visible = [];
    function visit(columns) {
        for (const column of columns) {
            if (column.hidden) {
                continue;
            }
            if (column.columns?.length) {
                visit(column.columns);
            } else if (candidates.has(column.columnId)) {
                visible.push(column.columnId);
            }
        }
    }

    visit(grid.columns);
    return visible;
}

function excelColumnIds(form) {
    return new Set(Array.from(form.querySelectorAll('input[name="ColumnIds"]'), field => field.value));
}

function setExcelExportColumns(form, columnIds) {
    const result = document.getElementById('labExportResult');
    if (columnIds.length === 0) {
        result.textContent = '请至少选择一列。';
        return false;
    }

    // 按文件中的顺序移动字段。隐藏的列保留在表单中，例如恢复姓名列后可再次导出。
    const fields = new Map();
    for (const field of form.querySelectorAll('input[name="ColumnIds"]')) {
        fields.set(field.value, field);
        field.disabled = true;
    }
    for (const columnId of columnIds) {
        const field = fields.get(columnId);
        field.disabled = false;
        form.append(field);
    }

    result.textContent = '';
    return true;
}

function appendExcelHiddenField(container, name, value) {
    const field = document.createElement('input');
    field.type = 'hidden';
    field.name = name;
    field.value = value;
    container.append(field);
}

function navigateExcelExample(name, value) {
    const url = new URL(window.location.href);
    url.searchParams.set(name, value);
    window.location.href = url.href;
}

function excelDownloadProblem(frame) {
    const response = frame.contentDocument;
    if (!response || response.URL === 'about:blank') {
        return null;
    }

    // 附件交给浏览器下载。只有错误响应会在同源 iframe 中形成可读取的文档。
    const text = (response.querySelector('pre') || response.body)?.textContent;
    const fallback = '未能下载文件，请检查登录状态后重试。';
    try {
        return JSON.parse(text).title || fallback;
    } catch {
        return fallback;
    }
}

function takeExcelDownloadReady(cookieName) {
    if (!cookieName || !document.cookie.split(/;\s*/).includes(cookieName + '=1')) {
        return false;
    }

    document.cookie = cookieName + '=; Max-Age=0; Path=/; SameSite=Lax';
    return true;
}

function watchExcelDownload(cookieName, onReady) {
    // 附件响应不会加载 iframe 文档。服务器生成文件后用短期 Cookie 通知本页恢复按钮。
    return window.setInterval(function () {
        if (takeExcelDownloadReady(cookieName)) {
            onReady();
        }
    }, 200);
}
