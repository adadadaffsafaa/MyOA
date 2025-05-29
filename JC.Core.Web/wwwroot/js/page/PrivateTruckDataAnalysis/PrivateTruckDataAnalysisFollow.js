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

$("#btnSMS").bind("click", function () {
    var dataId = $("#Id").val();
    var carnum = $("#CarNum").val();
    var driverTel = $("#ContactMode").val();
    sendSMS(dataId,carnum,driverTel);
});

//发送短信
function sendSMS(dataId, carnum, driverTel) {
    parent.layer.open({
        title: "发送短信",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/SMSData/SendSMS?dataId=' + dataId + '&carnum=' + carnum + '&phone=' + driverTel],
        area: ['80%', '60%'],
        success: function (layero, index) {
            layer.iframeAuto(index);
        }, end: function () {
            jQuery("#table_list").trigger("reloadGrid");
        }
    });
}