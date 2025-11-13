var selectedFiles = [];
var existingAttachments = [];

$(document).ready(function () {
    // 初始化已存在的附件
    var attachmentsJson = $('#existingAttachments').val();
    if (attachmentsJson && attachmentsJson.trim() !== '') {
        try {
            existingAttachments = JSON.parse(attachmentsJson);
            displayExistingAttachments();
        } catch (e) {
            console.error('解析已存在附件失败:', e);
            existingAttachments = [];
        }
    }

    // 点击拖拽区域触发文件选择
    $('#dropArea').click(function () {
        $('#fileInput').click();
    });

    // 点击选择文件按钮
    $('#selectFileBtn').click(function () {
        $('#fileInput').click();
    });

    // 文件选择事件
    $('#fileInput').change(function () {
        var files = this.files;
        handleFilesSelection(Array.prototype.slice.call(files));
    });

    // 下载所有文件
    $('#downloadAllBtn').click(function () {
        downloadAllFiles();
    });

    // 拖拽文件到自定义区域
    var $drop = $('#dropArea');
    if ($drop.length) {
        $drop.on('dragenter dragover', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $drop.css({ borderColor: '#409eff', color: '#409eff', background: '#f7fbff' });
        });
        $drop.on('dragleave', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $drop.css({ borderColor: '#ccc', color: '#666', background: '#fafafa' });
        });
        $drop.on('drop', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $drop.css({ borderColor: '#ccc', color: '#666', background: '#fafafa' });

            var dt = e.originalEvent.dataTransfer;
            if (!dt || !dt.files) return;

            var files = Array.prototype.slice.call(dt.files);
            handleFilesSelection(files);
        });
    }
});

// 显示已存在的附件
function displayExistingAttachments() {
    var $container = $("#existingFilesList");
    $container.empty();

    if (!existingAttachments || existingAttachments.length === 0) {
        $container.html('<div style="color:#999;padding:20px;text-align:center;">暂无附件</div>');
        return;
    }

    for (var i = 0; i < existingAttachments.length; i++) {
        var attachment = existingAttachments[i];
        if (!attachment) continue;

        var displayName = attachment.FileName || attachment.fileName || '';
        var displaySize = attachment.FileSize || attachment.fileSize || 0;
        var filePath = attachment.FilePath || attachment.filePath || '';

        if (!filePath && !displayName) continue;

        // 确保filePath以/开头
        if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            filePath = '/' + filePath;
        }

        var fullPath = filePath;
        if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
        }

        var isImage = filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i);

        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (isImage ?
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
                'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + displayName.replace(/'/g, "\\'") + '">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + (displaySize > 0 ? formatFileSize(displaySize) : '未知大小') + '</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewExistingFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadExistingFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeExistingFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        $container.append(fileItem);
    }
}

// 处理文件选择
function handleFilesSelection(files) {
    var allowedTypes = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'pdf', 'doc', 'docx', 'xls', 'xlsx'];
    var addedCount = 0;

    for (var i = 0; i < files.length; i++) {
        var f = files[i];
        if (!f || !f.name) continue;
        var ext = f.name.split('.').pop().toLowerCase();
        if (allowedTypes.indexOf(ext) === -1) {
            continue;
        }
        // 简单去重
        var exists = false;
        for (var j = 0; j < selectedFiles.length; j++) {
            var sf = selectedFiles[j];
            if (sf.name === f.name && sf.size === f.size) {
                exists = true;
                break;
            }
        }
        if (!exists) {
            selectedFiles.push(f);
            addedCount++;
        }
    }

    if (addedCount > 0) {
        layer.msg('已添加 ' + addedCount + ' 个文件');
    }
    updateFileList();
}

// 更新文件列表显示
function updateFileList() {
    // 清理所有之前的预览 URL
    $('#selectedFiles .file-item').each(function () {
        var previewUrl = $(this).data('preview-url');
        if (previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) {
                console.warn('清理预览 URL 失败:', e);
            }
        }
    });

    $('#selectedFiles').empty();

    for (var i = 0; i < selectedFiles.length; i++) {
        var file = selectedFiles[i];
        var previewUrl = null;
        var isImage = file.type && file.type.match(/^image\//);

        if (isImage) {
            previewUrl = URL.createObjectURL(file);
        }

        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (isImage && previewUrl ?
                '<img src="' + previewUrl + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
                'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + file.name.replace(/'/g, "\\'") + '">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + file.name + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + formatFileSize(file.size) + '</div>' +
            '<div style="font-size:12px;color:#409eff;">(新选择)</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewNewFile(' + i + ')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadNewFile(' + i + ')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        if (previewUrl) {
            fileItem.data('preview-url', previewUrl);
        }

        $('#selectedFiles').append(fileItem);
    }
}

