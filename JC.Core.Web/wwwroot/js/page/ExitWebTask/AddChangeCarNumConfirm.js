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
var isChangeCostomerUnit = document.getElementById("IsChangeCostomerUnit");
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

function handleCostomerUnitChange() {
    var selectedValue = isChangeCostomerUnit.value;
    var isExistIndustry = $("#IsExistIndustry").val();
    var isIndustryCar = changeCarType.value == "行业车";

    if (selectedValue == "true") {
        //当选中要更改客户名称，并且要变更车类型时
        if (changeCarType.value !== undefined && isChangeCarType.value == "true") {
            //变更后的车类型为行业车,就显示行业客户选项框
            toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isIndustryCar);
            //变更后的车类型为个人车,就显示个人客户选项填写框
            toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', !isIndustryCar);
        }
        //当选中要更改客户名称，并且不变更车类型时
        else {
            //获取初始时判断的，选中变更车牌的数据有没有行业车
            //有行业车,就显示行业客户选项框
            toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isExistIndustry == "True");
            //没有行业车,就显示个人客户选项填写框
            toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', isExistIndustry != "True");
        }
        resetCustomerUnitFields();
    } else {
        toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', false);
        toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', false);
        resetCustomerUnitFields();
    }
}

function handleCarTypeChange() {
    var selectedValue = isChangeCarType.value;
    toggleElementVisibility('#ChangeCarTypeDiv', selectedValue == "true");

    if (selectedValue != "true") {
        $("#ChangeCarType").val("");

        //变更车类型选择不变更，并且选中要变更客户名称时
        if (isChangeCostomerUnit.value == "true") {
            //获取初始时判断的，选中变更车牌的数据有没有行业车
            var isExistIndustry = $("#IsExistIndustry").val();
            //有行业车,就显示行业客户选项框
            toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isExistIndustry == "True");
            //没有行业车,就显示个人客户选项填写框
            toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', isExistIndustry != "True");
            resetCustomerUnitFields();
        }
    }
}

function handleChangeCarTypeSelection() {
    var selectedValue = changeCarType.value;
    //变更车类型发生变化并且选中要变更客户名称时
    if (isChangeCostomerUnit.value == "true") {
        var isIndustryCar = selectedValue == "行业车";
        //变更后的车类型为行业车,就显示行业客户选项框
        toggleElementVisibility('#ChangeIndustryCostomerUnitDiv', isIndustryCar);
        //变更后的车类型为个人车,就显示个人客户选项填写框
        toggleElementVisibility('#ChangePrivatetruckCostomerUnitDiv', !isIndustryCar);
        resetCustomerUnitFields();
    }
}

// 监听change事件
isChangeBelongingBusiness.addEventListener("change", handleBelongingBusinessChange);
isChangeCostomerUnit.addEventListener("change", handleCostomerUnitChange);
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
    var isChangeCostomerUnit = $('#IsChangeCostomerUnit').val();
    var changeCostomerUnit = "";
    var isChangeCarType = $('#IsChangeCarType').val();
    var changeCarType = $('#ChangeCarType').val();

    if (!common.isEmpty($('#ChangeCostomerunitExt').val())) {
        changeCostomerUnit = $('#ChangeCostomerunitExt').val();
    } else if (!common.isEmpty($('#ChangeCostomerUnit').val())){
        changeCostomerUnit = $('#ChangeCostomerUnit').val();
    }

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
    var isNullChangeCarNum = false;
    var isNullCarNum = "";

    addChangeCarNumDataList = JSON.parse(localStorage.getItem("addChangeCarNumDataList"));
    for (const item of addChangeCarNumDataList) {
        if(item.ChangeCarNum == "") {
            isNullChangeCarNum = true;
            isNullCarNum = item.CarNum;
            break;
        }
    }

    if (isNullChangeCarNum) {
        layer.msg(isNullCarNum + "变更后的车牌为空，请注意检查");
        return false;
    }


    $('#loading').show();
    layer.msg("正在下单...");

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/AddChangeCarNumTask',	//这是后端接口的url
        data: { allArray: JSON.stringify(addChangeCarNumDataList), remarks: remarks, changeBelongingBusiness: changeBelongingBusiness, changeBelongingBusinessId: changeBelongingBusinessId, changeCostomerUnit: changeCostomerUnit, changeCarType: changeCarType },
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

