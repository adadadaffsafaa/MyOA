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

}).on('onUnsetSelectValue', function () {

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

$('#EntryBusiness').select2({
    placeholder: "请选择入账业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#EntryBusiness").on("change", function (e) {
    var entryBusinessId = $(this).val();
    if (!common.isEmpty(entryBusinessId)) {
        $("#EntryBusinessId").val(entryBusinessId);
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

$('#UseState').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=使用状态',
        dataType: 'json'
    }
});

$("#UseState").on("change", function (e) {
    var useState = $(this).val();
    if (useState != "" && useState != null) {
        $("#UseStateName").val($("#UseState").select2("data")[0].text);
    }
    else {
        $("#UseStateName").val("");
    }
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

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

$("#btnInformationSave").click(function () {
    var installationMode = $("#InstallationMode").val(); //安装模式
    var motorCade = $("#MotorCade").val(); //隶属车队
    var costomerUnit = $("#CostomerUnit").val(); //客户单位名称
    var useState = $("#UseState").val(); //使用状态
    var equipmentName = $("#EquipmentName").val(); //设备名称
    var departmentId = $("#DepartmentId").val(); //部门
    var entryBusinessId = $("#EntryBusinessId").val(); //入账业务员
    var firstSignerId = $("#FirstSignerId").val(); //第一签约人
    var firstSigningTime = $("#FirstSigningTime").val(); //第一签约时间
    var nextTimePayDate = $("#NextTimePayDate").val(); //下次缴费时间
    var serviceFee = $("#ServiceFee").val(); //服务费
    var serviceFeeUnit = $("#ServiceFeeUnit").val(); //服务费单位
    var paymentMode = $("#PaymentMode").val(); //缴费方式
    var installFee = $("#InstallFee").val(); //安装费
    var carType = $("#CarType").val(); //车类型
    var costomerType = $("#CostomerType").val();//客户类型
    var belongingBusinessId = $("#BelongingBusinessId").val();//所属业务员Id
    var BelongingBusinessExt = $("#BelongingBusinessExt").val();//所属业务员名称
    var remarksExt = $("#RemarksExt").val();

    if (common.isEmpty(installationMode) && common.isEmpty(motorCade) &&common.isEmpty(remarksExt) && common.isEmpty(costomerUnit) && common.isEmpty(useState) && common.isEmpty(equipmentName) && common.isEmpty(departmentId) && common.isEmpty(entryBusinessId) && common.isEmpty(firstSignerId) && common.isEmpty(firstSigningTime) && common.isEmpty(nextTimePayDate) && common.isEmpty(serviceFee) && common.isEmpty(serviceFeeUnit) && common.isEmpty(paymentMode) && common.isEmpty(installFee) && common.isEmpty(carType) && common.isEmpty(costomerType) && common.isEmpty(BelongingBusinessExt) && common.isEmpty(belongingBusinessId) && common.isEmpty(installationMode)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $.ajax({
        url: '/BasicInformation/SaveBatchEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromBasicInformation').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
                $("#table_list").trigger("reloadGrid");
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});