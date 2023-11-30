//行业转为个人车，默认变更所属人为王艺颖，后续更换人员要在此处更改
$("#ChangeBelongingBusinessId").val("78836a11ce50499cb52c4a2ff0044513");
$("#ChangeBelongingBusinessExt").val("王艺颖");

var initializeBelongingBusiness = $("#ChangeBelongingBusinessExt").val(); 
var option = new Option(initializeBelongingBusiness, true);
$("#ChangeBelongingBusiness").append(option);
$("#ChangeBelongingBusiness").trigger('change');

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
var isChangeCostomerUnit = document.getElementById("IsChangeCostomerUnit");

// 监听change事件
isChangeCostomerUnit.addEventListener("change", function () {
    // 获取选中的值
    var selectedValue = isChangeCostomerUnit.value;

    if (selectedValue == "true") {
        $('#ChangeCostomerUnitDiv').show();

    } else {
        //是否变更所属业务员选否时，要将变更后的业务员以及id初始化
        $("#ChangeCostomerUnitDiv").hide();
        $("#ChangeCostomerUnit").val("");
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
    var isChangeCostomerUnit = $('#IsChangeCostomerUnit').val();
    var changeCostomerUnit = $('#ChangeCostomerUnit').val();

    if (isChangeBelongingBusiness == "true" && common.isEmpty(changeBelongingBusiness)) {
        layer.msg("变更后的所属业务员不能为空");
        return false;
    }
    if (isChangeCostomerUnit == "true" && common.isEmpty(changeCostomerUnit)) {
        layer.msg("变更后的客户名称不能为空");
        return false;
    }

    $('#loading').show();
    layer.msg("正在下单...");

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddIndustryShiftPrivateTask',	//这是后端接口的url
        data: { idArrayString: idArrayString, remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId, changeCostomerUnit: changeCostomerUnit },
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