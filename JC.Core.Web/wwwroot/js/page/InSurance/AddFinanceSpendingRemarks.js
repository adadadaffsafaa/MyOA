//退回操作
function btnSure() {
    var id = $("#Id").val();
    var financeSpendingRemarks = $("#FinanceSpendingRemarks").val();
    if (common.isEmpty(financeSpendingRemarks)) {
        layer.msg("财务支出备注不能为空");
        return false;
    }
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/InSurance/AddFinanceSpendingRemarksExplain',	//这是后端接口的url
        data: { id: id, financeSpendingRemarks: financeSpendingRemarks },
        success: function (data) {
            if (data) {
                layer.msg("财务支出备注添加完成");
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