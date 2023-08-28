$('#PurchaseDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#InSuranceExpireDate').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#BelongsPerson').select2({
    placeholder: "请选择所属人",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$("#BelongsPerson").on("change", function (e) {
    var belongsPersonId = $(this).val();
    if (!common.isEmpty(belongsPersonId)) {
        $("#BelongsPersonId").val(belongsPersonId);
        $("#BelongsPersonExt").val($("#BelongsPerson").select2("data")[0].text);
    }
    else {
        $("#BelongsPersonId").val("");
        $("#BelongsPersonExt").val("");
    }
});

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

$("#InSuranceCompanyName").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "保险公司名称" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/Type/GetTypeListWithTypeCode?typeGroupCode=InSuranceCompanyName&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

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
    var realityCollectionPeopleId = $(this).val();
    if (!common.isEmpty(realityCollectionPeopleId)) {
        $("#RealityCollectionPeopleId").val(realityCollectionPeopleId);
        $("#RealityCollectionPeopleExt").val($("#RealityCollectionPeople").select2("data")[0].text);
    }
    else {
        $("#RealityCollectionPeopleId").val("");
        $("#RealityCollectionPeopleExt").val("");
    }
});

$("#IsNeedRemind").click(function (e) {
    var isNeedRemind = "";
    isNeedRemind = $('#IsNeedRemind').val();
    if (isNeedRemind == "是") {
        $("#OnRemindDeadline").show();
    } else {
        $("#OnRemindDeadline").hide();
    }
});

$("#btnAddSave").click(function (e) {

    var uploadFilesDataStr = $("#UploadFilesDataStr").val();
    if (common.isEmpty(uploadFilesDataStr)) {
        layer.msg("车辆保险列表数据不能为空");
        return false;
    }

    var carType = $("#CarType").val();
    if (common.isEmpty(carType)) {
        layer.msg("车类型不能为空");
        return false;
    }

    var belongsPersonExt = $("#BelongsPersonExt").val();
    if (common.isEmpty(belongsPersonExt)) {
        layer.msg("所属人不能为空");
        return false;
    }

    var customerUnit = $("#CustomerUnit").val();
    if (common.isEmpty(customerUnit)) {
        layer.msg("客户公司名称不能为空");
        return false;
    }

    var inSuranceCompanyName = $("#InSuranceCompanyName").val();
    if (common.isEmpty(inSuranceCompanyName)) {
        layer.msg("保险公司名称不能为空");
        return false;
    }

    var purchaseDate = $("#PurchaseDate").val();
    if (common.isEmpty(purchaseDate)) {
        layer.msg("购买时间不能为空");
        return false;
    }

    var inSuranceExpireDate = $("#InSuranceExpireDate").val();
    if (common.isEmpty(inSuranceExpireDate)) {
        layer.msg("保险到期时间不能为空");
        return false;
    }

    var contactPerson = $("#ContactPerson").val();
    if (common.isEmpty(contactPerson)) {
        layer.msg("联系人不能为空");
        return false;
    }

    var contactNumber = $("#ContactNumber").val();
    if (isNaN(contactNumber)) {
        layer.msg("联系人电话必须为数字");
        return false;
    } else if (contactNumber.toString().length != 11) {
        layer.msg("联系人电话必须为11位数字");
        return false;
    }

    var entryTypeName = $("#EntryTypeName").val();
    if (common.isEmpty(entryTypeName)) {
        layer.msg("入账方式不能为空");
        return false;
    }

    var realityCollectionPeopleExt = $("#RealityCollectionPeopleExt").val();
    if (common.isEmpty(realityCollectionPeopleExt)) {
        layer.msg("实际收款人不能为空");
        return false;
    }

    var isNeedRemind = $("#IsNeedRemind").val();
    if (isNeedRemind == "是") {
        var remindDeadline = $("#RemindDeadline").val();

        if (isNaN(remindDeadline)) {
            layer.msg("请输入整数");
            return false;
        } else if (remindDeadline == 0) {
            layer.msg("提醒的期限不能为0");
            return false;
        } else if (remindDeadline < 0) {
            layer.msg("提醒的期限不能小于0");
            return false;
        } else if ((remindDeadline.toString()).indexOf(".") != -1) { //判断金额里是否有小数部分
            layer.msg("不能输入小数");
            return false;
        }
    } else {
        $("#RemindDeadline").val(0);
    }
    OneStopInSuranceEntry();
});


