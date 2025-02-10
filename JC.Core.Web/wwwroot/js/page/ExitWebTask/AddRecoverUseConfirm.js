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

$("#ChangeCostomerUnit").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "客户名称" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/ExitWebTask/GetTypeListWithTypeCode?typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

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

// 获取下拉框元素
var isChangeCostomerUnit = document.getElementById("IsChangeCostomerUnit");

// 监听change事件
isChangeCostomerUnit.addEventListener("change", function () {
    // 获取选中的值
    var selectedValue = isChangeCostomerUnit.value;

    if (selectedValue == "true") {
        $('#ChangeCostomerUnitDiv').show();

    } else {
        //是否变更客户名称选否时，要将变更后的客户名称初始化
        $("#ChangeCostomerUnitDiv").hide();
        $("#ChangeCostomerUnit").val("");
    }
});

// 获取下拉框元素
var isChangeCarType = document.getElementById("IsChangeCarType");

// 监听change事件
isChangeCarType.addEventListener("change", function () {
    // 获取选中的值
    var selectedValue = isChangeCarType.value;

    if (selectedValue == "true") {
        $('#ChangeCarTypeDiv').show();

    } else {
        //是否变更车类型选否时，要将变更后的车类型初始化
        $("#ChangeCarTypeDiv").hide();
        $("#ChangeCarType").val("");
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
    var isExistSold = $('#IsExistSold').val();
    var isChangeBelongingBusiness = $('#IsChangeBelongingBusiness').val();
    var changeBelongingBusiness = $('#ChangeBelongingBusinessExt').val();
    var changeBelongingBusinessId = $('#ChangeBelongingBusinessId').val();
    var isChangeCostomerUnit = $('#IsChangeCostomerUnit').val();
    var changeCostomerUnit = $('#ChangeCostomerUnit').val();
    var isChangeCarType = $('#IsChangeCarType').val();
    var changeCarType = $('#ChangeCarType').val();
    var owners = $('#Owners').val();
    var ownersContact = $('#OwnersContact').val();

    if (isChangeBelongingBusiness == "true" && common.isEmpty(changeBelongingBusiness)) {
        layer.msg("变更后的所属业务员不能为空");
        return false;
    }
    if (isExistSold == "True" && common.isEmpty(owners)) {
        layer.msg("车主不能为空");
        return false;
    }
    if (isExistSold == "True" && common.isEmpty(ownersContact)) {
        layer.msg("车主联系方式不能为空");
        return false;
    }
    if (isChangeCostomerUnit == "true" && common.isEmpty(changeCostomerUnit)) {
        layer.msg("变更后的客户名称不能为空");
        return false;
    }
    if (isChangeCarType == "true" && common.isEmpty(changeCarType)) {
        layer.msg("变更后的车类型不能为空");
        return false;
    }

    $('#loading').show();
    layer.msg("正在下单...");

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddRecoverUseTask',	//这是后端接口的url
        data: { idArrayString: idArrayString, remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId, changeCostomerUnit: changeCostomerUnit, changeCarType: changeCarType, owners: owners, ownersContact: ownersContact },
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