// 格式化文件大小
function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    var k = 1024;
    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// 移除文件
function removeFile(index) {
    var file = selectedFiles[index];
    var fileName = file ? file.name : '';
    var fileIndex = index;

    $('#selectedFiles .file-item').each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
        var itemIndex = $item.find('button[onclick*="removeFile(' + fileIndex + ')"]').length > 0;
        if (itemIndex && previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) {
                console.warn('清理预览 URL 失败:', e);
            }
        }
    });

    layer.confirm('确定要删除附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        selectedFiles.splice(fileIndex, 1);
        updateFileList();
        layer.close(confirmIndex);
    });
}

// 删除已存在的文件
function removeExistingFile(index) {
    var attachment = existingAttachments[index];
    var fileName = attachment ? (attachment.FileName || attachment.fileName || '') : '';
    var fileIndex = index;

    layer.confirm('确定要删除附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        existingAttachments.splice(fileIndex, 1);
        displayExistingAttachments();
        layer.close(confirmIndex);
    });
}

// 查看已存在的文件（支持缩放、旋转）
function viewExistingFile(filePath, fileName) {
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        filePath = '/' + filePath;
    }

    var fullPath = filePath;
    if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
    }

    if (filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i)) {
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
            yes: function (index) {
                parent.layer.close(index);
            },
            success: function (layero, index) {
                initImageViewer(layero, fullPath);
            }
        });
    } else {
        window.open(fullPath, '_blank');
    }
}

// 下载已存在的文件
function downloadExistingFile(filePath, fileName) {
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        filePath = '/' + filePath;
    }

    var fullPath = filePath;
    if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
    }

    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

