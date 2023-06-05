$("#btnAddSave").click(function (e) {
    var equipmentName = $("#EquipmentName").val();
    if (common.isEmpty(equipmentName)) {
        layer.msg("设备名称不能为空");
        return false;
    }

    var equipmentCommission = $("#EquipmentCommission").val();
    if (isNaN(equipmentCommission)) {
        layer.msg("请输入数字");
        return false;
    } else if (equipmentCommission == 0) {
        layer.msg("设备提成费用不能为0");
        return false;
    } else if (equipmentCommission < 0) {
        layer.msg("设备提成费用不能小于0");
        return false;
    } else if ((equipmentCommission.toString()).indexOf(".") != -1 && equipmentCommission.toString().split('.')[1].length > 2) { //判断小数部分是否超过三位
        layer.msg("设备提成费用不能超过两位小数");
        return false;
    }

    var equipmentType = $("#EquipmentType").val();
    if (common.isEmpty(equipmentType)) {
        layer.msg("设备类型不能为空");
        return false;
    }

    OneStopAnnualAuditEntryEdit(equipmentName);
});


function OneStopAnnualAuditEntryEdit(equipmentName) {
    $.ajax({
        url: '/TechnicalServiceCommission/IsExistEquipmentName?equipmentName=' + equipmentName,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (result) {
            if (result) {
                $.ajax({
                    url: '/TechnicalServiceCommission/AddEquipmentCommissionDate',
                    dataType: "json",
                    async: true,
                    type: "POST",
                    data: $('#FromAddEquipmentCommission').serialize(),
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
                parent.layer.msg('该设备名称已经存在，请勿重复添加！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});