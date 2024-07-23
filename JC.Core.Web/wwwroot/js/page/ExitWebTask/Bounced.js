//退回操作
function btnSure() {
    var batchPlaceOrderId = $("#BatchPlaceOrderId").val();
    var taskType = $("#TaskType").val();
    var handleRemarks = $("#HandleRemarks").val();
    if (common.isEmpty(handleRemarks)) {
        layer.msg("退回说明不能为空");
        return false;
    }
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/BouncedExplain',	//这是后端接口的url
        data: { batchPlaceOrderId: batchPlaceOrderId, taskType: taskType, handleRemarks: handleRemarks },
        success: function (data) {
            if (data) {
                layer.msg("退回完成");
                parent.layer.closeAll();
            }
        },
    });
}

//关闭当前页面
function btnCancel() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};