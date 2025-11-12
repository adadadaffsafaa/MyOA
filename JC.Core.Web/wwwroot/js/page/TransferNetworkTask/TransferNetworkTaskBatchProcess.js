// 保存批量处理
function saveBatchProcess() {
    var submitStatus = $("#SubmitStatus").val();
    var dataIntegrity = $("#DataIntegrity").val();
    var resultStatus = $("#ResultStatus").val();
    var processRemarks = $("#ProcessRemarks").val();
    var ids = $("#Ids").val();

    if (!submitStatus || !dataIntegrity || !resultStatus) {
        layer.msg('请填写完整信息', { icon: 2 });
        return;
    }

    layer.confirm('确定要批量提交处理结果吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $('#loading').show();
        $.ajax({
            url: '/TransferNetworkTask/BatchSaveProcess',
            type: 'POST',
            data: {
                ids: ids,
                submitStatus: submitStatus,
                dataIntegrity: dataIntegrity,
                resultStatus: resultStatus,
                processRemarks: processRemarks
            },
            success: function (data) {
                $('#loading').hide();
                if (data.success) {
                    layer.msg(data.message || '批量处理成功', { icon: 1});
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);

                } else {
                    layer.msg(data.message || '批量处理失败', { icon: 2 });
                }
            },
            error: function () {
                $('#loading').hide();
                layer.msg('批量处理失败', { icon: 2 });
            }
        });
        layer.close(index);
    });
}

