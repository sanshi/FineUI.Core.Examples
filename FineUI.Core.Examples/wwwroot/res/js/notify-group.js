/**
 * 把连续弹出的通知按高度排成一组，关闭其中一条时自动补齐空位。
 * 由消息分类中的通知分组示例按需引入，并配合 notify-group 对应样式。
 * 页面调用 showNotifyGroup(options, newestOnTop)，options 是 F.notify 的配置；true 表示新消息放最上方，否则追加到底部。
 * 本文件维护当前页面自己的通知队列，引入时不自动弹出消息。
 */

// 通知对话框分组
(function () {

    const _notifySpace = 5;
    const _notifies = [];
    const moveQueues = new WeakMap();

    // 播放一条通知队列里的下一段位移。element 是通知的 DOM 节点，queue 是这条通知自己的动画队列。
    // 例如 element 当前的 top 是 40px，queue.pending 的第一项是 { top: 120 }，空闲时就开始移到 120px。
    // 如果 queue.finishCurrent 已有值，说明上一段还在播放，当前调用让后续位移继续等待。
    function startNextMove(element, queue) {
        if (queue.finishCurrent || !queue.pending.length) {
            return;
        }

        const move = queue.pending.shift();
        const start = parseFloat(getComputedStyle(element).top) || 0;
        const target = `${move.top}px`;
        const animation = element.animate(
            [{ top: `${start}px` }, { top: target }],
            { duration: 400, easing: 'ease-in-out', fill: 'forwards' }
        );

        function finish() {
            if (queue.finishCurrent !== finish) {
                return;
            }

            // 例如通知从 40px 移到 120px，插入下一条时先写入 120px，再移除动画并执行回调。
            // 提前结束和自然播放共用收尾，避免浏览器稍后派发 finish 时重复显示新通知。
            animation.onfinish = null;
            element.style.top = target;
            animation.cancel();
            queue.finishCurrent = null;
            try {
                move.complete?.();
            } finally {
                startNextMove(element, queue);
            }
        }

        queue.finishCurrent = finish;
        animation.onfinish = finish;
    }

    // 为指定通知登记一次位移。item 是 F.notify 返回的实例，例如 item.top 为 120，表示这次要移到 120px。
    // complete 可省略，也可传入结束后要做的事，例如最后一条旧通知让出位置后显示新通知。
    function moveNotify(item, complete) {
        const element = item.el[0];
        let queue = moveQueues.get(element);
        if (!queue) {
            queue = { pending: [], finishCurrent: null };
            moveQueues.set(element, queue);
        }

        // 记录本次的目标值。后续重排更新 item.top 时，已排队的位移仍使用原目标。
        queue.pending.push({ top: item.top, complete });
        startNextMove(element, queue);
    }

    /**
     * 通知关闭时移出队列，把后续通知向上移动，消除留下的空位。
     * 由 showNotifyGroup 登记为通知 hide 回调；this 是正在关闭的通知实例。
     */
    function onNotifyHide() {
        finishNotifyMoves();

        var notify = this;
        var notifyHeight = notify.el.outerHeight(true) + _notifySpace;
        var notifyIndex = _notifies.indexOf(notify);
        _notifies.splice(notifyIndex, 1);

        var count = _notifies.length;
        if (count) {
            for (var i = notifyIndex; i < count; i++) {
                var item = _notifies[i];
                item.top -= notifyHeight;
                moveNotify(item);
            }

            // 按照 notify.top 重新排序
            _notifies.sort(function (a, b) {
                return a.top - b.top;
            });
        }
    }

    /**
     * 在顶部插入新通知前，把已有通知按新消息高度整体下移。
     * 内部调用 moveNotifiesDown(newNotify, fn)；所有移动完成后执行 fn，再显示新消息，避免重叠。
     */
    function moveNotifiesDown(newNotify, fn) {
        finishNotifyMoves();

        var count = _notifies.length,
            finished = 0;
        if (!count) {
            fn.apply(window);
            return;
        }

        var notifyHeight = newNotify.el.outerHeight(true) + _notifySpace;
        for (var i = 0; i < count; i++) {
            var item = _notifies[i];
            item.top += notifyHeight;
            moveNotify(item, function () {
                // 动画完成后执行的函数
                finished++;

                if (finished >= count) {
                    fn.apply(window);
                }
            });
        }
    }

    /**
     * 重新排布前立即完成每条通知正在播放的位移，保留同一通知后面等待的位移。
     * 例如第二条还在等第一条让出位置，此时插入第三条，先显示第二条，再计算第三条的位置。
     */
    function finishNotifyMoves() {
        for (const item of _notifies) {
            moveQueues.get(item.el[0])?.finishCurrent?.();
        }
    }

    /**
     * 计算追加到底部的新通知位置，包含已有消息高度和消息间距。
     * 内部调用 calcNotifyTop()；队列为空时返回顶部预留的间距。
     */
    function calcNotifyTop() {
        var top = _notifySpace;
        if (_notifies.length) {
            var lastNotify = _notifies[_notifies.length - 1];
            top += lastNotify.top + lastNotify.el.outerHeight(true);
        }
        return top;
    }

    /**
     * 创建一条分组通知，并根据插入方向维护已有通知的位置。
     * 调用示例：showNotifyGroup({ message: '保存完成' }, true)。
     * 会更新传入 options 的定位、样式和 hide 监听；newestOnTop 为 true 时先等待旧消息下移，再显示新消息。
     */
    window.showNotifyGroup = function (options, newestOnTop) {
        // 创建一个消息对话框实例
        Object.assign(options, {
            cls: 'notify-group-item', // 自定义样式
            constrainInitialSize: false, // 不限制初始大小，因为本示例的消息框可能会超出页面边界
            positionX: 'right',
            listeners: {
                hide: onNotifyHide
            }
        });

        if (newestOnTop) {
            // 最新的显示在最上方，需要先隐藏，等 moveNotifiesDown 之后再显示
            options.hidden = true;
            options.top = _notifySpace;
        } else {
            options.top = calcNotifyTop();
        }

        var notify = F.notify(options);

        if (newestOnTop) {
            moveNotifiesDown(notify, function () {
                notify.show();
            });
            _notifies.splice(0, 0, notify);
        } else {
            _notifies.push(notify);
        }
    }

})();
