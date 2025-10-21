var selectedFile = null;


$(document).ready(function () {
    // 文件选择事件
    $('#fileInput').change(function () {
        var files = this.files;
        selectedFiles = [];
        $('#selectedFiles').empty();

        for (var i = 0; i < files.length; i++) {
            var file = files[i];
            var fileType = file.name.split('.').pop().toLowerCase();

            // 检查文件类型 - 支持PDF、Word、图片和Excel文件
            var allowedTypes = ['jpg', 'jpeg', 'png', 'gif', 'bmp'];
            if (allowedTypes.indexOf(fileType) === -1) {
                layer.msg('只支持图片文件(JPG/PNG/GIF/BMP)格式！');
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
    formData.append('CarNum', carNum);

    // 添加文件（以当前已选择列表为准，支持删除后的重新提交）
    for (var i = 0; i < selectedFiles.length; i++) {
        formData.append('files', selectedFiles[i]);
    }

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/CarDataLibrary/SaveAdd',
        data: formData,
        processData: false,
        contentType: false,
        success: function (data) {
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

    // 验证车牌号格式（简单验证）
    var carNumPattern = /^[京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领A-Z]{1}[A-Z]{1}[A-Z0-9]{4}[A-Z0-9挂学警港澳]{1}$/;
    if (!carNumPattern.test(carNum)) {
        layer.msg('请输入正确的车牌号格式');
        $('#CarNum').focus();
        return false;
    }

    if (selectedFiles.length === 0) {
        layer.msg('请选择合同附件');
        return false;
    }

    return true;
}