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
    var remarks = $("#Remarks").val();
    var isChangeBelongingBusiness = $('#IsChangeBelongingBusiness').val();
    var changeBelongingBusiness = $('#ChangeBelongingBusinessExt').val();
    var changeBelongingBusinessId = $('#ChangeBelongingBusinessId').val();
    var isChangeCostomerUnit = $('#IsChangeCostomerUnit').val();
    var changeCostomerUnit = $('#ChangeCostomerUnit').val();
    var isChangeCarType = $('#IsChangeCarType').val();
    var changeCarType = $('#ChangeCarType').val();

    if (isChangeBelongingBusiness == "true" && common.isEmpty(changeBelongingBusiness)) {
        layer.msg("变更后的所属业务员不能为空");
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

    //要保证变更后的车牌号不能为空，所以在这里叫上校验
    //个人车辆或者要变更为个人车的转卖车辆都要填写客户信息
    addRecoverUseDataList = JSON.parse(localStorage.getItem("addRecoverUseDataList"));
    const missingOwnerCar = addRecoverUseDataList.find(item => {

        const isResell = item.UseState === "转卖";
        const isOwnerInfoMissing = !item.Owners || !item.OwnersContact;

        const isPersonalCar = item.CarType === "个人车辆" && (isChangeCarType === "false" || changeCarType === "个人车辆");
        const isIndustryToPersonal = item.CarType === "行业车" && isChangeCarType === "true" && changeCarType === "个人车辆";

        return isResell && isOwnerInfoMissing && (isPersonalCar || isIndustryToPersonal);
    });

    if (missingOwnerCar) {
        layer.msg(`${missingOwnerCar.CarNum}转卖车辆车主信息不能为空，请注意检查`);
        return false;
    }

    $('#loading').show();
    layer.msg("正在下单...");

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddRecoverUseTask',	//这是后端接口的url
        data: { allArray: JSON.stringify(addRecoverUseDataList), remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId, changeCostomerUnit: changeCostomerUnit, changeCarType: changeCarType },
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

var idArrayString = $("#IdArrayString").val();

var addRecoverUseDataList = [];
$.ajax({
    type: 'POST',
    url: "/ExitWebTask/GetBasicInformationDataList",	//这是后端接口的url
    dataType: 'json',
    traditional: true,
    data: { idArrayString: idArrayString },
    async: false,
    success: function (res) {
        res.forEach(element => {
            let obj = Object.create(null);
            obj.Id = element.id;
            obj.CarNum = element.carNum;
            obj.CarType = element.carType;
            obj.UseState = element.useState;
            obj.TerminalID = element.terminalID;
            obj.ChangeCarNum = element.changeCarNum;
            obj.Owners = element.owners;
            obj.OwnersContact = element.ownersContact;

            addRecoverUseDataList.push(obj);
        });
    },
});
localStorage.setItem("addRecoverUseDataList", JSON.stringify(addRecoverUseDataList))

//调用生成表单的方法，参数为车辆信息数组
var str = GetStr(addRecoverUseDataList);
//将创建好的内容放入tbody标签内
$("#J_TbData").html(str);

//编辑变更后的车牌号
function editKey(number, id, key) {
    var nowKey = $("#" + number).text();
    addRecoverUseDataList = JSON.parse(localStorage.getItem("addRecoverUseDataList"));
    addRecoverUseDataList.forEach(function (item) {
        if (id != "" && item.Id != null && item.Id == id) {
            if (key == "ChangeCarNum") {
                item.ChangeCarNum = nowKey;
            } else if (key == "Owners") {
                item.Owners = nowKey;
            } else if (key == "OwnersContact") {
                item.OwnersContact = nowKey;
            }
        }
    })
    //将旧的本地数组清除
    localStorage.removeItem("addRecoverUseDataList");
    //重新将数组存储到本地
    localStorage.setItem("addRecoverUseDataList", JSON.stringify(addRecoverUseDataList));
    //调用生成表单的方法，参数为车辆信息数组
    var str = GetStr(addRecoverUseDataList);
    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);
};

//返回动态生成的表单 arrayIndustryCarMessage:车辆信息数组
function GetStr(arrayIndustryCarMessage) {
    //动态生成表单
    var str = ""
    var sum = 1;
    var number = 0;
    arrayIndustryCarMessage.forEach(function (a) {
        str += "<tr >";
        str += " <td style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><input name='ic'  type='checkbox' style='margin-left:14px' value='" + a.Id + " '></td>";
        str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
        for (var key in a) {
            //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
            a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
            if (key == "CarNum" || key == "UseState" || key == "CarType" || key == "TerminalID") {
                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
                number++;
            } else if (key == "ChangeCarNum" || key == "Owners" || key == "OwnersContact") {
                str += "<td id='" + number + "' style='height: 35px; text-align: center; border-left: 1px solid #e5e5e5; border-top: 1px solid #e5e5e5;' contentEditable='true' onblur=editKey('" + number + "','" + a.Id + "','" + key + "')";

                // 如果内容为空，则添加 placeholder 属性
                if (!a[key]) {
                    str += " data-placeholder='点击此处进行编辑'";
                }

                str += ">";

                // 显示内容或者空内容的处理
                str += a[key] || "";

                str += "</td>";
                number++;
            }
        }
        str += "</tr>";
        sum += 1;
    })

    return str;
}