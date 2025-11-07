// 保存处理
function saveProcess() {
    if (!$("#processForm").valid()) {
        return;
    }

    var submitStatus = $("#SubmitStatus").val();
    var dataIntegrity = $("#DataIntegrity").val();
    var resultStatus = $("#ResultStatus").val();
    var processRemarks = $("#ProcessRemarks").val();
    var id = $("#Id").val();

    if (!submitStatus || !dataIntegrity || !resultStatus) {
        layer.msg('请填写完整信息', { icon: 2 });
        return;
    }

    layer.confirm('确定要提交处理结果吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $('#loading').show();
        $.ajax({
            url: '/TransferNetworkTask/SaveProcess',
            type: 'POST',
            data: {
                id: id,
                submitStatus: submitStatus,
                dataIntegrity: dataIntegrity,
                resultStatus: resultStatus,
                processRemarks: processRemarks
            },
            success: function (data) {
                $('#loading').hide();
                if (data.success) {
                    layer.msg('提交成功', { icon: 1 });
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);
                } else {
                    layer.msg(data.message || '提交失败', { icon: 2 });
                }
            },
            error: function () {
                $('#loading').hide();
                layer.msg('提交失败', { icon: 2 });
            }
        });
        layer.close(index);
    });
}

