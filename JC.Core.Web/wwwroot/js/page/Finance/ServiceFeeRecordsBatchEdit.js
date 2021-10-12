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

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

$("#btnSave").click(function () {
    var firstSigningTime = $("#FirstSigningTime").val();//第一次签约时间
    var nextTimePayDate = $("#NextTimePayDate").val();//下次缴费时间
    var entryAmount = $("#EntryAmount").val();//入账金额
    var entryDate = $("#EntryDate").val();//入账时间
    var entryType = $("#EntryType").val();//入账方式
    var preferentialAmount = $("#PreferentialAmount").val();//优惠金额
    var entryBusinessId = $("#EntryBusinessId").val(); //入账业务员

    if (common.isEmpty(firstSigningTime) && common.isEmpty(nextTimePayDate) && common.isEmpty(entryAmount) && common.isEmpty(entryDate) && common.isEmpty(entryType) && common.isEmpty(preferentialAmount) && common.isEmpty(entryBusinessId)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $.ajax({
        url: '/ServiceFeeRecords/SaveBatchEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#ServiceFeeRecords').serialize(),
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

$("#btnInstallSave").click(function () {
    var firstSigningTime = $("#FirstSigningTime").val();//第一次签约时间
    var nextTimePayDate = $("#NextTimePayDate").val();//下次缴费时间
    var entryAmount = $("#EntryAmount").val();//入账金额
    var entryDate = $("#EntryDate").val();//入账时间
    var entryType = $("#EntryType").val();//入账方式
    var preferentialAmount = $("#PreferentialAmount").val();//优惠金额
    var entryBusinessId = $("#EntryBusinessId").val(); //入账业务员

    if (common.isEmpty(firstSigningTime) && common.isEmpty(nextTimePayDate) && common.isEmpty(entryAmount) && common.isEmpty(entryDate) && common.isEmpty(entryType) && common.isEmpty(preferentialAmount) && common.isEmpty(entryBusinessId)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $.ajax({
        url: '/InstallPayment/SaveBatchEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#InstallPayment').serialize(),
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