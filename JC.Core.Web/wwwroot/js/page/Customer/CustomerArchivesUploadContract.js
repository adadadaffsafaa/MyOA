var selectedFiles = [];

$(document).ready(function () {
    // 初始化日期选择器
    $('#CovenantStartDate').datetimepicker({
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

    $('#CovenantExpireDate').datetimepicker({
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

    // 文件选择事件
    $('#fileInput').change(function () {
        var files = this.files;
        selectedFiles = [];
        $('#selectedFiles').empty();

        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            var fileType = file.name.split('.').pop().toLowerCase();

            // 检查文件类型 - 支持PDF、Word、图片和Excel文件
            var allowedTypes = ['pdf', 'doc', 'docx', 'jpg', 'jpeg', 'png', 'gif', 'bmp', 'xlsx', 'xls'];
            if (allowedTypes.indexOf(fileType) === -1) {
                layer.msg('只支持PDF、Word文档、图片文件(JPG/PNG/GIF/BMP)和Excel文件(XLS/XLSX)格式！');
                continue;
            }

            selectedFiles.push(file);

            var fileItem = $('<div class="file-item" style="margin-bottom: 5px;">' +
                '<span class="file-name">' + file.name + '</span> ' +
                '<span class="file-size">(' + formatFileSize(file.size) + ')</span> ' +
                '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
                '</div>');
            $('#selectedFiles').append(fileItem);
        }
    });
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
    selectedFiles.splice(index, 1);
    updateFileList();
}

// 更新文件列表显示
function updateFileList() {
    $('#selectedFiles').empty();
    for (var i = 0; i < selectedFiles.length; i++) {
        var file = selectedFiles[i];
        var fileItem = $('<div class="file-item" style="margin-bottom: 5px;">' +
            '<span class="file-name">' + file.name + '</span> ' +
            '<span class="file-size">(' + formatFileSize(file.size) + ')</span> ' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeFile(' + i + ')">删除</button>' +
            '</div>');
        $('#selectedFiles').append(fileItem);
    }
}

// 保存合同
function saveContract() {
    if (!validateForm()) {
        return;
    }

    var customerArchivesId = $("#CustomerArchivesId").val();
    var customerUnit = $("#CustomerUnit").val();
    var covenantName = $("#CovenantName").val();
    var covenantStartDate = $("#CovenantStartDate").val();
    var covenantExpireDate = $("#CovenantExpireDate").val();

    // 组装表单数据（包含附件和防伪标记）
    var formData = new FormData();
    var token = $('input[name="__RequestVerificationToken"]').val();
    if (token) {
        formData.append('__RequestVerificationToken', token);
    }

    formData.append('CustomerArchivesId', customerArchivesId);
    formData.append('CustomerUnit', customerUnit);
    formData.append('CovenantName', covenantName);
    formData.append('CovenantStartDate', covenantStartDate);
    formData.append('CovenantExpireDate', covenantExpireDate);

    // 添加文件（以当前已选择列表为准，支持删除后的重新提交）
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/CustomerArchives/SaveContract',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
            if (data.success) {
                layer.msg("合同保存成功");
                //入账完成后关闭当前页面
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        },
        error: function () {
            parent.layer.msg('合同保存失败');
        }
    });
}

// 验证表单
function validateForm() {
    if (common.isEmpty($('#CovenantName').val())) {
        layer.msg('请输入合同名称');
        return false;
    }

    var start = $('#CovenantStartDate').val();
    var end = $('#CovenantExpireDate').val();

    // 先校验是否为空
    if (common.isEmpty(start)) {
        layer.msg('请选择合同开始时间');
        return false;
    }

    if (common.isEmpty(end)) {
        layer.msg('请选择合同截至时间');
        return false;
    }

    // 再校验时间大小关系
    var startDate = new Date(start.replace(/-/g, '/'));
    var endDate = new Date(end.replace(/-/g, '/'));
    if (endDate < startDate) {
        layer.msg('合同截至时间不能小于开始时间');
        return false;
    }

    if (selectedFiles.length === 0) {
        layer.msg('请选择合同附件');
        return false;
    }

    return true;
}
