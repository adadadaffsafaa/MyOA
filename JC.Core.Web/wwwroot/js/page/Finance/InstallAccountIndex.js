var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();
var editMarketFee = $("#EditMarketFee").val();
var deleteRight = $("#DeleteRight").val();
var selectRight = $("#SelectRight").val();
var batchPaymentRight = $("#BatchPaymentRight").val();
var dataLogRight = $("#DataLogRight").val();
var entryRight = $("#EntryRight").val();
var removeAccountRight = $("#RemoveAccountRight").val();


if (deleteRight == "'False'") {
    $("#btnDel").hide();
}

if (batchPaymentRight == "'False'") {
    $("#btnBatchPayment").hide();
}

if (removeAccountRight == "'False'") {
    $("#removeAccount").hide();
}


function addModel() {
    parent.layer.open({
        title: "添加",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/InstallAccount/Add'],
        shadeClose: true,
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallAccount/edit?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要编辑的数据");
    }
}

//查看操作记录
function getDataLog(ID) {
    if (ID != null) {
        parent.layer.open({
            title: "操作记录",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/OperateDataLog/DataLogIndex?modelName=InstallAccount&entityKey=' + ID],
            area: ['60%', '65%'],
        });
    } else {
        layer.msg('请选择查看记录的数据');
    }
}

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallAccount/select?id=' + id],
            area: ['50%', '80%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

//编辑市场费
function EditMarketFee(id) {
    var rowData = $("#table_list").jqGrid("getRowData", id);//根据上面的id获得本行的所有数据
    var val = rowData["carNum"]; //获得制定列的值 （paymentState 为colModel的name）
    if (id != null) {
        parent.layer.open({
            title: "编辑车牌【" + val + "】的市场费",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallAccount/EditMarketFee?id=' + id],
            area: ['30%', '30%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

$("#removeAccount").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;

    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/InstallAccount/IsAbsentStopCollectionData',	//这是后端接口的url
            data: { ids: idsArray },
            success: function (data) {
                if (data) {
                    parent.layer.open({
                        title: "取消挂账",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/InstallAccount/RemoveAccount?ids=' + idsArray],
                        area: ['35%', '50%'],
                        closeBtn: 1,
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        },
                    });
                } else {
                    layer.msg("存在已回款数据，无法取消挂账");
                    $("#table_list").trigger("reloadGrid");
                }
            },
        });
    } else {
        parent.layer.alert("请选择要取消的数据");
    }
});

function Exprot() { //导出
    var ImportExcel = $("#ImportExcel").val();

    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.CostomerUnit = $("#CostomerUnit").val();
    filters.MotorCade = $("#MotorCade").val();
    filters.CarNum = $("#CarNum").val();
    //SelfMadeNumber: $("#SelfMadeNumber").val(),
    filters.TerminalID = $("#TerminalID").val();
    filters.EquipmentName = $("#EquipmentName").val();
    filters.BusinessId = $("#BusinessId").val();
    filters.BelongingBusinessId = $("#BelongingBusinessId").val();
    filters.EntryBusinessId = $("#EntryBusinessId").val();
    filters.FirstSignerId = $("#FirstSignerId").val();
    filters.StartInstallDate = $("#StartInstallDate").val();
    filters.EndInstallDate = $("#EndInstallDate").val();
    filters.PaymentMode = $("#PaymentModeName").val();
    filters.PaymentState = $("#PaymentState").val();

    filters.Field = $("#Field").val();
    filters.Separator = $("#Separator").val();
    filters.Content = $("#Content").val();
    filters.CheckStatus = $("#CheckStatus").val();
    filters.UseState = $("#UseStateName").val();

    if (ImportExcel == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                //url: '@Url.Action("ImportExcel", "BasicInformation")',
                url: '/InstallAccount/ImportExcel',
                data: filters,
                success: function (result) {
                    $('#loading').hide();
                    if (result.success) {
                        // 新文件名
                        const newFileName = '财务新装未回款资料';

                        // 发起fetch请求获取文件
                        fetch(result.fileUrl)
                            .then(response => response.blob())
                            .then(blob => {
                                // 创建一个下载链接
                                const url = window.URL.createObjectURL(blob);
                                const a = document.createElement('a');
                                a.href = url;
                                a.download = newFileName;

                                // 模拟点击下载链接
                                a.click();

                                // 释放URL对象
                                window.URL.revokeObjectURL(url);
                            })
                            .catch(error => {
                                console.error('下载文件时出错:', error);
                            });
                    } else {
                        layer.msg(result.message);
                    }
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            alert("无数据，无法导出！");
        }
    } else {
        layer.msg("没有导出权限，请联系管理员...");
    } 
}

function delData() {
    XPage.DelData("/InstallAccount/Delete");
}

function batchPayment() {
    var batchPaymentDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchPaymentDatas.Len > 0 && batchPaymentDatas.Data.length > 0) {
        $.ajax({
            url: "/InstallBatchPayment/BatchPayment",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(batchPaymentDatas.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "批量回款",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/InstallBatchPayment/Add'],
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#ReceivableAmount").val(res.receivableAmount);
                            a.find("#Remarks").val(res.remarks);
                            a.find("#InstallAccountIds").val(res.installAccountIds);
                            a.find("#CarNums").val(res.carNums);
                            a.find("#BusinessId").val(res.businessId);
                            a.find("#Business").val(res.business);
                            a.find("#NextTimePayDate").val(res.nextTimePayDateStr);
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

function entry(id) {
    if (id != null) {
        var myArray = new Array();
        myArray[0] = id;
        $.ajax({
            url: "/InstallBatchPayment/BatchPayment",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(myArray),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (res == "存在已回款数据" || res == "参数有误") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "新装入账",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/InstallBatchPayment/Entry'],
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#ReceivableAmount").val(res.receivableAmount);
                            a.find("#Remarks").val(res.remarks);
                            a.find("#InstallAccountIds").val(res.installAccountIds);
                            a.find("#CarNums").val(res.carNums);
                            a.find("#BusinessId").val(res.businessId);
                            a.find("#Business").val(res.business);
                            a.find("#NextTimePayDate").val(res.nextTimePayDateStr);
                        },
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                }
            }
        });
    }
}

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function searchData() {
    var json = getJsonData();
    XPage.Search(json);
    common.calculateSum('InstallAccount', json);
    document.getElementById("Select").click();
}

function BatchQueryCalculateSum(json) {
    common.calculateSum('InstallAccount', json);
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
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        EntryBusinessId: $("#EntryBusinessId").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        PaymentMode: $("#PaymentModeName").val(),
        PaymentState: $("#PaymentState").val(),
        UseState: $("#UseStateName").val(),
        Field: "",
        Separator: "",
        Content: ""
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

$('#BusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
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

$('#PaymentMode').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=缴费方式',
        dataType: 'json'
    }
});

$("#PaymentMode").on("change", function (e) {
    var paymentMode = $(this).val();
    if (paymentMode != "" && paymentMode != null) {
        $("#PaymentModeName").val($("#PaymentMode").select2("data")[0].text);
    }
    else {
        $("#PaymentModeName").val("");
    }
});

$('#UseState').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=使用状态',
        dataType: 'json'
    }
});

