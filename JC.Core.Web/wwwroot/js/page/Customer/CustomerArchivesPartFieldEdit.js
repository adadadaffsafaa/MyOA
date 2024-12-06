$("#btnPartFieldEditSave").click(function () {
    var principal = $("#Principal").val();
    if (common.isEmpty(principal)) {
        layer.msg("负责人姓名不能为空");
        return false;
    }

    var principalPhone = $("#PrincipalPhone").val();
    if (common.isEmpty(principalPhone)) {
        layer.msg("负责人电话不能为空");
        return false;
    }

    var principalDuty = $("#PrincipalDuty").val();
    if (common.isEmpty(principalDuty)) {
        layer.msg("负责人职位不能为空");
        return false;
    }

    var nextFollowRemindTerm = $("#NextFollowRemindTerm").val();
    if (common.isEmpty(nextFollowRemindTerm)) {
        layer.msg("下次跟进提醒的期限不能为空");
        return false;
    } else if (parseInt(nextFollowRemindTerm) < 0) {
        layer.msg("下次跟进提醒的期限不能小于零");
        return false;
    } else if (parseInt(nextFollowRemindTerm) == 0) {
        layer.msg("下次跟进提醒的期限不能等于零");
        return false;
    }

    var address = $("#Address").val();
    if (common.isEmpty(address)) {
        layer.msg("地址不能为空");
        return false;
    }

    $.ajax({
        url: '/CustomerArchives/PartFieldEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromCustomerArchivesPartFieldEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});

$('#ContractStartDate').datetimepicker({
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

$('#ContractExpireDate').datetimepicker({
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