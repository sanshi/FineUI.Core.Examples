// 只改变预览容器的宽度，不重建字段。例如点“窄容器”后，再恢复宽度，已填值和输入节点仍保留。
F.ready(function () {
    document.querySelectorAll('[data-layout-preview]').forEach(function (preview) {
        const ids = preview.dataset.layoutTargets.trim().split(/\s+/);
        const output = preview.querySelector('[data-layout-result]');
        const widthOutput = preview.querySelector('[data-layout-width-result]');
        let requestedWidth = null;
        let scheduled = false;

        function updateWidth() {
            scheduled = false;
            const availableWidth = Math.floor(preview.clientWidth);
            if (availableWidth <= 0) {
                return;
            }
            const results = [];
            ids.forEach(function (id) {
                const component = F.ui[id];
                if (!component) {
                    return;
                }
                const root = document.getElementById(id);
                const body = root.querySelector('.f-panel-body') || root;
                const style = getComputedStyle(body);
                const currentContentWidth = body.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight);
                // 按正文宽度演示断点。例如选择 1180px 时，带左右边框的表单应占 1182px，正文才能放下四列。
                const horizontalChrome = root.getBoundingClientRect().width - currentContentWidth;
                const width = requestedWidth == null ? availableWidth : Math.min(requestedWidth + horizontalChrome, availableWidth);
                component.setWidth(width);
                const contentWidth = body.clientWidth - parseFloat(style.paddingLeft) - parseFloat(style.paddingRight);
                results.push(Math.floor(contentWidth) + 'px');
            });
            widthOutput.textContent = '实际正文宽度：' + results.join(' / ');
        }

        function scheduleWidth() {
            if (!scheduled) {
                scheduled = true;
                requestAnimationFrame(updateWidth);
            }
        }

        preview.querySelectorAll('[data-layout-width]').forEach(function (button) {
            button.addEventListener('click', function () {
                requestedWidth = button.dataset.layoutWidth === 'fit' ? null : Number(button.dataset.layoutWidth);
                updateWidth();
            });
        });
        preview.querySelectorAll('[data-layout-validate]').forEach(function (button) {
            button.addEventListener('click', function () {
                const target = F.ui[button.dataset.layoutValidate];
                const valid = target.isValid()[0];
                output.textContent = valid ? '验证结果：本页字段填写完整。' : '验证结果：请检查标出的字段。';
            });
        });
        preview.querySelectorAll('[data-layout-read]').forEach(function (button) {
            button.addEventListener('click', function () {
                const target = F.ui[button.dataset.layoutRead];
                output.textContent = '读取结果：' + target.getValue();
            });
        });
        window.addEventListener('resize', scheduleWidth);
        const observer = new ResizeObserver(scheduleWidth);
        observer.observe(preview);
        updateWidth();
    });
});