// 查看新选择的文件（支持缩放、旋转）
function viewNewFile(index) {
    var file = selectedFiles[index];
    if (!file) return;

    var url = URL.createObjectURL(file);
    var isImage = file.type && file.type.match(/^image\//);

    if (isImage) {
        parent.layer.open({
            type: 1,
            title: '查看图片 - ' + file.name,
            shadeClose: true,
            shade: 0.3,
            maxmin: true,
            area: ['90%', '90%'],
            content: '<div id="imageViewerContainer" style="position:relative;width:100%;height:100%;overflow:hidden;background:#000;cursor:grab;">' +
                '<div id="imageViewerWrapper" style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);transition:transform 0.3s ease-in-out;">' +
                '<img id="viewerImage" src="' + url + '" style="display:block;max-width:none;user-select:none;-webkit-user-drag:none;" alt="' + file.name + '" />' +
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
            yes: function (index) {
                parent.layer.close(index);
            },
            success: function (layero, index) {
                initImageViewer(layero, url);
            },
            end: function () {
                URL.revokeObjectURL(url);
            }
        });
    } else {
        try {
            window.open(url, '_blank');
            setTimeout(function () {
                URL.revokeObjectURL(url);
            }, 1000);
        } catch (e) {
            layer.msg('无法预览此文件类型，请下载后查看');
            URL.revokeObjectURL(url);
        }
    }
}

// 下载新选择的文件
function downloadNewFile(index) {
    var file = selectedFiles[index];
    if (!file) return;

    var url = URL.createObjectURL(file);
    var link = document.createElement('a');
    link.href = url;
    link.download = file.name;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    setTimeout(function () {
        URL.revokeObjectURL(url);
    }, 100);
}

// 下载所有文件
function downloadAllFiles() {
    var customerArchivesId = $('#customerArchivesId').val();
    if (!customerArchivesId) {
        layer.msg('客户档案ID不存在');
        return;
    }

    $('#loading').show();
    var downloadUrl = '/CustomerArchives/DownloadAllFiles?id=' + customerArchivesId;
    window.open(downloadUrl, '_blank');
    setTimeout(function () {
        $('#loading').hide();
    }, 1000);
}

// 初始化图片查看器
function initImageViewer(layero, imageUrl) {
    var container = layero.find('#imageViewerContainer')[0];
    var wrapper = layero.find('#imageViewerWrapper')[0];
    var img = layero.find('#viewerImage')[0];
    var zoomIndicator = layero.find('#zoomIndicator')[0];

    if (!img || !container || !wrapper) return;

    img.onerror = function () {
        layero.find('#imageViewerContainer').html('<div style="padding:40px;text-align:center;color:#fff;"><i class="fa fa-exclamation-triangle" style="font-size:48px;color:#f56c6c;"></i><p style="margin-top:20px;">图片加载失败</p></div>');
    };

    var scale = 1;
    var minScale = 0.1;
    var maxScale = 5;
    var translateX = 0;
    var translateY = 0;
    var rotation = 0;
    var isDragging = false;
    var startX = 0;
    var startY = 0;

    function updateTransform(enableTransition) {
        if (enableTransition) {
            wrapper.style.transition = 'transform 0.3s ease-in-out';
        } else {
            wrapper.style.transition = 'none';
        }
        var transform = 'translate(' + (translateX + (-50)) + '%, ' + (translateY + (-50)) + '%) rotate(' + rotation + 'deg) scale(' + scale + ')';
        wrapper.style.transform = transform;
        zoomIndicator.textContent = Math.round(scale * 100) + '%';
    }

    function clampScale(value) {
        return Math.max(minScale, Math.min(maxScale, value));
    }

    function clampTranslate(value, containerSize, imgSize, currentScale) {
        var maxTranslate = (imgSize * currentScale - containerSize) / (2 * containerSize) * 100;
        if (maxTranslate < 0) return 0;
        return Math.max(-maxTranslate, Math.min(maxTranslate, value));
    }

    container.addEventListener('wheel', function (e) {
        e.preventDefault();
        e.stopPropagation();

        var delta = e.deltaY > 0 ? -0.1 : 0.1;
        var oldScale = scale;
        scale = clampScale(scale + delta);

        var rect = container.getBoundingClientRect();
        var mouseX = e.clientX - rect.left;
        var mouseY = e.clientY - rect.top;
        var mouseXPercent = (mouseX / rect.width - 0.5) * 100;
        var mouseYPercent = (mouseY / rect.height - 0.5) * 100;
        var scaleDiff = scale - oldScale;
        translateX -= mouseXPercent * scaleDiff;
        translateY -= mouseYPercent * scaleDiff;

        var containerWidth = rect.width;
        var containerHeight = rect.height;
        var imgWidth = img.naturalWidth || img.width;
        var imgHeight = img.naturalHeight || img.height;

        translateX = clampTranslate(translateX, containerWidth, imgWidth, scale);
        translateY = clampTranslate(translateY, containerHeight, imgHeight, scale);

        updateTransform();
    }, { passive: false });

    container.addEventListener('mousedown', function (e) {
        if (scale > 1) {
            isDragging = true;
            startX = e.clientX - translateX;
            startY = e.clientY - translateY;
            container.style.cursor = 'grabbing';
        }
    });

    container.addEventListener('mousemove', function (e) {
        if (isDragging && scale > 1) {
            translateX = e.clientX - startX;
            translateY = e.clientY - startY;

            var rect = container.getBoundingClientRect();
            var imgWidth = img.naturalWidth || img.width;
            var imgHeight = img.naturalHeight || img.height;

            translateX = clampTranslate(translateX, rect.width, imgWidth, scale);
            translateY = clampTranslate(translateY, rect.height, imgHeight, scale);

            updateTransform();
        }
    });

    container.addEventListener('mouseup', function () {
        isDragging = false;
        container.style.cursor = scale > 1 ? 'grab' : 'default';
    });

    container.addEventListener('mouseleave', function () {
        isDragging = false;
        container.style.cursor = scale > 1 ? 'grab' : 'default';
    });

    var rotateLeftBtn = layero.find('#rotateLeftBtn')[0];
    var rotateRightBtn = layero.find('#rotateRightBtn')[0];
    var resetViewBtn = layero.find('#resetViewBtn')[0];

    if (rotateLeftBtn) {
        rotateLeftBtn.addEventListener('click', function () {
            rotation = rotation - 90;
            updateTransform(true);
        });
    }
    if (rotateRightBtn) {
        rotateRightBtn.addEventListener('click', function () {
            rotation = rotation + 90;
            updateTransform(true);
        });
    }
    if (resetViewBtn) {
        resetViewBtn.addEventListener('click', function () {
            scale = 1;
            translateX = 0;
            translateY = 0;
            rotation = 0;
            updateTransform(true);
        });
    }

    img.onload = function () {
        updateTransform();
    };

    if (img.complete) {
        updateTransform();
    }
}

// 保存附件
function saveAttachments() {
    var customerArchivesId = $('#customerArchivesId').val();
    if (!customerArchivesId) {
        layer.msg('客户档案ID不存在');
        return;
    }

    var formData = new FormData();
    formData.append('id', customerArchivesId);

    // 添加新上传的文件
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    // 添加保留的已存在附件信息
    if (existingAttachments && existingAttachments.length > 0) {
        formData.append('existingAttachments', JSON.stringify(existingAttachments));
    }

    // 添加防伪标记
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    $('#loading').show();

    $.ajax({
        url: '/CustomerArchives/SaveAttachments',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (result) {
            $('#loading').hide();
            if (result && result.success) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(result && result.message ? result.message : '保存失败！');
            }
        },
        error: function () {
            $('#loading').hide();
            layer.msg('保存失败！');
        }
    });
}

