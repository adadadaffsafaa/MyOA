const equipmentTypeSourceMap = {
    设备: "/Type/GetTypeListWithTypeCode?typeGroupCode=Equipment&typeGroupName=",
    常规配件: "/Type/GetTypeListWithTypeCode?typeGroupCode=RegularAccessories&typeGroupName=",
    摄像头配件: "/Type/GetTypeListWithTypeCode?typeGroupCode=CameraAccessories&typeGroupName=",
    存储配件: "/Type/GetTypeListWithTypeCode?typeGroupCode=StorageAccessories&typeGroupName="
};

function initEquipmentTypeSelect(initialType) {
    $("#EquipmentType").select2({
        placeholder: "请选择设备类型",
        allowClear: true,
        width: "100%"
    });
    if (!common.isEmpty(initialType)) {
        $("#EquipmentType").val(initialType).trigger("change");
    }
}

function initEquipmentNameSelect(initialName) {
    $("#EquipmentName").select2({
        placeholder: "请选择设备名称",
        allowClear: true,
        width: "100%"
    });

    if (!common.isEmpty(initialName)) {
        $("#EquipmentName").val(initialName).trigger("change");
    }
}

// 根据设备类型加载名称列表
function loadEquipmentNames(typeCode, selectedName) {
    $("#EquipmentName").empty().append("<option value=''>请选择</option>");

    var requestUrl = equipmentTypeSourceMap[typeCode];
    if (common.isEmpty(typeCode) || common.isEmpty(requestUrl)) {
        $("#EquipmentName").trigger("change");
        return;
    }

    $.ajax({
        url: requestUrl,
        dataType: "json",
        async: true,
        type: "POST",
        success: function (req) {
            for (var k in req) {
                if (!req.hasOwnProperty(k)) continue;
                for (var i = 0; i < req[k].length; i++) {
                    var typeName = req[k][i]["typeName"];
                    $("#EquipmentName").append("<option value='" + typeName + "'>" + typeName + "</option>");
                }
            }
            if (!common.isEmpty(selectedName)) {
                $("#EquipmentName").val(selectedName);
            }
            $("#EquipmentName").trigger("change");
        }
    });
}

$(document).ready(function () {
    var initialType = $("#EquipmentType").val();
    var initialName = $("#EquipmentName").data("selected");

    initEquipmentTypeSelect(initialType);
    initEquipmentNameSelect(initialName);

    // 初始载入对应类型下的设备名称
    loadEquipmentNames(initialType, initialName);

    $("#EquipmentType").on("change", function () {
        loadEquipmentNames($(this).val(), "");
    });
});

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

    OneStopAnnualAuditEntryEdit();
});


function OneStopAnnualAuditEntryEdit() {

    $.ajax({
        url: '/TechnicalServiceCommission/EditEquipmentCommissionDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEditEquipmentCommission').serialize(),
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