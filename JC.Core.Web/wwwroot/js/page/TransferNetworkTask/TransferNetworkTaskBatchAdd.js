var customerArchiveFiles = [];
var existingCustomerArchiveAttachments = [];
var selectedCarNums = []; // 已选择的车牌号列表
var validatingCarNums = []; // 正在验证的车牌号列表，防止重复验证

$(document).ready(function () {
    // 默认选择个人车
    $("#CarType").val("个人车");
    initCustomerUnitInput();
    toggleCustomerArchiveUpload();
    initCarNumsSelect();
    // 初始化已选择车牌号显示
    updateCarNumsDisplay();

    // 车类型切换事件
    $("#CarType").change(function () {
        toggleCustomerArchiveUpload();
        initCustomerUnitInput();
        // 清空已选择列表和正在验证列表
        selectedCarNums = [];
        validatingCarNums = [];
        updateCarNumsDisplay();
        // 重新初始化select2
        if ($("#CarNums").data('select2')) {
            $("#CarNums").select2('destroy');
        }
        initCarNumsSelect();
    });

    // 客户名称变化时，重新加载车辆列表
    $("#CustomerUnit, #IndustryCustomerUnit").on('change', function () {
        // 清空已选择列表和正在验证列表
        selectedCarNums = [];
        validatingCarNums = [];
        updateCarNumsDisplay();
        // 重新初始化select2以刷新数据
        if ($("#CarNums").data('select2')) {
            $("#CarNums").select2('destroy');
        }
        initCarNumsSelect();
        // 如果是行业车，加载客户附件
        if ($("#CarType").val() === "行业车") {
            var customerArchivesId = $("#CustomerArchivesId").val();
            if (customerArchivesId) {
                loadCustomerArchiveAttachments(customerArchivesId);
            }
        }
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

// 初始化车辆选择下拉框（select2单选）
function initCarNumsSelect() {
    // 如果已经初始化过，先销毁并移除事件监听器
    if ($("#CarNums").data('select2')) {
        $("#CarNums").off('select2:select'); // 先移除事件监听器
        $("#CarNums").select2('destroy');
    }

    $("#CarNums").select2({
        placeholder: "请选择车辆",
        allowClear: true,
        ajax: {
            url: '/TransferNetworkTask/GetCarNumsByFilter',
            dataType: 'json',
            delay: 250,
            data: function (params) {
                var carType = $("#CarType").val() || '';
                var customerUnit = getCustomerUnit() || '';
                // 个人车填写客户名称后，不过滤该客户的车牌
                if (carType === "个人车") {
                    customerUnit = '';
                }
                return {
                    search: params.term || '',
                    carType: carType,
                    customerUnit: customerUnit,
                    page: params.page || 1
                };
            },
            processResults: function (data, params) {
                // 确保 data 和 data.value 存在
                if (!data || !data.value) {
                    return {
                        results: [],
                        pagination: {
                            more: false
                        }
                    };
                }

                // 确保每个项目都有 id 和 text 属性，并过滤已选择的
                var results = (data.value || []).map(function (item) {
                    if (typeof item === 'string') {
                        return { id: item, text: item };
                    }
                    return {
                        id: item.id || item.Id || '',
                        text: item.text || item.Text || item.id || item.Id || ''
                    };
                }).filter(function (item) {
                    // 过滤掉已选择的车牌号
                    return selectedCarNums.indexOf(item.id) === -1;
                });

                params.page = params.page || 1;
                return {
                    results: results,
                    pagination: {
                        more: (params.page * 20) < (data.total || 0)
                    }
                };
            },
            cache: true
        },
        minimumInputLength: 0
    }).on('select2:select', function (e) {
        // 用户选中车牌号后自动添加
        var selectedCarNum = e.params.data.id;
        if (selectedCarNum && selectedCarNums.indexOf(selectedCarNum) === -1) {
            validateAndAddCarNum(selectedCarNum);
        }
    });
}

// 添加车牌号
function addCarNum() {
    var selectedCarNum = $("#CarNums").val();
    if (!selectedCarNum) {
        layer.msg('请先选择一个车牌号');
        return;
    }

    // 检查是否已存在
    if (selectedCarNums.indexOf(selectedCarNum) !== -1) {
        layer.msg('该车牌号已添加');
        return;
    }

    // 验证车牌号是否存在
    validateAndAddCarNum(selectedCarNum);
}

// 验证并添加车牌号
function validateAndAddCarNum(carNum) {
    // 检查是否已存在
    if (selectedCarNums.indexOf(carNum) !== -1) {
        layer.msg('该车牌号已添加');
        return;
    }

    // 检查是否正在验证中
    if (validatingCarNums.indexOf(carNum) !== -1) {
        layer.msg('该车牌号正在验证中，请稍候');
        return;
    }

    var carType = $("#CarType").val();
    var customerUnit = getCustomerUnit();

    // 个人车不必填写客户名称
    if (carType !== "个人车" && !customerUnit) {
        layer.msg('请先选择客户名称');
        return;
    }

    // 添加到正在验证列表
    validatingCarNums.push(carNum);

    // 验证车牌号是否存在
    $.ajax({
        url: '/TransferNetworkTask/ValidateCarNum',
        type: 'GET',
        data: {
            carNum: carNum,
            carType: carType,
            customerUnit: carType === "个人车" ? '' : customerUnit  // 个人车不过滤客户名称
        },
        success: function (result) {
            // 从正在验证列表中移除
            var validatingIndex = validatingCarNums.indexOf(carNum);
            if (validatingIndex !== -1) {
                validatingCarNums.splice(validatingIndex, 1);
            }

            if (result.success) {
                // 再次检查是否已存在（防止并发问题）
                if (selectedCarNums.indexOf(carNum) === -1) {
                    // 添加车牌号
                    selectedCarNums.push(carNum);
                    updateCarNumsDisplay();
                    // 清空选择框并刷新select2
                    $("#CarNums").val(null).trigger('change');
                    // 重新初始化select2以刷新下拉列表（过滤已选择的）
                    if ($("#CarNums").data('select2')) {
                        $("#CarNums").select2('destroy');
                    }
                    initCarNumsSelect();
                    layer.msg('添加成功');
                } else {
                    layer.msg('该车牌号已添加');
                }
            } else {
                layer.msg(result.message || '车牌号不存在或不匹配');
            }
        },
        error: function () {
            // 从正在验证列表中移除
            var validatingIndex = validatingCarNums.indexOf(carNum);
            if (validatingIndex !== -1) {
                validatingCarNums.splice(validatingIndex, 1);
            }
            layer.msg('验证失败，请重试');
        }
    });
}

// 删除车牌号
function removeCarNum(carNum) {
    var index = selectedCarNums.indexOf(carNum);
    if (index !== -1) {
        selectedCarNums.splice(index, 1);
        updateCarNumsDisplay();
        // 重新初始化select2以刷新下拉列表（使已删除的车牌号重新出现）
        if ($("#CarNums").data('select2')) {
            $("#CarNums").select2('destroy');
        }
        initCarNumsSelect();
        layer.msg('删除成功');
    }
}

// 更新车牌号显示
function updateCarNumsDisplay() {
    var $container = $("#carNumsContainer");
    var $count = $("#selectedCarNumsCount");

    // 更新计数
    if ($count.length > 0) {
        $count.text('(' + selectedCarNums.length + '个)');
    }

    $container.empty();

    if (selectedCarNums.length === 0) {
        $container.html('<div style="color: #999; font-style: italic; text-align: center;">暂无选择的车牌号</div>');
        return;
    }

    selectedCarNums.forEach(function (carNum) {
        var $item = $('<div style="display: inline-block; margin: 5px; padding: 8px 12px; background: #fff; border: 1px solid #ddd; border-radius: 4px; box-shadow: 0 1px 2px rgba(0,0,0,0.1);">' +
            '<span style="margin-right: 10px; font-weight: 500; color: #333;">' + carNum + '</span>' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeCarNum(\'' + carNum.replace(/'/g, "\\'") + '\')" style="padding: 2px 8px;"><i class="fa fa-times"></i> 删除</button>' +
            '</div>');
        $container.append($item);
    });
}

// 批量添加车牌号
function batchAddCarNums() {
    var input = $("#batchCarNumInput").val().trim();
    if (!input) {
        layer.msg('请输入车牌号');
        return;
    }

    // 分割车牌号（支持逗号、换行、空格分隔）
    var carNums = input.split(/[,，\n\r\s]+/).map(function (item) {
        return item.trim();
    }).filter(function (item) {
        return item.length > 0;
    });

    if (carNums.length === 0) {
        layer.msg('未找到有效的车牌号');
        return;
    }

    // 去重
    carNums = carNums.filter(function (item, index) {
        return carNums.indexOf(item) === index;
    });

    // 过滤已存在的
    var newCarNums = carNums.filter(function (carNum) {
        return selectedCarNums.indexOf(carNum) === -1;
    });

    if (newCarNums.length === 0) {
        layer.msg('所有车牌号都已添加');
        $("#batchCarNumInput").val('');
        return;
    }

    // 批量验证并添加
    var carType = $("#CarType").val();
    var customerUnit = getCustomerUnit();

    // 个人车不必填写客户名称
    if (carType !== "个人车" && !customerUnit) {
        layer.msg('请先选择客户名称');
        return;
    }

    // 批量验证车牌号
    $.ajax({
        url: '/TransferNetworkTask/BatchValidateCarNums',
        type: 'POST',
        data: {
            carNumsJson: JSON.stringify(newCarNums),
            carType: carType,
            customerUnit: carType === "个人车" ? '' : customerUnit  // 个人车不过滤客户名称
        },
        success: function (result) {
            // 即使result.success为false，只要dataList存在，也要处理失败信息
            if (result.dataList) {
                var validCarNums = result.dataList.validCarNums || [];
                var failedCarNums = result.dataList.failedCarNums || {};

                // 兼容大小写
                if (!validCarNums || validCarNums.length === 0) {
                    validCarNums = result.dataList.ValidCarNums || [];
                }
                if (!failedCarNums || Object.keys(failedCarNums).length === 0) {
                    failedCarNums = result.dataList.FailedCarNums || {};
                }

                // 添加验证通过的车牌号
                validCarNums.forEach(function (carNum) {
                    if (selectedCarNums.indexOf(carNum) === -1) {
                        selectedCarNums.push(carNum);
                    }
                });

                updateCarNumsDisplay();
                $("#batchCarNumInput").val('');

                // 重新初始化select2以刷新下拉列表（过滤已选择的）
                if ($("#CarNums").data('select2')) {
                    $("#CarNums").select2('destroy');
                }
                initCarNumsSelect();

                var validatedCount = validCarNums.length;
                var failedCount = 0;
                var failedMsgParts = [];

                // 处理失败的车牌号
                for (var errorMsg in failedCarNums) {
                    if (failedCarNums.hasOwnProperty(errorMsg)) {
                        var carNums = failedCarNums[errorMsg] || [];
                        if (carNums.length > 0) {
                            failedCount += carNums.length;
                            failedMsgParts.push(errorMsg + ': ' + carNums.join(', '));
                        }
                    }
                }

                var message = '批量添加完成。成功: ' + validatedCount + ' 个';
                if (failedCount > 0) {
                    message += '，失败: ' + failedCount + ' 个';
                    if (failedMsgParts.length > 0) {
                        var failedMsg = failedMsgParts.join('; ');
                        // 如果错误信息太长，只显示前3条
                        if (failedMsgParts.length > 3) {
                            var shownMsg = failedMsgParts.slice(0, 3).join('; ');
                            failedMsg = shownMsg + '（还有 ' + (failedMsgParts.length - 3) + ' 种错误）';
                        }
                        layer.msg(message + '\n' + failedMsg, { time: 5000 });
                    } else {
                        layer.msg(message);
                    }
                } else {
                    layer.msg(message);
                }
            } else {
                layer.msg(result.message || '批量验证失败');
            }
        },
        error: function () {
            layer.msg('批量验证失败，请重试');
        }
    });
}

// 获取客户名称
function getCustomerUnit() {
    var carType = $("#CarType").val();
    if (carType === "个人车") {
        return $("#CustomerUnit").val() || "";
    } else {
        var selectedData = $("#IndustryCustomerUnit").select2("data");
        if (selectedData && selectedData.length > 0) {
            return selectedData[0].text || "";
        }
        return "";
    }
}

// 加载车辆列表
function loadCarNums() {
    // 清空当前选择
    $("#CarNums").val(null).trigger('change');
    // 清空已选择列表和正在验证列表
    selectedCarNums = [];
    validatingCarNums = [];
    updateCarNumsDisplay();
}

// 打开批量上传车辆资料页面
function openBatchUpload() {
    parent.layer.open({
        title: "批量上传车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/BatchUpload'],
        area: ['80%', '95%'],
        closeBtn: 1,
        end: function () {
            // 上传完成后，刷新车辆列表
            loadCarNums();
        }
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
                '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3gd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';">' :
                '<div style="width:80px;height:80px;display:flex;align-items:center;justify-content:center;background:#f5f5f5;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;"><i class="fa fa-file" style="font-size:32px;color:#999;"></i></div>') +
            '<div style="flex:1;min-width:0;">' +
            '<div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + displayName.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</div>' +
            '<div style="font-size:12px;color:#999;margin-bottom:4px;">' + (displaySize > 0 ? formatFileSize(displaySize) : '未知大小') + '</div>' +
            '<div style="font-size:12px;color:#409eff;">(客户公共附件)</div>' +
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewCustomerArchiveFile(\'' + (filePath || '').replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadCustomerArchiveFile(\'' + (filePath || '').replace(/'/g, "\\'") + '\', \'' + displayName.replace(/'/g, "\\'") + '\')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeExistingCustomerArchiveFile(' + i + ')">删除</button> ' +
            '</div>' +
            '</div>');
        $container.append(fileItem);
        appendedCount++;
    }
}

// 查看客户档案文件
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

// 下载客户档案文件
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

// 删除已存在的客户档案文件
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

// 更新客户档案文件列表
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

// 删除新选择的客户档案文件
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
    bytes = parseInt(bytes) || 0;
    if (bytes === 0) return '0 Bytes';
    var k = 1024;
    var sizes = ['Bytes', 'KB', 'MB', 'GB'];
    var i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

// 保存批量下单
function saveBatchAdd() {
    if (!validateForm()) {
        return;
    }

    var formData = new FormData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    var carType = $("#CarType").val();
    var customerUnit = getCustomerUnit();
    var contactNumber = $("#ContactNumber").val();
    var remarks = $("#Remarks").val();
    var carNums = selectedCarNums; // 使用已选择的车牌号数组

    if (!carNums || carNums.length === 0) {
        layer.msg('请至少选择一辆车');
        return;
    }

    formData.append('CarType', carType || '个人车');
    formData.append('CustomerUnit', customerUnit || '');
    formData.append('ContactNumber', contactNumber || '');
    formData.append('Remarks', remarks || '');
    formData.append('CustomerArchivesId', $("#CustomerArchivesId").val() || '');

    // 添加车辆列表（JSON字符串）
    formData.append('CarNums', JSON.stringify(carNums));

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
    $('#btnBatchAdd').prop('disabled', true);

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/TransferNetworkTask/BatchSaveAdd',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            $('#loading').hide();
            $('#btnBatchAdd').prop('disabled', false);
            if (data.success) {
                layer.msg("批量下单成功，共创建 " + (data.data && data.data.successCount ? data.data.successCount : 0) + " 个转网任务");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
                // 刷新列表页
                if (parent.$("#table_list").length > 0) {
                    parent.$("#table_list").trigger("reloadGrid");
                }
            } else {
                layer.msg(data.message || '批量下单失败');
            }
        },
        error: function () {
            $('#loading').hide();
            $('#btnBatchAdd').prop('disabled', false);
            parent.layer.msg('批量下单失败');
        }
    });
}

// 验证表单
function validateForm() {
    var carType = $('#CarType').val();
    if (!carType) {
        layer.msg('请选择车类型');
        return false;
    }

    // 个人车客户名称不是必填项
    var customerUnit = getCustomerUnit();
    if (carType !== "个人车" && !customerUnit) {
        layer.msg('请选择或输入客户名称');
        return false;
    }

    if (!selectedCarNums || selectedCarNums.length === 0) {
        layer.msg('请至少选择一辆车');
        return false;
    }

    return true;
}

