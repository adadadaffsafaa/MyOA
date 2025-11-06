// 转网任务查看详情页面JS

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

// 加载车辆资料库附件
function loadCarDataLibraryAttachments() {
    var carNum = $('#CarNum').val();
    if (!carNum) {
        $('#attachmentsList').html('<div style="color:#999;">暂无附件</div>');
        return;
    }

    $.ajax({
        url: '/TransferNetworkTask/GetCarDataLibraryAttachments',
        type: 'GET',
        data: { carNum: carNum },
        success: function (result) {
            if (result.success && result.data) {
                displayAttachments(result.data);
            } else {
                $('#attachmentsList').html('<div style="color:#999;">暂无附件</div>');
            }
        },
        error: function () {
            console.error('加载附件失败');
            $('#attachmentsList').html('<div style="color:#999;">加载附件失败</div>');
        }
    });
}

// 显示附件列表
function displayAttachments(attachments) {
    var html = '';
    if (attachments && attachments.length > 0) {
        attachments.forEach(function (attachment) {
            // 兼容大小写
            var fileName = attachment.FileName || attachment.fileName || '';
            var filePath = attachment.FilePath || attachment.filePath || '';
            var fileSize = attachment.FileSize || attachment.fileSize || 0;

            var fullPath = window.location.origin + filePath;
            html += '<div style="display:flex;align-items:center;margin-bottom:10px;padding:8px;border:1px solid #e0e0e0;border-radius:4px;background:#fff;">';
            html += '<img src="' + fullPath + '" style="width:80px;height:80px;object-fit:cover;border-radius:4px;margin-right:12px;border:1px solid #e0e0e0;" ';
            html += 'onerror="this.src=\'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iODAiIGhlaWdodD0iODAiIHZpZXdCb3g9IjAgMCA4MCA4MCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPHJlY3Qgd2lkdGg9IjgwIiBoZWlnaHQ9IjgwIiBmaWxsPSIjRjVGNUY1Ii8+CjxwYXRoIGQ9Ik00MCAyNUMzMy45MjQ5IDI1IDI5IDI5LjkyNDkgMjkgMzZDMjkgNDIuMDc1MSAzMy45MjQ5IDQ3IDQwIDQ3QzQ2LjA3NTEgNDcgNTEgNDIuMDc1MSA1MSAzNkM1MSAyOS45MjQ5IDQ2LjA3NTEgMjUgNDAgMjVaTTUwIDUwSDEwQzguODk1NDMgNTAgOCA1MC44OTU0IDggNTJWNzBDOCA3MS4xMDQ2IDguODk1NDMgNzIgMTAgNzJINDBDNTEuMDQ1NyA3MiA2MCA2My4wNDU3IDYwIDUyVjUwQzYwIDUwLjg5NTQgNTkuMTA0NiA1MCA1MCA1MFoiIGZpbGw9IiNEREQiLz4KPC9zdmc+\';" alt="' + fileName.replace(/'/g, "\\'") + '">';
            html += '<div style="flex:1;min-width:0;"><div style="font-weight:500;color:#333;margin-bottom:4px;word-break:break-all;">' + fileName + '</div>';
            html += '<div style="font-size:12px;color:#999;">' + formatFileSize(fileSize) + '</div></div>';
            html += '<div style="display:flex;gap:6px;margin-left:12px;">';
            html += '<button type="button" class="btn btn-xs btn-info" onclick="viewFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + fileName.replace(/'/g, "\\'") + '\')">查看</button> ';
            html += '<button type="button" class="btn btn-xs btn-success" onclick="downloadFile(\'' + filePath.replace(/'/g, "\\'") + '\', \'' + fileName.replace(/'/g, "\\'") + '\')">下载</button>';
            html += '</div></div>';
        });
    } else {
        html = '<div style="color:#999;">暂无附件</div>';
    }
    $('#attachmentsList').html(html);
}

// 查看文件
function viewFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    parent.layer.open({
        type: 1,
        title: '查看图片 - ' + fileName,
        shadeClose: true,
        shade: 0.3,
        maxmin: true,
        area: ['90%', '90%'],
        content: '<div style="text-align:center;padding:20px;"><img src="' + fullPath + '" style="max-width:100%;max-height:100%;" /></div>'
    });
}

// 下载单个文件
function downloadFile(filePath, fileName) {
    var fullPath = window.location.origin + filePath;
    var link = document.createElement('a');
    link.href = fullPath;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

// 下载全部文件
function downloadAllFiles() {
    var id = $('#TaskId').val();
    if (!id) {
        layer.msg('获取任务ID失败');
        return;
    }
    var downloadUrl = '/TransferNetworkTask/DownloadAllFiles?id=' + id;
    window.open(downloadUrl, '_blank');
}

// 页面初始化
$(document).ready(function () {
    loadCarDataLibraryAttachments();
});

