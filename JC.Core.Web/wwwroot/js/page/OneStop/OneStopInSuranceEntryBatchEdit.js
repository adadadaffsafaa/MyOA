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

$("#btnAddSave").click(function (e) {
    var belongsPersonExt = $("#BelongsPersonExt").val();
    var customerUnit = $("#CustomerUnit").val();
    var inSuranceCompanyName = $("#InSuranceCompanyName").val();
    var purchaseDate = $("#PurchaseDate").val();
    var inSuranceExpireDate = $("#InSuranceExpireDate").val();
    var contactPerson = $("#ContactPerson").val();
    var contactNumber = $("#ContactNumber").val();
    if (!common.isEmpty(contactNumber)) {
        if (isNaN(contactNumber)) {
            layer.msg("联系人电话必须是数字");
            return false;
        }
        if (contactNumber.toString().length != 11) {
            layer.msg("联系人电话必须为11位数字");
            return false;
        }
    }
    var entryTypeName = $("#EntryTypeName").val();
    var realityCollectionPeopleExt = $("#RealityCollectionPeopleExt").val();
    var remarks = $("#Remarks").val();

    if (!common.isEmpty(belongsPersonExt) || !common.isEmpty(customerUnit) || !common.isEmpty(inSuranceCompanyName) || !common.isEmpty(purchaseDate) || !common.isEmpty(inSuranceExpireDate) || !common.isEmpty(contactPerson) || !common.isEmpty(contactNumber) || !common.isEmpty(entryTypeName) || !common.isEmpty(realityCollectionPeopleExt) || !common.isEmpty(remarks)) {
        OneStopInSuranceEntryEdit();
    } else {
        layer.msg("不能全都为空");
        return false;
    }

});


function OneStopInSuranceEntryEdit() {

    $.ajax({
        url: '/OneStop/OneStopInSuranceEntryBatchEditOperate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopInSuranceEntryBatchEdit').serialize(),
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