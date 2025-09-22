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

$('#CostomerType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=客户类型',
        dataType: 'json'
    }
});

$("#CostomerType").on("change", function (e) {
    var costomerType = $(this).val();
    if (costomerType != "" && costomerType != null) {
        $("#CostomerTypeName").val($("#CostomerType").select2("data")[0].text);
    }
    else {
        $("#CostomerTypeName").val("");
    }
});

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

$('#InstallationMode').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=安装模式',
        dataType: 'json'
    }
});

$("#InstallationMode").on("change", function (e) {
    var installationMode = $(this).val();
    if (installationMode != "" && installationMode != null) {
        $("#InstallationModeName").val($("#InstallationMode").select2("data")[0].text);
    }
    else {
        $("#InstallationModeName").val("");
    }
});

$('#CarType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=车类型',
        dataType: 'json'
    }
});

$("#CarType").on("change", function (e) {
    var carType = $(this).val();
    if (carType != "" && carType != null) {
        $("#CarTypeName").val($("#CarType").select2("data")[0].text);
    }
    else {
        $("#CarTypeName").val("");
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

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$("#btnSearch").click(function (e) {
    searchData();
});

function Exprot() { //导出
    var filters = new Object();
    filters.CostomerUnit = $("#CustomerUnit").val();
    filters.IsSelectExpirat = $("#IsSelectExpirat").val() === "true";
    filters.CarNum = $("#CarNum").val();
    filters.CostomerType = $("#CostomerTypeName").val();
    filters.StartInstallDate = $("#StartInstallDate").val();
    filters.EndInstallDate = $("#EndInstallDate").val();
    filters.StartNextTimePayDate = $("#StartNextTimePayDate").val();
    filters.EndNextTimePayDate = $("#EndNextTimePayDate").val();
    filters.PaymentMode = $("#PaymentModeName").val();
    filters.UseState = $("#UseStateName").val();
    filters.IsOnAccount = $("#IsOnAccount").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.CarType = $("#CarTypeName").val();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/CustomerArchives/ImportBasicInformationExcel',
            data: filters,
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '基础资料';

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
        CostomerType: $("#CostomerTypeName").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        PaymentMode: $("#PaymentModeName").val(),
        UseState: $("#UseStateName").val(),
        IsOnAccount: $("#IsOnAccount").val(),
        TerminalID: $("#TerminalID").val(),
        InstallationMode: $("#InstallationModeName").val(),
        CarType: $("#CarTypeName").val(),
    };

    return json;
}

$(document).ready(function () {
    var customerUnit = $("#CustomerUnit").val();
    var isSelectExpirat = $("#IsSelectExpirat").val() === "true";

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowList: [10, 15, 20, 25, 30, 40, 50, 500],
        url: '/CustomerArchives/SelectBasicInformationList?CostomerUnit=' + customerUnit + "&&IsSelectExpirat=" + isSelectExpirat,
        colNames: ['操作', '安装模式', '车类型', '数据来源', '是否挂账', '车牌号', '车载号', '安装日期', '安装业务员', '入账业务员', '所属业务员', '第一签约人', '主键', '部门ID', '业务员ID', '第一签约人ID', '创建者', '更新人', '更新时间', '添加时间', '第二车牌号', '自编号', '客户类型', 'SIM 卡号', '车架号', '隶属车队', '设备名称', '部门', '第一签约时间', '平台名称', '服务费', '累计欠款', '服务费单位', '缴费方式', '安装费', '上次缴费时间', '下次缴费时间', '最后入账时间', '使用状态', '退网/暂停时间', '车主联系方式', '市场费', '变更内容'],
        colModel: [
            { name: 'All', index: 'All', width: 80, frozen: false, sortable: false },
            { name: 'installationMode', index: 'installationMode', width: 150, frozen: false },
            { name: 'carType', index: 'carType', width: 80, frozen: false },
            {
                name: 'installId', index: 'installId', width: 115,
                formatter: function (cellvalue, options, rowObject) {
                    if (common.isEmpty(cellvalue)) {
                        return "手动录入";
                    } else {

                        return '新装结单';

                    }
                },
                frozen: false
            },
            {
                name: 'isOnAccount', index: 'isOnAccount', width: 90,
                formatter: function (cellvalue, options, rowObject) {
                    if (cellvalue == true) {
                        return "已挂账";
                    } else {
                        return '未挂账';
                    }
                },
                frozen: false,
                hidden: common.fieldVisible('IsOnAccount')
            },
            { name: 'carNum', index: 'carNum', width: 80, hidden: common.fieldVisible('CarNum'), frozen: false },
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
            { name: 'entryBusiness', index: 'entryBusiness', width: 100, hidden: common.fieldVisible('EntryBusiness') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100 },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner') },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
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
            { name: 'simID', index: 'simID', width: 120, hidden: common.fieldVisible('SimID') },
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
            { name: 'accumulatedArrears', index: 'accumulatedArrears', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('AccumulatedArrears') },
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
            { name: 'marketFee', index: 'marketFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('MarketFee') },
            { name: 'modifiedContents', index: 'modifiedContents', width: 400, hidden: common.fieldVisible('ModifiedContents') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var all = "<div style='text-align: center;'><a onclick=\"selectModel('" + id[0] + "')\" style='color:#337ab7'>查看</a></div>";
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});