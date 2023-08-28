var inSuranceTypesStr = $("#InSuranceTypesStr").val();
var option = new Option(inSuranceTypesStr, true);
$("#InSuranceTypes").append(option);
$("#InSuranceTypes").trigger('change');
$("#InSuranceTypesName").val(inSuranceTypesStr);

$('#InSuranceTypes').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=一站式保险种类',
        dataType: 'json'
    }
});
$("#InSuranceTypes").on("change", function (e) {
    var inSuranceTypes = $(this).val();
    if (inSuranceTypes != "" && inSuranceTypes != null) {
        $("#InSuranceTypesName").val($("#InSuranceTypes").select2("data")[0].text);
    }
    else {
        $("#InSuranceTypesName").val("");
    }
});

$("#btnAddSave").click(function (e) {

    var inSuranceTypes = $("#InSuranceTypes").val();
    if (common.isEmpty(inSuranceTypes)) {
        layer.msg("保险种类不能为空");
        return false;
    }

    var inSuranceFees = $("#InSuranceFees").val();
    if (isNaN(inSuranceFees)) {
        layer.msg("请输入数字");
        return false;
    } else if (inSuranceFees == 0) {
        layer.msg("保险费用不能为0");
        return false;
    } else if (inSuranceFees < 0) {
        layer.msg("保险费用不能小于0");
        return false;
    } else if ((inSuranceFees.toString()).indexOf(".") != -1 && inSuranceFees.toString().split('.')[1].length > 2) { //判断保险费用里是否有小数部分，如果有就判断小数部分是否超过三位
        layer.msg("保险费用不能超过两位小数");
        return false;
    }

    var commissionOneMoney = $("#CommissionOneMoney").val();
    var checkFieldResult = GetCheckFieldResult(commissionOneMoney, "提成1金额");
    if (checkFieldResult != "验证成功") {
        layer.msg(checkFieldResult);
        return false;
    }

    var commissionOneRatio = $("#CommissionOneRatio").val();
    var checkFieldResult = GetCheckFieldResult(commissionOneRatio, "提成1比例");
    if (checkFieldResult != "验证成功") {
        layer.msg(checkFieldResult);
        return false;
    }

    var commissionTwoMoney = $("#CommissionTwoMoney").val();
    var checkFieldResult = GetCheckFieldResult(commissionTwoMoney, "提成2金额");
    if (checkFieldResult != "验证成功") {
        layer.msg(checkFieldResult);
        return false;
    }

    var commissionTwoRatio = $("#CommissionTwoRatio").val();
    var checkFieldResult = GetCheckFieldResult(commissionTwoRatio, "提成2比例");
    if (checkFieldResult != "验证成功") {
        layer.msg(checkFieldResult);
        return false;
    }

    OneStopinSuranceTypeDataEdit();
});

function GetCheckFieldResult(field, name) {
    if (isNaN(field)) {
        return name + "请输入数字";
    }
    else if (field < 0) {
        return name + "不能小于0";
    }
    else if ((field.toString()).indexOf(".") != -1 && field.toString().split('.')[1].length > 2) { //判断是否有小数部分，如果有就判断小数部分是否超过三位
        return name + "不能超过两位小数";
    }

    return "验证成功";
}

function OneStopinSuranceTypeDataEdit() {

    $.ajax({
        url: '/InSurance/OneStopinSuranceTypeDataEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopinSuranceTypeDataEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('更新成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('更新失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});