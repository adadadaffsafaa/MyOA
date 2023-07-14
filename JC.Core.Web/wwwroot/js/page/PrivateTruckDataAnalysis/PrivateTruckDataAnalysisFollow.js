$(document).ready(function () {
    moveCompanyShowOrHide();
});

$('#NextFollowTime').datetimepicker({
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

$('#LicenseExpirationTime').datetimepicker({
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

$("#btnBack").bind("click", function () {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});

$("#alreadyPaid").bind("click", function () {
    $('#FollowCondition').val("此车今年已缴费")
});
$("#beOutPlatform").bind("click", function () {
    $('#FollowCondition').val("此车不在我们货运平台")
});

$("#UseState").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "使用状态" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=PrivateUseState&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {
    moveCompanyShowOrHide();
}).on('onUnsetSelectValue', function () {

});

function moveCompanyShowOrHide() {
    var useState = $('#UseState').val();
    if (useState == "退网") {
        $("#divMoveCompany").show();
    } else {
        $("#divMoveCompany").hide();
    }
}

$("#btnSave").click(function () {

    var nextFollowTime = $("#UseState").val();
    if (common.isEmpty(nextFollowTime)) {
        layer.msg("跟进状态不能为空");
        return false;
    }

    var nextFollowTime = $("#FollowCondition").val();
    if (common.isEmpty(nextFollowTime)) {
        layer.msg("跟进内容不能为空");
        return false;
    }

    $.ajax({
        url: '/PrivateTruckDataAnalysis/Follow',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromPrivateTruckDataAnalysis').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('成功跟进！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('跟进失败！');
            }
        },
    });
});