$("#btnAddSave").click(function (e) {

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    OneStopinSuranceCarNumEdit();
});

function OneStopinSuranceCarNumEdit() {

    $.ajax({
        url: '/InSurance/OneStopinSuranceCarNumEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopinSuranceCarNumEdit').serialize(),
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
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});