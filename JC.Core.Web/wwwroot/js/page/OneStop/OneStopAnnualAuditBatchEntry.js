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

$('#AnnualAuditDate').datetimepicker({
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

$("#OneStopCarType").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,    
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车辆类型" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=OneStopCarType&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#BusinessTypes").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "业务种类" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=BusinessTypes&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$('#RealityCollectionPeople').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#RealityCollectionPeople").on("change", function (e) {
    var realityCollectionPeopleId = $(this).val();
    if (!common.isEmpty(realityCollectionPeopleId)) {
        $("#RealityCollectionPeopleId").val(realityCollectionPeopleId);
        $("#RealityCollectionPeopleExt").val($("#RealityCollectionPeople").select2("data")[0].text);
    }
    else {
        $("#RealityCollectionPeopleId").val("");
        $("#RealityCollectionPeopleExt").val("");
    }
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

$("#btnAddSave").click(function (e) {

    var oneStopCarType = $("#OneStopCarType").val();
    if (common.isEmpty(oneStopCarType)) {
        layer.msg("车辆类型不能为空");
        return false;
    }

    var belongsPersonExt = $("#BelongsPersonExt").val();
    if (common.isEmpty(belongsPersonExt)) {
        layer.msg("所属人不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    var result = removeSpecialCharacters(carNum);
    $("#CarNum").val(result);

    var businessTypes = $("#BusinessTypes").val();
    if (common.isEmpty(businessTypes)) {
        layer.msg("业务种类不能为空");
        return false;
    }

    var annualAuditFees = $("#AnnualAuditFees").val();
    if (isNaN(annualAuditFees)) {
        layer.msg("请输入数字");
        return false;
    } else if (annualAuditFees == 0) {
        layer.msg("年审费用不能为0");
        return false;
    } else if (annualAuditFees < 0) {
        layer.msg("年审费用不能小于0");
        return false;
    } else if ((annualAuditFees.toString()).indexOf(".") != -1 && annualAuditFees.toString().split('.')[1].length > 2) { //判断年审费用里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("年审费用不能超过两位小数");
        return false;
    }

    var purchaseDate = $("#PurchaseDate").val();
    if (common.isEmpty(purchaseDate)) {
        layer.msg("购买时间不能为空");
        return false;
    }

    var annualAuditDate = $("#AnnualAuditDate").val();
    if (common.isEmpty(annualAuditDate)) {
        layer.msg("年审时间不能为空");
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

    var realityCollectionPeopleExt = $("#RealityCollectionPeopleExt").val();
    if (common.isEmpty(realityCollectionPeopleExt)) {
        layer.msg("实际收款人不能为空");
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
    OneStopAnnualAuditEntry();
});

function removeSpecialCharacters(str) {
    // 使用正则表达式匹配除了中文、字母和数字之外的所有字符，并将其替换为空字符串
    return str.replace(/[^\u4E00-\u9FA5a-zA-Z0-9]/g, '');
}

function OneStopAnnualAuditEntry() {

    $.ajax({
        url: '/OneStop/OneStopAnnualAuditBatchEntry',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopAnnualAuditBatchEntry').serialize(),
        success: function (result) {
           
            if (result == "添加成功!") {
                parent.layer.msg(result);
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            }
            else {
                alert(result);
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});