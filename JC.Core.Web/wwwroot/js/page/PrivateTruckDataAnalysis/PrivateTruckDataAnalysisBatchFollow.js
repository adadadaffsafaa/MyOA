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

$("#exitWebTaskPlaceAnOrder").bind("click", function () {
    var batchFollowIdArrays = $("#BatchFollowIdArrays").val();
    parent.layer.open({
        title: "选择任务类型",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruck/SelectTaskType?idArrayString=' + batchFollowIdArrays],
        area: ['35%', '38%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#btnSave").click(function () {
    var batchFollowIdArrays = $("#BatchFollowIdArrays").val();
    batchFollowIdArrays = batchFollowIdArrays.split(",")
    var moveCompany = $("#MoveCompany").val();
    var nextFollowTime = $("#NextFollowTime").val();
    var contactMode = $("#ContactMode").val();
    var followUpType = $("#FollowUpType").val();

    var followCondition = $("#FollowCondition").val();
    if (common.isEmpty(followCondition)) {
        layer.msg("跟进内容不能为空");
        return false;
    }

    $.ajax({
        type: 'POST',
        url: '/PrivateTruckDataAnalysis/StorageBatchFollowData',	//这是后端接口的url
        traditional: true,
        data: { BatchFollowIdArrays: batchFollowIdArrays, NextFollowTime: nextFollowTime, FollowCondition: followCondition, MoveCompany: moveCompany, ContactMode: contactMode, FollowUpType: followUpType },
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