$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$("#btnBack").bind("click", function (e) {
    XPage.GoTo(e.target, "/ExitWebTask/Index");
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

$("#btnPlaceOrder").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        parent.layer.open({
            title: "选择任务类型",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/ExitWebTask/SelectTaskType?ids=' + idsArray],
            area: ['35%', '38%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要下单的数据");
    }

});

function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        CarType: $("#CarType").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        UseState: $("#UseStateName").val(),
        Field: "",
        Content: "",
        Separator: "",
    };
}

$(document).ready(function () {

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        rowList: [10, 15, 20, 25, 30, 40, 50, 100],
        url: '/ExitWebTask/AddData',
        colNames: ['待处理的任务', '客户名称', '客户类型', "车牌号", '车载号', '车类型', "下次缴费时间", "所属业务员",'使用状态'],
        colModel: [
            { name: 'placeOrderState', index: 'placeOrderState', width: 200, hidden: common.fieldVisible('PlaceOrderState') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 230, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 150, hidden: common.fieldVisible('CostomerType') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carType', index: 'carType', width: 100, hidden: common.fieldVisible('CarType') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'useState', index: 'useState', width: 120, hidden: common.fieldVisible('UseState') },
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
    $("#Content").val(json.Content);
}