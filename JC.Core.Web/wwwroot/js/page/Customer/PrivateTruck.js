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
    parent.layer.closeAll();
});

$("#UseState").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "使用状态" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=UseState&typeGroupName=",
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

$("#alreadyPaid").bind("click", function () {
    $('#FollowCondition').val("此车今年已缴费")
});
$("#beOutPlatform").bind("click", function () {
    $('#FollowCondition').val("此车不在我们货运平台")
});
$("#exitWebTaskPlaceAnOrder").bind("click", function () {
    var id = document.getElementById("Id").value;
    parent.layer.open({
        title: "选择任务类型",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruck/SelectTaskType?idArrayString=' + id],
        area: ['35%', '38%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});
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
        url: '/PrivateTruck/Follow',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromPrivateTruck').serialize(),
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
    parent.layer.closeAll();
});