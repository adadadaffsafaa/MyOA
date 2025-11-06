var selectedFile = null;
var selectedFiles = [];

//获取车牌号
$("#CarNum").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { carNum: "车牌号" },
    effectiveFields: ["carNum"],
    getDataMethod: "url",
    url: "/CarDataLibrary/GetBasicInformationCarNum?CarName=",
    idField: "typeCode",
    keyField: "carNum"
}).on('onSetSelectValue', function (e, data) {
    var CarNum = $("#CarNum").val();
    //校验资料库中是否已经存在此车,存在则无法再添加
    if (CarNum != null) {
        $.ajax({
            url: "/CarDataLibrary/ExistsByCarNum?CarNum=" + CarNum,    //请求的url地址
            dataType: "json",   //返回格式为json
            async: true,//请求是否异步，默认为异步，这也是ajax重要特性
            type: "POST",   //请求方式
            success: function (data) {
                if (data.success) {
                    parent.layer.msg(CarNum + "车辆已经存在资料库！", { icon: 2 });
                    document.getElementById("TJ-box").setAttribute("disabled", true);//设置不可点击
                } else {
                    document.getElementById("TJ-box").removeAttribute("disabled");//去掉不可点击
                }
            },
        });
    }

}).on('onUnsetSelectValue', function () {
});


$(document).ready(function () {
    // 点击拖拽区域触发文件选择
    $('#dropArea').click(function () {
        $('#fileInput').click();
    });

    // 点击选择文件按钮
    $('#selectFileBtn').click(function () {
        $('#fileInput').click();
    });

    // 点击选择文件夹按钮
    $('#selectFolderBtn').click(function () {
        $('#folderInput').click();
    });

    // 文件选择事件
    $('#fileInput').change(function () {
        var files = this.files;
        handleFilesSelection(Array.prototype.slice.call(files));
    });

    // 文件夹选择事件
    $('#folderInput').change(function () {
        var files = this.files;
        if (files.length > 0) {
            // 提取文件夹名称
            var folderName = '';
            // 从第一个文件的webkitRelativePath中提取文件夹名称
            if (files[0] && files[0].webkitRelativePath) {
                var relativePath = files[0].webkitRelativePath;
                // 处理不同操作系统的路径分隔符（/ 或 \）
                var pathParts = relativePath.split(/[/\\]/);
                if (pathParts.length > 0) {
                    folderName = pathParts[0];
                }
            }

            // 如果CarNum为空，将文件夹名称赋值给CarNum
            var currentCarNum = $('#CarNum').val();
            if ((!currentCarNum || currentCarNum.trim() === '') && folderName) {
                $('#CarNum').val(folderName);
                // 触发change事件，以触发车牌号验证等逻辑
                $('#CarNum').trigger('change');
            }

            handleFilesSelection(Array.prototype.slice.call(files));
            // 清空输入框，允许重复选择同一文件夹
            $(this).val('');
        }
    });

    // 拖拽文件/文件夹到自定义区域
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
                    if (pending === 0) {
                        addFilesToSelection(collected);
                    }
                };

                for (var i = 0; i < items.length; i++) {
                    var item = items[i];
                    if (item.kind === 'file') {
                        var entry = item.webkitGetAsEntry ? item.webkitGetAsEntry() : null;
                        if (entry && entry.isDirectory) {
                            // 获取文件夹名称
                            var folderName = entry.name || '';

                            // 如果CarNum为空，将文件夹名称赋值给CarNum
                            var currentCarNum = $('#CarNum').val();
                            if ((!currentCarNum || currentCarNum.trim() === '') && folderName) {
                                $('#CarNum').val(folderName);
                                // 触发change事件，以触发车牌号验证等逻辑
                                $('#CarNum').trigger('change');
                            }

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
                addFilesToSelection(Array.prototype.slice.call(dt.files));
            }
        });
    }
});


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
    // 清理之前为该文件创建的预览 URL
    $('#selectedFiles .file-item').each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
        // 检查是否是当前要删除的文件项（通过索引匹配）
        var itemIndex = $item.find('button[onclick*="removeFile(' + index + ')"]').length > 0;
        if (itemIndex && previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) {
                console.warn('清理预览 URL 失败:', e);
            }
        }
    });

    selectedFiles.splice(index, 1);
    updateFileList();
}

// 更新文件列表显示
function updateFileList() {
    // 清理所有之前的预览 URL，避免内存泄漏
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
        var previewUrl = URL.createObjectURL(file);

        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            '<img src="' + previewUrl + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
            'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + file.name.replace(/'/g, "\\'") + '">' +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + file.name + '</div>' +
            '<div style="font-size:12px;color:#999;">' + formatFileSize(file.size) + '</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        // 存储 previewUrl，以便在删除文件时清理
        fileItem.data('preview-url', previewUrl);
        $('#selectedFiles').append(fileItem);
    }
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

// 处理文件选择（文件或文件夹）
function handleFilesSelection(files) {
    var allowedTypes = ['jpg', 'jpeg', 'png', 'gif', 'bmp'];
    var beforeCount = selectedFiles.length;
    var addedCount = 0;

    for (var i = 0; i < files.length; i++) {
        var f = files[i];
        if (!f || !f.name) continue;
        var ext = f.name.split('.').pop().toLowerCase();
        if (allowedTypes.indexOf(ext) === -1) {
            continue;
        }
        // 简单去重：按 名称+大小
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
    } else if (files.length > 0) {
        layer.msg('未发现新的可用图片文件（可能已存在或格式不支持）');
    }
    updateFileList();
}

// 将文件加入选中集合（过滤类型、去重）
function addFilesToSelection(files) {
    handleFilesSelection(files);
}

// 保存
function saveAdd() {
    if (!validateForm()) {
        return;
    }

    // 组装表单数据（包含附件和防伪标记）
    var formData = new FormData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    var carNum = $("#CarNum").val();
    var remarks = $("#Remarks").val();
    formData.append('CarNum', carNum);
    formData.append('Remarks', remarks);

    // 添加文件（以当前已选择列表为准，支持删除后的重新提交）
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    $('#loading').show();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/CarDataLibrary/SaveAdd',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("保存成功");
                //入账完成后关闭当前页面
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        },
        error: function () {
            $('#loading').hide();
            parent.layer.msg('保存失败');
        }
    });
}

// 验证表单
function validateForm() {
    var carNum = $('#CarNum').val().trim();
    if (!carNum) {
        layer.msg('请输入车牌号');
        $('#CarNum').focus();
        return false;
    }

    if (selectedFiles.length === 0) {
        layer.msg('请选择附件');
        return false;
    }

    return true;
}