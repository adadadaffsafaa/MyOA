function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InstallAccount/select?id=' + id],
            area: ['90%', '97%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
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

function Exprot() { //导出

    var filters = new Object();
    filters.CostomerUnit = $("#CustomerUnit").val();
    filters.CarNum = $("#CarNum").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.StartInstallDate = $("#StartInstallDate").val();
    filters.EndInstallDate = $("#EndInstallDate").val();
    filters.PaymentMode = $("#PaymentModeName").val();
    filters.PaymentState = $("#PaymentState").val();
    filters.UseState = $("#UseStateName").val();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/CustomerArchives/ImportInstallExpirationCarDetailExcel',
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
}

function searchData() {
    var json = getJsonData();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function getJsonData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        PaymentMode: $("#PaymentModeName").val(),
        PaymentState: $("#PaymentState").val(),
        UseState: $("#UseStateName").val(),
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
    var customerUnit = $("#CustomerUnit").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/CustomerArchives/SelectInstallExpirationCarDetailList?CostomerUnit=' + customerUnit,
        colNames: ['查看', '车牌号', '车类型', '主键', '基础资料表Id', '新装表Id', '部门ID', '业务员ID', '第一签约人ID', '创建者', '更新人', '更新时间', '是否删除', '添加时间', '回款状态值', '回款状态', '使用状态', '隶属车队', '自编号', '车载号', '设备名称', '所属业务员', '安装业务员', '第一签约人', '第一签约时间', '安装日期', '缴费方式', '市场费值', '市场费', '安装费', '服务费', '应收金额', '已收金额', '未收金额'],
        colModel: [
            { name: 'Select', index: 'Select', width: 80, sortable: false, frozen: false },
            { name: 'carNum', index: 'carNum', width: 120, frozen: false, hidden: common.fieldVisible('CarNum') },
            { name: 'carType', index: 'carType', width: 120, hidden: common.fieldVisible('CarType') },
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
                var select = "<a style='color:#337ab7' onclick=\"selectModel('" + id[0] + "')\">查看</a>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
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