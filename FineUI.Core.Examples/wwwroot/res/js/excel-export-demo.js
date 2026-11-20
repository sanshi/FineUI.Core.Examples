/* global F */

function excelForm() {
    return document.getElementById('frmExcelExport');
}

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

function collectExcelColumns(form, grid) {
    const candidates = form.dataset.columns.split(',').filter(Boolean);
    const selection = F.ui.pnlExportColumns;
    if (!grid || form.dataset.followLayout !== 'true') {
        return candidates;
    }

    let columns = visibleExportColumns(grid, new Set(candidates));
    if (selection) {
        const chosen = new Set(selection.getValue());
        columns = columns.filter(id => chosen.has(id));
    }
    return columns;
}

function appendExcelInputs(data, grid, scenario) {
    if (scenario === 'NativeInputs') {
        grid.getRowEls().each(function () {
            const input = this.querySelector('.excel-quantity');
            const row = grid.getRowData(window.jQuery(this));
            if (input && row) {
                data.append('Inputs[' + row.id + ']', input.value);
            }
        });
    }

    if (scenario === 'EditedRows') {
        grid.saveEdit();
        for (const edit of grid.getModifiedData()) {
            if (Object.hasOwn(edit.values, 'Amount')) {
                data.append('Inputs[' + edit.id + ']', edit.values.Amount);
            }
        }
    }
}

let activeExcelDownload;

async function downloadExcelExample(scope, options = {}) {
    if (activeExcelDownload) {
        return;
    }

    const form = excelForm();
    const grid = F.ui.Grid1;
    const result = document.getElementById('labExportResult');
    const data = new FormData(form);
    const scenario = form.dataset.scenario;
    const fields = {
        scenario,
        scope,
        engine: options.engine || '',
        customer: form.dataset.customer,
        sort: form.dataset.sort,
        pageIndex: form.dataset.page,
        variant: options.variant ?? form.dataset.variant,
        rowId: options.rowId ?? 0
    };
    for (const [key, value] of Object.entries(fields)) {
        data.set(key, value);
    }

    const columns = collectExcelColumns(form, grid);
    if (columns.length === 0 && scenario !== 'ExistingFile') {
        result.textContent = '请至少选择一列。';
        return;
    }
    for (const id of columns) {
        data.append('ColumnIds', id);
    }
    appendExcelInputs(data, grid, scenario);

    const controller = new AbortController();
    const cancel = F.ui.btnCancelExport;
    activeExcelDownload = controller;
    result.textContent = '正在准备下载。';
    if (cancel) {
        cancel.setDisabled(false);
    }

    try {
        const response = await fetch(form.action, { method: 'POST', body: data, signal: controller.signal });
        const type = response.headers.get('content-type') || '';
        const expected = scenario === 'ExistingFile'
            ? 'text/xml'
            : 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
        if (!response.ok || !type.toLowerCase().startsWith(expected)) {
            const problem = type.includes('json') ? await response.json() : null;
            throw new Error(problem?.title || '未能下载文件，请检查登录状态后重试。');
        }

        const disposition = response.headers.get('content-disposition') || '';
        const filename = /filename\*=UTF-8''([^;]+)/i.exec(disposition)?.[1];
        const url = URL.createObjectURL(await response.blob());
        const link = document.createElement('a');
        link.href = url;
        link.download = filename ? decodeURIComponent(filename) : scenario === 'ExistingFile' ? '示例菜单.xml' : '订单.xlsx';
        link.click();
        // 给浏览器留出读取 Blob 的时间，再清理本次下载对象。
        window.setTimeout(() => URL.revokeObjectURL(url), 1000);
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

function renderExcelQuantity(value) {
    const quantity = Number(value);
    return '<input class="excel-quantity" type="number" min="0" max="1000000" aria-label="数量" value="' + quantity + '">';
}

function renderExcelPicture() {
    const url = new URL('../res/images/16/1.png', excelForm().action);
    return '<img src="' + url.href + '" width="16" height="16" alt="分组图片">';
}

function renderExcelApproved(value) {
    return value ? '√' : '×';
}

function renderExcelChinese() {
    return '91';
}

function renderExcelMath() {
    return '89';
}

function renderExcelTotal() {
    return '180';
}

function renderExcelRowLink() {
    return '<a class="excel-row-link" href="#">下载此行</a>';
}

function onExcelRowCommand(event, rowId, rowIndex, columnId, commandName) {
    if (commandName === 'download') {
        downloadExcelExample('row', { rowId });
    }
}

function onExcelRowDoubleClick(event, rowId) {
    if (!event.target.closest('a, button, input, select, textarea')) {
        downloadExcelExample('row', { rowId });
    }
}

function onExportCurrent() {
    downloadExcelExample('current');
}

function onExportAll() {
    downloadExcelExample('all');
}

function onExportMiniExcel() {
    downloadExcelExample('current', { engine: 'miniexcel' });
}

function onExportClosedXml() {
    downloadExcelExample('current', { engine: 'closedxml' });
}

function onCancelExcel() {
    activeExcelDownload?.abort();
}

function onChooseExcelColumns() {
    const choices = F.ui.pnlExportColumns;
    choices.setHidden(choices.isVisible());
}

function onHideExcelColumn() {
    F.ui.Grid1.hideColumn(excelForm().dataset.targetColumn);
}

function onShowExcelColumn() {
    F.ui.Grid1.showColumn(excelForm().dataset.targetColumn);
}

function onExportRowLimit() {
    downloadExcelExample('current', { variant: 'rows' });
}

function onExportByteLimit() {
    downloadExcelExample('current', { variant: 'bytes' });
}

function onExportQuerySequence() {
    downloadExcelExample('current', { variant: 'query' });
}

function onSearchExcelCustomer() {
    navigateExcelExample('customer', F.ui.ddlCustomer.getValue());
}

function onExcelFirstPage() {
    navigateExcelExample('pageIndex', 0);
}

function onExcelSecondPage() {
    navigateExcelExample('pageIndex', 1);
}

function onExcelThirdPage() {
    navigateExcelExample('pageIndex', 2);
}

function onExcelTaxTitle() {
    navigateExcelExample('variant', 'tax');
}

function onExcelEmptyResult() {
    navigateExcelExample('variant', 'empty');
}

function navigateExcelExample(name, value) {
    const url = new URL(window.location.href);
    url.searchParams.set(name, value);
    window.location.href = url.href;
}

document.addEventListener('click', function (event) {
    const link = event.target.closest('.excel-row-link');
    if (!link) {
        return;
    }

    event.preventDefault();
    const row = F.ui.Grid1.getRowData(window.jQuery(link.closest('.f-grid-row')));
    if (row) {
        downloadExcelExample('row', { rowId: row.id });
    }
});
