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

// 初始化设备型号下拉框
function initEquipmentModelSelect() {
    $('#EquipmentModel').select2({
        placeholder: "请选择设备型号",
        allowClear: true,
        ajax: {
            url: '/EquipmentMessageBind/GetNetworkAccessProveEquipmentMessageData',
            dataType: 'json'
        }
    });

    $("#EquipmentModel").on("change", function (e) {
        var id = $(this).val();
        if (!common.isEmpty(id)) {
            var selectedData = $("#EquipmentModel").select2("data")[0];
            if (selectedData) {
                $("#EquipmentMessageId").val(id);
                $("#Manufacturer").val(selectedData.manufacturer || "");
                $("#Batch").val(selectedData.batch || "");
                $("#GpsDeviceType").val(selectedData.gpsDeviceType || "");
                $("#GpsDeviceMode").val(selectedData.gpsDeviceMode || "");
            }
        }
        else {
            $("#EquipmentMessageId").val("");
            $("#Manufacturer").val("");
            $("#Batch").val("");
            $("#GpsDeviceType").val("");
            $("#GpsDeviceMode").val("");
        }
    });
}

$(document).ready(function () {
    initEquipmentNameSelect();
    initEquipmentModelSelect();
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

    // 校验设备名称是否已存在
    CheckEquipmentNameExists(equipmentName, null);
});

// 校验设备名称是否存在
function CheckEquipmentNameExists(equipmentName, excludeId) {
    $.ajax({
        url: '/EquipmentMessageBind/IsEquipmentNameExists',
        dataType: "json",
        async: true,
        type: "GET",
        data: { equipmentName: equipmentName, id: excludeId },
        success: function (exists) {
            if (exists) {
                layer.msg('该设备名称已经存在，不能重复绑定！');
                return false;
            } else {
                // 设备名称不存在，可以继续保存
                Add();
            }
        },
        error: function () {
            layer.msg('校验设备名称时发生错误，请重试！');
        }
    });
}

function Add() {
    $.ajax({
        url: '/EquipmentMessageBind/AddEquipmentMessageBind',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromAddEquipmentMessageBind').serialize(),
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
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});

