$('#BelongingBusiness').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$("#BelongingBusiness").on("change", function (e) {
    var belongingBusiness = $(this).val();
    if (belongingBusiness != "" && belongingBusiness != null) {
        $("#BelongingBusinessName").val($("#BelongingBusiness").select2("data")[0].text);
        $("#BelongingBusinessId").val($("#BelongingBusiness").select2("data")[0].id);
    } else {
        $("#BelongingBusinessName").val("");
        $("#BelongingBusinessId").val("");
    }
});

//关闭当前页面
function btnBack() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//确认入账
function btnEntry() {
    var belongingBusiness = $("#BelongingBusinessName").val();
    var belongingBusinessId = $("#BelongingBusinessId").val();
    var money = $("#Money").val();
    var remarks = $("#Remarks").val();
    var idArrayStr = $("#IdArrayStr").val();

    if (common.isEmpty(belongingBusiness) && common.isEmpty(money) && common.isEmpty(remarks)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $('#loading').show();
    layer.msg("正在保存...");
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/GpsRenewalProve/BatchEditProveStorage',	//这是后端接口的url
        data: { belongingBusiness: belongingBusiness, belongingBusinessId: belongingBusinessId, money: money, remarks: remarks, IdArrayStr: idArrayStr},
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("保存完毕");
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        }
    });
};