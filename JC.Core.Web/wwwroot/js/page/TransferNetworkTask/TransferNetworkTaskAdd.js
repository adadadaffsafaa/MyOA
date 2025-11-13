var selectedFiles = [];
var carDataLibraryAttachments = [];
var customerArchiveFiles = [];
var existingCustomerArchiveAttachments = [];

//获取车牌号（从CarDataLibrary）
$("#CarNum").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { carNum: "车牌号" },
    effectiveFields: ["carNum"],
    getDataMethod: "url",
    url: "/TransferNetworkTask/GetCarNumList?CarName=",
    idField: "id",
    keyField: "carNum"
}).on('onSetSelectValue', function (e, data) {
    var CarNum = $("#CarNum").val();
    if (CarNum != null) {
        // 加载CarDataLibrary的附件
        loadCarDataLibraryAttachments();
        // 自动带出车辆信息（车类型、客户、联系方式、客户公共附件）
        autoFillCarInfo();
    }
}).on('onUnsetSelectValue', function () {
    carDataLibraryAttachments = [];
    updateFileList();
});

// 加载CarDataLibrary的附件
function loadCarDataLibraryAttachments() {
    var carNum = $("#CarNum").val();
    if (!carNum) {
        carDataLibraryAttachments = [];
        updateFileList();
        return;
    }

    $.ajax({
        url: '/TransferNetworkTask/GetCarDataLibraryAttachments',
        type: 'GET',
        data: { carNum: carNum },
        success: function (result) {
            if (result.success && result.data) {
                carDataLibraryAttachments = result.data;
                updateFileList();
            } else {
                carDataLibraryAttachments = [];
                updateFileList();
            }
        },
        error: function () {
            carDataLibraryAttachments = [];
            updateFileList();
        }
    });
}

$(document).ready(function () {
    // 默认选择个人车
    $("#CarType").val("个人车");
    initCustomerUnitInput();
    toggleCustomerArchiveUpload();

    // 车类型切换事件
    $("#CarType").change(function () {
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
            if (files[0] && files[0].webkitRelativePath) {
                var relativePath = files[0].webkitRelativePath;
                var pathParts = relativePath.split(/[/\\]/);
                if (pathParts.length > 0) {
                    folderName = pathParts[0];
                }
            }

            // 如果CarNum为空，将文件夹名称赋值给CarNum
            var currentCarNum = $('#CarNum').val();
            if ((!currentCarNum || currentCarNum.trim() === '') && folderName) {
                $('#CarNum').val(folderName);
                $('#CarNum').trigger('change');
            }

            handleFilesSelection(Array.prototype.slice.call(files));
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
                            var folderName = entry.name || '';
                            var currentCarNum = $('#CarNum').val();
                            if ((!currentCarNum || currentCarNum.trim() === '') && folderName) {
                                $('#CarNum').val(folderName);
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
                done();
            } else if (dt.files && dt.files.length) {
                addFilesToSelection(Array.prototype.slice.call(dt.files));
            }
        });
    }
});

// 根据选车牌自动带出信息
function autoFillCarInfo() {
    var carNum = $('#CarNum').val();
    if (!carNum) return;
    $.ajax({
        url: '/TransferNetworkTask/GetCarInfo',
        type: 'GET',
        data: { carNum: carNum },
        success: function (resp) {
            if (resp && resp.success && resp.data) {
                var d = resp.data;
                // 车类型
                var carType = d.carType || '个人车';
                $('#CarType').val(carType);
                // 确保控件初始化与显隐正确
                initCustomerUnitInput();
                toggleCustomerArchiveUpload();

                // 客户与联系方式
                $('#CustomerUnit').val(d.customerUnit || '');
                $('#ContactNumber').val(d.contactNumber || '');

                // 客户档案（行业车时设置select2选中项并显示附件）
                var customerArchivesId = d.customerArchivesId || '';
                $('#CustomerArchivesId').val(customerArchivesId);
                if (carType === '行业车') {
                    var $industry = $('#IndustryCustomerUnit');
                    if (!$industry.data('select2')) {
                        // 保底初始化
                        initCustomerUnitInput();
                    }
                    if (customerArchivesId) {
                        var currentOption = $industry.find("option[value='" + customerArchivesId + "']");
                        if (currentOption.length === 0) {
                            var option = new Option(d.customerUnit || '', customerArchivesId, true, true);
                            $industry.append(option);
                        }
                        $industry.val(customerArchivesId).trigger('change');
                    }
                    existingCustomerArchiveAttachments = d.customerArchiveAttachments || [];
                    displayExistingCustomerArchiveAttachments();
                } else {
                    // 个人车清空行业客户选择与附件
                    $('#IndustryCustomerUnit').val(null).trigger('change');
                    existingCustomerArchiveAttachments = [];
                    displayExistingCustomerArchiveAttachments();
                }
            }
        }
    });
}