function OneStopInSuranceEntry() {

    $.ajax({
        url: '/InSurance/OneStopInSuranceEntry',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromOneStopInSuranceEntry').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('添加成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('添加失败！');
            }
        },
    });
}

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name);
    parent.layer.close(index);
});


//导入
function Upload() {
    $("#btnUpload1").show();
    $("#btnUpload").hide();
    var height = $(window).height();
    var width = $(window).width();
    var htmlValue = '<div class="loading_masker" style="height:' + height + 'px;width:' + width + 'px;position:fixed;top:0px;left:0px;text-align:center;verticle-align:middle;"><img style="margin-top:400px;" src="https://hf.egongli.net/js/plugins/layer/skin/default/loading-0.gif"><div>';
    $("#aaa").append(htmlValue);

    var fileUpload = $("#input-b9").get(0);
    var files = fileUpload.files;
    var data = new FormData();
    for (var i = 0; i < files.length; i++) {
        data.append(files[i].name, files[i]);
    }

    $.ajax({
        type: "POST",
        url: "/InSurance/UploadFilesCheck",
        contentType: false,
        processData: false,
        data: data,
        success: function (message) {

            if (message != "校验成功") {
                alert(message);
            }
            else {
                uploadFilesData = GteUploadFilesData(data);
                $("#UploadFilesDataStr").val(JSON.stringify(uploadFilesData));

                //调用生成表单的方法，参数为车辆信息数组
                var str = GetStr(uploadFilesData);

                //将创建好的内容放入tbody标签内
                $("#J_TbData").html(str);

                alert("成功导入" + uploadFilesData.length + "条数据");
            }

            $("#btnUpload").show();
            $("#btnUpload1").hide();
        },
        error: function () {
            //debugger
            $("#btnUpload").show();
            $("#btnUpload1").hide();
            alert("文件上传错误");
        }
    });
}

//返回导入的表格数据
function GteUploadFilesData(data) {
    var uploadFilesData = [];
    let entryMoneySum = 0;
    $.ajax({
        type: 'POST',
        url: "/InSurance/GteUploadFilesData",	//这是后端接口的url
        contentType: false,
        processData: false,
        data: data,
        async: false,
        success: function (res) {
            res.forEach(element => {
                let obj = Object.create(null);
                obj.CarNum = element.carNum;
                obj.TerminalID = element.terminalID;
                obj.InSuranceTypes = element.inSuranceTypes;
                obj.InSuranceFees = element.inSuranceFees;
                obj.CommissionOneRatio = element.commissionOneRatio;
                obj.CommissionOneMoney = element.commissionOneMoney;
                obj.CommissionTwoRatio = element.commissionTwoRatio;
                obj.CommissionTwoMoney = element.commissionTwoMoney;
                uploadFilesData.push(obj);

                entryMoneySum += element.commissionOneMoney;
            });
        },
    });
    $("#EntryMoneySum").text(entryMoneySum);
    return uploadFilesData;
}

//返回动态生成的表单 arrayIndustryCarMessage:车辆信息数组
function GetStr(uploadFilesData) {
    //动态生成表单
    var str = ""
    var sum = 1;
    uploadFilesData.forEach(function (a) {
        str += "<tr >";
        str += " <td style=' width: 40px; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '><input name='ic'  type='checkbox' style='margin-left:14px' value='" + a.Id + " '></td>";
        str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
        for (var key in a) {
            //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
            a[key] = (a[key] == "null" || a[key] == null) ? "" : a[key];
            if (key == "CarNum" || key == "TerminalID" || key == "InSuranceTypes" || key == "InSuranceFees" || key == "CommissionOneRatio" || key == "CommissionOneMoney" || key == "CommissionTwoRatio" || key == "CommissionTwoMoney" ) {
                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + a[key] + "</td>";
            }
        }
        str += "</tr>";
        sum += 1;
    })

    return str;
}