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

$("#btnBack").bind("click", function () {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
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

$("#btnSave").click(function () {
    var batchFollowIdArrays = $("#BatchFollowIdArrays").val();
    batchFollowIdArrays = batchFollowIdArrays.split(",")
    var moveCompany = $("#MoveCompany").val();
    var nextFollowTime = $("#NextFollowTime").val();
    if (common.isEmpty(nextFollowTime)) {
        layer.msg("下次跟进时间不能为空");
        return false;
    }

    var useState = $("#UseState").val();
    if (common.isEmpty(useState)) {
        layer.msg("跟进状态不能为空");
        return false;
    }

    var followCondition = $("#FollowCondition").val();
    if (common.isEmpty(followCondition)) {
        layer.msg("跟进内容不能为空");
        return false;
    }

    $.ajax({
        type: 'POST',
        url: '/PrivateTruckDataAnalysis/StorageBatchFollowData',	//这是后端接口的url
        traditional: true,
        data: { BatchFollowIdArrays: batchFollowIdArrays, NextFollowTime: nextFollowTime, UseState: useState, FollowCondition: followCondition, MoveCompany: moveCompany},
        dataType: 'json',
        success: function (res) {
            if (res) {
                parent.layer.msg('成功跟进！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('跟进失败！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            }
        }
    });
});