$("#btnAddSave").click(function (e) {

    var name = $("#Name").val();
    if (common.isEmpty(name)) {
        layer.msg("角色名称不能为空");
        return false;
    }

    var description = $("#Description").val();
    if (common.isEmpty(description)) {
        layer.msg("描述不能为空");
        return false;
    }
            
    $.ajax({
        url: '/DingTalkRoles/EditDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('修改成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('修改失败！');
            }
        },
    });
       
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});