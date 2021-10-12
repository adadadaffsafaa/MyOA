$("#btnSave").click(function () {
    var entryAmount = $("#EntryAmount").val();
    if (common.isEmpty(entryAmount) || entryAmount == 0) {
        layer.msg("入账金额不能为空或0");
        return false;
    }

    var receivableAmount = $("#ReceivableAmount").val();
    if (entryAmount > receivableAmount) {
        layer.msg("入账金额不能大于应收金额");
        return false;
    }

    var entryDate = $("#EntryDate").val();
    if (common.isEmpty(entryDate)) {
        layer.msg("入账时间不能为空");
        return false;
    }

    var entryType = $("#EntryType").val();
    if (common.isEmpty(entryType)) {
        layer.msg("入账方式不能为空");
        return false;
    }

    var entryBusinessId = $("#EntryBusinessId").val();
    if (common.isEmpty(entryBusinessId)) {
        layer.msg("入账业务员不能为空");
        return false;
    }

    var nextTimePayDate = $("#NextTimePayDate").val();
    if (common.isEmpty(nextTimePayDate)) {
        layer.msg("下次缴费时间不能为空");
        return false;
    }

    $.ajax({
        url: '/InstallBatchPayment/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddInstallBatchPayment').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('批量操作成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('批量操作失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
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

$('#EntryBusiness').select2({
    placeholder: "请选择安装业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#EntryBusiness").on("change", function (e) {
    debugger;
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