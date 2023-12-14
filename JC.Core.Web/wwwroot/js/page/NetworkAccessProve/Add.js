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
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        BusinessId: $("#BusinessId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

$("#btnBack").bind("click", function (e) {
    XPage.GoTo(e.target, "/NetworkAccessProve/Index");
});

function addModel() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;

    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        parent.layer.open({
            title: "选择入网证明类型",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProve/NetworkAccessProveType?idArray=' + idsArray + "&boolFull=" + true],
            area: ['40%', '38%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要入网的数据");
    }
}


$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/NetworkAccessProve/GetBasicInformation',
        colNames: ['已下单待处理证明','车牌号', '车架号', '客户单位名称', '车载号', 'SIM 卡号', '设备名称', '所属业务员', '安装业务员', '安装日期'],
        colModel: [
            { name: 'waitDisposeProve', index: 'waitDisposeProve', width: 150, hidden: common.fieldVisible('WaitDisposeProve') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'frameNumber', index: 'frameNumber', width: 160, hidden: common.fieldVisible('FrameNumber') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 200, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            { name: 'simID', index: 'simID', width: 120, hidden: common.fieldVisible('SimID') },
            { name: 'equipmentName', index: 'equipmentName', width: 200, hidden: common.fieldVisible('EquipmentName') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100 },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business') },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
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