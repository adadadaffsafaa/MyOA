/**
 * FilePreviewer.js
 * 统一文件 / 图片 Blob 预览组件
 */
(function (global) {

    var layerRef = (window.parent && window.parent.layer)
        ? window.parent.layer
        : layer;

    function isImage(fileName) {
        return /\.(jpg|jpeg|png|gif|bmp|webp)$/i.test(fileName || '');
    }

    function preview(url, fileName) {
        if (!url) {
            layerRef.msg('预览地址无效');
            return;
        }

        // 非图片，直接打开
        if (!isImage(fileName)) {
            window.open(url, '_blank');
            return;
        }

        layerRef.load(1, { shade: [0.1, '#fff'] });

        fetch(url)
            .then(r => {
                if (!r.ok) throw new Error('fetch failed');
                return r.blob();
            })
            .then(blob => {
                var blobUrl = URL.createObjectURL(blob);
                openImageViewer(blobUrl, fileName);
            })
            .catch(() => {
                layerRef.msg('图片预览失败');
            })
            .finally(() => {
                layerRef.closeAll('loading');
            });
    }

    function openImageViewer(blobUrl, fileName) {
        parent.layer.open({
            type: 1,
            title: '查看图片 - ' + (fileName || ''),
            shadeClose: true,
            shade: 0.3,
            maxmin: true,
            area: ['90%', '90%'],
            content: `
<div id="fp-container"
     style="position:relative;width:100%;height:100%;
            background:#000;overflow:hidden;cursor:grab;">
    <div id="fp-wrapper"
         style="position:absolute;top:50%;left:50%;
                transform:translate(-50%,-50%);
                transition:transform .2s;">
        <img id="fp-img"
             src="${blobUrl}"
             style="display:block;max-width:none;user-select:none;" />
    </div>

    <div id="fp-zoom"
         style="position:absolute;top:10px;left:10px;
                background:rgba(0,0,0,.6);
                color:#fff;padding:5px 10px;
                border-radius:4px;font-size:12px;">
        100%
    </div>

    <div style="position:absolute;bottom:10px;left:50%;
                transform:translateX(-50%);
                display:flex;gap:8px;
                background:rgba(0,0,0,.6);
                padding:6px 10px;border-radius:6px;">
        <button id="fp-rotate-left">左旋90°</button>
        <button id="fp-reset">重置</button>
        <button id="fp-rotate-right">右旋90°</button>
        <span style="color:#fff;">滚轮缩放</span>
    </div>
</div>
            `,
            end: function () {
                URL.revokeObjectURL(blobUrl);
            },
            success: function (layero) {
                var container = layero.find('#fp-container')[0];
                var wrapper = layero.find('#fp-wrapper')[0];
                var zoomEl = layero.find('#fp-zoom')[0];

                var scale = 1, rotate = 0, tx = 0, ty = 0;
                var dragging = false, sx = 0, sy = 0;

                function update() {
                    wrapper.style.transform =
                        `translate(${tx - 50}%,${ty - 50}%)
                         rotate(${rotate}deg)
                         scale(${scale})`;
                    zoomEl.innerText = Math.round(scale * 100) + '%';
                }

                container.addEventListener('wheel', function (e) {
                    e.preventDefault();
                    scale += (e.deltaY > 0 ? -0.1 : 0.1);
                    scale = Math.min(5, Math.max(0.1, scale));
                    update();
                }, { passive: false });

                container.addEventListener('mousedown', function (e) {
                    dragging = true;
                    sx = e.clientX - tx;
                    sy = e.clientY - ty;
                    container.style.cursor = 'grabbing';
                });

                container.addEventListener('mousemove', function (e) {
                    if (!dragging) return;
                    tx = e.clientX - sx;
                    ty = e.clientY - sy;
                    update();
                });

                container.addEventListener('mouseup', function () {
                    dragging = false;
                    container.style.cursor = 'grab';
                });

                layero.find('#fp-rotate-left').on('click', function () {
                    rotate -= 90; update();
                });
                layero.find('#fp-rotate-right').on('click', function () {
                    rotate += 90; update();
                });
                layero.find('#fp-reset').on('click', function () {
                    scale = 1; rotate = 0; tx = 0; ty = 0; update();
                });

                update();
            }
        });
    }

    global.FilePreviewer = {
        preview: preview
    };

})(window);
