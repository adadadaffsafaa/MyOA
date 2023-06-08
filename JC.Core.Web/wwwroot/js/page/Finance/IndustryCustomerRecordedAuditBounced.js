//退回操作
function btnSure() {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var id = $("#Id").val();
    var feeType = $("#FeeType").val();
    var auditStateRemarks = $("#AuditStateRemarks").val();
    if (common.isEmpty(auditStateRemarks)) {
        layer.msg("退回说明不能为空");
        return false;
    }
    if (feeType == "服务费" || feeType == "安装费") { //不等于0是GPS费用
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/IndustryCustomerRecordedAudit/BouncedExplain',	//这是后端接口的url
            data: { industryCustomerAccountId: industryCustomerAccountId, auditStateRemarks: auditStateRemarks },
            success: function (data) {
                if (data) {
                    layer.msg("退回完成");
                    parent.layer.closeAll();
                }
            },
        });
    } else {
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/OneStop/BouncedExplain',	//这是后端接口的url
            data: { id: id, feeType: feeType, auditStateRemarks: auditStateRemarks },
            success: function (data) {
                if (data) {
                    layer.msg("退回完成");
                    parent.layer.closeAll();
                }
            },
        });
    }
    
}

//关闭当前页面
function btnCancel() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};