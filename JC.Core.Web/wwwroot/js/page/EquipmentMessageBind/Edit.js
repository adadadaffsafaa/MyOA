// 初始化设备名称下拉框
function initEquipmentNameSelect() {
    var equipmentName = $("#EquipmentNameValue").val();
    $.ajax({
        url: "/Type/GetTypeListWithTypeCode?typeGroupCode=Equipment&typeGroupName=",
        dataType: "json",
        async: true,
        type: "POST",
        success: function (req) {
            //请求成功时处理
            for (k in req) {
                for (var i = 0; i < req[k].length; i++) {
                    var selected = req[k][i]["typeName"] == equipmentName ? "selected" : "";
                    $("#EquipmentName").append("<option value='" + req[k][i]["typeName"] + "' " + selected + ">" + req[k][i]["typeName"] + "</option>");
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
    var equipmentMessageId = $("#EquipmentMessageId").val();
    var equipmentModel = $("#EquipmentModelValue").val();
    var batch = $("#BatchValue").val();
    
    $('#EquipmentModel').select2({
        placeholder: "请选择设备型号",
        allowClear: true,
        ajax: {
            url: '/EquipmentMessageBind/GetNetworkAccessProveEquipmentMessageData',
            dataType: 'json'
        }
    });

    // 如果有已选中的设备型号，设置初始值
    if (!common.isEmpty(equipmentMessageId) && !common.isEmpty(equipmentModel)) {
        var displayText = equipmentModel + (common.isEmpty(batch) ? "" : "(" + batch + ")");
        var option = new Option(displayText, equipmentMessageId, true, true);
        $("#EquipmentModel").append(option).trigger('change');
    }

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
            } else {
                // 如果select2 data不可用，尝试从隐藏字段获取（页面初始加载时）
                var manufacturer = $("#Manufacturer").val();
                var batch = $("#Batch").val();
                var gpsDeviceType = $("#GpsDeviceType").val();
                var gpsDeviceMode = $("#GpsDeviceMode").val();
                // 这些值已经在页面上设置了，不需要再次设置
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

    // 获取当前记录的ID，用于编辑时排除自身
    var currentId = $("#Id").val();
    
    // 校验设备名称是否已存在（排除当前记录）
    CheckEquipmentNameExists(equipmentName, currentId);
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
                Edit();
            }
        },
        error: function () {
            layer.msg('校验设备名称时发生错误，请重试！');
        }
    });
}

function Edit() {
    $.ajax({
        url: '/EquipmentMessageBind/EditEquipmentMessageBind',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditEquipmentMessageBind').serialize(),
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

