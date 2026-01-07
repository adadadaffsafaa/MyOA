var selectedFiles = [];
var existingAttachments = [];
var customerArchiveFiles = [];
var existingCustomerArchiveAttachments = [];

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

    // 初始化客户档案附件
    var customerArchiveAttachmentsJson = $('#existingCustomerArchiveAttachments').val();
    if (customerArchiveAttachmentsJson && customerArchiveAttachmentsJson.trim() !== '') {
        try {
            existingCustomerArchiveAttachments = JSON.parse(customerArchiveAttachmentsJson);
        } catch (e) {
            console.error('解析客户档案附件失败:', e);
            existingCustomerArchiveAttachments = [];
        }
    }

    // 初始化车类型和客户名称
    // 先初始化客户名称，再切换附件上传控件（这样可以在切换时正确显示已存在的附件）
    initCustomerUnitInput();
    // 延迟一下确保DOM已准备好
    setTimeout(function () {
        toggleCustomerArchiveUpload();
        // 如果是行业车且有客户档案ID，加载客户公共附件
        var carType = $("#CarType").val();
        var customerArchivesId = $("#CustomerArchivesId").val();
        if (carType === "行业车" && customerArchivesId) {
            loadCustomerArchiveAttachments(customerArchivesId);
        }
    }, 100);

    // 车类型切换事件
    $("#CarType").change(function () {
        // 清除客户公共附件
        existingCustomerArchiveAttachments = [];
        customerArchiveFiles = [];
        $("#existingCustomerArchiveFileList").empty();
        updateCustomerArchiveFileList();
        toggleCustomerArchiveUpload();
        initCustomerUnitInput();
    });

    // 客户档案文件选择
    $("#selectCustomerArchiveFileBtn").click(function () {
        $("#customerArchiveFileInput").click();
    });

    $("#customerArchiveFileInput").change(function () {
        var files = this.files;
        handleCustomerArchiveFiles(Array.prototype.slice.call(files));
    });
});

// 初始化客户名称输入框
function initCustomerUnitInput() {
    var carType = $("#CarType").val();
    var $customerUnit = $("#CustomerUnit");
    var $industryCustomerUnit = $("#IndustryCustomerUnit");
    var $customerTip = $("#customerTip");
    var existingCustomerUnit = $customerUnit.val();
    var existingCustomerArchivesId = $("#CustomerArchivesId").val();

    // 清除之前的bsSuggest和select2
    if ($customerUnit.data('bsSuggest')) {
        $customerUnit.bsSuggest('destroy');
    }
    if ($industryCustomerUnit.data('select2')) {
        $industryCustomerUnit.select2('destroy');
    }

    if (carType === "个人车") {
        // 个人车：使用选择输入框
        $("#PersonalCustomerUnitDiv").show();
        $("#IndustryCustomerUnitDiv").hide();
        $customerTip.hide();

        $customerUnit.bsSuggest({
            allowNoKeyword: true,
            multiWord: true,
            showHeader: true,
            effectiveFieldsAlias: { typeName: "客户名称" },
            effectiveFields: ["typeName"],
            getDataMethod: "url",
            url: "/ExitWebTask/GetTypeListWithTypeCode?typeGroupName=",
            idField: "typeCode",
            keyField: "typeName"
        }).on('onSetSelectValue', function (e, data) {
            $("#CustomerArchivesId").val("");
            // 清除客户公共附件
            existingCustomerArchiveAttachments = [];
            customerArchiveFiles = [];
            $("#existingCustomerArchiveFileList").empty();
            updateCustomerArchiveFileList();
        });
    } else if (carType === "行业车") {
        // 行业车：使用select2下拉框
        $("#PersonalCustomerUnitDiv").hide();
        $("#IndustryCustomerUnitDiv").show();
        $customerTip.show();

        $industryCustomerUnit.select2({
            placeholder: "请选择客户名称",
            allowClear: true,
            ajax: {
                url: '/TypeGroup/GetTypes_Customer',
                dataType: 'json'
            },
            language: {
                noResults: function (params) {
                    return "客户档案中不存在此客户单位信息，请重新输入！请先在客户档案中添加客户信息！";
                }
            }
        });

        // 如果有已存在的客户档案ID，设置选中值
        if (existingCustomerArchivesId) {
            var option = new Option(existingCustomerUnit, existingCustomerArchivesId, true, true);
            $industryCustomerUnit.append(option).trigger('change');
        }

        $industryCustomerUnit.on("change", function (e) {
            var customerId = $(this).val();
            if (customerId) {
                var selectedData = $industryCustomerUnit.select2("data")[0];
                $("#CustomerUnit").val(selectedData ? selectedData.text : "");
                $("#CustomerArchivesId").val(customerId);
                // 加载客户公共附件
                loadCustomerArchiveAttachments(customerId);
            } else {
                $("#CustomerUnit").val("");
                $("#CustomerArchivesId").val("");
                // 清除客户公共附件
                existingCustomerArchiveAttachments = [];
                customerArchiveFiles = [];
                $("#existingCustomerArchiveFileList").empty();
                updateCustomerArchiveFileList();
            }
        });
    }
}

