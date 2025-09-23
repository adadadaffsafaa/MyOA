var selectRight = $("#SelectRight").val();
var checkRight = $("#CheckRight").val();
var batchCheckRight = $("#BatchCheckRight").val();

if (batchCheckRight == "'False'") {
    $("#btnBatchCheck").hide();
}

var dataGenerateNumberError = $("#DataGenerateNumberIsError").val();
if (dataGenerateNumberError == "True") {
    $("#DataGenerateNumberError").show();
}

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

//前端清空全部搜索字段内容
$("#btnBatchQuery").click(function (e) {
    $("#CostomerUnit").val("");
    $("#MotorCade").val("");
    $("#CarNum").val("");
    $("#TerminalID").val("");
    $("#EquipmentName").val("");
    $("#BusinessId").val("");
    $("#BusinessId").find("option").remove();
    $("#EntryBusinessId").val("");
    $("#EntryBusinessId").find("option").remove();
    $("#FirstSignerId").val("");
    $("#FirstSignerId").find("option").remove();
    $("#StartInstallDate").val("");
    $("#EndInstallDate").val("");
    $("#StartEntryDate").val("");
    $("#EndEntryDate").val("");
    $("#CheckStatus").val("");
    $("#EntryAmount").val("");
    $("#EntryType").val("");
    $("#EntryType").find("option").remove();
    $("#EntryTypeName").val("");
    common.batchQuery();
});

function searchData() {
    var json = getJsonData();
    XPage.Search(json);
    common.calculateSum('InstallPayment', json);
    document.getElementById("Select").click();
}

function BatchQueryCalculateSum(json) {
    common.calculateSum('InstallPayment', json);
}

