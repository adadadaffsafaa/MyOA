$("#btnAddSave").click(function () {

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户单位不能为空");
        return false;
    }

    var customerType = $("#CustomerType").val();
    if (common.isEmpty(customerType)) {
        layer.msg("客户类型不能为空");
        return false;
    }

    var principal = $("#Principal").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSignatory = $("#FirstSignatory").val();
    if (common.isEmpty(firstSignatory)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSignTime = $("#FirstSignTime").val();
    if (common.isEmpty(firstSignTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

    CustomerArchivesAdd();
});

function CustomerArchivesAdd() {
    $.ajax({
        url: '/CustomerArchives/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddCustomerArchives').serialize(),
        success: function (result) {
            if (result == "exist") {
                layer.msg("该客户单位已存在，不允许再次提交保存");
            } else if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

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

$('#Principal').select2({
    placeholder: "请选择负责人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#Principal").on("change", function (e) {
    var principalId = $(this).val();
    if (!common.isEmpty(principalId)) {
        $("#PrincipalId").val(principalId);
        $("#PrincipalExt").val($("#Principal").select2("data")[0].text);
    }
    else {
        $("#PrincipalId").val("");
        $("#PrincipalExt").val("");
    }
});

$('#FirstSignatory').select2({
    placeholder: "请选择第一签约人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#FirstSignatory").on("change", function (e) {
    var firstSignatoryId = $(this).val();
    if (!common.isEmpty(firstSignatoryId)) {
        $("#FirstSignatoryId").val(firstSignatoryId);
        $("#FirstSignatoryExt").val($("#FirstSignatory").select2("data")[0].text);
    }
    else {
        $("#FirstSignatoryId").val("");
        $("#FirstSignatoryExt").val("");
    }
});

$('#FirstSignTime').datetimepicker({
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

$("#MemberShipGroup").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "所属集团" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=Group&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#BelongingBusiness").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "所属业务员" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/TypeGroup/GetTypes_UserExt",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#CustomerType").bsSuggest({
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

$("#btnSave").click(function () {

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户单位不能为空");
        return false;
    }

    var customerType = $("#CustomerType").val();
    if (common.isEmpty(customerType)) {
        layer.msg("客户类型不能为空");
        return false;
    }

    var principal = $("#PrincipalId").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var firstSignatory = $("#FirstSignatory").val();
    if (common.isEmpty(firstSignatory)) {
        layer.msg("第一签约人不能为空");
        return false;
    }

    var firstSignTime = $("#FirstSignTime").val();
    if (common.isEmpty(firstSignTime)) {
        layer.msg("第一签约时间不能为空");
        return false;
    }

    var belongingBusiness = $("#BelongingBusiness").val();
    if (common.isEmpty(belongingBusiness)) {
        layer.msg("所属业务员不能为空");
        return false;
    }

    $.ajax({
        url: '/CustomerArchives/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromCustomerArchives').serialize(),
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
    parent.layer.closeAll();
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});