// 切换客户档案附件上传控件显示
function toggleCustomerArchiveUpload() {
    var carType = $("#CarType").val();
    if (carType === "行业车") {
        $("#customerArchiveUploadDiv").show();
        displayExistingCustomerArchiveAttachments();
    } else {
        $("#customerArchiveUploadDiv").hide();
        customerArchiveFiles = [];
        existingCustomerArchiveAttachments = [];
        updateCustomerArchiveFileList();
        $("#existingCustomerArchiveFileList").empty();
    }
}

// 加载客户公共附件
function loadCustomerArchiveAttachments(customerArchivesId) {
    if (!customerArchivesId) {
        existingCustomerArchiveAttachments = [];
        displayExistingCustomerArchiveAttachments();
        return;
    }

    $.ajax({
        url: '/CarDataLibrary/GetCustomerArchiveEnclosure',
        type: 'GET',
        data: { customerArchivesId: customerArchivesId },
        dataType: 'json',
        success: function (response) {
            console.log('加载客户公共附件响应:', response);
            if (response && response.success && response.data) {
                existingCustomerArchiveAttachments = response.data;
                console.log('已加载附件数量:', existingCustomerArchiveAttachments.length);
                displayExistingCustomerArchiveAttachments();
            } else {
                existingCustomerArchiveAttachments = [];
                displayExistingCustomerArchiveAttachments();
            }
        },
        error: function (xhr, status, error) {
            console.error('加载客户公共附件失败:', error);
            layer.msg('加载客户公共附件失败');
            existingCustomerArchiveAttachments = [];
            displayExistingCustomerArchiveAttachments();
        }
    });
}

// 显示已存在的客户档案附件（与Add页面一致的垂直列表布局）
function displayExistingCustomerArchiveAttachments() {
    var $container = $("#existingCustomerArchiveFileList");

    // 确保容器存在
    if ($container.length === 0) {
        console.error('找不到 existingCustomerArchiveFileList 容器');
        return;
    }

    $container.empty();

    console.log('显示客户公共附件，数量:', existingCustomerArchiveAttachments ? existingCustomerArchiveAttachments.length : 0);
    console.log('附件数据:', existingCustomerArchiveAttachments);

    if (!existingCustomerArchiveAttachments || existingCustomerArchiveAttachments.length === 0) {
        console.log('没有附件需要显示');
        return;
    }

    // 确保客户档案上传区域是可见的
    var $uploadDiv = $("#customerArchiveUploadDiv");
    if ($uploadDiv.length > 0 && $uploadDiv.is(':hidden')) {
        console.log('显示客户档案上传区域');
        $uploadDiv.show();
    }

    var appendedCount = 0;
    for (var i = 0; i < existingCustomerArchiveAttachments.length; i++) {
        var attachment = existingCustomerArchiveAttachments[i];
        if (!attachment) {
            console.warn('附件 ' + i + ' 为空，跳过');
            continue; // 跳过无效附件
        }

        // 支持大小写字段名（后端返回的是小写）
        var displayName = attachment.FileName || attachment.fileName || '';
        var displaySize = attachment.FileSize || attachment.fileSize || 0;
        var filePath = attachment.FilePath || attachment.filePath || '';

        console.log('处理附件 ' + i + ':', {
            FileName: displayName,
            FilePath: filePath,
            FileSize: displaySize
        });

        // 如果文件路径和文件名都为空，跳过
        if (!filePath && !displayName) {
            console.warn('附件 ' + i + ' 的文件路径和文件名都为空，跳过');
            continue;
        }

        // 确保filePath以/开头，避免路径拼接错误
        if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            filePath = '/' + filePath;
        }

        // 构建完整路径
        var fullPath = filePath;
        if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
        }

        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i) ?
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
                'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + displayName.replace(/'/g, "\\'") + '">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + (displaySize > 0 ? formatFileSize(displaySize) : '未知大小') + '</div>' +
            '<div style="font-size:12px;color:#409eff;">(客户公共附件)</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewCustomerArchiveFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadCustomerArchiveFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeExistingCustomerArchiveFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        $container.append(fileItem);
        appendedCount++;
    }

    console.log('成功添加 ' + appendedCount + ' 个附件到页面');
}

