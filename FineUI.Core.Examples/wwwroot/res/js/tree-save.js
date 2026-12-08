/*
 * 供树拖动和标题编辑的保存页共用。
 * 它把后台记录还原为 Tree 节点，将本次修改交给页面提供的发送函数，收到版本号后才清除修改标记。
 */
const treeSaveActions = new WeakMap();

/**
 * 调用本按钮的保存逻辑。按钮通过 ClickHandler 或创建配置绑定此函数，当前修改由 prepareTreeSave 读取。
 */
function onSaveTreeClick(event) {
    treeSaveActions.get(this)?.();
}

/**
 * 还原初始树并准备保存操作。send 收到差异、版本和完成回调，后台成功后传入新版本，失败时传入 null。
 * @example
 * // state 是页面读到的目录和版本，saveToServer 是本页提供的保存函数，返回新版本号。
 * // 页面为 button 声明 ClickHandler="onSaveTreeClick"，点击后调用发送函数。
 * prepareTreeSave(tree, button, label, state, (changes, version, complete) => {
 *     saveToServer(changes, version).then(complete, () => complete(null));
 * });
 */
function prepareTreeSave(tree, button, label, state, send) {
    let version = state.version;
    let saving = false;

    // 根据目录的有序子项和标题重建节点，显式空目录仍能接收拖入的节点。
    function createNode(id) {
        const item = { id: id, text: state.titles[id] };
        if (tree.nodeMoving && id === 'china') {
            item.movable = false;
        }
        if (Object.hasOwn(state.orders, id)) {
            item.expanded = true;
            item.leaf = false;
            item.children = state.orders[id].map(createNode);
        }
        return item;
    }
    tree.setRootNode({ children: [createNode('china')] });


    // 保存成功才接受草稿，失败保留角标并恢复按钮，让用户可以重试。
    function complete(savedVersion) {
        saving = false;
        tree.setDisabled(false);
        button.setDisabled(false);
        if (!Number.isInteger(savedVersion) || savedVersion < 0) {
            label.setText('保存失败，请重试；若其他页面已保存，请刷新后核对。');
            return;
        }
        version = savedVersion;
        tree.commitChanges();
        label.setText('已保存修改');
    }

    treeSaveActions.set(button, function saveTreeChanges() {
        if (saving || !tree.finishNodeEdit()) {
            return;
        }
        const changes = tree.getModifiedData();
        if (!changes.renamed.length && !changes.childOrders.length) {
            label.setText('没有待保存的修改');
            return;
        }
        saving = true;
        button.setDisabled(true);
        // 页面内的第二次修改需等本次请求结束，避免成功回调误接受另一份尚未送出的草稿。
        tree.setDisabled(true);
        label.setText('正在保存修改…');
        try {
            send(changes, version, complete);
        } catch {
            complete(null);
        }
    });
    return complete;
}

/**
 * 只允许移动收藏根目录下的节点。把漯河市放进安徽收藏可以通过，放到“常用地点”根节点上方会被拒绝。
 */
function onBeforeSavedNodeMove(event, id, targetId, position, oldParentId, newParentId) {
    return id !== 'china' && newParentId !== null;
}
