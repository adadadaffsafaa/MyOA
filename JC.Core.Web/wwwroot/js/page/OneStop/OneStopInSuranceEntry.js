$('.select2').select2();//初始化插件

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

//动态给select增加option
$.ajax({
    url: '/Type/GetTypeListWithTypeCode?typeGroupCode=InSuranceTypes&typeGroupName=',
    dataType: "json",
    async: true,
    type: "Get",
    success: function (result) {
        for (var i = 0; i < result.value.length; i++) {
            //获取到下拉框的id
            var sel = document.getElementById("multipleSelect");
            //将值添加到option中，Option（a,b）a是value b是值
            var opt = new Option(result.value[i].typeName, result.value[i].typeName);
            sel.options.add(opt);
        }
    },
});

//将下拉多选框选中的值赋值给输入框，作用是选中的值返回给后端
$('#multipleSelect').change(function () {
    //获取选中的值
    var o = document.getElementById('multipleSelect').getElementsByTagName('option');
    var all = "";
    console.log(o[1]);
    //使用逗号拼接选中的值
    for (var i = 0; i < o.length; i++) {
        if (o[i].selected) {
            all += o[i].value + ",";
        }
    }

    all = all.substr(0, all.length - 1);//去掉末尾的逗号
    $("#InSuranceTypes").val(all);//赋值给隐藏的文本框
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

$("#CarNum").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车牌号" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/OneStop/GetTypeListWithTypeCode?typeGroupCode=CarNum&typeGroupName=",
    idField: "typeCode",
    keyField: "typeName"
}).on('onSetSelectValue', function (e, data) {

}).on('onUnsetSelectValue', function () {

});