// 查看客户档案文件（统一使用 FilePreviewer）
function viewCustomerArchiveFile(filePath, fileName) {
    // 确保filePath以/开头，避免路径拼接错误
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        filePath = '/' + filePath;
    }

    // 构建完整路径
    var fullPath = filePath;
    if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
    }

    FilePreviewer.preview(fullPath, fileName);
}

// 下载客户档案文件
function downloadCustomerArchiveFile(filePath, fileName) {
    // 确保filePath以/开头，避免路径拼接错误
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        filePath = '/' + filePath;
    }

    // 构建完整路径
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

// 删除已存在的客户档案文件
function removeExistingCustomerArchiveFile(index) {
    var attachment = existingCustomerArchiveAttachments[index];
    var fileName = attachment ? (attachment.FileName || '') : '';
    var fileIndex = index;

    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        existingCustomerArchiveAttachments.splice(fileIndex, 1);
        displayExistingCustomerArchiveAttachments();
        layer.close(confirmIndex);
    });
}

// 处理客户档案文件
function handleCustomerArchiveFiles(files) {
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
        for (var j = 0; j < customerArchiveFiles.length; j++) {
            var sf = customerArchiveFiles[j];
            if (sf.name === f.name && sf.size === f.size) {
                exists = true;
                break;
            }
        }
        if (!exists) {
            customerArchiveFiles.push(f);
            addedCount++;
        }
    }

    if (addedCount > 0) {
        layer.msg('已添加 ' + addedCount + ' 个客户档案文件');
    }
    updateCustomerArchiveFileList();
}

// 更新客户档案文件列表显示
function updateCustomerArchiveFileList() {
    // 清理所有之前的预览 URL，避免内存泄漏
    $("#customerArchiveFileList .file-item").each(function () {
        var previewUrl = $(this).data('preview-url');
        if (previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) {
                console.warn('清理预览 URL 失败:', e);
            }
        }
    });

    $("#customerArchiveFileList").empty();

    for (var i = 0; i < customerArchiveFiles.length; i++) {
        var file = customerArchiveFiles[i];
        var previewUrl = null;
        var isImage = file.type && file.type.match(/^image\//);

        // 如果是图片，创建预览URL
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
            '<button type="button" class="btn btn-xs btn-info" onclick="viewNewCustomerArchiveFile(' + i + ')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadNewCustomerArchiveFile(' + i + ')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeCustomerArchiveFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        // 存储 previewUrl，以便在删除文件时清理
        if (previewUrl) {
            fileItem.data('preview-url', previewUrl);
        }

        $("#customerArchiveFileList").append(fileItem);
    }
}

