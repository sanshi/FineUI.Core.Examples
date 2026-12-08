/*
 * 树表格行拖拽示例共用目录读取和保存反馈。页面的保存按钮把目录结构交给后台，
 * 后台核对原始文件清单、检查当前页面的移动限制，然后通知本页显示保存结果。
 */

/**
 * 给全量加载的目录保留子项集合。例如把唯一文件移走、保存并刷新，空目录仍可接收文件。
 * 此示例一次加载所有记录，因此空数组表示目录确实为空。
 * @example
 * prepareDirectoryRow(row);
 */
function prepareDirectoryRow(row) {
    if (row.values.Type === '文件夹') {
        row.leaf = false;
        row.children = [];
    }
}

/**
 * 按表格当前的父子顺序读取所有记录，折叠目录的后代也一起提交。根节点的父编号统一为 null。
 * @example
 * const rows = readDirectoryOrder(F.ui.Grid1);
 */
function readDirectoryOrder(grid) {
    const rows = [];
    grid.resolveRow(function (row, path, index, siblings, parent) {
        rows.push({ id: String(row.id), parentId: parent ? String(parent.id) : null });
    });
    return rows;
}

/**
 * 显示后台对本次保存的处理结果。校验不通过时仍可刷新读回上一份成功保存的目录。
 * @example
 * completeDirectorySave(true);
 */
function completeDirectorySave(success) {
    document.getElementById('rowSortResult').textContent = success
        ? '目录已保存。'
        : '保存失败，请刷新目录后重试。';
}
