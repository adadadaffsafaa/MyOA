$('#ChangeBelongingBusiness').select2({
    placeholder: "请选择所属业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#ChangeBelongingBusiness").on("change", function (e) {
    var changeBelongingBusinessId = $(this).val();
    if (!common.isEmpty(changeBelongingBusinessId)) {
        $("#ChangeBelongingBusinessId").val(changeBelongingBusinessId);
        $("#ChangeBelongingBusinessExt").val($("#ChangeBelongingBusiness").select2("data")[0].text);
    }
    else {
        $("#ChangeBelongingBusinessId").val("");
        $("#ChangeBelongingBusinessExt").val("");
    }
});

// 获取下拉框元素
var dropdown = document.getElementById("IsChangeBelongingBusiness");

// 监听change事件
dropdown.addEventListener("change", function () {
    // 获取选中的值
    var selectedValue = dropdown.value;

    if (selectedValue == "true") {
        $('#ChangeBelongingBusinessId').show();

    } else {
        //是否变更所属业务员选否时，要将变更后的业务员以及id初始化
        $("#ChangeBelongingBusinessId").hide();
        $("#ChangeBelongingBusinessId").val("");
        $("#ChangeBelongingBusinessExt").val("");
    }
});

//关闭当前页面
function btnCancel() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//下单操作
function btnSure() {
    var idArrayString = $("#IdArrayString").val();
    var remarks = $("#Remarks").val();
    var isChangeBelongingBusiness = $('#IsChangeBelongingBusiness').val();
    var changeBelongingBusiness = $('#ChangeBelongingBusinessExt').val();
    var changeBelongingBusinessId = $('#ChangeBelongingBusinessId').val();

    if (isChangeBelongingBusiness == "true" && common.isEmpty(changeBelongingBusiness)) {
        layer.msg("变更后的所属业务员不能为空");
        return false;
    }

    $('#loading').show();
    layer.msg("正在下单...");

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddRecoverUseTask',	//这是后端接口的url
        data: { idArrayString: idArrayString, remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId },
        success: function (data) {
            $('#loading').hide();
            if (data) {
                parent.layer.alert("下单完成");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.alert("下单失败");
            }
        },
    });
}