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

$('#ChangeIndustryCostomerUnit').select2({
    placeholder: "请选择客户单位",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_Customer',
        dataType: 'json'
    },
    language: {
        noResults: function (params) {
            return "客户档案中不存在此客户单位信息，请重新输入！请先在客户档案中添加客户信息！";
        }
    }
});

$("#ChangeIndustryCostomerUnit").on("change", function (e) {
    var costomerunitId = $(this).val();
    if (!common.isEmpty(costomerunitId)) {
        $("#ChangeCostomerunitExt").val($("#ChangeIndustryCostomerUnit").select2("data")[0].text);
    }
    else {
        $("#ChangeCostomerunitExt").val("");
    }
});

// 获取下拉框元素
var isChangeBelongingBusiness = document.getElementById("IsChangeBelongingBusiness");

// 监听change事件
isChangeBelongingBusiness.addEventListener("change", function () {
    // 获取选中的值
    var selectedValue = isChangeBelongingBusiness.value;

    if (selectedValue == "true") {
        $('#ChangeBelongingBusinessDiv').show();

    } else {
        //是否变更所属业务员选否时，要将变更后的业务员以及id初始化
        $("#ChangeBelongingBusinessDiv").hide();
        $("#ChangeBelongingBusinessId").val("");
        $("#ChangeBelongingBusinessExt").val("");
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
    var isChangeBelongingBusiness = $('#IsChangeBelongingBusiness').val();
    var changeBelongingBusiness = $('#ChangeBelongingBusinessExt').val();
    var changeBelongingBusinessId = $('#ChangeBelongingBusinessId').val();
    var changeCostomerUnit = "";
    var isChangeCarType = $('#IsChangeCarType').val();
    var changeCarType = $('#ChangeCarType').val();

    var isExistIndustry = $('#IsExistIndustry').val();
    if (isExistIndustry == "True") {
        changeCostomerUnit = $('#ChangeCostomerunitExt').val();
    } else {
        changeCostomerUnit = $('#ChangeCostomerUnit').val();
    }

    if (common.isEmpty(changeCostomerUnit)) {
        layer.msg("变更后的客户名称不能为空");
        return false;
    }
    if (isChangeBelongingBusiness == "true" && common.isEmpty(changeBelongingBusiness)) {
        layer.msg("变更后的所属业务员不能为空");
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
        url: '/ExitWebTask/AddChangeCustomerTask',	//这是后端接口的url
        data: { idArrayString: idArrayString, remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId, changeCostomerUnit: changeCostomerUnit, changeCarType: changeCarType },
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