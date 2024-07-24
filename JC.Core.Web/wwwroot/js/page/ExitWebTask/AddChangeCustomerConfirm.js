var isExistIndustry = $("#IsExistIndustry").val();
if (isExistIndustry == "True") {
    $('#ChangePrivatetruckCostomerUnitDiv').hide();
} else {
    $('#ChangeIndustryCostomerUnitDiv').hide();
}
$('#ChangeBelongingBusinessDiv').hide();
$('#ChangeCarTypeDiv').hide();
$("#ChangeCarType").val("");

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
    placeholder: "变更后的客户名称",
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
var isChangeCarType = document.getElementById("IsChangeCarType");
var changeCarType = document.getElementById("ChangeCarType");

// 显示或隐藏元素的通用函数
function toggleElementVisibility(elementId, show) {
    if (show) {
        $(elementId).show();
    } else {
        $(elementId).hide();
    }
}

// 初始化变更后的业务员及ID
function resetBusinessFields() {
    $("#ChangeBelongingBusinessId").val("");
    $("#ChangeBelongingBusinessExt").val("");
}

// 初始化变更后的客户单位及ID
function resetCustomerUnitFields() {
    $("#ChangeCostomerUnit").val("");
    $("#ChangeCostomerunitExt").val("");
}

// 监听事件处理函数
function handleBelongingBusinessChange() {
    var selectedValue = isChangeBelongingBusiness.value;
    if (selectedValue == "true") {
        toggleElementVisibility('#ChangeBelongingBusinessDiv', true);
    } else {
        toggleElementVisibility('#ChangeBelongingBusinessDiv', false);
        resetBusinessFields();
    }
}

function handleCarTypeChange() {
    var selectedValue = isChangeCarType.value;
    toggleElementVisibility('#ChangeCarTypeDiv', selectedValue == "true");

    if (selectedValue != "true") {
        $("#ChangeCarType").val("");

        //变更车类型选择不变更时，获取初始时判断的，选中变更车牌的数据有没有行业车
        var isExistIndustry = $("#IsExistIndustry").val();
        //有行业车,就显示行业客户选项框
        toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isExistIndustry == "True");
        //没有行业车,就显示个人客户选项填写框
        toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', isExistIndustry != "True");
        resetCustomerUnitFields();
    }
}

function handleChangeCarTypeSelection() {
    var selectedValue = changeCarType.value;
    //变更车类型发生变化
    var isIndustryCar = selectedValue == "行业车";
    //变更后的车类型为行业车,就显示行业客户选项框
    toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isIndustryCar);
    //变更后的车类型为个人车,就显示个人客户选项填写框
    toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', !isIndustryCar);
    resetCustomerUnitFields();
}

// 监听change事件
isChangeBelongingBusiness.addEventListener("change", handleBelongingBusinessChange);
isChangeCarType.addEventListener("change", handleCarTypeChange);
changeCarType.addEventListener("change", handleChangeCarTypeSelection);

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

    if (!common.isEmpty($('#ChangeCostomerunitExt').val())) {
        changeCostomerUnit = $('#ChangeCostomerunitExt').val();
    } else if (!common.isEmpty($('#ChangeCostomerUnit').val())) {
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