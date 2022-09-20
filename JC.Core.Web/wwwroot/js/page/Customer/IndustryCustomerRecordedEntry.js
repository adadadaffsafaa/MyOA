$('#EntryType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=入账方式',
        dataType: 'json'
    }
});

$("#EntryType").on("change", function (e) {
    var entryType = $(this).val();
    if (entryType != "" && entryType != null) {
        $("#EntryTypeName").val($("#EntryType").select2("data")[0].text);
    }
    else {
        $("#EntryTypeName").val("");
    }
});

$('#EntryBusiness').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$("#EntryBusiness").on("change", function (e) {
    var entryBusiness = $(this).val();
    if (entryBusiness != "" && entryBusiness != null) {
        $("#EntryBusinessName").val($("#EntryBusiness").select2("data")[0].text);
        $("#EntryBusinessId").val($("#EntryBusiness").select2("data")[0].id);
    } else {
        $("#EntryBusinessName").val("");
        $("#EntryBusinessId").val($("#EntryBusiness").select2("data")[0].Id);
    }
});
    
//关闭当前页面
function btnBack() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//确认入账
function btnEntry() {
    var costomerUnit = $("#CostomerUnit").val();
    var entryMoney = $("#EntryMoney").val();
    var entryTime = $("#EntryTime").val();
    var entryType = $("#EntryTypeName").val();
    var entryBusiness = $("#EntryBusinessName").val();
    var entryBusinessId = $("#EntryBusinessId").val();
    var receivablesMoney = $("#ReceivablesMoney").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();

    if (common.isEmpty(entryType)) {
        layer.msg("请选择入账方式");
        return false;
    }
    if (common.isEmpty(entryBusiness)) {
        layer.msg("请选择入账业务员");
        return false;
    }
    if (common.isEmpty(entryTime)) {
        layer.msg("请选择入账时间");
        return false;
    }

    //用于判断输入的是否是数字
    var re = /^[0-9]+.?[0-9]*$/;

    if (!re.test(entryMoney)) {
        layer.msg("请输入数子");
        return false;
    } else if (entryMoney == 0) {
        layer.msg("入账金额不能为0");
        return false;
    } else if (entryMoney < 0) {
        layer.msg("入账金额不能小于0");
        
    } else {
        if (receivablesMoney != parseFloat(entryMoney).toFixed(2)) {
            layer.msg("入账金额与应收金额不一样，入账金额应为：" + receivablesMoney);
            return false;
        } else {
            layer.msg("正在入账...")
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/IndustryCustomerRecorded/CustomerEntry',	//这是后端接口的url
                data: { CostomerUnit: costomerUnit, EntryBusiness: entryBusiness, EntryBusinessId: entryBusinessId, EntryType: entryType, EntryTime: entryTime, EntryMoney: entryMoney, IndustryCustomerAccountId: industryCustomerAccountId},
                success: function (data) {
                    if (data) {
                        layer.msg("入账完毕")

                        //入账完成后关闭当前页面
                        var index = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(index);
                    }
                }
            });
        }
    }
    
};

