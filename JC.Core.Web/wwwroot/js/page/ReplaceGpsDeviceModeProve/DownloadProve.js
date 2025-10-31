$(document).ready(function () {
    // 初始化文件预览
    initializeFilePreviews();

    // 绑定复选框变化事件
    $('input[type="checkbox"]').change(function () {
        updateFilePreview($(this));
    });
});

// 初始化文件预览
function initializeFilePreviews() {
    var fileFields = [
        { checkbox: '#carOwnerPdf', field: 'CarOwnerAllyProveUrlAddress', preview: '#carOwnerPdfPreview' },
        { checkbox: '#carrierPdf', field: 'CarrierAllyProveUrlAddress', preview: '#carrierPdfPreview' },
        { checkbox: '#regulatoryAuthorityPdf', field: 'RegulatoryAuthorityAllyProveUrlAddress', preview: '#regulatoryAuthorityPdfPreview' },
        { checkbox: '#carOwnerImage', field: 'CarOwnerAllyImageUrlAddress', preview: '#carOwnerImagePreview' },
        { checkbox: '#carrierImage', field: 'CarrierAllyImageUrlAddress', preview: '#carrierImagePreview' },
        { checkbox: '#regulatoryAuthorityImage', field: 'RegulatoryAuthorityAllyImageUrlAddress', preview: '#regulatoryAuthorityImagePreview' }
    ];

    fileFields.forEach(function (item) {
        var fileUrl = $('#' + item.field).val();
        if (fileUrl && fileUrl.trim() !== '') {
            $(item.checkbox).prop('disabled', false);
            updateFilePreview($(item.checkbox));
        } else {
            $(item.checkbox).prop('disabled', true);
            $(item.checkbox).closest('.file-checkbox').addClass('disabled');
        }
    });
}

// 更新文件预览
function updateFilePreview(checkbox) {
    var fieldName = checkbox.val();
    var previewDiv = checkbox.attr('id') + 'Preview';
    var fileUrl = $('#' + fieldName).val();

    if (checkbox.is(':checked') && fileUrl && fileUrl.trim() !== '') {
        var fullUrl = window.location.origin + fileUrl;
        var fileExtension = fileUrl.split('.').pop().toLowerCase();

        if (['jpg', 'jpeg', 'png', 'gif', 'bmp'].includes(fileExtension)) {
            $('#' + previewDiv).html('<img src="' + fullUrl + '" alt="文件预览" style="max-width: 200px; max-height: 200px;">');
        } else {
            $('#' + previewDiv).html('<p>文件类型: ' + fileExtension.toUpperCase() + '</p><p>文件地址: ' + fileUrl + '</p>');
        }
        $('#' + previewDiv).show();
    } else {
        $('#' + previewDiv).hide();
    }
}

// 下载选中的文件
function downloadSelectedFiles() {
    var selectedFiles = [];
    var fileFields = [
        { checkbox: '#carOwnerPdf', field: 'CarOwnerAllyProveUrlAddress', name: '车主联PDF证明' },
        { checkbox: '#carrierPdf', field: 'CarrierAllyProveUrlAddress', name: '运营商联PDF证明' },
        { checkbox: '#regulatoryAuthorityPdf', field: 'RegulatoryAuthorityAllyProveUrlAddress', name: '主管部门联PDF证明' },
        { checkbox: '#carOwnerImage', field: 'CarOwnerAllyImageUrlAddress', name: '车主联图片' },
        { checkbox: '#carrierImage', field: 'CarrierAllyImageUrlAddress', name: '运营商联图片' },
        { checkbox: '#regulatoryAuthorityImage', field: 'RegulatoryAuthorityAllyImageUrlAddress', name: '主管部门联图片' }
    ];

    fileFields.forEach(function (item) {
        if ($(item.checkbox).is(':checked')) {
            var fileUrl = $('#' + item.field).val();
            if (fileUrl && fileUrl.trim() !== '') {
                selectedFiles.push({
                    field: item.field,
                    url: fileUrl,
                    name: item.name
                });
            }
        }
    });

    if (selectedFiles.length === 0) {
        layer.msg('请选择要下载的文件');
        return;
    }

    if (selectedFiles.length === 1) {
        // 单个文件直接下载
        var fileUrl = selectedFiles[0].url;
        var fullUrl = window.location.origin + fileUrl;
        var link = document.createElement('a');
        link.href = fullUrl;
        link.download = selectedFiles[0].name + '.' + fileUrl.split('.').pop();
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    } else {
        // 多个文件使用压缩包下载
        var fileFields = selectedFiles.map(function (file) {
            return file.field;
        }).join(',');

        var downloadUrl = '/ReplaceGpsDeviceModeProve/DownloadSelectedFiles?id=' + $('#Id').val() + '&fileFields=' + fileFields;
        window.open(downloadUrl, '_blank');
    }
}

// 全选文件
function selectAllFiles() {
    $('input[type="checkbox"]:not(:disabled)').prop('checked', true).trigger('change');
}

// 全不选文件
function clearAllFiles() {
    $('input[type="checkbox"]').prop('checked', false).trigger('change');
}