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

// 例如表单原顺序为 A、B，界面改为 B、A 时按新顺序重建同名字段。
function setExcelExportColumns(data, columnIds) {
    if (columnIds.length === 0) {
        document.getElementById('labExportResult').textContent = '请至少选择一列。';
        return false;
    }

    data.delete('ColumnIds');
    for (const columnId of columnIds) {
        data.append('ColumnIds', columnId);
    }
    return true;
}

let activeExcelDownload;

async function postExcelDownload(url, data, options = {}) {
    if (activeExcelDownload) {
        return;
    }

    const result = document.getElementById('labExportResult');
    const controller = new AbortController();
    const cancel = options.cancelButton;
    activeExcelDownload = controller;
    result.textContent = '正在准备下载。';
    if (cancel) {
        cancel.setDisabled(false);
    }

    try {
        const response = await fetch(url, { method: 'POST', body: data, signal: controller.signal });
        const type = response.headers.get('content-type') || '';
        const expected = options.fileType || 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
        if (!response.ok || !type.toLowerCase().startsWith(expected)) {
            const problem = type.includes('json') ? await response.json() : null;
            throw new Error(problem?.title || '未能下载文件，请检查登录状态后重试。');
        }

        const disposition = response.headers.get('content-disposition') || '';
        const filename = /filename\*=UTF-8''([^;]+)/i.exec(disposition)?.[1];
        const blobUrl = URL.createObjectURL(await response.blob());
        const link = document.createElement('a');
        link.href = blobUrl;
        link.download = filename ? decodeURIComponent(filename) : (options.fileName || '订单.xlsx');
        link.click();
        // 给浏览器留出读取 Blob 的时间，再清理本次下载对象。
        window.setTimeout(() => URL.revokeObjectURL(blobUrl), 1000);
        result.textContent = '文件已生成。';
    } catch (error) {
        result.textContent = error.name === 'AbortError' ? '已取消导出。' : error.message;
    } finally {
        activeExcelDownload = null;
        if (cancel) {
            cancel.setDisabled(true);
        }
    }
}

function cancelExcelDownload() {
    activeExcelDownload?.abort();
}

function navigateExcelExample(name, value) {
    const url = new URL(window.location.href);
    url.searchParams.set(name, value);
    window.location.href = url.href;
}
