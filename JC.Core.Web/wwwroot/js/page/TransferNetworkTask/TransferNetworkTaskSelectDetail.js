// 转网任务查看详情页面JS

// 格式化文件大小
function formatFileSize(bytes) {
    if (!bytes || bytes === 0) return '0 Bytes';
    bytes = parseInt(bytes) || 0;
    if (bytes === 0) return '0 Bytes';
    var k = 1024;
    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// 加载车辆资料库附件
function loadCarDataLibraryAttachments() {
    var carNum = $('#CarNum').val();
    if (!carNum) {
        $('#attachmentsList').html('<div style="color:#999;">暂无附件</div>');
        return;
    }

    $.ajax({
        url: '/TransferNetworkTask/GetCarDataLibraryAttachments',
        type: 'GET',
        data: { carNum: carNum },
        success: function (result) {
            if (result.success && result.data) {
                displayAttachments(result.data);
            } else {
                $('#attachmentsList').html('<div style="color:#999;">暂无附件</div>');
            }
        },
        error: function () {
            console.error('加载附件失败');
            $('#attachmentsList').html('<div style="color:#999;">加载附件失败</div>');
        }
    });
}

// 显示附件列表
function displayAttachments(attachments) {
    var html = '';
    if (attachments && attachments.length > 0) {
        attachments.forEach(function (attachment) {
            // 兼容大小写
            var fileName = attachment.FileName || attachment.fileName || '';
            var filePath = attachment.FilePath || attachment.filePath || '';
            var fileSize = attachment.FileSize || attachment.fileSize || 0;

            var fullPath = window.location.origin + filePath;
            html += '<div style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">';
            html += '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ';
            html += 'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + fileName.replace(/'/g, "\\'") + '">';
            html += '<div style="flex:1;min-width:0;"><div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + fileName + '</div>';
            html += '<div style="font-size:12px;color:#999;">' + formatFileSize(fileSize) + '</div></div>';
            html += '<div style="display:flex;gap:6px;margin-left:12px;">';
            html += '<button type="button" class="btn btn-xs btn-info" onclick="viewFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + fileName.replace(/'/g, "\\'") + '\')">查看</button> ';
            html += '<button type="button" class="btn btn-xs btn-success" onclick="downloadFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + fileName.replace(/'/g, "\\'") + '\')">下载</button>';
            html += '</div></div>';
        });
    } else {
        html = '<div style="color:#999;">暂无附件</div>';
    }
    $('#attachmentsList').html(html);
}