// 删除客户档案文件
function removeCustomerArchiveFile(index) {
    var file = customerArchiveFiles[index];
    var fileName = file ? file.name : '';
    var fileIndex = index;

    // 清理预览 URL
    $("#customerArchiveFileList .file-item").each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
        var itemIndex = $item.find('button[onclick*="removeCustomerArchiveFile(' + fileIndex + ')"]').length > 0;
        if (itemIndex && previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) {
                console.warn('清理预览 URL 失败:', e);
            }
        }
    });

    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        customerArchiveFiles.splice(fileIndex, 1);
        updateCustomerArchiveFileList();
        layer.close(confirmIndex);
    });
}

// 查看新选择的客户档案文件（统一使用 FilePreviewer）
function viewNewCustomerArchiveFile(index) {
    var file = customerArchiveFiles[index];
    if (!file) return;

    var url = URL.createObjectURL(file);
    FilePreviewer.preview(url, file.name);
    // 延迟清理当前创建的 URL，避免内存泄漏
    setTimeout(function () {
        try {
            URL.revokeObjectURL(url);
        } catch (e) { }
    }, 10000);
}

// 下载新选择的客户档案文件
function downloadNewCustomerArchiveFile(index) {
    var file = customerArchiveFiles[index];
    if (!file) return;

    var url = URL.createObjectURL(file);
    var link = document.createElement('a');
    link.href = url;
    link.download = file.name;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    // 延迟清理，确保下载开始
    setTimeout(function () {
        URL.revokeObjectURL(url);
    }, 100);
}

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
            $drop.css({ borderColor: '#ccc', color: '#666', background: '#fafafa' });
        });
        $drop.on('drop', function (e) {
            e.preventDefault();
            e.stopPropagation();
            $drop.css({ borderColor: '#ccc', color: '#666', background: '#fafafa' });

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

// 显示已存在的附件
function displayExistingAttachments() {
    updateFileList();
}

// 删除已存在的文件
function removeExistingFile(index) {
    var attachment = existingAttachments[index];
    var fileName = attachment ? (attachment.FileName || '') : '';
    var fileIndex = index; // 保存文件索引，避免被回调参数覆盖

    layer.confirm('确定要删除附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        existingAttachments.splice(fileIndex, 1);
        updateFileList();
        layer.close(confirmIndex);
    });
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
    var fileIndex = index; // 保存文件索引，避免被回调参数覆盖

    // 清理之前为该文件创建的预览 URL
    $('#selectedFiles .file-item').each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
        // 检查是否是当前要删除的文件项（通过索引匹配）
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

    // 显示已存在的附件
    if (existingAttachments && existingAttachments.length > 0) {
        for (var i = 0; i < existingAttachments.length; i++) {
            var attachment = existingAttachments[i];
            var displayName = attachment.FileName || '';
            var displaySize = attachment.FileSize || 0;
            var filePath = attachment.FilePath || '';
            var fullPath = window.location.origin + filePath;

            var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
                'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + displayName + '">' +
                '<div style="flex:1;min-width:0;">' +
                '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName + '</div>' +
                '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + formatFileSize(displaySize) + '</div>' +
                '<div style="font-size:12px;color:#409eff;">(已存在)</div>' +
                '</div>' +
                '<div style="display:flex;gap:6px;margin-left:12px;">' +
                '<button type="button" class="btn btn-xs btn-info" onclick="viewFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
                '<button type="button" class="btn btn-xs btn-success" onclick="downloadFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
                '<button type="button" class="btn btn-xs btn-danger" onclick="removeExistingFile(' + i + ')">删除</button>' +
                '</div>' +
                '</div>');
            $('#selectedFiles').append(fileItem);
        }
    }

    // 显示新选择的文件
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
            '<button type="button" class="btn btn-xs btn-info" onclick="viewNewFile(' + i + ')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadNewFile(' + i + ')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        // 存储 previewUrl，以便在删除文件时清理
        fileItem.data('preview-url', previewUrl);
        $('#selectedFiles').append(fileItem);
    }
}

// 查看已存在的文件（统一使用 FilePreviewer）
function viewFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;

    FilePreviewer.preview(fullPath, fileName);
}

