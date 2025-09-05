var selectRight = $("#SelectRight").val();
var addRight = $("#AddRight").val();
var deleteRight = $("#DeleteRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#StartCreateDateTime').datetimepicker({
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

$('#EndCreateDateTime').datetimepicker({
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

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#CreatorId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#TaskType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=变更任务类型',
        dataType: 'json'
    }
});

$("#TaskType").on("change", function (e) {
    var taskType = $(this).val();
    if (taskType != "" && taskType != null) {
        $("#TaskTypeName").val($("#TaskType").select2("data")[0].text);
    }
    else {
        $("#TaskTypeName").val("");
    }
});

$("#btnAdd").click(function () {
    if (addRight != "'True'") {
        parent.layer.alert("没有操作权限");
    }
    else {
        window.location.href = "/ExitWebTask/Add";
    }
});

function deleteModel(batchPlaceOrderId, costomerUnit) {
    parent.layer.confirm("是否将'" + costomerUnit + "'退网单删除", {
        title: ['删除退网单操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/ExitWebTask/DeleteExitTask',	//这是后端接口的url
            data: { batchPlaceOrderId: batchPlaceOrderId },
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("该退网单已有车辆被处理，无法删除");
                }
            },
        });
    }
    );
}

function selectModel(batchPlaceOrderId, taskType) {
    var url = "";
    if (taskType == "退网" || taskType == "报停") {
        url = "/ExitWebTask/Select";
    } else if (taskType == "恢复使用") {
        url = "/ExitWebTask/SelectRecoverUse";
    } else if (taskType == "变更车牌") {
        url = "/ExitWebTask/SelectChangeCarNum";
    } else if (taskType == "变更客户名称" || taskType == "个人车转行业车" || taskType == "行业车转个人车") {
        url = "/ExitWebTask/SelectChangeCustomer";
    }

    parent.layer.open({
        title: taskType+"单详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: [url+'?batchPlaceOrderId=' + batchPlaceOrderId],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

function searchData() {
    setExitWebTaskCount();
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
        EndCreateDateTime: $("#EndCreateDateTime").val(),
        StartCreateDateTime: $("#StartCreateDateTime").val(),
        HandleState: $("#HandleState").val(),
        TaskType: $("#TaskTypeName").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        CreatorId: $("#CreatorId").val(),
    };
}

//导出操作方法
$("#export").click(function (e) {
    var importExcelRight = $("#ImportExcelRight").val();
    if (importExcelRight == "'True'") {
        $('#loading').show();
        layer.msg("正在导出...")
        var filters = new Object();
        filters.carNum = $("#CarNum").val();
        filters.terminalID = $("#TerminalID").val();
        filters.costomerUnit = $("#CostomerUnit").val();
        filters.costomerType = $("#CostomerTypeName").val();
        filters.endCreateDateTime = $("#EndCreateDateTime").val();
        filters.startCreateDateTime = $("#StartCreateDateTime").val();
        filters.handleState = $("#HandleState").val();
        filters.taskType = $("#TaskTypeName").val();
        filters.belongingBusinessId = $("#BelongingBusinessId").val();
        filters.creatorId = $("#CreatorId").val();

        $.ajax({
            url: '/ExitWebTask/ImportExcel',
            data: filters,
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '变更任务';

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
        layer.msg("没有权限");
    }
});

function setExitWebTaskCount() {
    var carNum = $("#CarNum").val();
    var terminalID = $("#TerminalID").val();
    var costomerUnit = $("#CostomerUnit").val();
    var costomerType = $("#CostomerTypeName").val();
    var endCreateDateTime = $("#EndCreateDateTime").val();
    var startCreateDateTime = $("#StartCreateDateTime").val();
    var handleState = $("#HandleState").val();
    var taskType = $("#TaskTypeName").val();
    var belongingBusinessId = $("#BelongingBusinessId").val();
    var creatorId = $("#CreatorId").val();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/GetExitWebTaskCount',	//这是后端接口的url
        data: {
            carNum: carNum, terminalID: terminalID,
            costomerUnit: costomerUnit, costomerType: costomerType, endCreateDateTime: endCreateDateTime,
            startCreateDateTime: startCreateDateTime, handleState: handleState, taskType: taskType,
            belongingBusinessId: belongingBusinessId, creatorId: creatorId
        },
        success: function (data) {
            $("#AllHandleStateCount").text(data.allHandleStateCount);
            $("#AllHandleStateBouncedCount").text(data.allHandleStateBouncedCount);
            $("#AllAwaitHandleStateCount").text(data.allAwaitHandleStateCount);
        },
    });
}

$(document).ready(function () {
    setExitWebTaskCount();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/ExitWebTask/GetListWithPager',
        colNames: ['操作', '处理情况', "任务类型", "客户名称", '客户类型', '所属业务员', '下单人', '下单时间', '车辆数', '业务备注', '处理备注', '批量下单id'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 100, hidden: common.fieldVisible('HandleState') },
            { name: 'taskType', index: 'TaskType', width: 120, hidden: common.fieldVisible('TaskType')},
            { name: 'costomerUnit', index: 'costomerUnit', width: 250, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 150, hidden: common.fieldVisible('CostomerType') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 70, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 70, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('CreateDateTime')
            },
            { name: 'carSum', index: 'carSum', width: 70, hidden: common.fieldVisible('CarSum') },
            { name: 'remarks', index: 'remarks', width: 350, hidden: common.fieldVisible('Remarks') },
            { name: 'handleRemarks', index: 'handleRemarks', width: 350, hidden: common.fieldVisible('HandleRemarks') },
            { name: 'batchPlaceOrderId', index: 'batchPlaceOrderId', width: 350, hidden: common.fieldVisible('BatchPlaceOrderId'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var batchPlaceOrderId = allRowsInGrid[i].batchPlaceOrderId;
                var costomerUnit = allRowsInGrid[i].costomerUnit;
                var handleState = allRowsInGrid[i].handleState;
                var taskType = allRowsInGrid[i].taskType;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (selectRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + batchPlaceOrderId + "','" + taskType + "')\" style='color:#337ab7'>查看</a>";
                }
                if (deleteRight == "'True'" && handleState != "已处理") {
                    auditAction += "<a onclick=\"deleteModel('" + batchPlaceOrderId + "','" + costomerUnit + "')\" style='color:#ed5565; margin-left:15px'>删除</a>";
                }

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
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