var selectedFiles = [];
var folderStructure = {}; // 存储文件夹结构 { "车牌号": [文件列表] }

$(document).ready(function () {
    // 点击拖拽区域触发文件夹选择
    $('#dropArea').click(function () {
        $('#folderInput').click();
    });

    // 点击选择文件夹按钮
    $('#selectFolderBtn').click(function () {
        $('#folderInput').click();
    });

    // 文件夹选择事件
    $('#folderInput').change(function () {
        var files = this.files;
        if (files.length > 0) {
            // 确保所有文件都有webkitRelativePath属性
            var filesArray = Array.prototype.slice.call(files);
            processFolderStructure(filesArray);
            // 清空输入框，允许重复选择同一文件夹
            $(this).val('');
        }
    });

    // 拖拽文件夹到自定义区域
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
            $drop.css({ borderColor: '#bbb', color: '#666', background: '' });
        });
        $drop.on('drop', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $drop.css({ borderColor: '#bbb', color: '#666', background: '' });

            var dt = e.originalEvent.dataTransfer;
            if (!dt) return;

            var items = dt.items;
            if (items && items.length) {
                var pending = 0;
                var collected = [];
                var done = function () {
                    if (pending === 0 && collected.length > 0) {
                        processFolderStructure(collected);
                    }
                };

                for (var i = 0; i < items.length; i++) {
                    var item = items[i];
                    if (item.kind === 'file') {
                        var entry = item.webkitGetAsEntry ? item.webkitGetAsEntry() : null;
                        if (entry && entry.isDirectory) {
                            pending++;
                            traverseDirectory(entry, function (file) {
                                collected.push(file);
                            }, function () {
                                pending--;
                                done();
                            });
                        } else {
                            var f = item.getAsFile ? item.getAsFile() : null;
                            if (f) collected.push(f);
                        }
                    }
                }
                // 若全是文件而无目录，立即汇总
                done();
            } else if (dt.files && dt.files.length) {
                processFolderStructure(Array.prototype.slice.call(dt.files));
            }
        });
    }
});

