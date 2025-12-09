$('#NewVehicleTerminalTypeSelect').select2({
    placeholder: "请选择车载终端型号",
    allowClear: true,
    ajax: { url: '/NetworkAccessProve/GetNetworkAccessProveEquipmentMessageData', dataType: 'json' }
});

$("#NewVehicleTerminalTypeSelect").on("change", function () {
    var id = $(this).val();
    if (id) {
        var data = $("#NewVehicleTerminalTypeSelect").select2("data")[0];
        $("#NewVehicleTerminalType").val(data.equipmentModel);
        $("#ProduceFactory").val(data.manufacturer);
        $("#GpsDeviceType").val(data.gpsDeviceType);
    }
    else {
        $("#NewVehicleTerminalType").val("");
        $("#ProduceFactory").val("");
        $("#GpsDeviceType").val("");
    }
});

$('#OldVehicleTerminalTypeSelect').select2({
    placeholder: "请选择车载终端型号",
    allowClear: true,
    ajax: { url: '/NetworkAccessProve/GetNetworkAccessProveEquipmentMessageData', dataType: 'json' }
});

$("#OldVehicleTerminalTypeSelect").on("change", function () {
    var id = $(this).val();
    if (id) {
        var data = $("#OldVehicleTerminalTypeSelect").select2("data")[0];
        $("#OldVehicleTerminalType").val(data.equipmentModel);
    }
    else {
        $("#OldVehicleTerminalType").val("");
    }
});

var oldVehicleTerminalType = $("#OldVehicleTerminalType").val();
if (!common.isEmpty(oldVehicleTerminalType)) {
    var oldVehicleTerminalTypeOption = new Option(oldVehicleTerminalType, oldVehicleTerminalType, true, true);
    $("#OldVehicleTerminalTypeSelect").append(oldVehicleTerminalTypeOption);
}

var newVehicleTerminalType = $("#NewVehicleTerminalType").val();
if (!common.isEmpty(newVehicleTerminalType)) {
    var newVehicleTerminalTypeOption = new Option(newVehicleTerminalType, newVehicleTerminalType, true, true);
    $("#NewVehicleTerminalTypeSelect").append(newVehicleTerminalTypeOption);
}

$('#ReplaceDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

var proveRemarksMaxLength = 32;
function updateProveRemarksCounter() {
    var $proveRemarks = $("#ProveRemarks");
    var currentLength = ($proveRemarks.val() || "").length;
    var isOver = currentLength > proveRemarksMaxLength;
    $("#proveRemarksCounter")
        .text(currentLength + "/" + proveRemarksMaxLength)
        .toggleClass("text-danger", isOver);
    $proveRemarks.closest(".form-group").toggleClass("has-error", isOver);
}
$("#ProveRemarks").on("input", updateProveRemarksCounter);
updateProveRemarksCounter();


$("#btnAddSave").click(function (e) {
    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    if (common.isEmpty($("#GpsDeviceModel").val())) {
        layer.msg("卫星定位装置模式不能为空");
        return false;
    }

    // 备注（证明打印）长度校验
    var proveRemarks = $("#ProveRemarks").val();
    if (!common.isEmpty(proveRemarks) && proveRemarks.length > 32) {
        layer.msg("备注（证明打印）长度不能超过32个字符");
        return false;
    }

    $.ajax({
        url: '/ReplaceGpsDeviceModeProve/EditDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEdit').serialize(),
        success: function (result) {
            if (result.success) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！' + result.message);
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});
