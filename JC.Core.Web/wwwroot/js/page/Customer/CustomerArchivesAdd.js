var selectedFiles = [];

// 表单验证和提交
$("#btnAddSave").click(function () {
    var isIntention = $("input:radio[name='IsIntention']:checked").val();

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户单位不能为空");
        return false;
    }

    var customerType = $("#CustomerType").val();
    if (common.isEmpty(customerType)) {
        layer.msg("客户类型不能为空");
        return false;
    }

    var principal = $("#Principal").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (isIntention == "False" && common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSigner = $("#FirstSigner").val();
    if (isIntention == "False" && common.isEmpty(firstSigner)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (isIntention == "False" && common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

    var nextFollowRemindTerm = $("#NextFollowRemindTerm").val();
    if (common.isEmpty(nextFollowRemindTerm)) {
        layer.msg("下次跟进提醒的期限不能为空");
        return false;
    } else if (parseInt(nextFollowRemindTerm) < 0) {
        layer.msg("下次跟进提醒的期限不能小于零");
        return false;
    } else if (parseInt(nextFollowRemindTerm) == 0) {
        layer.msg("下次跟进提醒的期限不能等于零");
        return false;
    }

    var address = $("#Address").val();
    if (common.isEmpty(address)) {
        layer.msg("地址不能为空");
        return false;
    }

    CustomerArchivesAdd();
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

    // 文件选择事件
    $('#fileInput').change(function () {
        var files = this.files;
        handleFilesSelection(Array.prototype.slice.call(files));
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

    // 初始化select2
    $('#BelongingBusiness').select2({
        placeholder: "请选择所属业务员",
        allowClear: true,
        ajax: {
            url: '/TypeGroup/GetTypes_User',
            dataType: 'json'
        }
    });

    $("#BelongingBusiness").on("change", function (e) {
        var belongingBusinessId = $(this).val();
        if (!common.isEmpty(belongingBusinessId)) {
            $("#BelongingBusinessId").val(belongingBusinessId);
            $("#BelongingBusinessExt").val($("#BelongingBusiness").select2("data")[0].text);
        }
        else {
            $("#BelongingBusinessId").val("");
            $("#BelongingBusinessExt").val("");
        }
    });

    $('#FirstSigner').select2({
        placeholder: "请选择第一签约人",
        allowClear: true,
        ajax: {
            url: '/TypeGroup/GetTypes_User',
            dataType: 'json'
        }
    });

    $("#FirstSigner").on("change", function (e) {
        var firstSignerId = $(this).val();
        if (!common.isEmpty(firstSignerId)) {
            $("#FirstSignerId").val(firstSignerId);
            $("#FirstSignerExt").val($("#FirstSigner").select2("data")[0].text);
        }
        else {
            $("#FirstSignerId").val("");
            $("#FirstSignerExt").val("");
        }
    });

    // 初始化日期选择器
    $('#FirstSigningTime').datetimepicker({
        format: 'yyyy-mm-dd',
        language: 'zh-CN',
        weekStart: 1,
        todayBtn: 1,
        autoclose: 1,
        todayHighlight: 1,
        startView: 2,
        minView: 2,
        forceParse: 0
    });

    $('#ContractStartDate').datetimepicker({
        format: 'yyyy-mm-dd',
        language: 'zh-CN',
        weekStart: 1,
        todayBtn: 1,
        autoclose: 1,
        todayHighlight: 1,
        startView: 2,
        minView: 2,
        forceParse: 0
    });

    $('#ContractExpireDate').datetimepicker({
        format: 'yyyy-mm-dd',
        language: 'zh-CN',
        weekStart: 1,
        todayBtn: 1,
        autoclose: 1,
        todayHighlight: 1,
        startView: 2,
        minView: 2,
        forceParse: 0
    });

    // 初始化bsSuggest
    $("#BelongingBusiness").bsSuggest({
        allowNoKeyword: true,
        multiWord: true,
        showHeader: true,
        effectiveFieldsAlias: { typeName: "所属业务员" },
        effectiveFields: ["typeName"],
        getDataMethod: "url",
        url: "/TypeGroup/GetTypes_UserExt",
        idField: "typeCode",
        keyField: "typeName"
    }).on('onSetSelectValue', function (e, data) {

    }).on('onUnsetSelectValue', function () {

    });

    $("#CustomerType").bsSuggest({
        allowNoKeyword: true,
        multiWord: true,
        showHeader: true,
        effectiveFieldsAlias: { typeName: "客户类别" },
        effectiveFields: ["typeName"],
        getDataMethod: "url",
        url: "/Type/GetTypeListWithTypeCode?typeGroupCode=UserType&typeGroupName=",
        idField: "typeCode",
        keyField: "typeName"
    }).on('onSetSelectValue', function (e, data) {

    }).on('onUnsetSelectValue', function () {

    });

    // 返回按钮
    $("#btnBack").bind("click", function (e) {
        parent.layer.closeAll();
    });
});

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
            '</div>' +
            '<div style="display:flex;gap:6px;margin-left:12px;">' +
            '<button type="button" class="btn btn-xs btn-info" onclick="viewNewFile(' + i + ')">查看</button> ' +
            '<button type="button" class="btn btn-xs btn-success" onclick="downloadNewFile(' + i + ')">下载</button> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
            '</div>' +
            '</div>');

        // 存储 previewUrl，以便在删除文件时清理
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

    // 清理预览 URL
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

// 查看新选择的文件（支持缩放、旋转）
function viewNewFile(index) {
    var file = selectedFiles[index];
    if (!file) return;

    var url = URL.createObjectURL(file);
    var isImage = file.type && file.type.match(/^image\//);

    if (isImage) {
        // 图片使用弹窗查看（支持缩放、旋转）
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
        // 其他文件类型，尝试打开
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

// 初始化图片查看器（支持缩放、旋转）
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

// 保存函数，支持文件上传
function CustomerArchivesAdd() {
    var formData = new FormData();
    var form = $('#FromAddCustomerArchives')[0];

    // 添加表单字段
    $(form).find('input, select, textarea').each(function () {
        var $field = $(this);
        var name = $field.attr('name');
        var type = $field.attr('type');

        if (name && type !== 'file' && type !== 'button' && type !== 'submit') {
            if (type === 'checkbox' || type === 'radio') {
                if ($field.is(':checked')) {
                    formData.append(name, $field.val());
                }
            } else {
                formData.append(name, $field.val() || '');
            }
        }
    });

    // 添加文件（如果有）
    if (selectedFiles.length > 0) {
        for (var i = 0; i < selectedFiles.length; i++) {
            formData.append('files', selectedFiles[i]);
        }
    }

    // 添加防伪标记
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    $('#loading').show();

    $.ajax({
        url: '/CustomerArchives/Add',
        type: 'POST',
        data: formData,
        processData: false,
        contentType: false,
        success: function (result) {
            $('#loading').hide();
            if (result == "exist") {
                layer.msg("该客户单位已存在，不允许再次提交保存");
            } else if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
        error: function () {
            $('#loading').hide();
            parent.layer.msg('添加失败！');
        }
    });
}