// 初始化客户名称输入框
function initCustomerUnitInput() {
    var carType = $("#CarType").val();
    var $customerUnit = $("#CustomerUnit");
    var $industryCustomerUnit = $("#IndustryCustomerUnit");
    var $customerTip = $("#customerTip");

    if ($customerUnit.data('bsSuggest')) {
        $customerUnit.bsSuggest('destroy');
    }
    if ($industryCustomerUnit.data('select2')) {
        $industryCustomerUnit.select2('destroy');
    }

    if (carType === "个人车") {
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
        }).on('onSetSelectValue', function () {
            $("#CustomerArchivesId").val("");
        });
    } else {
        $("#PersonalCustomerUnitDiv").hide();
        $("#IndustryCustomerUnitDiv").show();
        $customerTip.show();

        $industryCustomerUnit.select2({
            placeholder: "请选择客户名称",
            allowClear: true,
            ajax: { url: '/TypeGroup/GetTypes_Customer', dataType: 'json' },
            language: { noResults: function () { return "客户档案中不存在此客户单位信息，请重新输入！请先在客户档案中添加客户信息！"; } }
        });
        $industryCustomerUnit.on("change", function () {
            var customerId = $(this).val();
            if (customerId) {
                var selectedData = $industryCustomerUnit.select2("data")[0];
                $("#CustomerUnit").val(selectedData ? selectedData.text : "");
                $("#CustomerArchivesId").val(customerId);
                loadCustomerArchiveAttachments(customerId);
            } else {
                $("#CustomerUnit").val("");
                $("#CustomerArchivesId").val("");
                existingCustomerArchiveAttachments = [];
                displayExistingCustomerArchiveAttachments();
            }
        });
    }
}

// 切换客户档案附件上传控件显示
function toggleCustomerArchiveUpload() {
    var carType = $("#CarType").val();
    if (carType === "行业车") {
        $("#customerArchiveUploadDiv").show();
    } else {
        $("#customerArchiveUploadDiv").hide();
        customerArchiveFiles = [];
        existingCustomerArchiveAttachments = [];
        updateCustomerArchiveFileList();
        displayExistingCustomerArchiveAttachments();
    }
}

// 处理客户档案文件
function handleCustomerArchiveFiles(files) {
    var allowedTypes = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'pdf', 'doc', 'docx', 'xls', 'xlsx'];
    var addedCount = 0;
    for (var i = 0; i < files.length; i++) {
        var f = files[i];
        if (!f || !f.name) continue;
        var ext = f.name.split('.').pop().toLowerCase();
        if (allowedTypes.indexOf(ext) === -1) continue;
        var exists = false;
        for (var j = 0; j < customerArchiveFiles.length; j++) {
            var sf = customerArchiveFiles[j];
            if (sf.name === f.name && sf.size === f.size) { exists = true; break; }
        }
        if (!exists) { customerArchiveFiles.push(f); addedCount++; }
    }
    if (addedCount > 0) { layer.msg('已添加 ' + addedCount + ' 个客户档案文件'); }
    updateCustomerArchiveFileList();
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
            if (response && response.success && response.data) {
                existingCustomerArchiveAttachments = response.data;
                displayExistingCustomerArchiveAttachments();
            } else {
                existingCustomerArchiveAttachments = [];
                displayExistingCustomerArchiveAttachments();
            }
        },
        error: function () {
            existingCustomerArchiveAttachments = [];
            displayExistingCustomerArchiveAttachments();
        }
    });
}

function displayExistingCustomerArchiveAttachments() {
    var $container = $("#existingCustomerArchiveFileList");
    if ($container.length === 0) return;
    $container.empty();
    if (!existingCustomerArchiveAttachments || existingCustomerArchiveAttachments.length === 0) return;
    var appendedCount = 0;
    for (var i = 0; i < existingCustomerArchiveAttachments.length; i++) {
        var attachment = existingCustomerArchiveAttachments[i] || {};
        var displayName = attachment.FileName || attachment.fileName || '';
        var displaySize = attachment.FileSize || attachment.fileSize || 0;
        var filePath = attachment.FilePath || attachment.filePath || '';
        if (!filePath && !displayName) { continue; }
        if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http')) {
            filePath = '/' + filePath;
        }
        var fullPath = filePath && !filePath.startsWith('http') ? (window.location.origin + filePath) : filePath;
        var isImage = filePath && filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i);

        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (isImage ?
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + (displaySize > 0 ? formatFileSize(displaySize) : '未知大小') + '</div>' +
            '<div style="font-size:12px;color:#409eff;">(客户公共附件)</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewCustomerArchiveFile(\'' + (filePath || '') + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadCustomerArchiveFile(\'' + (filePath || '') + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeExistingCustomerArchiveFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');
        $container.append(fileItem);
        appendedCount++;
    }
}

