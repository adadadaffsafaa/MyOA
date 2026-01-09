(function (global) {

    var layerRef = (window.parent && window.parent.layer)
        ? window.parent.layer
        : layer;

    var rootWindow = window.parent || window;

    function isImage(name) {
        return /\.(jpg|jpeg|png|gif|bmp|webp)$/i.test(name || '');
    }

    function preview(url, fileName) {
        if (!isImage(fileName)) {
            window.open(url, '_blank');
            return;
        }

        layerRef.load(1, { shade: [0.1, '#fff'] });

        fetch(url)
            .then(r => r.blob())
            .then(b => openViewer(URL.createObjectURL(b), fileName))
            .finally(() => layerRef.closeAll('loading'));
    }

    function openViewer(blobUrl, fileName) {

        parent.layer.open({
            type: 1,
            title: '查看图片 - ' + (fileName || ''),
            shadeClose: true,
            shade: 0.3,
            maxmin: true,
            area: ['90%', '90%'],
            content: `
<div id="fp-container" style="
    position:relative;
    width:100%;
    height:100%;
    background:#000;
    overflow:hidden;
    cursor:grab;
    user-select:none;
">
    <div style="position:absolute;left:50%;top:50%;transform:translate(-50%,-50%);">
        <div id="fp-transform" style="transform-origin:center center;transition:transform .2s ease;">
            <img id="fp-img" src="${blobUrl}" draggable="false" style="display:block;max-width:none;" />
        </div>
    </div>

    <div id="fp-zoom" style="
        position:absolute;top:10px;left:10px;
        color:#fff;background:rgba(0,0,0,.6);
        padding:4px 8px;border-radius:4px;font-size:12px;
    ">100%</div>

    <div style="
        position:absolute;bottom:10px;left:50%;
        transform:translateX(-50%);
        background:rgba(0,0,0,.6);
        padding:6px 10px;border-radius:6px;
        display:flex;gap:8px;
    ">
        <button id="fp-rotate-left">左旋</button>
        <button id="fp-reset">重置</button>
        <button id="fp-rotate-right">右旋</button>
        <span style="color:#fff;font-size:12px;">滚轮 / 双击放大、还原/按住鼠标左键拖拽</span>
    </div>
</div>
            `,
            end: () => URL.revokeObjectURL(blobUrl),
            success: function (layero) {

                var container = layero.find('#fp-container')[0];
                var transformEl = layero.find('#fp-transform')[0];
                var imgEl = layero.find('#fp-img')[0];
                var zoomEl = layero.find('#fp-zoom')[0];

                imgEl.onmousedown = imgEl.ondragstart = e => e.preventDefault();

                var state = {
                    x: 0,
                    y: 0,
                    scale: 1,
                    rotate: 0,
                    dragging: false,
                    sx: 0,
                    sy: 0
                };

                function apply() {
                    transformEl.style.transform =
                        `translate(${state.x}px,${state.y}px)
                         rotate(${state.rotate}deg)
                         scale(${state.scale})`;
                    zoomEl.innerText = Math.round(state.scale * 100) + '%';
                }

                /* ===== 计算 Fit-to-Container 初始缩放 ===== */
                function fitToContainer() {
                    var containerRect = container.getBoundingClientRect();
                    var cw = containerRect.width;
                    var ch = containerRect.height;

                    // 如果图片还没加载完成，等它加载
                    if (!imgEl.naturalWidth || !imgEl.naturalHeight) {
                        imgEl.onload = fitToContainer;
                        return;
                    }

                    var iw = imgEl.naturalWidth;
                    var ih = imgEl.naturalHeight;

                    var scale = Math.min(cw / iw, ch / ih, 1); // 避免放大小图
                    state.scale = scale;
                    state.x = 0;
                    state.y = 0;
                    apply();
                }

                fitToContainer();

                /* ===== 拖拽（无限制，无回弹） ===== */
                container.addEventListener('mousedown', e => {
                    e.preventDefault();
                    state.dragging = true;
                    state.sx = e.clientX - state.x;
                    state.sy = e.clientY - state.y;
                    transformEl.style.transition = 'none';
                    container.style.cursor = 'grabbing';
                });

                rootWindow.addEventListener('mousemove', e => {
                    if (!state.dragging) return;
                    state.x = e.clientX - state.sx;
                    state.y = e.clientY - state.sy;
                    apply();
                });

                rootWindow.addEventListener('mouseup', () => {
                    if (!state.dragging) return;
                    state.dragging = false;
                    transformEl.style.transition = 'transform .2s ease';
                    container.style.cursor = 'grab';
                });

                /* ===== 滚轮缩放 ===== */
                container.addEventListener('wheel', e => {
                    e.preventDefault();

                    var rect = container.getBoundingClientRect();
                    var mx = e.clientX - rect.left;
                    var my = e.clientY - rect.top;
                    var cx = rect.width / 2;
                    var cy = rect.height / 2;

                    var old = state.scale;
                    var next = old + (e.deltaY > 0 ? -0.1 : 0.1);
                    next = Math.min(5, Math.max(0.1, next));
                    if (next === old) return;

                    var dx = mx - cx - state.x;
                    var dy = my - cy - state.y;
                    var ratio = next / old;

                    state.x -= dx * (ratio - 1);
                    state.y -= dy * (ratio - 1);
                    state.scale = next;

                    transformEl.style.transition = 'none';
                    apply();
                }, { passive: false });

                /* ===== 双击放大 / 还原 ===== */
                container.addEventListener('dblclick', e => {
                    var rect = container.getBoundingClientRect();
                    var mx = e.clientX - rect.left;
                    var my = e.clientY - rect.top;
                    var cx = rect.width / 2;
                    var cy = rect.height / 2;

                    var target = state.scale > 1 ? fitScale() : state.scale * 2; // 双击放大时保持基于fitScale
                    var ratio = target / state.scale;

                    var dx = mx - cx - state.x;
                    var dy = my - cy - state.y;

                    state.x -= dx * (ratio - 1);
                    state.y -= dy * (ratio - 1);
                    state.scale = target;

                    transformEl.style.transition = 'transform .25s ease';
                    apply();
                });

                // 获取 Fit-to-Container 的缩放
                function fitScale() {
                    var containerRect = container.getBoundingClientRect();
                    var cw = containerRect.width;
                    var ch = containerRect.height;
                    var iw = imgEl.naturalWidth;
                    var ih = imgEl.naturalHeight;
                    return Math.min(cw / iw, ch / ih, 1);
                }

                /* ===== 旋转 / 重置 ===== */
                layero.find('#fp-rotate-left').on('click', () => {
                    state.rotate -= 90; apply();
                });
                layero.find('#fp-rotate-right').on('click', () => {
                    state.rotate += 90; apply();
                });
                layero.find('#fp-reset').on('click', () => {
                    state.x = 0; state.y = 0;
                    state.scale = fitScale();
                    state.rotate = 0;
                    apply();
                });

                apply();
            }
        });
    }

    global.FilePreviewer = { preview };

})(window);
