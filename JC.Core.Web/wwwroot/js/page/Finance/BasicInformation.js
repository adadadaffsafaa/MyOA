$("#btnAddSave").click(function () {
    var installationMode = $("#InstallationMode").val();
    if (common.isEmpty(installationMode)) {
        layer.msg("安装模式不能为空");
        return false;
    }

    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var installDate = $("#InstallDate").val();
    if (common.isEmpty(installDate)) {
        layer.msg("安装日期不能为空");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("业务员不能为空");
        return false;
    }

    var firstSignerId = $("#FirstSignerId").val();
    if (common.isEmpty(firstSignerId)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var serviceFee = $("#ServiceFee").val();
    if (common.isEmpty(serviceFee) || serviceFee == 0) {
        layer.msg("服务费不能为空或0");
        return false;
    }

    var serviceFeeUnit = $("#ServiceFeeUnit").val();
    if (common.isEmpty(serviceFeeUnit)) {
        layer.msg("服务费单位不能为空");
        return false;
    }

    var paymentMode = $("#PaymentMode").val();
    if (common.isEmpty(paymentMode)) {
        layer.msg("缴费方式不能为空");
        return false;
    }

    var installFee = $("#InstallFee").val();
    if (common.isEmpty(installFee)) {
        layer.msg("安装费不能为空");
        return false;
    }

    var nextTimePayDate = $("#NextTimePayDate").val();
    if (common.isEmpty(nextTimePayDate)) {
        layer.msg("下次缴费时间不能为空");
        return false;
    }

    parent.layer.confirm("是否挂账", {
        btn: ['是', '否']
    }, function () {
        $("#IsOnAccount").val("True");
        basicInformationAdd();
    }, function () {
        $("#IsOnAccount").val("False");
        basicInformationAdd();
    });
});

function basicInformationAdd() {
    $.ajax({
        url: '/BasicInformation/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddBasicInformation').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$("#btnSave").click(function () {
    var installationMode = $("#InstallationMode").val();
    if (common.isEmpty(installationMode)) {
        layer.msg("安装模式不能为空");
        return false;
    }
    
    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var isPlatFormHillock = $("#IsPlatFormHillock").val();

    if (isPlatFormHillock == "F alse") {
        var nextTimePayDate = $("#NextTimePayDate").val();
        if (common.isEmpty(nextTimePayDate)) {
            layer.msg("下次缴费时间不能为空");
            return false;
        }

        var installDate = $("#InstallDate").val();
        if (common.isEmpty(installDate)) {
            layer.msg("安装日期不能为空");
            return false;
        }

        var departmentId = $("#DepartmentId").val();
        if (common.isEmpty(departmentId)) {
            layer.msg("部门不能为空");
            return false;
        }

        var businessId = $("#BusinessId").val();
        if (common.isEmpty(businessId)) {
            layer.msg("业务员不能为空");
            return false;
        }

        var firstSignerId = $("#FirstSignerId").val();
        if (common.isEmpty(firstSignerId)) {
            layer.msg("第一签约人不能为空");
            return false;
        }

        var firstSigningTime = $("#FirstSigningTime").val();
        if (common.isEmpty(firstSigningTime)) {
            layer.msg("第一签约时间不能为空");
            return false;
        }

        var serviceFee = $("#ServiceFee").val();
        if (common.isEmpty(serviceFee) || serviceFee == 0) {
            layer.msg("服务费不能为空或0");
            return false;
        }

        var serviceFeeUnit = $("#ServiceFeeUnit").val();
        if (common.isEmpty(serviceFeeUnit)) {
            layer.msg("服务费单位不能为空");
            return false;
        }

        var paymentMode = $("#PaymentMode").val();
        if (common.isEmpty(paymentMode)) {
            layer.msg("缴费方式不能为空");
            return false;
        }

        var installFee = $("#InstallFee").val();
        if (common.isEmpty(installFee)) {
            layer.msg("安装费不能为空");
            return false;
        }
    }

    $.ajax({
        url: '/BasicInformation/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromBasicInformation').serialize(),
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

$("#btnSaveCheck").click(function () {
    var installationMode = $("#InstallationMode").val();
    if (common.isEmpty(installationMode)) {
        layer.msg("安装模式不能为空");
        return false;
    }

    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var installDate = $("#InstallDate").val();
    if (common.isEmpty(installDate)) {
        layer.msg("安装日期不能为空");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("业务员不能为空");
        return false;
    }

    var firstSignerId = $("#FirstSignerId").val();
    if (common.isEmpty(firstSignerId)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var serviceFee = $("#ServiceFee").val();
    if (common.isEmpty(serviceFee) || serviceFee == 0) {
        layer.msg("服务费不能为空或0");
        return false;
    }

    var serviceFeeUnit = $("#ServiceFeeUnit").val();
    if (common.isEmpty(serviceFeeUnit)) {
        layer.msg("服务费单位不能为空");
        return false;
    }

    var paymentMode = $("#PaymentMode").val();
    if (common.isEmpty(paymentMode)) {
        layer.msg("缴费方式不能为空");
        return false;
    }

    var installFee = $("#InstallFee").val();
    if (common.isEmpty(installFee)) {
        layer.msg("安装费不能为空");
        return false;
    }

    var nextTimePayDate = $("#NextTimePayDate").val();
    if (common.isEmpty(nextTimePayDate)) {
        layer.msg("下次缴费时间不能为空");
        return false;
    }

    //var EntryBusinessId = $("#EntryBusinessId").val();
    //console.log("入账业务员：" + EntryBusinessId);
    //if (common.isEmpty(EntryBusinessId)) {
    //    layer.msg("入账业务员不能为空");
    //    return false;
    //}

    $.ajax({
        url: '/BasicInformation/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromBasicInformation').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                common.FormDisable(true);
                $("#FirstSigningTime").prop('disabled', 'disabled');
                $("#InstallDate").prop('disabled', 'disabled');
                $("#ThisTimePayDate").prop('disabled', 'disabled');
                $("#NextTimePayDate").prop('disabled', 'disabled');
                $("#LastPayDate").prop('disabled', 'disabled');
                $("#UseStateDate").prop('disabled', 'disabled');
                common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
                common.SetBackGroundColor("InstallDate", "#e5e6e7");
                common.SetBackGroundColor("ThisTimePayDate", "#e5e6e7");
                common.SetBackGroundColor("NextTimePayDate", "#e5e6e7");
                common.SetBackGroundColor("LastPayDate", "#e5e6e7");
                common.SetBackGroundColor("UseStateDate", "#e5e6e7");
                $("#btnSaveCheck").hide();
                $("#btnEdit").show();
               
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    /*var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭*/
    parent.layer.closeAll();
});

$('#InstallDate').datetimepicker({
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

//$("#InstallDate").on("change", function (e) {
//    var installDate = $(this).val();
//    $("#ThisTimePayDate").val(installDate);
//    calculateNextTimePayDate();
//});

//$("#FirstSigningTime").on("change", function (e) {
//    var firstSigningTime = $(this).val();
//    $("#NextTimePayDate").val(firstSigningTime);
//});

$('#FirstSigningTime').datetimepicker({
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

$('#ThisTimePayDate').datetimepicker({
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

$('#NextTimePayDate').datetimepicker({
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

$('#LastPayDate').datetimepicker({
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

$('#UseStateDate').datetimepicker({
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

//暂时屏蔽，编辑操作由超级管理员操作，只采用修改哪个就更新哪个，不需要自动查询数据
/*$("#CostomerUnit").on("change", function (e) {
    var costomerUnit = $(this).val();
    var id = $("#Id").val();
    if (!common.isEmpty(costomerUnit)) {
        $.ajax({
            url: '/BasicInformation/FindLastByCostomerUnit?id=' + id + '&costomerUnit=' + costomerUnit,
            dataType: "json",
            async: true,
            type: "get",
            success: function (req) {
                if (!common.isEmpty(req)) {
                    var data = eval(req);
                    updataFirstSigner(data.firstSignerId, data.firstSigner);
                    if (!common.isEmpty(data.firstSigningTime)) {
                        var date = new Date(data.firstSigningTime);
                        var year = date.getFullYear();
                        var month = date.getMonth() + 1;
                        var day = date.getDate();
                        $("#FirstSigningTime").val(year + '-' + common.getFormatDate(month) + '-' + common.getFormatDate(day));
                        $("#NextTimePayDate").val(year + '-' + common.getFormatDate(month) + '-' + common.getFormatDate(day));
                    }
                } else {
                    $("#select2-FirstSigner-container").html("");
                    $("#FirstSignerId").val("");
                    $("#FirstSignerExt").val("");
                    $("#FirstSigningTime").val("");
                    $("#NextTimePayDate").val("");
                }
            },
        });
    } else {
        $("#select2-FirstSigner-container").html("");
        $("#FirstSignerId").val("");
        $("#FirstSignerExt").val("");
        $("#FirstSigningTime").val("");
        $("#NextTimePayDate").val("");
    }
});*/

$('#DepartmentName').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/Department/GetDepartments',
        dataType: 'json'
    }
});

$("#DepartmentName").on("change", function (e) {
    var departmentId = $(this).val();
    if (departmentId != "" && departmentId != null) {
        $("#DepartmentId").val(departmentId);
        $("#DepartmentNameExt").val($("#DepartmentName").select2("data")[0].text);
    }
    else {
        $("#DepartmentId").val("");
        $("#DepartmentNameExt").val("");
    }
});

$('#Business').select2({
    placeholder: "请选择安装业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#Business").on("change", function (e) {
    var businessId = $(this).val();
    if (!common.isEmpty(businessId)) {
        $("#BusinessId").val(businessId);
        $("#BusinessExt").val($("#Business").select2("data")[0].text);
        if (common.isEmpty($("#FirstSignerId").val()))
            updataFirstSigner(businessId, $("#Business").select2("data")[0].text);
    }
    else {
        $("#BusinessId").val("");
        $("#BusinessExt").val("");
    }
});

$('#EntryBusiness').select2({
    placeholder: "请选择入账业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#EntryBusiness").on("change", function (e) {
    var EntryBusinessId = $(this).val();
    if (!common.isEmpty(EntryBusinessId)) {
        $("#EntryBusinessId").val(EntryBusinessId);
        $("#EntryBusinessExt").val($("#EntryBusiness").select2("data")[0].text);
    }
    else {
        $("#EntryBusinessId").val("");
        $("#EntryBusinessExt").val("");
    }
});

function updataFirstSigner(firstSignerId, firstSignerExt) {
    $("#FirstSignerId").val(firstSignerId);
    var firstSignerContainer = document.getElementById('select2-FirstSigner-container');
    $("#select2-FirstSigner-container").html("");
    firstSignerContainer.title = firstSignerExt;
    var newSpan = document.createElement('span');
    newSpan.className = 'select2-selection__clear';
    //newSpan.innerHTML = '×';
    firstSignerContainer.appendChild(newSpan);
    firstSignerContainer.append(firstSignerContainer.title);
    $("#FirstSignerExt").val(firstSignerExt);
}

$('#FirstSigner').select2({
    placeholder: "请选择第一签约人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#FirstSigner").on("change", function (e) {
    var firstSignerId = $(this).val();
    if (firstSignerId != "" && firstSignerId != null) {
        $("#FirstSignerId").val(firstSignerId);
        $("#FirstSignerExt").val($("#FirstSigner").select2("data")[0].text);
    }
    else {
        $("#FirstSignerId").val("");
        $("#FirstSignerExt").val("");
    }
});

$('#BelongingBusiness').select2({
    placeholder: "请选择所属业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongingBusiness").on("change", function (e) {
    var belongingBusinessId = $(this).val();
    if (!common.isEmpty(belongingBusinessId)) {
        $("#BelongingBusinessId").val(belongingBusinessId);
        $("#BelongingBusinessExt").val($("#BelongingBusiness").select2("data")[0].text);
    }
    else {
        $("#BelongingBusinessId").val("");
        $("#BelongingBusinessExt").val("");
    }
});

$("#CostomerType").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "客户类别" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=UserType&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#InstallationMode").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "安装模式" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=InstallationMode&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#CarType").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车类型" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=CarType&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#CostomerUnit").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "客户名称" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/ExitWebTask/GetTypeListWithTypeCode?typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$(document).ready(function () {
    $("#btnSaveCheck").hide();
    getPlatformTypeList();
});

function getPlatformTypeList() {
    var platformType = $("#PlatformType").val();
    var arr = platformType.split(',');
    $.ajax({
        type: "post",
        contentType: "application/json;utf-8",
        url: "/Type/GetTypeListWithTypeCode?typeGroupCode=PlatformName&typeGroupName=",
        dataType: 'json',
        async: false,
        success: function (data) {
            for (var i = 0; i < data.value.length; i++) {
                if (isInArray(arr, data.value[i].typeName)) {
                    $("#checkbox_list").append(
                        "<label>"
                        + "<input name='PlatformTypeGroup' type='checkbox' checked='checked' onclick=\"checkedThis(this);\" value="
                        + data.value[i].id
                        + " title=" + data.value[i].typeName + ">"
                        + data.value[i].typeName
                        + "</label>" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                    );
                } else {
                    $("#checkbox_list").append(
                        "<label>"
                        + "<input name='PlatformTypeGroup' type='checkbox' onclick=\"checkedThis(this);\" value="
                        + data.value[i].id
                        + " title=" + data.value[i].typeName + ">"
                        + data.value[i].typeName
                        + "</label>" + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;"
                    );
                }
                if ((i + 1) % 6 == 0) {
                    $("#checkbox_list").append("<br>");
                }
            }
        },
        error: function (data) {
            AjaxErrorDeal(data);
        }
    });
}

function isInArray(arr, value) {
    if (arr == null)
        return false;
    for (var i = 0; i < arr.length; i++) {
        if (value === arr[i]) {
            return true;
        }
    }
    return false;
}

function checkedThis(obj) {
    if (obj.checked)
        obj.checked = true;
    else
        obj.checked = false;
    var platformType = "";
    $('input:checkbox[name=PlatformTypeGroup]:checked').each(function (i) {
        if (i == 0)
            platformType = this.title;
        else
            platformType += "," + this.title;
    });
    $("#PlatformType").val(platformType);
}

$("#ServiceFeeUnit").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "服务费单位" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=ServiceFeeUnit&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#PaymentMode").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "缴费方式" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=PaymentMode&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {
    //calculateNextTimePayDate();
}).on('onUnsetSelectValue', function () {

});

//$("#PaymentMode").on("change", function (e) {
//    var paymentMode = $(this).val();
//    if (common.isEmpty(paymentMode)) {
//        calculateNextTimePayDate();
//    }
//});

//$("#ThisTimePayDate").on("change", function (e) {
//    calculateNextTimePayDate();
//});

$("#UseState").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "使用状态" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=UseState&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

function calculateNextTimePayDate() {
    var paymentMode = $("#PaymentMode").val();
    var thisTimePayDate = $("#ThisTimePayDate").val();
    var month = 1;
    var day = 1;

    if (!common.isEmpty(paymentMode) && !common.isEmpty(thisTimePayDate)) {
        var date = new Date(thisTimePayDate);
        if (paymentMode == "月付") {
            date.setMonth(date.getMonth() + 1);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "季度付") {
            date.setMonth(date.getMonth() + 3);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "半年付") {
            date.setMonth(date.getMonth() + 6);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "年付") {
            date.setFullYear(date.getFullYear() + 1);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "2年付") {
            date.setFullYear(date.getFullYear() + 2);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "3年付") {
            date.setFullYear(date.getFullYear() + 3);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "4年付") {
            date.setFullYear(date.getFullYear() + 4);
            month = date.getMonth() + 1;
            day = date.getDate();
        }
        else if (paymentMode == "5年付") {
            date.setFullYear(date.getFullYear() + 5);
            month = date.getMonth() + 1;
            day = date.getDate();
        }

        $("#NextTimePayDate").val(date.getFullYear() + '-' + common.getFormatDate(month) + '-' + common.getFormatDate(day));
    }
    else
        $("#NextTimePayDate").val("");
}
var checkRight = $("#CheckRight").val();
//console.log(checkRight)
if (checkRight =="'True'") {
    common.FormDisable(true);
    $("#FirstSigningTime").prop('disabled', 'disabled');
    $("#InstallDate").prop('disabled', 'disabled');
    $("#ThisTimePayDate").prop('disabled', 'disabled');
    $("#NextTimePayDate").prop('disabled', 'disabled');
    $("#LastPayDate").prop('disabled', 'disabled');
    $("#UseStateDate").prop('disabled', 'disabled');
    common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
    common.SetBackGroundColor("InstallDate", "#e5e6e7");
    common.SetBackGroundColor("ThisTimePayDate", "#e5e6e7");
    common.SetBackGroundColor("NextTimePayDate", "#e5e6e7");
    common.SetBackGroundColor("LastPayDate", "#e5e6e7");
    common.SetBackGroundColor("UseStateDate", "#e5e6e7");
    $("#btnSave").hide();
}


$("#btnEdit").click(function () {
    common.FormDisable(false);
    $("#FirstSigningTime").prop('disabled', '');
    $("#InstallDate").prop('disabled', '');
    $("#ThisTimePayDate").prop('disabled', '');
    $("#NextTimePayDate").prop('disabled', '');
    $("#LastPayDate").prop('disabled', '');
    $("#UseStateDate").prop('disabled', '');
    common.SetBackGroundColor("FirstSigningTime", "#FFFFFF");
    common.SetBackGroundColor("InstallDate", "#FFFFFF");
    common.SetBackGroundColor("ThisTimePayDate", "#FFFFFF");
    common.SetBackGroundColor("NextTimePayDate", "#FFFFFF");
    common.SetBackGroundColor("LastPayDate", "#FFFFFF");
    common.SetBackGroundColor("UseStateDate", "#FFFFFF");

    $("#btnEdit").hide();
   /* $("#btnSave").show();*/
    $("#btnSaveCheck").show();
});

$("#btnCheck").click(function () {

    var installationMode = $("#InstallationMode").val();
    if (common.isEmpty(installationMode)) {
        layer.msg("安装模式不能为空");
        return false;
    }

    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var installDate = $("#InstallDate").val();
    if (common.isEmpty(installDate)) {
        layer.msg("安装日期不能为空");
        return false;
    }

    var departmentName = $("#DepartmentName").val();
    if (common.isEmpty(departmentName)) {
        layer.msg("部门不能为空");
        return false;
    }

    var business = $("#Business").val();
    if (common.isEmpty(business)) {
        layer.msg("业务员不能为空");
        return false;
    }

    var firstSigner = $("#FirstSigner").val();
    if (common.isEmpty(firstSigner)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSigningTime = $("#FirstSigningTime").val();
    if (common.isEmpty(firstSigningTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var serviceFee = $("#ServiceFee").val();
    if (common.isEmpty(serviceFee) || serviceFee == 0) {
        layer.msg("服务费不能为空或0");
        return false;
    }

    var serviceFeeUnit = $("#ServiceFeeUnit").val();
    if (common.isEmpty(serviceFeeUnit)) {
        layer.msg("服务费单位不能为空");
        return false;
    }

    var paymentMode = $("#PaymentMode").val();
    if (common.isEmpty(paymentMode)) {
        layer.msg("缴费方式不能为空");
        return false;
    }

    var installFee = $("#InstallFee").val();
    if (common.isEmpty(installFee)) {
        layer.msg("安装费不能为空");
        return false;
    }

    var nextTimePayDate = $("#NextTimePayDate").val();
    if (common.isEmpty(nextTimePayDate)) {
        layer.msg("下次缴费时间不能为空");
        return false;
    }
    var id = $("#Id").val();
    var arr = common.GetSelected(id);
    parent.layer.confirm("确认要审核这条数据？", function () {
        $.ajax({
            url: "/BasicInformation/Check",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(arr.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (res != "ok" && res != "no") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                }
                else if (res == "ok") {
                    parent.layer.msg("操作成功", { icon: 1 });
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg("操作失败", { icon: 2 });
                }
            }
        });
    });
});