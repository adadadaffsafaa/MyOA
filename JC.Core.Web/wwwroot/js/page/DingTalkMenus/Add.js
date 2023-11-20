$("#btnAddSave").click(function (e) {

    var name = $("#Name").val();
    if (common.isEmpty(name)) {
        layer.msg("菜单名称不能为空");
        return false;
    }

    var url = $("#Url").val();
    if (common.isEmpty(url)) {
        layer.msg("菜单地址不能为空");
        return false;
    }

    $.ajax({
        url: '/DingTalkMenus/IsExistName?name=' + name + "&url=" + url,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (result) {
            if (result) {
                $.ajax({
                    url: '/DingTalkMenus/AddDate',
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
                parent.layer.msg('该菜单已经存在，请勿重复添加！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});