$("#btnSave").click(function () {
    var marketFee = $("#MarketFee").val();
    if (common.isEmpty(marketFee) || marketFee == 0) {
        layer.msg("市场费不能为空或0");
        return false;
    }

    $.ajax({
        url: '/BatchMarketFee/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddBatchMarketFee').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('批量操作成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('批量操作失败！');
            }
        },
    });
});

$("#btnInstallSave").click(function () {
    var marketFee = $("#MarketFee").val();
    if (common.isEmpty(marketFee) || marketFee == 0) {
        layer.msg("市场费不能为空或0");
        return false;
    }

    $.ajax({
        url: '/BatchMarketFee/InstallAdd',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddBatchMarketFee').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('批量操作成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('批量操作失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});