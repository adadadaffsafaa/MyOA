$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

$("#btnSave").click(function () {
    var commissionPoint = $("#CommissionPoint").val();
    if (common.isEmpty(commissionPoint) ||isNaN(commissionPoint) || parseFloat(commissionPoint) <= 0) {
        layer.msg("提成点数必须大于0");
        return false;
    }

    var deductionAmount = $("#DeductionAmount").val();
    if (common.isEmpty(deductionAmount) || isNaN(deductionAmount) || parseFloat(deductionAmount) < 0) {
        layer.msg("扣款金额必须为大于等于0的数字");
        return false;
    }

    $.ajax({
        url: '/Commission/Edit',
        dataType: "json",
        async: false,
        type: "POST",
        data: $('#CommissionEdit').serialize(),
        success: function (result) {
            if (result == "ok") {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#DeductionAmount").on("change", function (e) {
    deductionAmountChange();
});

//扣款金额改变时，更新剩余提成金额
function deductionAmountChange() {
    var commissionAmount = common.IFNegativeNumReturnZero($("#CommissionAmount").val());
    var departmentFee = common.IFNegativeNumReturnZero($("#DepartmentFee").val());
    var deductionAmount = common.IFNegativeNumReturnZero($("#DeductionAmount").val());
    $("#DeductionAmount").val(deductionAmount);
    var _deductionAmount = commissionAmount - departmentFee;
    if (deductionAmount > _deductionAmount) {
        layer.msg('最多只能扣' + common.IFNegativeNumReturnZero(_deductionAmount).toFixed(2) + '元');
        $("#DeductionAmount").val(common.IFNegativeNumReturnZero(_deductionAmount).toFixed(2));
        deductionAmount = common.IFNegativeNumReturnZero(_deductionAmount).toFixed(2);
    }
    var surplusCommissionAmount = commissionAmount - departmentFee - deductionAmount;// 剩余提成金额=提成金额-部门经费-扣款金额
    $("#SurplusCommissionAmount").val(common.IFNegativeNumReturnZero(surplusCommissionAmount).toFixed(2));
}

$("#CommissionPoint").on("change", function (e) {
    commissionPointChange();
});

//计算提成点数相关字段的数据
function commissionPointChange() {
    var costType = $("#CostType").val(); //费用类型
    var id = $("#Id").val(); //提成表ID
    var foreignKeysId = $("#ForeignKeysId").val(); //外键
    var entryAmount = common.IFNegativeNumReturnZero($("#EntryAmount").val()); //入账金额
    var marketFee = common.IFNegativeNumReturnZero($("#MarketFee").val());  //市场费
    var commissionPoint = common.IFNegativeNumReturnZero($("#CommissionPoint").val()); //提成点数
    $("#CommissionPoint").val(commissionPoint);
    var calculateCommissionAmount = common.IFNegativeNumReturnZero(entryAmount) - common.IFNegativeNumReturnZero(marketFee); //用于计算提成金额 =入账金额-市场费
    var commissionAmount = 100 * common.IFNegativeNumReturnZero(calculateCommissionAmount) * common.IFNegativeNumReturnZero(commissionPoint) / 10000; //提成金额
    $("#CommissionAmount").val(common.IFNegativeNumReturnZero(commissionAmount).toFixed(2)); //提成金额
    var departmentFee = 1000 * common.IFNegativeNumReturnZero(commissionAmount) / 10000; //部门经费=提成金额*10%
    $("#DepartmentFee").val(common.IFNegativeNumReturnZero(departmentFee).toFixed(2)); //部门经费
    var deductionAmount = calculateDeductionAmount(costType, id, foreignKeysId, commissionAmount); //扣款金额
    $("#DeductionAmount").val(common.IFNegativeNumReturnZero(deductionAmount).toFixed(2)); //扣款金额
    var surplusCommissionAmount = commissionAmount - deductionAmount - departmentFee;  //剩余提成金额=提成金额-部门经费-扣款金额
    $("#SurplusCommissionAmount").val(common.IFNegativeNumReturnZero(surplusCommissionAmount).toFixed(2)); //剩余提成金额
}

//计算扣款金额
//costType：费用类型
//id：提成表ID
//foreignKeysId：外键
//commissionAmount：提成金额
function calculateDeductionAmount(costType, id, foreignKeysId, commissionAmount) {
    var deductionAmount = 0;
    var json = {
        CostType: costType,
        Id: id,
        ForeignKeysId: foreignKeysId,
        CommissionAmount: commissionAmount
    };

    $.ajax({
        url: "/Commission/CalculateDeductionAmount",
        type: "POST",
        async: false,
        dataType: "json",
        data: JSON.stringify(json),
        contentType: "application/json, charset=utf-8",
        success: function (res) {
            deductionAmount = res;
        }
    });

    return deductionAmount;
}