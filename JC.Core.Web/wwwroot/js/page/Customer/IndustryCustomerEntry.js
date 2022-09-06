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

$('#EntryTime').datetimepicker({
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
    } else {
        $("#EntryBusinessId").val("");
        $("#EntryBusinessExt").val("");
    }
});

$("#btnBack").bind("click", function () {
    parent.layer.closeAll();
});

$("#btnEntry").bind("click", function () {
    var entryTime = $("#EntryTime").val();
    var entryMoney = $("#EntryMoney").val();
    var entryType = $("#EntryType").val();
    var entryBusiness = $("#EntryBusiness").val();
    var money = $("#Money").val();
    if (entryTime == null && entryTime == "") {
        layer.msg("入账时间不能为空");
        return false;
    } else if (entryMoney == null && entryMoney == "") {
        layer.msg("入账金额不能为空");
        return false;
    } else if (entryType == null && entryType == "") {
        layer.msg("入账方式不能为空");
        return false;
    } else if (entryBusiness == null && entryBusiness == "") {
        layer.msg("入账时间不能为空");
        return false;
    } else if (parseFloat(entryMoney) != parseFloat(money)) {
        layer.msg("入账金额不等于应收金额");
        return false;
    }

    $.ajax({
        url: '/IndustryCustomerAccount/confirmEntry',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromIndustryCustomerEntry').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('入账操作成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('入账操作失败！');
            }
        },
    });
})