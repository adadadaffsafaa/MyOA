$(document).ready(function () {
    initDisabled();
    initBackgroundColor();
});

function initDisabled() {
    $("#CostomerUnit").prop('disabled', 'disabled');
    $("#CostomerType").prop('disabled', 'disabled');
    $("#CarType").prop('disabled', 'disabled');
    $("#FirstSigningTime").prop('disabled', 'disabled');
    $("#FirstSigner").prop('disabled', 'disabled');
    $("#BelongingBusiness").prop('disabled', 'disabled');
    $("#ModifiedContents").prop('disabled', 'disabled');
}

function initBackgroundColor() {
    common.SetBackGroundColor("CostomerUnit", "#e5e6e7");
    common.SetBackGroundColor("CostomerType", "#e5e6e7");
    common.SetBackGroundColor("CarType", "#e5e6e7");
    common.SetBackGroundColor("FirstSigningTime", "#e5e6e7");
    common.SetBackGroundColor("FirstSigner", "#e5e6e7");
    common.SetBackGroundColor("BelongingBusiness", "#e5e6e7");
    common.SetBackGroundColor("ModifiedContents", "#e5e6e7");
}

$("#btnSave").click(function () {
    $.ajax({
        url: '/FinancialVehicleManagement/SaveEdit',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FinancialVehicleManagementEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                parent.layer.close(parent.layer.getFrameIndex(window.name));
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    parent.layer.closeAll();
});