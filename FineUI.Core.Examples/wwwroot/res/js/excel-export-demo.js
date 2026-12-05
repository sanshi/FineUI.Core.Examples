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

function navigateExcelExample(name, value) {
    const url = new URL(window.location.href);
    url.searchParams.set(name, value);
    window.location.href = url.href;
}
