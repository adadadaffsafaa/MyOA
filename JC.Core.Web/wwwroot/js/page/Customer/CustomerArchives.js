$("#btnAddSave").click(function () {
    basicInformationAdd();
});

function basicInformationAdd() {
    $.ajax({
        url: '/CustomerArchives/Add',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddCustomerArchives').serialize(),
        success: function (result) {
            if (result != null) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});

