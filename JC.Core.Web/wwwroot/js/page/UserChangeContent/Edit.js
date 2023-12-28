$('#DepartmentName').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/Department/GetDepartments',
        dataType: 'json'
    }
});

$("#DepartmentName").on("change", function (e) {
    var departmentId = $(this).val();
    if (departmentId != "" && departmentId != null) {
        $("#DepartmentId").val(departmentId);
        $("#DepartmentNameExt").val($("#DepartmentName").select2("data")[0].text);
    }
    else {
        $("#DepartmentId").val("");
        $("#DepartmentNameExt").val("");
    }
});

$('#GroupName').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/UserChangeContent/GetUsersGroup',
        dataType: 'json'
    }
});

$("#GroupName").on("change", function (e) {
    var groupId = $(this).val();
    if (groupId != "" && groupId != null) {
        $("#GroupId").val(groupId);
        $("#GroupNameExt").val($("#GroupName").select2("data")[0].text);
    }
    else {
        $("#GroupId").val("");
        $("#GroupNameExt").val("");
    }
});

$('#EndTime').datetimepicker({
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

$('#StartTime').datetimepicker({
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

$("#btnSave").click(function () {
    var departmentId = $("#DepartmentId").val();
    if (common.isEmpty(departmentId)) {
        layer.msg("部门不能为空");
        return false;
    }

    var groupId = $("#GroupId").val();
    if (common.isEmpty(groupId)) {
        layer.msg("小组不能为空");
        return false;
    }

    var startTime = $("#StartTime").val();
    if (common.isEmpty(startTime)) {
        layer.msg("开始时间不能为空");
        return false;
    }
    edit();
});

function edit() {
    $.ajax({
        url: '/UserChangeContent/Edit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditUserChangeContent').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('更新成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('更新失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});