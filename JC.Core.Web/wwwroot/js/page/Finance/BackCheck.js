$('#OldThisTimePayDate').datetimepicker({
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

$('#OldNextTimePayDate').datetimepicker({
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

$('#OldLastPayDate').datetimepicker({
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


common.FormDisable(true);
$("#FirstSigningTime").prop('disabled', 'disabled');
$("#InstallDate").prop('disabled', 'disabled');
$("#NextTimePayDate").prop('disabled', 'disabled');
$("#EntryDate").prop('disabled', 'disabled');
$("#ThisTimePayDate").prop('disabled', 'disabled');
common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
common.SetBackGroundColor("InstallDate", "#e5e6e7");
common.SetBackGroundColor("NextTimePayDate", "#e5e6e7");
common.SetBackGroundColor("EntryDate", "#e5e6e7");
common.SetBackGroundColor("ThisTimePayDate", "#e5e6e7");

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});


$("#cancelCheck").click(function () {
    parent.layer.confirm("确认要取消审核这条数据？", function () {
        $.ajax({
            url: "/ServiceFeeRecords/BackCheck",
            type: "POST",
            async: true,
            dataType: "json",
            data: $('#ServiceFeeRecords').serialize(),
            success: function (res) {
                if (res != "ok" && res != "no") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                }
                else if (res == "ok") {
                    parent.layer.msg("操作成功", { icon: 1 });
                    var index = parent.layer.getFrameIndex(window.name);
                    parent.layer.close(index);
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg("操作失败", { icon: 2 });
                }
            }
        });
    });
});

