var selectRight = $("#SelectRight").val();
var batchPaymentRight = $("#BatchPaymentRight").val();

if (batchPaymentRight == "'False'") {
    $("#btnBatchPayment").hide();
}

$('#StartNextTimePayDate').datetimepicker({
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

$('#EndNextTimePayDate').datetimepicker({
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

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/select?id=' + id],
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

function batchPayment() {
    var batchPaymentDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchPaymentDatas.Len > 0) {
        if (batchPaymentDatas.Data.length == 1) {
            parent.layer.alert("单条数据请直接点击入账操作！");
        } else if (batchPaymentDatas.Data.length > 1) {
            $.ajax({
                url: "/ServiceFeeBatchPayment/BatchPayment",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(batchPaymentDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    if (common.isString(res)) {
                        parent.layer.msg("操作失败：" + res, { icon: 2 });
                    } else {
                        parent.layer.open({
                            title: "服务费批量回款",
                            offset: 'auto',
                            skin: 'demo-class',
                            type: 2,
                            content: ['/ServiceFeeBatchPayment/Add'],
                            area: ['90%', '95%'],
                            closeBtn: 1,
                            success: function (dom) {
                                var a = $(dom[0]).find("iframe").eq(0).contents();
                                a.find("#ReceivableAmount").val(res.receivableAmount);
                                a.find("#ReceivableAmountExt").val(res.receivableAmount);
                                a.find("#PaymentMode").val(res.paymentMode);
                                a.find("#PaymentModeExt").val(res.paymentMode);
                                a.find("#LastTimePayDate").val(res.lastTimePayDateStr);
                                a.find("#LastTimePayDateExt").val(res.lastTimePayDateStr);
                                a.find("#NextTimePayDate").val(res.nextTimePayDateStr);
                                a.find("#NextTimePayDateExt").val(res.nextTimePayDateStr);
                                a.find("#Remarks").val(res.remarks);
                                a.find("#BasicInformationIds").val(res.basicInformationIds);
                                a.find("#CarNums").val(res.carNums);
                                a.find("#Business").val(res.business);
                            },
                            end: function () {
                                $("#table_list").trigger("reloadGrid");
                            }
                        });
                    }
                }
            });
        }
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function entryModel(id) {
    if (id != null) {
        var myArray = new Array();
        myArray[0] = id;
        $.ajax({
            url: "/ServiceFeeBatchPayment/BatchPayment",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(myArray),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "服务费入账",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/ServiceFeeBatchPayment/Add'],
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#ReceivableAmount").val(res.receivableAmount);
                            a.find("#ReceivableAmountExt").val(res.receivableAmount);
                            a.find("#PaymentMode").val(res.paymentMode);
                            a.find("#PaymentModeExt").val(res.paymentMode);
                            a.find("#LastTimePayDate").val(res.lastTimePayDateStr);
                            a.find("#LastTimePayDateExt").val(res.lastTimePayDateStr);
                            a.find("#NextTimePayDate").val(res.nextTimePayDateStr);
                            a.find("#NextTimePayDateExt").val(res.nextTimePayDateStr);
                            a.find("#Remarks").val("此次是单条服务费入账，应收金额为" + res.receivableAmount + "元；");
                            a.find("#BasicInformationIds").val(res.basicInformationIds);
                            a.find("#CarNums").val(res.carNums);
                            a.find("#Business").val(res.business);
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

function Exprot() { //导出
    var ImportExcel = $("#ImportExcel").val();

    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.MotorCade = $("#MotorCade").val();
    filters.CostomerUnit = $("#CostomerUnit").val();
    filters.StartNextTimePayDate = $("#StartNextTimePayDate").val();
    filters.EndNextTimePayDate = $("#EndNextTimePayDate").val();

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
                //url: '@Url.Action("ImportExcel", "BasicInformation")',
                url: '/BasicInformation/ImportExcel_FWFRZ',
                data: filters,
                success: function (data) {
                    if (data) {
                        window.location.href = "/UploadFile/财务服务费入账资料.xls";//数据的文件路径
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

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        MotorCade: $("#MotorCade").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        Field: "",
        Separator: "",
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

$(document).ready(function () {
    common.getField('BasicInformation');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/BasicInformation/GetListWithPager',
        colNames: ['查看', '是否挂账','客户单位名称', '车牌号', '车载号', '安装日期', '安装业务员', '第一签约人', '主键', '新装表Id', '部门ID', '业务员ID', '第一签约人ID', '创建者', '更新人', '更新时间', '添加时间', '第二车牌号', '自编号', '客户类型', 'SIM 卡号', '车架号', '隶属车队', '设备名称', '部门', '第一签约时间', '平台名称', '服务费', '服务费单位', '缴费方式', '安装费', '上次缴费时间', '下次缴费时间', '最后入账时间', '使用状态', '退网/暂停时间', '车主联系方式', '市场费'],
        colModel: [
            { name: 'Select', index: 'Select', width: 50, sortable: false, frozen: true },
            {
                name: 'isOnAccount', index: 'isOnAccount', width: 90,frozen: true,
                formatter: function (cellvalue, options, rowObject) {
                    if (cellvalue == true) {
                        return "已挂账";
                    } else {
                        return '未挂账';
                    }
                },
                hidden: common.fieldVisible('IsOnAccount')
            },
           /* { name: 'Entry', index: 'Entry', width: 60, sortable: false, frozen: true },*/
            { name: 'costomerUnit', index: 'costomerUnit', width: 260, frozen: true, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'carNum', index: 'carNum', width: 120, frozen: true, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business') },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner') },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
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
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: true
            },
            { name: 'secondCarNum', index: 'secondCarNum', width: 120, hidden: common.fieldVisible('SecondCarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 120, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'costomerType', index: 'costomerType', width: 260, hidden: common.fieldVisible('CostomerType') },
            { name: 'simID', index: 'simID', width: 150, hidden: common.fieldVisible('SimID') },
            { name: 'frameNumber', index: 'frameNumber', width: 160, hidden: common.fieldVisible('FrameNumber') },
            { name: 'motorCade', index: 'motorCade', width: 160, hidden: common.fieldVisible('MotorCade') },
            { name: 'equipmentName', index: 'equipmentName', width: 160, hidden: common.fieldVisible('EquipmentName') },
            { name: 'departmentName', index: 'departmentName', width: 200, hidden: common.fieldVisible('DepartmentName') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'platformType', index: 'platformType', width: 160, hidden: common.fieldVisible('PlatformType') },
            { name: 'serviceFee', index: 'serviceFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ServiceFee') },
            { name: 'serviceFeeUnit', index: 'serviceFeeUnit', width: 100, hidden: common.fieldVisible('ServiceFeeUnit') },
            { name: 'paymentMode', index: 'paymentMode', width: 100, hidden: common.fieldVisible('PaymentMode') },
            { name: 'installFee', index: 'installFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallFee') },
            {
                name: 'thisTimePayDate',
                index: 'thisTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ThisTimePayDate')
            },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
            {
                name: 'useStateDate',
                index: 'useStateDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('UseStateDate')
            },
            { name: 'contactMode', index: 'contactMode', width: 160, hidden: common.fieldVisible('ContactMode') },
            { name: 'marketFee', index: 'marketFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('MarketFee') }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var select = "";
                /*entry = "<div class=\"btnexit\" onclick=\"entryModel('" + id[0] + "')\"></div>";*/
                if (selectRight == "'True'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
                /*jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Entry: entry });*/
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