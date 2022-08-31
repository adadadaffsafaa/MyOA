var batchEditRight = $("#BatchEditRight").val();
var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();
var changeBusinessRight = $("#ChangeBusinessRight").val();

function searchData() {
    var json = {
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        CarType: $("#CarTypeName").val(),
        TerminalID: $("#TerminalID").val(),
        CarNum: $("#CarNum").val(),
        FirstSigningTime: $("#FirstSigningTime").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        BatchQueryId: "",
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
        rowList: [10, 15, 20, 25, 30, 40, 50, 500],
        url: '/FinancialVehicleManagement/GetListWithPager',
        colNames: ['编辑','客户单位名称', '客户类型', '车类型', '车载号', '车牌号', '第二车牌号', '自编号', '第一签约时间', '第一签约人', '所属业务员', '变更内容'],
        colModel: [
            { name: 'Edit', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'costomerUnit', index: 'costomerUnit', width: 180, frozen: true },
            { name: 'costomerType', index: 'costomerType', width: 120, frozen: true },
            { name: 'carType', index: 'carType', width: 80, frozen: true },
            { name: 'terminalID', index: 'terminalID', width: 120, frozen: true },
            { name: 'carNum', index: 'carNum', width: 120, frozen: true }, 
            { name: 'secondCarNum', index: 'secondCarNum', width: 120 },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 120 },
            { name: 'firstSigningTime',index: 'firstSigningTime', width: 100, formatter: "date", formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }},
            { name: 'firstSigner', index: 'firstSigner', width: 100 },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100 },
            { name: 'modifiedContents', index: 'modifiedContents', width: 400 }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var id = dataIDs[i].split("|");
                var edit = "<div class=\"btnexit\" onclick=\"editModel('" + id[0] + "')\"></div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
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

$('#FirstSigningTime').datetimepicker({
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

$('#FirstSignerId').select2({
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

function batchEdit() {
    if (batchEditRight === "'False'") {
        layer.msg("没有批量编辑权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        parent.layer.open({
            title: "批量编辑，已选择 " + batchEditDatas.Len+" 条",
            skin: 'demo-class',
            type: 2,
            content: ['/FinancialVehicleManagement/BatchEdit'],
            area: ['65%', '50%'],
            maxmin: true,
            success: function (dom) {
                var a = $(dom[0]).find("iframe").eq(0).contents();
                a.find("#Ids").val(JSON.stringify(batchEditDatas.Data));
            },
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要批量编辑的数据！");
    }
}

function delData() {
    if (deleteRight === "'False'") {
        layer.msg("没有删除权限,需要请联系管理员！");
        return false;
    }
    XPage.DelData("/BasicInformation/Delete");
}

function editModel(id) {
    if (editRight === "'False'") {
        layer.msg("没有编辑权限,需要请联系管理员！");
        return false;
    }
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/FinancialVehicleManagement/Edit?id=' + id],
            area: ['70%', '75%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要编辑的数据");
    }
}

function changeBusiness() {
    if (changeBusinessRight === "'False'") {
        layer.msg("没有变更业务员权限,需要请联系管理员！");
        return false;
    }
    var changeBusinessDatas = JucheapGrid.GetDataTableDeleteData();
    if (changeBusinessDatas.Len > 0 && changeBusinessDatas.Data.length > 0) {
        parent.layer.open({
            title: "变更业务员，已选择 " + changeBusinessDatas.Len + " 条",
            skin: 'demo-class',
            type: 2,
            content: ['/FinancialVehicleManagement/ChangeBusiness'],
            area: ['45%', '40%'],
            maxmin: true,
            success: function (dom) {
                var a = $(dom[0]).find("iframe").eq(0).contents();
                a.find("#Ids").val(JSON.stringify(changeBusinessDatas.Data));
            },
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要变更业务员的数据！");
    }
}

//回调函数
//批量查询车牌号时会回调这个方法，提示未发现的车牌号
function SetBatchQueryData(json) {
    $("#BatchQueryId").val(json.BatchQueryId);
    $("#Field").val(json.Field);
    $("#Separator").val(json.Separator);
    $("#BatchCheckStatus").val(json.CheckStatus);
    $("#Content").val(json.Content);
}