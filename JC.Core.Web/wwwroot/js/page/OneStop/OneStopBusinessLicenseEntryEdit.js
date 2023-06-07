var isNeedRemindStr = $("#IsNeedRemindStr").val();
$("#IsNeedRemind").val(isNeedRemindStr);
if (isNeedRemindStr == "是") {
    $("#OnRemindDeadline").show();
}

var entryTypeNameStr = $("#EntryTypeNameStr").val();
var option = new Option(entryTypeNameStr, true);
$("#EntryType").append(option);
$("#EntryType").trigger('change');
$("#EntryTypeName").val(entryTypeNameStr);

var realityCollectionPeopleStr = $("#RealityCollectionPeopleStr").val();
var realityCollectionPeopleIdStr = $("#RealityCollectionPeopleIdStr").val();
var option = new Option(realityCollectionPeopleStr, true);
$("#RealityCollectionPeople").append(option);
$("#RealityCollectionPeople").trigger('change');
$("#RealityCollectionPeopleExt").val(realityCollectionPeopleStr);
$("#RealityCollectionPeopleId").val(realityCollectionPeopleIdStr);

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
    var companyName = $("#CompanyName").val();
    if (common.isEmpty(companyName)) {
        layer.msg("客户名称不能为空");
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

    var area = $("#Area").val();
    if (common.isEmpty(area)) {
        layer.msg("地区不能为空");
        return false;
    }

    var entryTypeName = $("#EntryTypeName").val();
    if (common.isEmpty(entryTypeName)) {
        layer.msg("入账方式不能为空");
        return false;
    }

    var businessLicenseFees = $("#BusinessLicenseFees").val();
    if (isNaN(businessLicenseFees)) {
        layer.msg("请输入数字");
        return false;
    } else if (businessLicenseFees == 0) {
        layer.msg("工商营业执照费用不能为0");
        return false;
    } else if (businessLicenseFees < 0) {
        layer.msg("工商营业执照费用不能小于0");
        return false;
    } else if ((businessLicenseFees.toString()).indexOf(".") != -1 && businessLicenseFees.toString().split('.')[1].length > 2) { //判断工商营业执照费用里是否有小数部分，如果有就判断小数部门是否超过三位
        layer.msg("工商营业执照费用不能超过两位小数");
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
    OneStopBusinessLicenseEntryEdit();
});


function OneStopBusinessLicenseEntryEdit() {

    $.ajax({
        url: '/OneStop/OneStopBusinessLicenseEntryEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopBusinessLicenseEntryEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('编辑成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('编辑失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});