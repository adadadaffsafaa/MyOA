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
        url: '/DingTalkRoles/IsExistName?name=' + name,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (result) {
            if (result) {
                $.ajax({
                    url: '/DingTalkRoles/AddDate',
                    dataType: "json",
                    async: true,
                    type: "POST",
                    data: $('#FromAdd').serialize(),
                    success: function (result) {
                        if (result) {
                            parent.layer.msg('添加成功！');
                            var index = parent.layer.getFrameIndex(window.name);
                            parent.layer.close(index);
                        } else {
                            parent.layer.msg('添加失败！');
                        }
                    },
                });
            } else {
                parent.layer.msg('该名称已经存在，请勿重复添加！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});