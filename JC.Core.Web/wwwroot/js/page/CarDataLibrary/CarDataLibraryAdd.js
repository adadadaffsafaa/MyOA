var selectedFile = null;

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
    var remarks = $("#Remarks").val();
    formData.append('CarNum', carNum);
    formData.append('Remarks', remarks);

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

    if (selectedFiles.length === 0) {
        layer.msg('请选择附件');
        return false;
    }

    return true;
}