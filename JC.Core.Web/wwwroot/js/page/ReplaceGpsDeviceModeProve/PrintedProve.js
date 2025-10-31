$(document).ready(function () {
    initializePdfCheckboxes();

    $('input[type="checkbox"]').change(function () {
        updatePdfPreview($(this));
    });
});

// 仅针对三个PDF
function initializePdfCheckboxes() {
    var fileFields = [
        { checkbox: '#carOwnerPdf', field: 'CarOwnerAllyProveUrlAddress', preview: '#carOwnerPdfPreview' },
        { checkbox: '#carrierPdf', field: 'CarrierAllyProveUrlAddress', preview: '#carrierPdfPreview' },
        { checkbox: '#regulatoryAuthorityPdf', field: 'RegulatoryAuthorityAllyProveUrlAddress', preview: '#regulatoryAuthorityPdfPreview' }
    ];

    fileFields.forEach(function (item) {
        var fileUrl = $('#' + item.field).val();
        if (fileUrl && fileUrl.trim() !== '') {
            $(item.checkbox).prop('disabled', false);
            updatePdfPreview($(item.checkbox));
        } else {
            $(item.checkbox).prop('disabled', true);
            $(item.checkbox).closest('.file-checkbox').addClass('disabled');
        }
    });
}

function updatePdfPreview(checkbox) {
    var fieldName = checkbox.val();
    var previewDiv = checkbox.attr('id') + 'Preview';
    var fileUrl = $('#' + fieldName).val();

    if (checkbox.is(':checked') && fileUrl && fileUrl.trim() !== '') {
        var fullUrl = window.location.origin + fileUrl;
        // 简要预览信息（PDF不内嵌预览，仅展示链接）
        $('#' + previewDiv).html('<p>PDF地址: ' + fileUrl + '</p>');
        $('#' + previewDiv).show();
    } else {
        $('#' + previewDiv).hide();
    }
}

function printSelectedPdfs() {

    var selected = [];
    var fileFields = [
        { checkbox: '#carOwnerPdf', field: 'CarOwnerAllyProveUrlAddress', name: '车主联PDF证明' },
        { checkbox: '#carrierPdf', field: 'CarrierAllyProveUrlAddress', name: '运营商联PDF证明' },
        { checkbox: '#regulatoryAuthorityPdf', field: 'RegulatoryAuthorityAllyProveUrlAddress', name: '主管部门联PDF证明' }
    ];

    fileFields.forEach(function (item) {
        if ($(item.checkbox).is(':checked')) {
            var url = $('#' + item.field).val();
            if (url && url.trim() !== '') {
                selected.push(url);
            }
        }
    });

    if (selected.length === 0) {
        layer.msg('请选择要打印的PDF');
        return;
    }

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ReplaceGpsDeviceModeProve/SavePrintFiles',	//这是后端接口的url
        data: { id: $('#Id').val() },
        success: function (data) {
        },
    });

    // 逐个打印PDF文件
    selected.forEach(function (fileUrl, index) {
        var fullUrl = window.location.origin + fileUrl;

        // 创建隐藏的iframe来加载PDF并触发打印
        var iframe = document.createElement('iframe');
        iframe.style.position = 'fixed';
        iframe.style.right = '0';
        iframe.style.bottom = '0';
        iframe.style.width = '0';
        iframe.style.height = '0';
        iframe.style.border = '0';
        iframe.style.visibility = 'hidden';

        iframe.onload = function () {
            try {
                // 延迟一点时间确保PDF完全加载
                setTimeout(function () {
                    iframe.contentWindow.focus();
                    iframe.contentWindow.print();
                    // 移除自动关闭iframe的代码，让打印对话框保持打开状态
                }, 500);
            } catch (e) {
                // 如果iframe打印失败，回退到新窗口打开
                console.warn('iframe打印失败，回退到新窗口:', e);
                window.open(fullUrl, '_blank');
                if (iframe && iframe.parentNode) {
                    iframe.parentNode.removeChild(iframe);
                }
            }
        };

        iframe.onerror = function () {
            // 如果加载失败，回退到新窗口打开
            window.open(fullUrl, '_blank');
            if (iframe && iframe.parentNode) {
                iframe.parentNode.removeChild(iframe);
            }
        };

        iframe.src = fullUrl;
        document.body.appendChild(iframe);
    });
}

function selectAllFiles() {
    $('input[type="checkbox"]:not(:disabled)').prop('checked', true).trigger('change');
}

function clearAllFiles() {
    $('input[type="checkbox"]').prop('checked', false).trigger('change');
}