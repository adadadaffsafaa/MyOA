// 初始化时根据现有的业务类别显示相应的字段
$(document).ready(function () {
    if ($("#IsReplaceSim").is(':checked')) {
        $('#simFields').show();
    }
    if ($("#IsReplaceVehicleTerminal").is(':checked')) {
        $('#terminalFields').show();
        $('#terminalFields2').show();
        $('#terminalFields3').show();
    }
});

// 处理业务类别复选框点击事件
$('.business-type').click(function () {
    var isChecked = $(this).is(':checked');
    var type = $(this).data('type');

    if (type === 'sim') {
        $('#simFields').toggle(isChecked);
    } else if (type === 'terminal') {
        $('#terminalFields').toggle(isChecked);
        $('#terminalFields2').toggle(isChecked);
        $('#terminalFields3').toggle(isChecked);
    }
});

$('#NewVehicleTerminalTypeSelect').select2({
    placeholder: "请选择车载终端型号",
    allowClear: true,
    ajax: {
        url: '/NetworkAccessProve/GetNetworkAccessProveEquipmentMessageData',
        dataType: 'json'
    }
});

$("#NewVehicleTerminalTypeSelect").on("change", function (e) {
    var id = $(this).val();
    if (!common.isEmpty(id)) {
        $("#NewVehicleTerminalType").val($("#NewVehicleTerminalTypeSelect").select2("data")[0].equipmentModel);
        $("#ProduceFactory").val($("#NewVehicleTerminalTypeSelect").select2("data")[0].manufacturer);
        $("#GpsDeviceType").val($("#NewVehicleTerminalTypeSelect").select2("data")[0].gpsDeviceType);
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
    ajax: {
        url: '/NetworkAccessProve/GetNetworkAccessProveEquipmentMessageData',
        dataType: 'json'
    }
});

$("#OldVehicleTerminalTypeSelect").on("change", function (e) {
    var id = $(this).val();
    if (!common.isEmpty(id)) {
        $("#OldVehicleTerminalType").val($("#OldVehicleTerminalTypeSelect").select2("data")[0].equipmentModel);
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

$('#RepairDate').datetimepicker({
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

$('#MaintainDate').datetimepicker({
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

$('#HandleDate').datetimepicker({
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

$('#WorkDate').datetimepicker({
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

$("#btnAddSave").click(function (e) {
    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
        return false;
    }

    // 验证业务类别 - 至少选择一个
    var isMaintainVehicleTerminal = $("#IsMaintainVehicleTerminal").is(':checked');
    var isReplaceSim = $("#IsReplaceSim").is(':checked');
    var isReplaceVehicleTerminal = $("#IsReplaceVehicleTerminal").is(':checked');

    if (!isMaintainVehicleTerminal && !isReplaceSim && !isReplaceVehicleTerminal) {
        layer.msg("请至少选择一个业务类别");
        return false;
    }

    // 验证更换sim卡号相关字段
    if (isReplaceSim) {
        if (common.isEmpty($("#OldSImCardNumber").val())) {
            layer.msg("原卡号不能为空");
            return false;
        }
        if (common.isEmpty($("#NewSImCardNumber").val())) {
            layer.msg("新卡号不能为空");
            return false;
        }
    }

    // 验证更换车载终端相关字段
    if (isReplaceVehicleTerminal) {
        if (common.isEmpty($("#OldVehicleTerminalType").val())) {
            layer.msg("原终端型号不能为空");
            return false;
        }
        if (common.isEmpty($("#NewVehicleTerminalType").val())) {
            layer.msg("新终端型号不能为空");
            return false;
        }
        if (common.isEmpty($("#GpsDeviceType").val())) {
            layer.msg("卫星定位模块型号不能为空");
            return false;
        }
        if (common.isEmpty($("#ProduceFactory").val())) {
            layer.msg("生产厂家不能为空");
            return false;
        }
        if (common.isEmpty($("#GpsDeviceModel").val())) {
            layer.msg("卫星定位装置模式不能为空");
            return false;
        }
    }

    // 处理业务类别未选中时的字段清空
    if (!isReplaceSim) {
        $("#OldSImCardNumber").val('');
        $("#NewSImCardNumber").val('');
    }
    if (!isReplaceVehicleTerminal) {
        $("#OldVehicleTerminalType").val('');
        $("#NewVehicleTerminalType").val('');
        $("#GpsDeviceType").val('');
        $("#ProduceFactory").val('');
        $("#GpsDeviceModel").val('');
    }

    $.ajax({
        url: '/MaintainProve/EditDate',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromEdit').serialize(),
        success: function (result) {
            if (result.success) {
                parent.layer.msg('编辑成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('编辑失败！' + result.message);
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});

