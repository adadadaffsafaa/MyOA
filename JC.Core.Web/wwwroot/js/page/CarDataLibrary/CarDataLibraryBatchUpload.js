var selectedFiles = [];
var folderStructure = {}; // 存储文件夹结构 { "车牌号": [文件列表] }
var carNumMapping = {}; // 存储车牌号映射 { "原始车牌号": "编辑后的车牌号" }
var contactNumberMapping = {}; // 存储联系电话映射 { "原始车牌号": "联系电话" }
var customerArchiveFiles = [];
var existingCustomerArchiveAttachments = []; // 已存在的客户公共附件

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

// 初始化客户名称输入框
function initCustomerUnitInput() {
    var carType = $("#CarType").val();
    var $customerUnit = $("#CustomerUnit");
    var $industryCustomerUnit = $("#IndustryCustomerUnit");
    var $customerTip = $("#customerTip");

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
                // 清空客户公共附件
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

// 处理文件夹结构，根据二级文件夹名称分组文件
function processFolderStructure(files) {
    folderStructure = {};
    selectedFiles = [];
    carNumMapping = {}; // 重置车牌号映射
    contactNumberMapping = {}; // 重置联系电话映射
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

    // 初始化车牌号映射和联系电话映射（如果之前没有编辑过，使用原始车牌号）
    for (var carNum in folderStructure) {
        if (!carNumMapping[carNum]) {
            carNumMapping[carNum] = carNum;
        }
        if (!contactNumberMapping[carNum]) {
            contactNumberMapping[carNum] = '';
        }
    }

    for (var carNum in folderStructure) {
        var files = folderStructure[carNum];
        var fileCount = files.length;
        var totalSize = 0;
        for (var i = 0; i < files.length; i++) {
            totalSize += files[i].size;
        }

        // 使用映射后的车牌号（如果已编辑）或原始车牌号
        var displayCarNum = carNumMapping[carNum] || carNum;
        var displayContactNumber = contactNumberMapping[carNum] || '';

        var $folderItem = $('<div class="folder-item" data-original-carnum="' + escapeHtml(carNum) + '" style="position:relative;">' +
            '<div style="display:flex;align-items:center;margin-bottom:8px;flex-wrap:wrap;gap:10px;">' +
            '<div style="display:flex;align-items:center;flex:1;min-width:300px;">' +
            '<i class="fa fa-folder" style="margin-right:8px;color:#409eff;"></i>' +
            '<label style="margin-right:8px;font-weight:bold;min-width:60px;">车牌号：</label>' +
            '<input type="text" class="form-control car-num-input" value="' + escapeHtml(displayCarNum) + '" ' +
            'data-original="' + escapeHtml(carNum) + '" ' +
            'style="max-width:200px;display:inline-block;" ' +
            'placeholder="请输入车牌号" ' +
            'title="可以编辑车牌号" />' +
            '</div>' +
            '<div style="display:flex;align-items:center;flex:1;min-width:300px;">' +
            '<label style="margin-right:8px;font-weight:bold;min-width:80px;">联系电话：</label>' +
            '<input type="text" class="form-control contact-number-input" value="' + escapeHtml(displayContactNumber) + '" ' +
            'data-original-carnum="' + escapeHtml(carNum) + '" ' +
            'style="max-width:200px;display:inline-block;" ' +
            'placeholder="请输入联系电话" />' +
            '</div>' +
            '<div style="display:flex;align-items:center;margin-left:auto;">' +
            '<button type="button" class="btn btn-xs btn-danger remove-folder-btn" ' +
            'data-original-carnum="' + escapeHtml(carNum) + '" ' +
            'title="删除此车牌文件夹">' +
            '<i class="fa fa-trash"></i> 删除' +
            '</button>' +
            '</div>' +
            '</div>' +
            '<div class="file-count" style="font-size:12px;color:#999;margin-top:4px;">' +
            '文件数量: ' + fileCount + ' 个，总大小: ' + formatFileSize(totalSize) +
            '</div>' +
            '</div>');
        $folderList.append($folderItem);
    }

    // 绑定车牌号输入框的change和blur事件
    $('.car-num-input').off('change blur').on('change blur', function () {
        var $input = $(this);
        var originalCarNum = $input.data('original');
        var newCarNum = $input.val().trim();

        // 更新映射
        if (newCarNum) {
            carNumMapping[originalCarNum] = newCarNum;
        } else {
            // 如果清空，恢复为原始车牌号
            carNumMapping[originalCarNum] = originalCarNum;
            $input.val(originalCarNum);
        }
    });

    // 绑定联系电话输入框的change和blur事件
    $('.contact-number-input').off('change blur').on('change blur', function () {
        var $input = $(this);
        var originalCarNum = $input.data('original-carnum');
        var contactNumber = $input.val().trim();
        contactNumberMapping[originalCarNum] = contactNumber;
    });

    // 绑定批量填充联系电话按钮
    $('#btnBatchFillContactNumber').off('click').on('click', function () {
        var batchContactNumber = $('#batchContactNumber').val().trim();
        if (!batchContactNumber) {
            layer.msg('请输入联系电话');
            return;
        }

        // 填充所有联系电话输入框
        $('.contact-number-input').each(function () {
            var $input = $(this);
            var originalCarNum = $input.data('original-carnum');
            $input.val(batchContactNumber);
            contactNumberMapping[originalCarNum] = batchContactNumber;
        });

        layer.msg('已批量填充 ' + Object.keys(folderStructure).length + ' 个车牌号的联系电话');
    });

    // 绑定删除文件夹按钮
    $('.remove-folder-btn').off('click').on('click', function () {
        var $btn = $(this);
        var originalCarNum = $btn.data('original-carnum');
        var displayCarNum = carNumMapping[originalCarNum] || originalCarNum;

        layer.confirm('确定要删除车牌号 "' + displayCarNum + '" 的文件夹吗？删除后将不会上传该车牌号的资料。', {
            icon: 3,
            title: '确认删除'
        }, function (confirmIndex) {
            removeFolderItem(originalCarNum);
            layer.close(confirmIndex);
        });
    });

    layer.msg('已识别 ' + folderCount + ' 个车牌号，共 ' + selectedFiles.length + ' 个文件，您可以编辑车牌号或删除不需要的文件夹');
}

// 删除文件夹项
function removeFolderItem(originalCarNum) {
    if (!folderStructure[originalCarNum]) {
        return;
    }

    // 获取该车牌号对应的文件列表
    var filesToRemove = folderStructure[originalCarNum];

    // 从 selectedFiles 中删除这些文件
    for (var i = selectedFiles.length - 1; i >= 0; i--) {
        var file = selectedFiles[i];
        var found = false;
        for (var j = 0; j < filesToRemove.length; j++) {
            if (file === filesToRemove[j] ||
                (file.name === filesToRemove[j].name && file.size === filesToRemove[j].size)) {
                found = true;
                break;
            }
        }
        if (found) {
            selectedFiles.splice(i, 1);
        }
    }

    // 从 folderStructure 中删除该车牌号
    delete folderStructure[originalCarNum];

    // 从映射中删除
    delete carNumMapping[originalCarNum];
    delete contactNumberMapping[originalCarNum];

    // 重新显示文件夹结构
    displayFolderStructure();

    // 如果删除后没有文件夹了，隐藏文件夹结构区域
    if (Object.keys(folderStructure).length === 0) {
        $('#folderStructure').hide();
        layer.msg('已删除所有文件夹');
    } else {
        layer.msg('已删除车牌号文件夹');
    }
}

// 显示已存在的客户公共附件
function displayExistingCustomerArchiveAttachments() {
    var $container = $("#existingCustomerArchiveFileList");
    if ($container.length === 0) return;

    $container.empty();
    if (!existingCustomerArchiveAttachments || existingCustomerArchiveAttachments.length === 0) {
        return;
    }

    for (var i = 0; i < existingCustomerArchiveAttachments.length; i++) {
        var attachment = existingCustomerArchiveAttachments[i];
        if (!attachment) continue;

        var displayName = attachment.FileName || attachment.fileName || '';
        var displaySize = attachment.FileSize || attachment.fileSize || 0;
        var filePath = attachment.FilePath || attachment.filePath || '';

        if (!filePath && !displayName) continue;

        if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            filePath = '/' + filePath;
        }

        var fullPath = filePath;
        if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
            fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
        }

        var isImage = filePath && filePath.match(/\.(jpg|jpeg|png|gif|bmp)$/i);
        var fileItem = $('<div class="file-item" style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">' +
            (isImage ?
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
    }
}

// 查看客户档案文件（统一使用 FilePreviewer）
function viewCustomerArchiveFile(filePath, fileName) {
    if (filePath && !filePath.startsWith('/') && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        filePath = '/' + filePath;
    }
    var fullPath = filePath;
    if (filePath && !filePath.startsWith('http://') && !filePath.startsWith('https://')) {
        fullPath = window.location.origin + (filePath.startsWith('/') ? filePath : '/' + filePath);
    }
    FilePreviewer.preview(fullPath, fileName);
}

// 下载客户档案文件
function downloadCustomerArchiveFile(filePath, fileName) {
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

// 删除已存在的客户公共附件
function removeExistingCustomerArchiveFile(index) {
    var attachment = existingCustomerArchiveAttachments[index];
    var fileName = attachment ? (attachment.FileName || attachment.fileName || '') : '';
    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        existingCustomerArchiveAttachments.splice(index, 1);
        displayExistingCustomerArchiveAttachments();
        layer.close(confirmIndex);
    });
}

