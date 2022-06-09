$("#btnSave").click(function () {

    $.ajax({
        url: '/BasicInformation/Charge',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromBasicInformation').serialize(),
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
    parent.layer.closeAll();
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});