function viewCustomerArchiveFile(filePath, fileName) {
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http')) {
        filePath = '/' + filePath;
    }
    var fullPath = filePath && !filePath.startsWith('http') ? (window.location.origin + filePath) : filePath;
    if (filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i)) {
        parent.layer.open({
            type: 1,
            title: '查看图片 - ' + fileName,
            shadeClose: true,
            shade: 0.3,
            maxmin: true,
            area: ['90%', '90%'],
            content: '<div style="display:flex;justify-content:center;align-items:center;width:100%;height:100%;background:#000;"><img src="' + fullPath + '" style="max-width:100%;max-height:100%;"/></div>',
            btn: ['关闭'],
            yes: function (index) { parent.layer.close(index); }
        });
    } else {
        window.open(fullPath, '_blank');
    }
}
function downloadCustomerArchiveFile(filePath, fileName) {
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http')) {
        filePath = '/' + filePath;
    }
    var fullPath = filePath && !filePath.startsWith('http') ? (window.location.origin + filePath) : filePath;
    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}
function removeExistingCustomerArchiveFile(index) {
    var attachment = existingCustomerArchiveAttachments[index];
    var fileName = attachment ? (attachment.FileName || attachment.fileName || '该文件') : '该文件';

    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        layer.close(confirmIndex);
        existingCustomerArchiveAttachments.splice(index, 1);
        displayExistingCustomerArchiveAttachments();
    });
}
function updateCustomerArchiveFileList() {
    $("#customerArchiveFileList").empty();
    if (!customerArchiveFiles || customerArchiveFiles.length === 0) return;
    for (var i = 0; i < customerArchiveFiles.length; i++) {
        var file = customerArchiveFiles[i];
        var previewUrl = null;
        var isImage = (file.type && file.type.match(/^image\//)) || (file.name && file.name.match(/\.(jpg|jpeg|png|gif|bmp)$/i));
        if (isImage) {
            try { previewUrl = URL.createObjectURL(file); } catch (e) { isImage = false; }
        }
        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (isImage && previewUrl ?
                '<img src="' + previewUrl + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + file.name + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + formatFileSize(file.size) + '</div>' +
            '<div style="font-size:12px;color:#409eff;">(新选择)</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeCustomerArchiveNewFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');
        if (previewUrl) { fileItem.data('preview-url', previewUrl); }
        $("#customerArchiveFileList").append(fileItem);
    }
}
function removeCustomerArchiveNewFile(index) {
    var file = customerArchiveFiles[index];
    var fileName = file ? file.name : '该文件';

    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        layer.close(confirmIndex);
        // 清理预览 URL
        $("#customerArchiveFileList .file-item").each(function () {
            var $item = $(this);
            var previewUrl = $item.data('preview-url');
            var itemIndex = $item.find('button[onclick*="removeCustomerArchiveNewFile(' + index + ')"]').length > 0;
            if (itemIndex && previewUrl) {
                try { URL.revokeObjectURL(previewUrl); } catch (e) { }
            }
        });
        customerArchiveFiles.splice(index, 1);
        updateCustomerArchiveFileList();
    });
}

