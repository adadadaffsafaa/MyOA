$('#BelongingBusiness').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongingBusiness").on("change", function (e) {
    var BelongingBusiness = $(this).val();
    if (BelongingBusiness != "" && BelongingBusiness != null) {
        $("#BelongingBusinessName").val($("#BelongingBusiness").select2("data")[0].text);
        $("#BelongingBusinessId").val($("#BelongingBusiness").select2("data")[0].id);
    } else {
        $("#BelongingBusinessName").val("");
        $("#BelongingBusinesssId").val("");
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
    var batchPlaceAnOrderId = $("#BatchPlaceAnOrderId").val();

    if (common.isEmpty(belongingBusiness)) {
        layer.msg("请选择所属业务员");
        return false;
    }
    
    $('#loading').show();
    layer.msg("正在更改...");
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/GpsRenewalProve/EditBelongingBusinessOperate',	//这是后端接口的url
        data: {
            BatchPlaceAnOrderId: batchPlaceAnOrderId,
            BelongingBusiness: belongingBusiness,
            BelongingBusinessId: belongingBusinessId,
        },
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("更改完毕");
                //入账完成后关闭当前页面
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        }
    });
};