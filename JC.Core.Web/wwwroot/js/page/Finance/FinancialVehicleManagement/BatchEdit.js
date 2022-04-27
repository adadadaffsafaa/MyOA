$(document).ready(function () {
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
        if (!common.isEmpty(firstSignerId)) {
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
});

$("#btnBatchEdit").click(function () {
    var costomerUnit = $("#CostomerUnit").val();
    var costomerType = $("#CostomerType").val();
    var carType = $("#CarType").val();
    var firstSigningTime = $("#FirstSigningTime").val();
    var firstSignerId = $("#FirstSignerId").val();
    var belongingBusinessId = $("#BelongingBusinessId").val();

    if (common.isEmpty(costomerUnit) && common.isEmpty(costomerType) && common.isEmpty(carType) && common.isEmpty(firstSigningTime) && common.isEmpty(firstSignerId) && common.isEmpty(belongingBusinessId)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $.ajax({
        url: '/FinancialVehicleManagement/SaveBatchEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FinancialVehicleManagementBatchEdit').serialize(),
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

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});