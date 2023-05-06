$('#PurchaseDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#InSuranceExpireDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#BelongsPerson').select2({
    placeholder: "请选择所属人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongsPerson").on("change", function (e) {
    var belongsPersonId = $(this).val();
    if (!common.isEmpty(belongsPersonId)) {
        $("#BelongsPersonId").val(belongsPersonId);
        $("#BelongsPersonExt").val($("#BelongsPerson").select2("data")[0].text);
    }
    else {
        $("#BelongsPersonId").val("");
        $("#BelongsPersonExt").val("");
    }
});

$('#EntryType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=入账方式',
        dataType: 'json'
    }
});

$("#EntryType").on("change", function (e) {
    var entryType = $(this).val();
    if (entryType != "" && entryType != null) {
        $("#EntryTypeName").val($("#EntryType").select2("data")[0].text);
    }
    else {
        $("#EntryTypeName").val("");
    }
});

$("#InSuranceTypes").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,    
    showHeader: true,
    effectiveFieldsAlias: { typeName: "保险种类" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=InSuranceTypes&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#InSuranceCompanyName").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "保险公司名称" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=InSuranceCompanyName&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#CarNum").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车牌号" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/OneStop/GetTypeListWithTypeCode?typeGroupCode=CarNum&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#TerminalID").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车载号" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/OneStop/GetTypeListWithTypeCode?typeGroupCode=TerminalID&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});



$("#IsNeedRemind").click(function (e) {
    var isNeedRemind = "";
    isNeedRemind = $('#IsNeedRemind').val();
    if (isNeedRemind == "是") {
        $("#OnRemindDeadline").show();
    } else {
        $("#OnRemindDeadline").hide();
    }
});

$('#InSuranceFees').on('keydown', function () { //监听保险费用的值是否发生变化，变化就重新计算提成1跟提成2的比例
    var commissionOne = $("#CommissionOne").val();
    var commissionTwo = $("#CommissionTwo").val();

    setTimeout(function () {//延迟一秒是为了获取到完整的输入值
        var inSuranceFees = $("#InSuranceFees").val();

        if (commissionOne > 0 && inSuranceFees > 0) {
            computeCommissionOnePercentage(inSuranceFees, commissionOne);
        } else {
            $("#CommissionOneRatio").val(0);
        }
        if (commissionTwo > 0 && inSuranceFees > 0) {
            computeCommissionTwoPercentage(inSuranceFees, commissionTwo);
        } else {
            $("#CommissionTwoRatio").val(0);
        }
    }, 1000);
});

$('#CommissionOne').on('keydown', function () { //监听提成1的值是否发生变化，变化就计算提成1的比例,比例公式为 （1.06*提成1）除于保险费用
    var commissionOne = 0;
    var inSuranceFees = $("#InSuranceFees").val();
    setTimeout(function () {//延迟一秒是为了获取到完整的输入值
        commissionOne = $('#CommissionOne').val();

        if (commissionOne > 0 && inSuranceFees > 0) {
            computeCommissionOnePercentage(inSuranceFees, commissionOne);
        } else {
            $("#CommissionOneRatio").val(0);
        }
    }, 1000);
});


$('#CommissionTwo').on('keydown', function () { //监听提成2的值是否发生变化，变化就计算提成2的比例,比例公式为 提成2除于保险费用
    var commissionTwo = 0;
    var inSuranceFees = $("#InSuranceFees").val();
    setTimeout(function () { //延迟一秒是为了获取到完整的输入值
        commissionTwo = $('#CommissionTwo').val();
        if (commissionTwo > 0 && inSuranceFees > 0) {
            computeCommissionTwoPercentage(inSuranceFees, commissionTwo);
        } else {
            $("#CommissionTwoRatio").val(0);
        }
    }, 1000);
});

//计算提成1的比例
function computeCommissionOnePercentage(inSuranceFees, commissionOne) {
    var commissionOneRatio = ((1.06 * commissionOne) / inSuranceFees) * 100; //求出比例并*100用于展示百分比

    if ((commissionOneRatio.toString()).indexOf(".") != -1 && commissionOneRatio.toString().split('.')[1].length > 2) {
        //比例小数点超过两位小数时对第三位进行四舍五入
        commissionOneRatio = Math.round(commissionOneRatio * 100) / 100;
    }

    $("#CommissionOneRatio").val(commissionOneRatio);
}

//计算提成2的比例
function computeCommissionTwoPercentage(inSuranceFees, commissionTwo) {
    
    var commissionTwoRatio = (commissionTwo / inSuranceFees) * 100; //求出比例并*100用于展示百分比

    if ((commissionTwoRatio.toString()).indexOf(".") != -1 && commissionTwoRatio.toString().split('.')[1].length > 2) {
        //比例小数点超过两位小数时对第三位进行四舍五入
        commissionTwoRatio = Math.round(commissionTwoRatio * 100) / 100;
    }

    $("#CommissionTwoRatio").val(commissionTwoRatio);
}


$("#btnAddSave").click(function (e) {
    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var belongsPersonExt = $("#BelongsPersonExt").val();
    if (common.isEmpty(belongsPersonExt)) {
        layer.msg("所属人不能为空");
        return false;
    }

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户公司名称不能为空");
        return false;
    }

    var inSuranceCompanyName = $("#InSuranceCompanyName").val();
    if (common.isEmpty(inSuranceCompanyName)) {
        layer.msg("保险公司名称不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    var purchaseDate = $("#PurchaseDate").val();
    if (common.isEmpty(purchaseDate)) {
        layer.msg("购买时间不能为空");
        return false;
    }

    var inSuranceExpireDate = $("#InSuranceExpireDate").val();
    if (common.isEmpty(inSuranceExpireDate)) {
        layer.msg("保险到期时间不能为空");
        return false;
    }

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
    } else if ((inSuranceFees.toString()).indexOf(".") != -1 && inSuranceFees.toString().split('.')[1].length > 2) { //判断保险费用里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("保险费用不能超过两位小数");
        return false;
    }

    var commissionOne = $("#CommissionOne").val();
    if (isNaN(commissionOne)) {
        layer.msg("请输入数字");
        return false;
    } else if (commissionOne == 0) {
        layer.msg("提成1不能为0");
        return false;
    } else if (commissionOne < 0) {
        layer.msg("提成1不能小于0");
        return false;
    } else if ((commissionOne.toString()).indexOf(".") != -1 && commissionOne.toString().split('.')[1].length > 2) { //判断提成1里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("提成1不能超过两位小数");
        return false;
    }

    var commissionTwo = $("#CommissionTwo").val();

    if (isNaN(commissionTwo)) {
        layer.msg("请输入数字");
        return false;
    } else if (commissionTwo == 0) {
        layer.msg("提成2不能为0");
        return false;
    } else if (commissionTwo < 0) {
        layer.msg("提成2不能小于0");
        return false;
    } else if ((commissionTwo.toString()).indexOf(".") != -1 && commissionTwo.toString().split('.')[1].length > 2) { //判断提成2里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("提成2不能超过两位小数");
        return false;
    }

    var contactPerson = $("#ContactPerson").val();
    if (common.isEmpty(contactPerson)) {
        layer.msg("联系人不能为空");
        return false;
    }

    var contactNumber = $("#ContactNumber").val();
    if (isNaN(contactNumber)) {
        layer.msg("联系人电话必须为数字");
        return false;
    } else if (contactNumber.toString().length != 11) {
        layer.msg("联系人电话必须为11位数字");
        return false;
    }

    var entryTypeName = $("#EntryTypeName").val();
    if (common.isEmpty(entryTypeName)) {
        layer.msg("入账方式不能为空");
        return false;
    }

    var isNeedRemind = $("#IsNeedRemind").val();
    if (isNeedRemind == "是") {
        var remindDeadline = $("#RemindDeadline").val();

        if (isNaN(remindDeadline)) {
            layer.msg("请输入整数");
            return false;
        } else if (remindDeadline == 0) {
            layer.msg("提醒的期限不能为0");
            return false;
        } else if (remindDeadline < 0) {
            layer.msg("提醒的期限不能小于0");
            return false;
        } else if ((remindDeadline.toString()).indexOf(".") != -1) { //判断金额里是否有小数部分
            layer.msg("不能输入小数");
            return false;
        }
    } else {
        $("#RemindDeadline").val(0);
    }
    OneStopInSuranceEntry();
});


function OneStopInSuranceEntry() {

    $.ajax({
        url: '/OneStop/OneStopInSuranceEntry',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopInSuranceEntry').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});