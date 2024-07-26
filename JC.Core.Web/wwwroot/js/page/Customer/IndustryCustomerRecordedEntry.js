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
    var costomerUnit = $("#CostomerUnit").val();
    var entryMoney = $("#EntryMoney").val();
    var receivedMoney = $("#ReceivedMoney").val();
    var notReceivedMoney = $("#NotReceivedMoney").val();
    var entryTime = $("#EntryTime").val();
    var entryType = $("#EntryTypeName").val();
    var entryBusiness = $("#EntryBusinessName").val();
    var entryBusinessId = $("#EntryBusinessId").val();
    var realityCollectionPeople = $("#RealityCollectionPeopleName").val();
    var realityCollectionPeopleId = $("#RealityCollectionPeopleId").val();
    var receivablesMoney = $("#ReceivablesMoney").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var entryRemarks = $("#EntryRemarks").val();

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

    //用于判断输入的是否是数字
    var re = /^[-0-9]+.?[-0-9]*$/;
    //用于去掉金额整数前多余的零
    var regex = /^[0]+/;
    entryMoney = entryMoney.replace(regex, "");

    if (!re.test(entryMoney)) {
        layer.msg("请输入数字");
        return false;
    } else if (entryMoney == 0) {
        layer.msg("入账金额不能为0");
        return false;
    } else if (entryMoney < 0) {
        layer.msg("入账金额不能小于0");

    } else if (!/^(?!0+(?:\.0+)?$)(?:[1-9]\d*|0)(?:\.\d{1,2})?$/.test(entryMoney)) {
        layer.msg("入账金额不能超过两位小数");
    } else {
        if (Math.floor(parseFloat(entryMoney * 100)) / 100 > Math.floor(parseFloat(notReceivedMoney * 100)) /100 ) {
            layer.msg("入账金额不能超过未收金额");
            return false;
        } else {
            $('#loading').show();
            layer.msg("正在入账...");
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/IndustryCustomerRecorded/CustomerEntry',	//这是后端接口的url
                data: { CostomerUnit: costomerUnit, EntryBusiness: entryBusiness, EntryBusinessId: entryBusinessId, EntryType: entryType, EntryTime: entryTime, EntryMoney: entryMoney, IndustryCustomerAccountId: industryCustomerAccountId, ReceivedMoney: receivedMoney, ReceivablesMoney: receivablesMoney, NotReceivedMoney: notReceivedMoney, EntryRemarks: entryRemarks, RealityCollectionPeople: realityCollectionPeople, RealityCollectionPeopleId: realityCollectionPeopleId,},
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
        }
    }
};

$(document).ready(function () {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    $.ajax({
        type: 'POST',
        url: '/IndustryCustomerRecorded/GetRecordedDetailsList',	//这是后端接口的url
        traditional: true,
        data: { IndustryCustomerAccountId: industryCustomerAccountId },
        dataType: 'json',
        success: function (res) {
            if (res.length==0) {
                if ($("#SelectDiv").attr("style") == "display: none;") {
                    $("#J_Table").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
                }
            } else {
                //动态生成表单
                var str = ""
                var sum = 1;
                res.forEach(function (item) {
                    str += "<tr >";
                    str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5'>" + sum + "</td>";
                    for (var key in item) {
                        //将null变成空白，不要转为" "否则在后端将json转为集合时会报错
                        item[key] = (item[key] == "null" || item[key] == null) ? "" : item[key];
                        if (key == "entryMoney" || key == "entryTime" || key == "entryType" || key == "entryBusiness" || key == "creator" || key == "createDateTime") {
                            if (key === "entryTime") {
                                let entryTime = /\d{4}-\d{1,2}-\d{1,2}/g.exec(item[key])[0];
                                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + entryTime + "</td>";
                            } else {
                                str += "<td style='height: 35px;text-align: center; border-left:1px solid #e5e5e5; border-top: 1px solid #e5e5e5 '>" + item[key] + "</td>";
                            }
                        }
                    }
                    str += "</tr>";
                    sum += 1;
                })
                $("#J_TbData").html(str);
                $("#SelectDiv").toggle();
            }
        }

    });
});