var addChangeCarNumDataList = [];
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
            obj.TerminalID = element.terminalID;
            obj.ChangeCarNum = element.changeCarNum;
           
            addChangeCarNumDataList.push(obj);
        });
    },
});
localStorage.setItem("addChangeCarNumDataList", JSON.stringify(addChangeCarNumDataList))

//调用生成表单的方法，参数为车辆信息数组
var str = GetStr(addChangeCarNumDataList);
//将创建好的内容放入tbody标签内
$("#J_TbData").html(str);

//编辑变更后的车牌号
function editKey(number, id) {
    var nowKey = $("#" + number).text();
    addChangeCarNumDataList = JSON.parse(localStorage.getItem("addChangeCarNumDataList"));
    addChangeCarNumDataList.forEach(function (item) {
        if (id != "") {
            if (item.Id != null && item.Id == id) {
                item.ChangeCarNum = nowKey;
            }
        }
    })
    //将旧的本地数组清除
    localStorage.removeItem("addChangeCarNumDataList");
    //重新将数组存储到本地
    localStorage.setItem("addChangeCarNumDataList", JSON.stringify(addChangeCarNumDataList));
    //调用生成表单的方法，参数为车辆信息数组
    var str = GetStr(addChangeCarNumDataList);
    //将创建好的内容放入tbody标签内
    $("#J_TbData").html(str);
};

//删除操作方法
function del(Id) {
    //获取本地的数组
    addChangeCarNumDataList = JSON.parse(localStorage.getItem("addChangeCarNumDataList"));
    var deleteId = Id;
    //循环数组查出与需要删除的id相同的车辆在数组的坐标
    for (var i = 0; i < addChangeCarNumDataList.length; i++) {
        if (addChangeCarNumDataList[i].Id == deleteId) {
            //弹窗提示信息框
            parent.layer.confirm("是否删除车牌号为" + addChangeCarNumDataList[i].CarNum + "的数据", {
                title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                area: ['400px', '200px'],
                btn: ['确认', '取消']
            }, function (index) {
                parent.layer.close(index);
                //将数组上该坐标的数据删除，1为删除的数量
                addChangeCarNumDataList.splice(i, 1)
                //将旧的本地数组清除
                localStorage.removeItem("addChangeCarNumDataList");
                //重新将数组存储到本地
                localStorage.setItem("addChangeCarNumDataList", JSON.stringify(addChangeCarNumDataList));
                //调用生成表单的方法，参数为车辆信息数组
                var str = GetStr(addChangeCarNumDataList);
                //将创建好的内容放入tbody标签内
                $("#J_TbData").html(str);
            });
            break;
        }
    }
}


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
        str += " <td  style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><a name='btn_del' style=' width: 40px;color: #2300ff;margin-left:20px' onclick=del('" + a.Id + "')>删除</a></td>";
        for (var key in a) {
            //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
            a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
            if (key == "CarNum" || key == "TerminalID") {
                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
                number++;
            } else if (key == "ChangeCarNum") {
                str += "<td id='" + number + "' style='height: 35px; text-align: center; border-left: 1px solid #e5e5e5; border-top: 1px solid #e5e5e5;' contentEditable='true' onblur=editKey('" + number + "','" + a.Id + "')";

                // 如果内容为空，则添加 placeholder 属性
                if (!a[key]) {
                    str += " data-placeholder='点击此处进行编辑'";
                }

                str += ">";

                // 显示内容或者空内容的处理
                str += a[key] || "";

                str += "</td>";
            }
        }
        str += "</tr>";
        sum += 1;
    })

    return str;
}