// 格式化文件大小
function formatFileSize(bytes) {
    if (!bytes || bytes === 0) return '0 Bytes';
    // 确保 bytes 是数字类型
    bytes = parseInt(bytes) || 0;
    if (bytes === 0) return '0 Bytes';
    var k = 1024;
    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// 移除文件
function removeFile(index) {
    $('#selectedFiles .file-item').each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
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

// 删除CarDataLibrary的附件
function removeCarDataLibraryFile(index) {
    var attachment = carDataLibraryAttachments[index];
    var fileName = attachment ? (attachment.FileName || attachment.fileName || '') : '';
    var fileIndex = index;

    layer.confirm('确定要删除附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        layer.close(confirmIndex);
        carDataLibraryAttachments.splice(fileIndex, 1);
        updateFileList();
    });
}

// 更新文件列表显示
function updateFileList() {
    // 先清理之前的预览URL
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

    // 使用文档片段批量更新，减少闪烁
    var container = $('<div></div>');

    // 显示CarDataLibrary的附件
    if (carDataLibraryAttachments && carDataLibraryAttachments.length > 0) {
        for (var i = 0; i < carDataLibraryAttachments.length; i++) {
            var attachment = carDataLibraryAttachments[i];
            var displayName = attachment.FileName || attachment.fileName || '';
            var displaySize = attachment.FileSize || attachment.fileSize || 0;
            var filePath = attachment.FilePath || attachment.filePath || '';
            var fullPath = window.location.origin + filePath;

            var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ' +
                'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + displayName + '">' +
                '<div style="flex:1;min-width:0;">' +
                '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName + '</div>' +
                '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + formatFileSize(displaySize) + '</div>' +
                '<div style="font-size:12px;color:#409eff;">(车辆资料库)</div>' +
                '</div>' +
                '<div style="display:flex;gap:6px;margin-left:12px;">' +
                '<button type="button" class="btn btn-xs btn-info" onclick="viewFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
                '<button type="button" class="btn btn-xs btn-success" onclick="downloadFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
                '<button type="button" class="btn btn-xs btn-danger" onclick="removeCarDataLibraryFile(' + i + ')">删除</button>' +
                '</div>' +
                '</div>');
            container.append(fileItem);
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

        fileItem.data('preview-url', previewUrl);
        container.append(fileItem);
    }

    // 一次性更新DOM，减少闪烁
    $('#selectedFiles').empty().append(container.children());
}

// 查看文件（CarDataLibrary）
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

// 下载文件（CarDataLibrary）
function downloadFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

// 查看新选择的文件
function viewNewFile(index) {
    var file = selectedFiles[index];
    var url = URL.createObjectURL(file);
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
        },
        end: function () { URL.revokeObjectURL(url); }
    });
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
    var addedCount = 0;

    for (var i = 0; i < files.length; i++) {
        var f = files[i];
        if (!f || !f.name) continue;
        var ext = f.name.split('.').pop().toLowerCase();
        if (allowedTypes.indexOf(ext) === -1) {
            continue;
        }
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

    var formData = new FormData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    var carNum = $("#CarNum").val();
    var remarks = $("#Remarks").val();
    var contactNumber = $("#ContactNumber").val();
    var carType = $("#CarType").val();
    var customerUnit = "";
    var customerArchivesId = $("#CustomerArchivesId").val();
    if (carType === "个人车") {
        customerUnit = $("#CustomerUnit").val();
    } else if (carType === "行业车") {
        var industryCustomerUnit = $("#IndustryCustomerUnit").val();
        if (industryCustomerUnit) {
            var selectedData = $("#IndustryCustomerUnit").select2("data")[0];
            customerUnit = selectedData ? selectedData.text : "";
        } else {
            customerUnit = $("#CustomerUnit").val();
        }
    }
    formData.append('CarNum', carNum);
    formData.append('Remarks', remarks);
    formData.append('ContactNumber', contactNumber || '');
    formData.append('CarType', carType || '个人车');
    formData.append('CustomerUnit', customerUnit || '');
    formData.append('CustomerArchivesId', customerArchivesId || '');

    // 添加新上传的文件
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    // 传递保留的CarDataLibrary附件（用户删除后的剩余附件）
    if (carDataLibraryAttachments && carDataLibraryAttachments.length > 0) {
        formData.append('carDataLibraryAttachments', JSON.stringify(carDataLibraryAttachments));
    }

    // 行业车客户公共附件
    if (carType === "行业车") {
        if (customerArchiveFiles.length > 0) {
            for (var j = 0; j < customerArchiveFiles.length; j++) {
                formData.append('customerArchiveFiles', customerArchiveFiles[j]);
            }
        }
        if (existingCustomerArchiveAttachments && existingCustomerArchiveAttachments.length > 0) {
            formData.append('existingCustomerArchiveAttachments', JSON.stringify(existingCustomerArchiveAttachments));
        }
    }

    $('#loading').show();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/TransferNetworkTask/SaveAdd',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("保存成功");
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

    // 行业车必须选择客户名称
    var carType = $("#CarType").val();
    if (carType === "行业车") {
        var customerArchivesId = $("#CustomerArchivesId").val();
        var industryCustomerUnit = $("#IndustryCustomerUnit").val();
        if (!customerArchivesId && !industryCustomerUnit) {
            layer.msg('行业车必须选择客户名称');
            $("#IndustryCustomerUnit").focus();
            return false;
        }
    }

    return true;
}

