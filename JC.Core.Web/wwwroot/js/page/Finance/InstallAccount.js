$("#btnAddSave").click(function () {
    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("单位名称不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("安装业务员不能为空");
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
    installAccountAdd();
});

function installAccountAdd() {
    $.ajax({
        url: '/InstallAccount/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddInstallAccount').serialize(),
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

//暂时屏蔽，编辑操作由超级管理员操作，只采用修改哪个就更新哪个，不需要自动查询数据
/*$("#CostomerUnit").on("change", function (e) {
    var costomerUnit = $(this).val();
    var id = $("#Id").val();
    var d = new Date();
    var time = d.getFullYear() + '-' + common.getFormatDate(d.getMonth() + 1) + '-' + common.getFormatDate(d.getDate());
    if (!common.isEmpty(costomerUnit)) {
        $.ajax({
            url: '/BasicInformation/FindLastByCostomerUnitAsync?id=' + id + '&costomerUnit=' + costomerUnit,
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
                    }
                } else {
                    $("#select2-FirstSigner-container").html("");
                    $("#FirstSignerId").val("");
                    $("#FirstSignerExt").val("");
                    $("#FirstSigningTime").val(time);
                }
            },
        });
    } else {
        $("#select2-FirstSigner-container").html("");
        $("#FirstSignerId").val("");
        $("#FirstSignerExt").val("");
        $("#FirstSigningTime").val(time);
    }
});*/

$("#btnSave").click(function () {
    var costomerUnit = $("#CostomerUnit").val();
    if (common.isEmpty(costomerUnit)) {
        layer.msg("单位名称不能为空");
        return false;
    }

    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    if (common.isEmpty(carNum) && common.isEmpty(terminalID)) {
        layer.msg("车牌号和车载号必须填一个");
        return false;
    }

    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
        return false;
    }

    var businessId = $("#BusinessId").val();
    if (common.isEmpty(businessId)) {
        layer.msg("安装业务员不能为空");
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

    installAccountEdit();
    $('#loading').show();
    $("#btnSave").button("loading");
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

function installAccountEdit() {
    $.ajax({
        url: '/InstallAccount/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditInstallAccount').serialize(),
        success: function (result) {
            if (result != null) {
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
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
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
    placeholder: "请选择业务员",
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

$("#InstallFee").on("change", function (e) {
    var installFee = $(this).val();
    var receivedAmount = $("#ReceivedAmount").val();
    if (!common.isRealNum(installFee)) {
        installFee = 0;
        $("#InstallFee").val(installFee);
    }
    if (!common.isRealNum(receivedAmount)) {
        receivedAmount = 0;
        $("#ReceivedAmount").val(receivedAmount);
    }
    $("#ReceivableAmount").val(installFee);
    var notReceivedAmount = installFee - receivedAmount;
    if (notReceivedAmount < 0)
        notReceivedAmount = 0;
    $("#NotReceivedAmount").val(notReceivedAmount);
});

$("#ReceivableAmount").on("change", function (e) {
    var receivableAmount = $(this).val();
    var receivedAmount = $("#ReceivedAmount").val();
    if (!common.isRealNum(receivableAmount)) {
        receivableAmount = 0;
        $("#ReceivableAmount").val(receivableAmount);
    }
    if (!common.isRealNum(receivedAmount)) {
        receivedAmount = 0;
        $("#ReceivedAmount").val(receivedAmount);
    }
    var notReceivedAmount = receivableAmount - receivedAmount;
    if (notReceivedAmount < 0)
        notReceivedAmount = 0;
    $("#NotReceivedAmount").val(notReceivedAmount);
});

$("#ReceivedAmount").on("change", function (e) {
    var receivedAmount = $(this).val();
    var receivableAmount = $("#ReceivableAmount").val();
    if (!common.isRealNum(receivedAmount)) {
        receivedAmount = 0;
        $("#ReceivedAmount").val(receivedAmount);
    }
    if (!common.isRealNum(receivableAmount)) {
        receivableAmount = 0;
        $("#ReceivableAmount").val(receivableAmount);
    }
    var notReceivedAmount = receivableAmount - receivedAmount;
    if (notReceivedAmount < 0)
        notReceivedAmount = 0;
    $("#NotReceivedAmount").val(notReceivedAmount);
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