$("#TerminalID").bsSuggest({
    allowNoKeyword: true,
    multiWord: true,
    showHeader: true,
    effectiveFieldsAlias: { typeName: "车载号" },
    effectiveFields: ["typeName"],
    getDataMethod: "url",
    url: "/OneStop/GetTypeListWithTypeCode?typeGroupCode=TerminalID&typeGroupName=",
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

$('#InSuranceFees').on('keydown', function () { //监听保险费用的值是否发生变化，变化就重新计算提成1跟提成2的比例
    var commissionOneRatio = $("#CommissionOneRatio").val();
    var commissionTwoRatio = $("#CommissionTwoRatio").val();
    var commissionOneState = $("#CommissionOneState").val();
    var commissionTwoState = $("#CommissionTwoState").val();

    setTimeout(function () {//延迟一秒是为了获取到完整的输入值
        var inSuranceFees = $("#InSuranceFees").val();

        if (commissionOneRatio > 0 && inSuranceFees > 0) {
            computeCommissionOnePercentage(inSuranceFees, commissionOneRatio, commissionOneState);
        } else {
            $("#CommissionOne").val(0);
        }
        if (commissionTwoRatio > 0 && inSuranceFees > 0) {
            computeCommissionTwoPercentage(inSuranceFees, commissionTwoRatio, commissionTwoState);
        } else {
            $("#CommissionTwo").val(0);
        }
    }, 1000);
});

$("#CommissionOneState").click(function (e) { //监听提成1状态是否更改
    var commissionOneState = $('#CommissionOneState').val();
    var commissionOneRatio = $("#CommissionOneRatio").val();
    var inSuranceFees = $("#InSuranceFees").val();

    if (commissionOneRatio > 0 && inSuranceFees > 0) {
        computeCommissionOnePercentage(inSuranceFees, commissionOneRatio, commissionOneState);
    }
});

$("#CommissionTwoState").click(function (e) { //监听提成2状态是否更改
    var commissionTwoState = $('#CommissionTwoState').val();
    var commissionTwoRatio = $("#CommissionTwoRatio").val();
    var inSuranceFees = $("#InSuranceFees").val();

    if (commissionTwoRatio > 0 && inSuranceFees > 0) {
        computeCommissionTwoPercentage(inSuranceFees, commissionTwoRatio, commissionTwoState);
    }
});

$('#CommissionOneRatio').on('keydown', function () { //监听提成1的值是否发生变化，变化就计算提成1的比例,比例公式为 （1.06*提成1）除于保险费用
    var commissionOneRatio = 0;
    var inSuranceFees = $("#InSuranceFees").val();
    var commissionOneState = $("#CommissionOneState").val();

    setTimeout(function () {//延迟一秒是为了获取到完整的输入值
        commissionOneRatio = $('#CommissionOneRatio').val();

        if (commissionOneRatio > 0 && inSuranceFees > 0) {
            computeCommissionOnePercentage(inSuranceFees, commissionOneRatio, commissionOneState);
        } else {
            $("#CommissionOne").val(0);
        }
    }, 1000);
});


$('#CommissionTwoRatio').on('keydown', function () { //监听提成2的值是否发生变化，变化就计算提成2的比例,比例公式为 提成2除于保险费用
    var commissionTwoRatio = 0;
    var inSuranceFees = $("#InSuranceFees").val();
    var commissionTwoState = $("#CommissionTwoState").val();

    setTimeout(function () { //延迟一秒是为了获取到完整的输入值
        commissionTwoRatio = $("#CommissionTwoRatio").val();

        if (commissionTwoRatio > 0 && inSuranceFees > 0) {
            computeCommissionTwoPercentage(inSuranceFees, commissionTwoRatio, commissionTwoState);
        } else {
            $("#CommissionTwo").val(0);
        }
    }, 1000);
});

//计算提成1的比例
function computeCommissionOnePercentage(inSuranceFees, commissionOneRatio, commissionOneState) {

    var commissionOne = 0;

    if (commissionOneState == "税前") {
        commissionOne = inSuranceFees * commissionOneRatio / 100;
    } else {
        commissionOne = inSuranceFees / 1.06 * commissionOneRatio / 100;
    }

    if ((commissionOne.toString()).indexOf(".") != -1 && commissionOne.toString().split('.')[1].length > 2) {
        //小数点超过两位小数时对第三位进行四舍五入
        commissionOne = Math.round(commissionOne * 100) / 100;
    }

    $("#CommissionOne").val(commissionOne);
}

//计算提成2的比例
function computeCommissionTwoPercentage(inSuranceFees, commissionTwoRatio, commissionTwoState) {

    var commissionTwo = 0;

    if (commissionTwoState == "税前") {
        commissionTwo = inSuranceFees * commissionTwoRatio / 100;
    } else {
        commissionTwo = inSuranceFees / 1.06 * commissionTwoRatio / 100;
    }

    if ((commissionTwo.toString()).indexOf(".") != -1 && commissionTwo.toString().split('.')[1].length > 2) {
        //小数点超过两位小数时对第三位进行四舍五入
        commissionTwo = Math.round(commissionTwo * 100) / 100;
    }

    $("#CommissionTwo").val(commissionTwo);
}


$("#btnAddSave").click(function (e) {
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

    var carNum = $("#CarNum").val();
    if (common.isEmpty(carNum)) {
        layer.msg("车牌号不能为空");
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

    var inSuranceTypes = $("#InSuranceTypes").val();
    if (common.isEmpty(inSuranceTypes)) {
        layer.msg("保险种类不能为空");
        return false;
    }

    var inSuranceFees = $("#InSuranceFees").val();
    if (isNaN(inSuranceFees)) {
        layer.msg("请输入数字");
        return false;
    } else if (inSuranceFees == 0) {
        layer.msg("保险费用不能为0");
        return false;
    } else if (inSuranceFees < 0) {
        layer.msg("保险费用不能小于0");
        return false;
    } else if ((inSuranceFees.toString()).indexOf(".") != -1 && inSuranceFees.toString().split('.')[1].length > 2) { //判断保险费用里是否有小数部分，如果有就判断小数部分是否超过三位
        layer.msg("保险费用不能超过两位小数");
        return false;
    }

    var commissionOneRatio = $("#CommissionOneRatio").val();
    if (isNaN(commissionOneRatio)) {
        layer.msg("请输入数字");
        return false;
    } else if (commissionOneRatio < 0) {
        layer.msg("提成1比例不能小于0");
        return false;
    } else if ((commissionOneRatio.toString()).indexOf(".") != -1 && commissionOneRatio.toString().split('.')[1].length > 2) { //判断提成1比例里是否有小数部分，如果有就判断小数部分是否超过三位
        layer.msg("提成1比例不能超过两位小数");
        return false;
    }

    var commissionTwoRatio = $("#CommissionTwoRatio").val();

    if (isNaN(commissionTwoRatio)) {
        layer.msg("请输入数字");
        return false;
    } else if (commissionTwoRatio < 0) {
        layer.msg("提成2比例不能小于0");
        return false;
    } else if ((commissionTwoRatio.toString()).indexOf(".") != -1 && commissionTwoRatio.toString().split('.')[1].length > 2) { //判断提成2里是否有小数部分，如果有就判断小数部分是否超过三位
        layer.msg("提成2比例不能超过两位小数");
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
        url: '/OneStop/OneStopInSuranceEntry',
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