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

$('#EntryDate').datetimepicker({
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

$("#EntryType").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "入账方式" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=EntryType&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

common.FormDisable(true);
$("#FirstSigningTime").prop('disabled', 'disabled');
$("#InstallDate").prop('disabled', 'disabled');
$("#NextTimePayDate").prop('disabled', 'disabled');
$("#EntryDate").prop('disabled', 'disabled');
common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
common.SetBackGroundColor("InstallDate", "#e5e6e7");
common.SetBackGroundColor("NextTimePayDate", "#e5e6e7");
common.SetBackGroundColor("EntryDate", "#e5e6e7");
$("#btnSave").hide();

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

$("#btnEdit").click(function () {
    common.FormDisable(false);
    $("#FirstSigningTime").prop('disabled', '');
    $("#InstallDate").prop('disabled', '');
    $("#NextTimePayDate").prop('disabled', '');
    $("#EntryDate").prop('disabled', '');
    common.SetBackGroundColor("FirstSigningTime", "#FFFFFF");
    common.SetBackGroundColor("InstallDate", "#FFFFFF");
    common.SetBackGroundColor("NextTimePayDate", "#FFFFFF");
    common.SetBackGroundColor("EntryDate", "#FFFFFF");
    $("#btnEdit").hide();
    $("#btnSave").show();
});

$("#btnSave").click(function () {
    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("安装业务员不能为空");
        return false;
    }

    var entryBusinessId = $("#EntryBusinessId").val();
    if (common.isEmpty(entryBusinessId)) {
        layer.msg("入账业务员不能为空");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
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

    var installDate = $("#InstallDate").val();
    if (common.isEmpty(installDate)) {
        layer.msg("安装日期不能为空");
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

    var entryAmount = $("#EntryAmount").val();
    if (common.isEmpty(entryAmount)) {
        layer.msg("入账金额不能为空");
        return false;
    }

    var entryDate = $("#EntryDate").val();
    if (common.isEmpty(entryDate)) {
        layer.msg("入账时间不能为空");
        return false;
    }

    $.ajax({
        url: '/InstallPayment/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#InstallPayment').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                //var index = parent.layer.getFrameIndex(window.name);
                //parent.layer.close(index);
                //$("#table_list").trigger("reloadGrid");
                common.FormDisable(true);
                $("#FirstSigningTime").prop('disabled', 'disabled');
                $("#InstallDate").prop('disabled', 'disabled');
                $("#NextTimePayDate").prop('disabled', 'disabled');
                $("#EntryDate").prop('disabled', 'disabled');
                common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
                common.SetBackGroundColor("InstallDate", "#e5e6e7");
                common.SetBackGroundColor("NextTimePayDate", "#e5e6e7");
                common.SetBackGroundColor("EntryDate", "#e5e6e7");
                $("#btnSave").hide();
                $("#btnEdit").show();
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnCheck").click(function () {
    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("客户单位名称不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("安装业务员不能为空");
        return false;
    }

    var entryBusinessId = $("#EntryBusinessId").val();
    if (common.isEmpty(entryBusinessId)) {
        layer.msg("入账业务员不能为空");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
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

    var installDate = $("#InstallDate").val();
    if (common.isEmpty(installDate)) {
        layer.msg("安装日期不能为空");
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

    var entryAmount = $("#EntryAmount").val();
    if (common.isEmpty(entryAmount)) {
        layer.msg("入账金额不能为空");
        return false;
    }

    var entryDate = $("#EntryDate").val();
    if (common.isEmpty(entryDate)) {
        layer.msg("入账时间不能为空");
        return false;
    }

    var id = $("#Id").val();
    var arr = common.GetSelected(id);
    $.ajax({
        url: "/InstallPayment/EntryDateAndThisTimePayDateContrast",
        type: "POST",
        dataType: "json",
        data: JSON.stringify(id),
        contentType: "application/json, charset=utf-8",
        success: function (result) {
            if (result.isSame === true) {
                Check("确认要审核这条数据？", JSON.stringify(arr.Data))
            }
            else {
                Check("入账时间【" + result.entryDate + "】" + "和本次应缴费时间【" + result.thisTimePayDate + "】不一致，是否继续审核？", JSON.stringify(arr.Data))
            }
        }
    });
});

function Check(message, data) {
    parent.layer.confirm(message, function () {
        $.ajax({
            url: "/InstallPayment/Check",
            type: "POST",
            dataType: "json",
            data: data,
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
}