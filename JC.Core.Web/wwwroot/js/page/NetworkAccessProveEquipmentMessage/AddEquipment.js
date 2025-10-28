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
    var gpsDeviceType = $("#GpsDeviceType").val();
    var gpsDeviceMode = $("#GpsDeviceMode").val();

    Add(equipmentModel, manufacturer, batch, gpsDeviceType, gpsDeviceMode);
});


function Add(equipmentModel, manufacturer, batch, gpsDeviceType, gpsDeviceMode) {
    $.ajax({
        url: '/NetworkAccessProveEquipmentMessage/IsExistEquipmentModel?equipmentModel=' + equipmentModel + "&manufacturer=" + manufacturer + "&batch=" + batch + "&gpsDeviceType=" + gpsDeviceType + "&gpsDeviceMode=" + gpsDeviceMode,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (result) {
            if (result) {
                $.ajax({
                    url: '/NetworkAccessProveEquipmentMessage/AddEquipmentDate',
                    dataType: "json",
                    async: true,
                    type: "POST",
                    data: $('#FromAddEquipment').serialize(),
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
                parent.layer.msg('该设备型号存在同一批次的数据，请勿重复添加！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});