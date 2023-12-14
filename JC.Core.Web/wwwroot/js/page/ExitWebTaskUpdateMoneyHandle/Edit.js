$("#btnSave").click(function () {
    var serviceFee = $("#ServiceFee").val();
    if (common.isEmpty(serviceFee)) {
        layer.msg("服务费不能为空");
        return false;
    }

    var installFee = $("#InstallFee").val();
    if (common.isEmpty(installFee)) {
        layer.msg("安装费不能为空");
        return false;
    }

    $.ajax({
        url: '/ExitWebTaskUpdateMoneyHandle/EditBasicInformation',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditBasicInformation').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});