// 更新客户档案文件列表显示
function updateCustomerArchiveFileList() {
    $("#customerArchiveFileList .file-item").each(function () {
        var previewUrl = $(this).data('preview-url');
        if (previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) { }
        }
    });
    $("#customerArchiveFileList").empty();
    if (!customerArchiveFiles || customerArchiveFiles.length === 0) return;

    for (var i = 0; i < customerArchiveFiles.length; i++) {
        var file = customerArchiveFiles[i];
        if (!file || !file.name) continue;

        var previewUrl = null;
        var isImageByType = file.type && file.type.match(/^image\//);
        var isImageByExt = file.name && file.name.match(/\.(jpg|jpeg|png|gif|bmp)$/i);
        var isImage = isImageByType || isImageByExt;

        if (isImage) {
            try {
                previewUrl = URL.createObjectURL(file);
            } catch (e) {
                isImage = false;
            }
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
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeCustomerArchiveFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');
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
    $("#customerArchiveFileList .file-item").each(function () {
        var $item = $(this);
        var previewUrl = $item.data('preview-url');
        var itemIndex = $item.find('button[onclick*="removeCustomerArchiveFile(' + index + ')"]').length > 0;
        if (itemIndex && previewUrl) {
            try {
                URL.revokeObjectURL(previewUrl);
            } catch (e) { }
        }
    });
    layer.confirm('确定要删除客户公共附件"' + fileName + '"吗？', {
        icon: 3,
        title: '确认删除'
    }, function (confirmIndex) {
        customerArchiveFiles.splice(index, 1);
        updateCustomerArchiveFileList();
        layer.close(confirmIndex);
    });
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

    // 行业车必须选择客户名称
    var carType = $("#CarType").val();
    if (carType === "行业车") {
        var customerArchivesId = $("#CustomerArchivesId").val();
        var industryCustomerUnit = $("#IndustryCustomerUnit").val();
        if (!customerArchivesId && !industryCustomerUnit) {
            layer.msg('行业车必须选择客户名称');
            $("#IndustryCustomerUnit").focus();
            return;
        }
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

        // 添加车牌号映射信息（JSON字符串）
        formData.append('carNumMapping', JSON.stringify(carNumMapping));

        // 添加联系电话映射信息（JSON字符串）
        formData.append('contactNumberMapping', JSON.stringify(contactNumberMapping));

        // 添加车类型、客户名称等信息
        var carType = $("#CarType").val();
        var customerUnit = $("#CustomerUnit").val();
        var customerArchivesId = $("#CustomerArchivesId").val();
        formData.append('CarType', carType || '个人车');
        formData.append('CustomerUnit', customerUnit || '');
        formData.append('CustomerArchivesId', customerArchivesId || '');

        // 添加客户公共附件文件
        for (var i = 0; i < customerArchiveFiles.length; i++) {
            formData.append('customerArchiveFiles', customerArchiveFiles[i]);
        }

        // 添加已存在的客户公共附件信息（JSON字符串）
        formData.append('existingCustomerArchiveAttachments', JSON.stringify(existingCustomerArchiveAttachments));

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
                    // 后端返回的message已经包含了完整的提示信息，直接使用
                    var message = data.message || '批量上传成功';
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

