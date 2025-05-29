$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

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

$('#BusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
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

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        BusinessId: $("#BusinessId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        TerminalID: $("#TerminalID").val(),
        InstallationMode: $("#InstallationModeName").val(),
        UseState: $("#UseStateName").val(),
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowList: [10, 15, 20, 25, 30, 40, 50, 500],
        url: '/BasicInformation/GetPersonalCarDataList',
        colNames: ['安装模式', '客户单位名称','车主联系方式', '客户类型', '数据来源', '车牌号', '车载号', '安装费', '服务费', '安装业务员', '所属业务员', '下次缴费时间','使用状态'],
        colModel: [
            { name: 'installationMode', index: 'installationMode', width: 80, hidden: common.fieldVisible('InstallationMode') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 200, hidden: common.fieldVisible('CostomerUnit') }, 
            { name: 'contactMode', index: 'contactMode', width: 140, hidden: common.fieldVisible('ContactMode') },
            { name: 'costomerType', index: 'costomerType', width: 150, hidden: common.fieldVisible('CostomerType') },
            {
                name: 'installId', index: 'installId', width: 115,
                formatter: function (cellvalue, options, rowObject) {
                    if (common.isEmpty(cellvalue)) {
                        return "手动录入";
                    } else {

                        return '新装结单';

                    }
                },
                hidden: common.fieldVisible('InstallId')
            },
            { name: 'carNum', index: 'carNum', width: 150, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            { name: 'installFee', index: 'installFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallFee') },
            { name: 'serviceFee', index: 'serviceFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ServiceFee') },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
        ],
        gridComplete: function () {
            var batchQueryId = $("#BatchQueryId").val();
            $("#BatchQueryId").val("");
            if (!common.isEmpty(batchQueryId))
                common.NotFoundCarNums(batchQueryId);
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