// 下载已存在的文件
function downloadFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

// 查看新选择的文件（统一使用 FilePreviewer）
function viewNewFile(index) {
    var file = selectedFiles[index];
    var url = URL.createObjectURL(file);
    FilePreviewer.preview(url, file.name);
    // 延迟清理当前创建的 URL，避免内存泄漏
    setTimeout(function () {
        try {
            URL.revokeObjectURL(url);
        } catch (e) { }
    }, 10000);
}

// 下载新选择的文件
function downloadNewFile(index) {
    var file = selectedFiles[index];
    var url = URL.createObjectURL(file);
    var link = document.createElement('a');
    link.href = url;
    link.download = file.name;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
}

// 下载全部文件
function downloadAllFiles() {
    var allFiles = [];

    // 收集已存在的附件
    if (existingAttachments && existingAttachments.length > 0) {
        for (var i = 0; i < existingAttachments.length; i++) {
            allFiles.push({
                name: existingAttachments[i].FileName,
                path: existingAttachments[i].FilePath,
                isExisting: true
            });
        }
    }

    if (allFiles.length === 0) {
        layer.msg('没有文件可下载');
        return;
    }

    $('#loading').show();

    // 调用后端接口下载压缩包
    var downloadUrl = '/CarDataLibrary/DownloadAllFiles?id=' + $('#Id').val();
    window.open(downloadUrl, '_blank');

    $('#loading').hide();
}

// 保存编辑
function saveEdit() {
    if (!validateForm()) {
        return;
    }

    // 组装表单数据（包含附件和防伪标记）
    var formData = new FormData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    // 添加基本字段
    var carType = $('#CarType').val();
    var customerUnit = "";
    var customerArchivesId = $('#CustomerArchivesId').val();

    // 根据车类型获取客户名称
    if (carType === "个人车") {
        customerUnit = $('#CustomerUnit').val();
    } else if (carType === "行业车") {
        var industryCustomerUnit = $('#IndustryCustomerUnit').val();
        if (industryCustomerUnit) {
            var selectedData = $('#IndustryCustomerUnit').select2("data")[0];
            customerUnit = selectedData ? selectedData.text : "";
        }
    }

    formData.append('Id', $('#Id').val());
    formData.append('CarNum', $('#CarNum').val());
    formData.append('CarType', carType);
    formData.append('CustomerUnit', customerUnit);
    formData.append('CustomerArchivesId', customerArchivesId);
    formData.append('ContactNumber', $('#ContactNumber').val() || '');

    var newRemarks = $("#NewRemarks").val();
    formData.append('NewRemarks', newRemarks);

    // 添加客户档案文件（仅行业车）
    var carType = $("#CarType").val();
    if (carType === "行业车") {
        // 添加新上传的文件
        if (customerArchiveFiles.length > 0) {
            for (var i = 0; i < customerArchiveFiles.length; i++) {
                formData.append('customerArchiveFiles', customerArchiveFiles[i]);
            }
        }
        // 添加保留的已存在附件信息（序列化为JSON）
        if (existingCustomerArchiveAttachments && existingCustomerArchiveAttachments.length > 0) {
            formData.append('existingCustomerArchiveAttachments', JSON.stringify(existingCustomerArchiveAttachments));
        }
    }

    // 添加新上传的文件
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    // 添加保留的已存在附件信息（序列化为JSON）
    if (existingAttachments && existingAttachments.length > 0) {
        formData.append('existingAttachments', JSON.stringify(existingAttachments));
    }

    $('#loading').show();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/CarDataLibrary/SaveEdit',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("编辑成功");
                // 编辑完成后关闭当前页面
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        },
        error: function () {
            $('#loading').hide();
            parent.layer.msg('编辑失败');
        }
    });
}

// 验证表单
function validateForm() {
    var hasFiles = selectedFiles.length > 0;
    var hasExistingFiles = existingAttachments && existingAttachments.length > 0;

    if (!hasFiles && !hasExistingFiles) {
        layer.msg('请选择附件');
        return false;
    }

    return true;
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