// 处理文件夹结构，根据二级文件夹名称分组文件
function processFolderStructure(files) {
    folderStructure = {};
    selectedFiles = [];
    var allowedTypes = ['jpg', 'jpeg', 'png', 'gif', 'bmp'];

    for (var i = 0; i < files.length; i++) {
        var file = files[i];
        if (!file || !file.name) continue;

        var ext = file.name.split('.').pop().toLowerCase();
        if (allowedTypes.indexOf(ext) === -1) {
            continue;
        }

        // 从文件的相对路径中提取二级文件夹名称（车牌号）
        // 优先使用webkitRelativePath，如果没有则使用文件名
        var relativePath = file.webkitRelativePath || file.name;
        var pathParts = relativePath.split(/[/\\]/);

        // 如果路径至少有2部分（二级文件夹/文件名），则使用二级文件夹名称作为车牌号
        // 如果路径有3部分或更多（主文件夹/二级文件夹/文件名），也使用二级文件夹名称作为车牌号
        var carNum = '';
        if (pathParts.length >= 2) {
            // 二级文件夹名称（索引为1，索引0是主文件夹）
            carNum = pathParts[1];
        } else {
            // 如果只有文件名，无法确定车牌号，跳过
            continue;
        }

        // 清理车牌号（去除空格和非法字符）
        carNum = carNum.trim().replace(/[<>:"/\\|?*]/g, '');

        if (!carNum) {
            continue;
        }

        // 确保文件对象保留webkitRelativePath信息
        // 如果文件没有webkitRelativePath但relativePath是从路径提取的，设置它
        if (!file.webkitRelativePath && relativePath !== file.name) {
            // 创建一个新的File对象，保留相对路径信息
            try {
                var blob = new Blob([file], { type: file.type });
                file = new File([blob], relativePath, { type: file.type, lastModified: file.lastModified });
            } catch (e) {
                // 如果File构造函数不支持，使用原始文件，但记录相对路径
                file._relativePath = relativePath;
            }
        }

        // 将文件按车牌号分组
        if (!folderStructure[carNum]) {
            folderStructure[carNum] = [];
        }
        folderStructure[carNum].push(file);
        selectedFiles.push(file);
    }

    // 显示文件夹结构预览
    displayFolderStructure();
}

// 显示文件夹结构预览
function displayFolderStructure() {
    var $folderList = $('#folderList');
    $folderList.empty();

    var folderCount = Object.keys(folderStructure).length;
    if (folderCount === 0) {
        $('#folderStructure').hide();
        layer.msg('未检测到有效的文件夹结构，请确保文件夹内包含二级文件夹');
        return;
    }

    $('#folderStructure').show();

    for (var carNum in folderStructure) {
        var files = folderStructure[carNum];
        var fileCount = files.length;
        var totalSize = 0;
        for (var i = 0; i < files.length; i++) {
            totalSize += files[i].size;
        }

        var $folderItem = $('<div class="folder-item">' +
            '<div class="folder-name"><i class="fa fa-folder"></i> 车牌号: ' + escapeHtml(carNum) + '</div>' +
            '<div class="file-count">文件数量: ' + fileCount + ' 个，总大小: ' + formatFileSize(totalSize) + '</div>' +
            '</div>');
        $folderList.append($folderItem);
    }

    layer.msg('已识别 ' + folderCount + ' 个车牌号，共 ' + selectedFiles.length + ' 个文件');
}

// 递归遍历目录，收集文件
function traverseDirectory(directoryEntry, onFile, onComplete) {
    var reader = directoryEntry.createReader();
    var readEntries = function () {
        reader.readEntries(function (entries) {
            if (!entries.length) {
                onComplete();
                return;
            }
            var pending = entries.length;
            entries.forEach(function (entry) {
                if (entry.isFile) {
                    entry.file(function (file) {
                        // 设置文件的相对路径
                        if (!file.webkitRelativePath && entry.fullPath) {
                            file.webkitRelativePath = entry.fullPath;
                        }
                        onFile(file);
                        if (--pending === 0) readEntries();
                    }, function () {
                        if (--pending === 0) readEntries();
                    });
                } else if (entry.isDirectory) {
                    traverseDirectory(entry, onFile, function () {
                        if (--pending === 0) readEntries();
                    });
                } else {
                    if (--pending === 0) readEntries();
                }
            });
        }, function () {
            onComplete();
        });
    };
    readEntries();
}

// 格式化文件大小
function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    var k = 1024;
    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// HTML转义
function escapeHtml(text) {
    var map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, function (m) { return map[m]; });
}

// 批量上传保存
function saveBatchUpload() {
    if (Object.keys(folderStructure).length === 0) {
        layer.msg('请先选择包含二级文件夹的主文件夹');
        return;
    }

    if (selectedFiles.length === 0) {
        layer.msg('没有可上传的文件');
        return;
    }

    layer.confirm('确定要批量上传 ' + Object.keys(folderStructure).length + ' 个车牌号的资料吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        layer.close(index);
        $('#loading').show();
        $('#btnBatchUpload').prop('disabled', true);

        // 组装表单数据
        var formData = new FormData();
        var token = $('input[name="__RequestVerificationToken"]').val();
        if (token) {
            formData.append('__RequestVerificationToken', token);
        }

        // 添加所有文件，确保相对路径信息被包含
        for (var i = 0; i < selectedFiles.length; i++) {
            var file = selectedFiles[i];
            // 如果文件有webkitRelativePath或_relativePath，使用相对路径作为文件名
            // 这样服务器端可以从文件名中提取路径信息
            var relativePath = file.webkitRelativePath || file._relativePath;
            if (relativePath && relativePath !== file.name) {
                try {
                    // 创建一个新的File对象，使用相对路径作为文件名
                    var blob = new Blob([file], { type: file.type });
                    var fileWithPath = new File([blob], relativePath, { type: file.type, lastModified: file.lastModified });
                    formData.append('files', fileWithPath);
                } catch (e) {
                    // 如果File构造函数不支持，使用原始文件
                    formData.append('files', file);
                }
            } else {
                formData.append('files', file);
            }
        }

        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/CarDataLibrary/BatchSaveAdd',
            data: formData,
            processData: false,
            contentType: false,
            success: function (data) {
                $('#loading').hide();
                $('#btnBatchUpload').prop('disabled', false);
                if (data.success) {
                    var message = data.message || '批量上传成功';
                    if (data.dataList) {
                        message += '\n成功: ' + data.dataList.successCount + ' 个';
                        if (data.dataList.failCount > 0) {
                            message += '\n失败: ' + data.dataList.failCount + ' 个';
                            if (data.dataList.failMessages && data.dataList.failMessages.length > 0) {
                                message += '\n失败详情:\n' + data.dataList.failMessages.join('\n');
                            }
                        }
                    }
                    layer.alert(message, function () {
                        var index = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(index);
                    });
                } else {
                    layer.msg(data.message || '批量上传失败');
                }
            },
            error: function (xhr, status, error) {
                $('#loading').hide();
                $('#btnBatchUpload').prop('disabled', false);
                var errorMessage = (xhr.responseJSON && xhr.responseJSON.message) || error || '未知错误';
                layer.msg('上传失败: ' + errorMessage);
            }
        });
    });
}