$("#UseState").on("change", function (e) {
    var useState = $(this).val();
    if (useState != "" && useState != null) {
        $("#UseStateName").val($("#UseState").select2("data")[0].text);
    }
    else {
        $("#UseStateName").val("");
    }
});

$(document).ready(function () {
    common.getField('InstallAccount');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowList: [10, 15, 50, 100, 200, 500],
        url: '/InstallAccount/GetListWithPager',
        colNames: ['查看', '单位名称', '车牌号', '车类型', '主键', '基础资料表Id', '新装表Id', '部门ID', '业务员ID', '第一签约人ID', '创建者', '更新人', '更新时间', '是否删除', '添加时间', '回款状态值', '回款状态', '使用状态', '隶属车队', '自编号', '车载号', '设备名称', '所属业务员', '安装业务员', '第一签约人', '第一签约时间', '安装日期', '缴费方式', '市场费值', '市场费', '安装费', '服务费', '应收金额', '已收金额', '未收金额'],
        colModel: [
            { name: 'Select', index: 'Select', width: 80, sortable: false, frozen: false },
             /*{ name: 'Edit', index: 'Edit', width: 80, sortable: false, frozen: false },
            { name: 'Entry', index: 'Entry', width: 80, sortable: false, frozen: false },
            { name: 'DataLog', index: 'DataLog', width: 100, sortable: false, frozen: false },*/
            { name: 'costomerUnit', index: 'costomerUnit', width: 60, width: 150, frozen: false, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'carNum', index: 'carNum', width: 120, frozen: false, hidden: common.fieldVisible('CarNum') },
            { name: 'carType', index: 'carType', width: 120, hidden: common.fieldVisible('CarType')  },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
            { name: 'basicInformationId', index: 'basicInformationId', width: 60, hidden: true },
            { name: 'installId', index: 'installId', width: 60, hidden: true },
            { name: 'departmentId', index: 'businessId', width: 60, hidden: true },
            { name: 'businessId', index: 'businessId', width: 60, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 60, hidden: true },
            { name: 'creator', index: 'creator', width: 60, hidden: true },
            { name: 'updater', index: 'updater', width: 60, hidden: true },
            {
                name: 'updateTime',
                index: 'updateTime',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: true
            },
            { name: 'isDeleted', index: 'isDeleted', width: 60, hidden: true },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: true
            },

            { name: 'paymentState', index: 'paymentState', width: 60, hidden: true },
            {
                name: 'paymentStateText', index: 'paymentStateText', width: 60, width: 100, hidden: common.fieldVisible('PaymentState'),
                formatter: function (value, options, row) {
                    if (value == "已回款") {
                        return '<span class="label label-primary pointer error">' + value + '</span>';
                    } else {
                        return '<span class="label label-danger pointer error" >' + value + '</span>';
                    }
                }
            },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
            { name: 'motorCade', index: 'motorCade', width: 120, hidden: common.fieldVisible('MotorCade') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 150, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            { name: 'equipmentName', index: 'equipmentName', width: 150, hidden: common.fieldVisible('EquipmentName') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100 },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business') },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
            { name: 'paymentMode', index: 'paymentMode', width: 120, hidden: common.fieldVisible('PaymentMode') },
            { name: 'marketFee', index: 'marketFee', width: 120, hidden: true, formatter: "number" },
            { name: 'MarketFeeBtn', index: 'MarketFeeBtn', width: 100, sortable: false, hidden: common.fieldVisible('MarketFee') },
            { name: 'installFee', index: 'installFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallFee') },
            { name: 'serviceFee', index: 'serviceFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ServiceFee') },
            { name: 'receivableAmount', index: 'receivableAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ReceivableAmount') },
            { name: 'receivedAmount', index: 'receivedAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ReceivedAmount') },
            { name: 'notReceivedAmount', index: 'notReceivedAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('NotReceivedAmount') }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var select = "";
              /*  var edit = "";
                var datalog = "";
                var entry = "";*/
                var marketFeeBtn = "";
                if (selectRight == "'True'") {
                    select = "<a style='color:#337ab7' onclick=\"selectModel('" + id[0] + "')\">查看</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                //回款状态为“已回款”；编辑及入账功能不允许操作
                var rowData = $("#table_list").jqGrid("getRowData", id);//根据上面的id获得本行的所有数据
                var val = rowData["paymentState"]; //获得制定列的值 （paymentState 为colModel的name）
/*                if (editRight == "'True'" && val != "部分回款" && val != "已回款") {
                    edit = "<a style='color:#337ab7' onclick=\"editModel('" + id[0] + "')\">编辑</a>";
                }*/

                /*if (dataLogRight == "'True'") {
                    datalog = "<a style='color:#337ab7' onclick=\"getDataLog('" + id[0] + "')\">操作记录</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("DataLog");
                }

                if (entryRight == "'True'" && val != "已回款") {
                    entry = "<a style='color:#337ab7' onclick=\"entry('" + id[0] + "')\">入账</a>";
                }*/

                if (editMarketFee == "'True'") {
                    marketFeeBtn = "<a onclick=\"EditMarketFee('" + id[0] + "')\"><span>" + rowData["marketFee"] + "<span\></a>";
                } else {
                    $("#table_list").setGridParam().hideCol("MarketFeeBtn");
                }

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
/*                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { DataLog: datalog });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Entry: entry });*/
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { MarketFeeBtn: marketFeeBtn });
                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);

    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");

    common.calculateSum('InstallAccount', getJsonData());
});

//回调函数
//批量查询车牌号时会回调这个方法，提示未发现的车牌号
function SetBatchQueryData(json) {
    $("#BatchQueryId").val(json.BatchQueryId);
    $("#Field").val(json.Field);
    $("#Separator").val(json.Separator);
    $("#CheckStatus").val(json.CheckStatus);
    $("#Content").val(json.Content);
}