$("#btnAddSave").click(function (e) {
    var equipmentModel = $("#EquipmentModel").val();
    if (common.isEmpty(equipmentModel)) {
        layer.msg("设备型号不能为空");
        return false;
    }

    var manufacturer = $("#Manufacturer").val();
    if (common.isEmpty(manufacturer)) {
        layer.msg("生产厂家不能为空");
        return false;
    }

    var batch = $("#Batch").val();
    if (common.isEmpty(batch)) {
        layer.msg("批次不能为空");
        return false;
    }

    Edit();
});


function Edit() {

    $.ajax({
        url: '/NetworkAccessProveEquipmentMessage/EditEquipmentDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditEquipment').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('编辑成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('编辑失败！');
            }
        },
    });
        
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});