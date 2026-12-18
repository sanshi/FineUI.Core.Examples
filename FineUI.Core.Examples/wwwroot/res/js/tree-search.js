/**
 * “搜索树节点”和“搜索树节点（即时过滤）”共用此脚本，按节点名称筛选并保留上级目录。
 * 页面加载 FineUI.js 并创建树和工具栏提示文字。默认页在确认搜索或清空时调用，
 * 即时过滤页在输入变化后调用。这里只处理已加载的节点，不向后台请求数据。
 */
const originalNodesByTree = new WeakMap();

/**
 * 在完整树中查找，避免先搜“大学”后再搜“陈庄”时找不到已经隐藏的分支。
 * 清空关键词会恢复搜索前的节点和展开状态。下一次搜索重新记录用户展开或收起的目录。
 * @example
 * // 示例加载完成后，按页面实际的客户端 ID 取得树和提示文字，再依次执行下面的搜索。
 * const tree = F('Tree1');
 * const result = F('txtSearchResult');
 * searchTreeNodes(tree, result, '大学');  // 只显示中国、安徽省、合肥市和中国科学技术大学。
 * searchTreeNodes(tree, result, '陈庄');  // 自动展开驻马店市下的目录，显示陈庄村。
 * searchTreeNodes(tree, result, '');      // 还原搜索前的节点和展开状态。
 */
function searchTreeNodes(tree, result, text) {
    const keyword = text.trim();
    let originalNodes = originalNodesByTree.get(tree);
    if (!keyword) {
        if (originalNodes) {
            tree.loadData(originalNodes);
            originalNodesByTree.delete(tree);
        }
        result.setText('');
        return;
    }

    // 不同树的节点和展开状态彼此独立，每棵树只在第一次搜索时保存完整数据。
    if (!originalNodes) {
        originalNodes = tree.getRootNode().children;
        originalNodesByTree.set(tree, originalNodes);
    }

    const matches = filterTreeNodes(originalNodes, keyword);
    tree.loadData(matches);
    result.setText(matches.length ? '' : '未找到匹配节点');
}

/**
 * 先查子节点，再保留匹配项和它的上级目录。只展开副本，避免搜索陈庄村后原树中的驻马店市也被展开。
 * @example
 * // 初始树中共有三个城市，返回结果按河南省、安徽省分组，不改变页面显示。
 * const cities = filterTreeNodes(F('Tree1').getRootNode().children, '市');
 */
function filterTreeNodes(nodes, keyword) {
    const matches = [];
    for (const node of nodes) {
        const children = filterTreeNodes(node.children || [], keyword);
        if (node.text.includes(keyword) || children.length > 0) {
            matches.push({
                id: node.id,
                text: node.text,
                expanded: children.length > 0,
                children: children
            });
        }
    }
    return matches;
}
