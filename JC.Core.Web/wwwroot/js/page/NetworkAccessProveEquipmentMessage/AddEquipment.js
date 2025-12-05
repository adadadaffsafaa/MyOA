// 初始化设备名称下拉框
function initEquipmentNameSelect() {
    $.ajax({
        url: "/Type/GetTypeListWithTypeCode?typeGroupCode=Equipment&typeGroupName=",
        dataType: "json",
        async: true,
        type: "POST",
        success: function (req) {
            //请求成功时处理
            for (k in req) {
                for (var i = 0; i < req[k].length; i++) {
                    $("#EquipmentName").append("<option value='" + req[k][i]["typeName"] + "'>" + req[k][i]["typeName"] + "</option>");
                }
            }
            // 初始化为可搜索下拉
            $("#EquipmentName").select2({
                placeholder: "请选择设备名称",
                allowClear: true,
                width: '100%'
            });
        },
    });
}

$(document).ready(function () {
    initEquipmentNameSelect();
});

$("#btnAddSave").click(function (e) {
    var equipmentName = $("#EquipmentName").val();
    if (common.isEmpty(equipmentName)) {
        layer.msg("设备名称不能为空");
        return false;
    }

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

    Add(equipmentName, equipmentModel, manufacturer, batch, gpsDeviceType, gpsDeviceMode);
});


function Add(equipmentName, equipmentModel, manufacturer, batch) {
    $.ajax({
        url: '/NetworkAccessProveEquipmentMessage/IsExistEquipmentModel?equipmentName=' + equipmentName + "&equipmentModel=" + equipmentModel + "&manufacturer=" + manufacturer + "&batch=" + batch,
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