function delData() {
    var del = $("#Delete").val();
    if (del == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    XPage.DelData("/InstallPayment/Delete");
}

function getJsonData() {
    var json = {
        CostomerUnit: $("#CostomerUnit").val(),
        MotorCade: $("#MotorCade").val(),
        CarNum: $("#CarNum").val(),
        //SelfMadeNumber: $("#SelfMadeNumber").val(),
        TerminalID: $("#TerminalID").val(),
        EquipmentName: $("#EquipmentName").val(),
        BusinessId: $("#BusinessId").val(),
        EntryBusinessId: $("#EntryBusinessId").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        StartEntryDate: $("#StartEntryDate").val(),
        EndEntryDate: $("#EndEntryDate").val(),
        CheckStatus: $("#CheckStatus").val(),
        EntryAmount: $("#EntryAmount").val() == "" ? 0 : $("#EntryAmount").val(),
        EntryType: $("#EntryTypeName").val(),
        QueryAmountSearchAbnormalCarSum: false,
        Field: "",
        Separator: "",
        Content: ""
    };

    return json;
}

//查询金额异常车辆
$("#amountSearch").click(function (e) {
    var json = getAmountSearchJson();
    XPage.Search(json);
});

function getAmountSearchJson() {
    var json = {
        QueryAmountSearchAbnormalCarSum: true,
    };

    return json;
}

$('#StartInstallDate').datetimepicker({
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

$('#EndInstallDate').datetimepicker({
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

$('#StartEntryDate').datetimepicker({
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

$('#EndEntryDate').datetimepicker({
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

$('#BusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#EntryBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#FirstSignerId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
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

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallPayment/select?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function batchEdit() {
    var batchEdit = $("#BatchEdit").val();
    if (batchEdit == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        $.ajax({
            url: "/InstallPayment/BatchEdit",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(batchEditDatas.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "批量编辑",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/InstallPayment/AddEdit'],
                        area: ['70%', '75%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#Remarks").val(res.remarks);
                            a.find("#Ids").val(res.ids);
                        },
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function batchCheck() {
    var batchCheckDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchCheckDatas.Len > 0 && batchCheckDatas.Data.length > 0) {
        parent.layer.confirm("确认要操作这" + batchCheckDatas.Len + "条数据？", function () {
            var btn = $("#btnBatchCheck");
            btn.button('loading');
            $.ajax({
                url: "/InstallPayment/BatchCheck",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(batchCheckDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res != "ok" && res != "no") {
                        parent.layer.msg("操作失败：" + res, { icon: 2 });
                    }
                    else if (res == "ok") {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败", { icon: 2 });
                    }
                }
            });
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function batch() {
    var batchMarketFee = $("#BatchMarketFee").val();
    if (batchMarketFee == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchMarketFeeDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchMarketFeeDatas.Len > 0 && batchMarketFeeDatas.Data.length > 0) {
        $.ajax({
            url: "/BatchMarketFee/InstallBatch",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(batchMarketFeeDatas.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "批量录入市场费",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/BatchMarketFee/InstallAdd'],
                        area: ['55%', '50%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#MarketFee").val(res.marketFee);
                            a.find("#InstallPaymentIds").val(res.installPaymentIds);
                            a.find("#Remarks").val(res.remarks);
                        },
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}


function check(id, status) {
    if (status == "审核") {
        selectCheck(id);
    } else {
        //cancelCheck(common.GetSelected(id));之前的取消审核
        selectCancelCheck(id);//目前的取消审核
    }
}

function selectCheck(id) {
    if (id != null) {
        parent.layer.open({
            title: "入账数据",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallPayment/Edit?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function selectCancelCheck(id) {
    if (id != null) {
        parent.layer.open({
            title: "取消审核",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallPayment/BackCheck?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要取消审核的数据");
    }
}

function batchCancelCheck() {
    var batchCancelCheck = $("#BatchCancelCheck").val();
    if (batchCancelCheck == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchCancelCheckDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchCancelCheckDatas.Len > 0 && batchCancelCheckDatas.Data.length > 0) {
        parent.layer.confirm("确认要操作这" + batchCancelCheckDatas.Len + "条数据？", function () {
            var btn = $("#btnBatchCancelCheck");
            btn.button('loading');
            $.ajax({
                url: "/InstallPayment/BatchCancelCheck",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(batchCancelCheckDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res != "ok" && res != "no") {
                        parent.layer.msg("操作失败：" + res, { icon: 2 });
                    }
                    else if (res == "ok") {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败", { icon: 2 });
                    }
                }
            });
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function cancelCheck(arr) {
    parent.layer.confirm("确认要取消审核这条数据？", function () {
        $.ajax({
            url: "/InstallPayment/CancelCheck",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(arr.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (res != "ok" && res != "no") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                }
                else if (res == "ok") {
                    parent.layer.msg("操作成功", { icon: 1 });
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg("操作失败", { icon: 2 });
                }
            }
        });
    });
}

function cancelEntry(id) {
    var entry = $("#Entry").val();
    if (entry == "'False'") {
        alert("没有访问权限,需要请联系管理员！");
        return false;
    }
    parent.layer.confirm("确认要取消入账这条数据？", function () {
        $.ajax({
            url: "/InstallPayment/CancelEntry",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(id),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (res != "ok" && res != "no") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                }
                else if (res == "ok") {
                    parent.layer.msg("操作成功", { icon: 1 });
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg("操作失败", { icon: 2 });
                }
            }
        });
    });
}

function Exprot() { //导出
    var ImportExcel = $("#ImportExcel").val();

    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.CostomerUnit = $("#CostomerUnit").val();
    filters.MotorCade = $("#MotorCade").val();
    filters.CarNum = $("#CarNum").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.EquipmentName = $("#EquipmentName").val();
    filters.BusinessId = $("#BusinessId").val();
    filters.EntryBusinessId = $("#EntryBusinessId").val();
    filters.FirstSignerId = $("#FirstSignerId").val();
    filters.StartInstallDate = $("#StartInstallDate").val();
    filters.EndInstallDate = $("#EndInstallDate").val();
    filters.StartEntryDate = $("#StartEntryDate").val();
    filters.EndEntryDate = $("#EndEntryDate").val();
    filters.CheckStatus = $("#CheckStatus").val();
    filters.EntryAmount = $("#EntryAmount").val() == "" ? 0 : $("#EntryAmount").val();
    filters.EntryType = $("#EntryTypeName").val();
    filters.IndustryCustomerAccountId = $("#Id").val();

    filters.Field = $("#Field").val();
    filters.Separator = $("#Separator").val();
    filters.Content = $("#Content").val();
    if (!common.isEmpty(filters.Field) && !common.isEmpty(filters.Separator) && !common.isEmpty(filters.Content)) {
        filters.CheckStatus = $("#BatchCheckStatus").val();
    }

    if (ImportExcel == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                url: '/InstallPayment/ImportExcel',
                data: filters,
                success: function (data) {
                    if (data) {
                        window.location.href = "/UploadFile/财务新装回款查询资料.xls";//数据的文件路径
                        $('#loading').hide();
                    }
                }
            });
        } else {
            alert("无数据，无法导出！");
        }
    } else {
        layer.msg("没有导出权限，请联系管理员...");
    }
}

function selectHistoryEntryRecord(value) {
    parent.layer.open({
        title: "查看历史入账记录",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/SelectEntry/SelectHistoryEntryRecordPage?basicInformationId=' + value],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {
    var industryCustomerAccountId = $("#Id").val();
    common.getField('InstallPayment');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/InstallPayment/GetListWithPager?industryCustomerAccountId=' + industryCustomerAccountId,
        //排序如下：单位、车牌、车载号、安装日期、入账业务员、费用类型、入账金额、入账时间、入账方式、下次缴费时间
        colNames: ['查看', '审核', '历史入账', '审核状态', '金额异常车辆数', '客户名称', '车牌号', '车载号', '安装日期', '入账业务员', '费用类型', '入账金额', '入账时间', '入账方式', '下次缴费时间', '备注', '入账安装费', '新装挂账安装费', '隶属车队', '主键', '新装挂账表Id', '基础资料表Id', '新装表Id', '部门ID', '安装业务员ID', '入账业务员ID', '第一签约人ID', '自编号', '设备名称', '安装业务员', '第一签约人', '第一签约时间', '优惠金额', '优惠月数', '市场费', '行业入账ID'],
        colModel: [
            { name: 'Select', index: 'Select', width: 50, sortable: false },
            { name: 'Check', index: 'Check', width: 80, sortable: false },
            { name: 'HistoryEntry', index: 'HistoryEntry', width: 100, sortable: false },
            { name: 'checkStatus', index: 'checkStatus', width: 80, sortable: false },
            { name: 'amountAbnormalCarSum', index: 'amountAbnormalCarSum', width: 120, hidden: true },
            { name: 'costomerUnit', index: 'costomerUnit', width: 120, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'carNum', index: 'carNum', width: 90, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 110, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'installDate',
                index: 'installDate',
                width: 90,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
            { name: 'entryBusiness', index: 'entryBusiness', width: 90, hidden: common.fieldVisible('EntryBusiness') },
            { name: 'costType', index: 'costType', width: 80 },
            { name: 'entryAmount', index: 'entryAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('EntryAmount') },
            {
                name: 'entryDate',
                index: 'entryDate',
                width: 90,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('entryDate')
            },
            { name: 'entryType', index: 'entryType', width: 70, hidden: common.fieldVisible('EntryType') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            { name: 'remarks', index: 'remarks', width: 200, hidden: common.fieldVisible('Remarks') },
            { name: 'installFee', index: 'installFee', width: 100, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallFee') },
            { name: 'installAccountFee', index: 'installAccountFee', width: 120, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallAccountFee') },
            { name: 'motorCade', index: 'motorCade', width: 120, frozen: true, hidden: common.fieldVisible('MotorCade') },          
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
            { name: 'installAccountId', index: 'installAccountId', width: 60, hidden: true },
            { name: 'basicInformationId', index: 'basicInformationId', width: 60, hidden: true },
            { name: 'installId', index: 'installId', width: 60, hidden: true },
            { name: 'departmentId', index: 'departmentId', width: 60, hidden: true },
            { name: 'businessId', index: 'businessId', width: 60, hidden: true },
            { name: 'entryBusinessId', index: 'entryBusinessId', width: 60, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 60, hidden: true },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 150, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'equipmentName', index: 'equipmentName', width: 100, hidden: common.fieldVisible('EquipmentName') },
            { name: 'business', index: 'business', width: 90, hidden: common.fieldVisible('Business') },
            { name: 'firstSigner', index: 'firstSigner', width: 90, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'preferentialAmount', index: 'preferentialAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('PreferentialAmount') },
            { name: 'preferentialMonths', index: 'preferentialMonths', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('PreferentialMonths') },
            { name: 'marketFee', index: 'marketFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('MarketFee') },
            { name: 'industryCustomerAccountId', index: 'industryCustomerAccountId', width: 60, hidden: true }
        ],
        gridComplete: function () {
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            if (allRowsInGrid.length > 0) {
                document.getElementById('AmountAbnormalCarSum').innerHTML = allRowsInGrid[0].amountAbnormalCarSum;
                if (allRowsInGrid[0].amountAbnormalCarSum != "0" && $("#amountSearch").attr("style") == "display: none;") {
                    $("#amountSearch").toggle();
                }
            } else {
                if ($("#amountSearch").attr("style") != "display: none;") {
                    $("#amountSearch").toggle();
                }
            }
            for (i = 0; i < dataIDs.length; i++) {
                var id = dataIDs[i];
                var checkStatus = allRowsInGrid[i].checkStatus;
                var basicInformationId = allRowsInGrid[i].basicInformationId;
                var industrycustomerAccountId = allRowsInGrid[i].industryCustomerAccountId;
                var select = "";
                var check = "";
                var cancelEntry = "";
                if (selectRight == "'True'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                if (checkRight == "'True'") {
                    if (checkStatus == "未审核" || checkStatus == "")
                        check = "<div style='text-align: center;'><a onclick=\"check('" + id + "','审核')\" style='color:#ed5565;'>审核</a></div>";
                    else
                        check = "<div style='text-align: center;'><a onclick=\"check('" + id + "','取消审核')\" style='color:#337ab7;'>取消审核</a></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("checkStatus");
                }
                if (checkStatus != "已审核") {
                    if (industrycustomerAccountId == "" || industrycustomerAccountId == null) {
                        cancelEntry = "<div style='text-align: center;'><a onclick=\"cancelEntry('" + id + "')\" style='color:#337ab7;'>取消入账</a></div>";
                    }
                }

                var historyEntry = "<div style='text-align: center;'><a onclick=\"selectHistoryEntryRecord('" + basicInformationId + "')\" style='color:#337ab7;'>查看记录</a></div>";

                jQuery("#table_list").jqGrid('setRowData', id, { Select: select });
                jQuery("#table_list").jqGrid('setRowData', id, { Check: check });
                jQuery("#table_list").jqGrid('setRowData', id, { HistoryEntry: historyEntry });
                jQuery("#table_list").jqGrid('setRowData', id, { CancelEntry: cancelEntry });
                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(id, false, { height: 55 });
            }
        }
    };
    JucheapGrid.Load(config);
    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "39px");
    common.calculateSum('InstallPayment', getJsonData());
});

//回调函数
//批量查询车牌号时会回调这个方法，提示未发现的车牌号
function SetBatchQueryData(json) {
    $("#BatchQueryId").val(json.BatchQueryId);
    $("#Field").val(json.Field);
    $("#Separator").val(json.Separator);
    $("#BatchCheckStatus").val(json.CheckStatus);
    $("#Content").val(json.Content);
}