// 查看文件
function viewFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    parent.layer.open({
        type: 1,
        title: '查看图片 - ' + fileName,
        shadeClose: true,
        shade: 0.3,
        maxmin: true,
        area: ['90%', '90%'],
        content: '<div id="imageViewerContainer" style="position:relative;width:100%;height:100%;overflow:hidden;background:#000;cursor:grab;">' +
            '<div id="imageViewerWrapper" style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);transition:transform 0.3s ease-in-out;">' +
            '<img id="viewerImage" src="' + fullPath + '" style="display:block;max-width:none;user-select:none;-webkit-user-drag:none;" alt="' + fileName + '" />' +
            '</div>' +
            '<div id="zoomIndicator" style="position:absolute;top:10px;left:10px;background:rgba(0,0,0,0.6);color:#fff;padding:5px 10px;border-radius:4px;font-size:12px;z-index:1000;">100%</div>' +
            '<div style="position:absolute;bottom:10px;left:50%;transform:translateX(-50%);display:flex;gap:8px;align-items:center;background:rgba(0,0,0,0.6);color:#fff;padding:6px 10px;border-radius:6px;font-size:12px;z-index:1000;">' +
            '<button id="rotateLeftBtn" type="button" style="border:none;background:#409eff;color:#fff;padding:4px 8px;border-radius:4px;cursor:pointer;">左旋90°</button>' +
            '<button id="resetViewBtn" type="button" style="border:none;background:#666;color:#fff;padding:4px 8px;border-radius:4px;cursor:pointer;">重置</button>' +
            '<button id="rotateRightBtn" type="button" style="border:none;background:#409eff;color:#fff;padding:4px 8px;border-radius:4px;cursor:pointer;">右旋90°</button>' +
            '<span style="margin-left:8px;opacity:0.85;">滚轮缩放</span>' +
            '</div>' +
            '</div>',
        btn: ['关闭'],
        yes: function (index) { parent.layer.close(index); },
        success: function (layero) {
            var container = layero.find('#imageViewerContainer')[0];
            var wrapper = layero.find('#imageViewerWrapper')[0];
            var img = layero.find('#viewerImage')[0];
            var zoomIndicator = layero.find('#zoomIndicator')[0];
            if (!img || !container || !wrapper) return;

            var scale = 1;
            var minScale = 0.1;
            var maxScale = 5;
            var translateX = 0;
            var translateY = 0;
            var rotation = 0;
            var isDragging = false;
            var startX = 0, startY = 0;

            function updateTransform(enableTransition) {
                wrapper.style.transition = enableTransition ? 'transform 0.3s ease-in-out' : 'none';
                var transform = 'translate(' + (translateX + (-50)) + '%, ' + (translateY + (-50)) + '%) rotate(' + rotation + 'deg) scale(' + scale + ')';
                wrapper.style.transform = transform;
                zoomIndicator.textContent = Math.round(scale * 100) + '%';
            }

            function clampScale(value) { return Math.max(minScale, Math.min(maxScale, value)); }
            function clampTranslate(value, containerSize, imgSize, currentScale) {
                var maxTranslate = (imgSize * currentScale - containerSize) / (2 * containerSize) * 100;
                if (maxTranslate < 0) return 0;
                return Math.max(-maxTranslate, Math.min(maxTranslate, value));
            }

            container.addEventListener('wheel', function (e) {
                e.preventDefault(); e.stopPropagation();
                var delta = e.deltaY > 0 ? -0.1 : 0.1;
                var oldScale = scale; scale = clampScale(scale + delta);
                var rect = container.getBoundingClientRect();
                var mouseXPercent = ((e.clientX - rect.left) / rect.width - 0.5) * 100;
                var mouseYPercent = ((e.clientY - rect.top) / rect.height - 0.5) * 100;
                var scaleDiff = scale - oldScale;
                translateX -= mouseXPercent * scaleDiff;
                translateY -= mouseYPercent * scaleDiff;
                var imgWidth = img.naturalWidth || img.width;
                var imgHeight = img.naturalHeight || img.height;
                translateX = clampTranslate(translateX, rect.width, imgWidth, scale);
                translateY = clampTranslate(translateY, rect.height, imgHeight, scale);
                updateTransform(false);
            }, { passive: false });

            container.addEventListener('mousedown', function (e) {
                if (scale > 1) { isDragging = true; startX = e.clientX - translateX; startY = e.clientY - translateY; container.style.cursor = 'grabbing'; }
            });
            container.addEventListener('mousemove', function (e) {
                if (isDragging && scale > 1) {
                    translateX = e.clientX - startX; translateY = e.clientY - startY;
                    var rect = container.getBoundingClientRect();
                    var imgWidth = img.naturalWidth || img.width; var imgHeight = img.naturalHeight || img.height;
                    translateX = clampTranslate(translateX, rect.width, imgWidth, scale);
                    translateY = clampTranslate(translateY, rect.height, imgHeight, scale);
                    updateTransform(false);
                }
            });
            container.addEventListener('mouseup', function () { isDragging = false; container.style.cursor = scale > 1 ? 'grab' : 'default'; });
            container.addEventListener('mouseleave', function () { isDragging = false; container.style.cursor = scale > 1 ? 'grab' : 'default'; });

            var rotateLeftBtn = layero.find('#rotateLeftBtn')[0];
            var rotateRightBtn = layero.find('#rotateRightBtn')[0];
            var resetViewBtn = layero.find('#resetViewBtn')[0];
            if (rotateLeftBtn) rotateLeftBtn.addEventListener('click', function () { rotation = rotation - 90; updateTransform(true); });
            if (rotateRightBtn) rotateRightBtn.addEventListener('click', function () { rotation = rotation + 90; updateTransform(true); });
            if (resetViewBtn) resetViewBtn.addEventListener('click', function () { scale = 1; translateX = 0; translateY = 0; rotation = 0; updateTransform(true); });

            img.onload = function () { updateTransform(false); };
            if (img.complete) { updateTransform(false); }
        }
    });
}

// 下载单个文件
function downloadFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

// 下载全部文件
function downloadAllFiles() {
    var id = $('#TaskId').val();
    if (!id) {
        layer.msg('获取任务ID失败');
        return;
    }
    $('#loading').show();
    var downloadUrl = '/TransferNetworkTask/DownloadAllFiles?id=' + id;
    window.open(downloadUrl, '_blank');
    $('#loading').hide();
}

// 页面初始化
$(document).ready(function () {
    loadCarDataLibraryAttachments();
});

