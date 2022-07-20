$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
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

$("#btnBack").bind("click", function () {
    parent.layer.closeAll();
});

function allCarPay() {
    var customerUnit = $("#CustomerUnit").val();
    parent.layer.open({
        title: "全部车辆生成付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/AllCarPay?customerUnit=' + customerUnit],
        shadeClose: true,
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}
function selectCarPay() {
    var carPayIds = JucheapGrid.GetDataTableDeleteData();
    if (carPayIds.Len > 0 && carPayIds.Data.length > 0) {
        parent.layer.open({
            title: "所选车辆生成付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomer/SelectCarPay?ids=' + carPayIds.Data],
            shadeClose: true,
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    }else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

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

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        Field: "",
        Content: "",
        Separator: "",
    };
    $("#Field").val("");
    $("#Separator").val("");
    $("#Content").val("");
    XPage.Search(json);
    document.getElementById("Select").click();
}

function ExportExcal() {//导出
    var filters = new Object();

    filters.CarNum = $("#CarNum").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.StartNextTimePayDate = $("StartNextTimePayDate").val();
    filters.EndNextTimePayDate = $("#EndNextTimePayDate").val();
    filters.CustomerUnit = $("#CustomerUnit").val();
    filters.Field = $("#Field").val();
    filters.Separator = $("#Separator").val();
    filters.Content = $("#Content").val();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData');
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出.....");
        $.ajax({
            url: '/IndustryCustomer/Export',
            data: filters,
            success: function (data) {
                if (data) {
                    window.location.href = "/UploadFile/车辆明细.xls";//数据的文件路径
                    $('#loading').hide();
                }
            }
        });
    } else {
        alert("无数据，无法导出！");
    }
}

$(document).ready(function () {
    var CustomerUnit = $("#CustomerUnit").val();
    $("#fontCustomerUnit").text(CustomerUnit);
    $("#fontCarCount").text($("#CarCount").val());
    common.getField('IndustryCustomer');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: "/IndustryCustomer/GetBasicInformation?customerUnit=" + CustomerUnit,
        colNames: ['序号','车牌号', '自编号', '车载号', '下次缴费时间', '最后回款时间', '使用状态'],
        colModel: [
            { name: 'serialNumber', index: 'serialNumber', width: 180, hidden: common.fieldVisible('SerialNumber') },
            { name: 'carNum', index: 'carNum', width: 180, hidden: common.fieldVisible('CarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 180, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID') },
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
            { name: 'useState', index: 'useState', width: 180, hidden: common.fieldVisible('UseState') },
        ],
        gridComplete: function () {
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