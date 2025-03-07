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
        $("#EntryBusinessId").val("");
    }
});

$('#RealityCollectionPeople').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#RealityCollectionPeople").on("change", function (e) {
    var realityCollectionPeople = $(this).val();
    if (realityCollectionPeople != "" && realityCollectionPeople != null) {
        $("#RealityCollectionPeopleName").val($("#RealityCollectionPeople").select2("data")[0].text);
        $("#RealityCollectionPeopleId").val($("#RealityCollectionPeople").select2("data")[0].id);
    } else {
        $("#RealityCollectionPeopleName").val("");
        $("#RealityCollectionPeoplesId").val("");
    }
});


//关闭当前页面
function btnBack() {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
};

//确认入账
function btnEntry() {
    var entryTime = $("#EntryTime").val();
    var entryType = $("#EntryTypeName").val();
    var entryBusiness = $("#EntryBusinessName").val();
    var entryBusinessId = $("#EntryBusinessId").val();
    var realityCollectionPeople = $("#RealityCollectionPeopleName").val();
    var realityCollectionPeopleId = $("#RealityCollectionPeopleId").val();
    var idArrayStr = $("#IdArrayStr").val();
    var entryRemarks = $("#EntryRemarks").val();
    var entryRemarks = $("#EntryRemarks").val();
    var preferentialAmount = $("#PreferentialAmount").val();
    var preferentialMonths = $("#PreferentialMonths").val();

    if (common.isEmpty(entryType)) {
        layer.msg("请选择入账方式");
        return false;
    }
    if (common.isEmpty(entryBusiness)) {
        layer.msg("请选择入账业务员");
        return false;
    }
    if (common.isEmpty(realityCollectionPeople)) {
        layer.msg("请选择实际收款人");
        return false;
    }
    if (common.isEmpty(entryTime)) {
        layer.msg("请选择入账时间");
        return false;
    }
    
    $('#loading').show();
    layer.msg("正在入账...");
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/GpsRenewalProve/CustomerEntry',	//这是后端接口的url
        data: {
            EntryBusiness: entryBusiness,
            EntryBusinessId: entryBusinessId,
            EntryType: entryType,
            EntryTime: entryTime,
            IdArrayStr: idArrayStr,
            EntryRemarks: entryRemarks,
            RealityCollectionPeople: realityCollectionPeople,
            RealityCollectionPeopleId: realityCollectionPeopleId,
            PreferentialAmount: preferentialAmount,
            PreferentialMonths: preferentialMonths,
        },
        success: function (data) {
            $('#loading').hide();
            if (data.success) {
                layer.msg("入账完毕");
                //入账完成后关闭当前页面
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                layer.msg(data.message);
            }
        }
    });
};