var handleRight = $("#HandleRight").val();
var selectHandleRight = $("#SelectHandleRight").val();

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

function handleModel(batchPlaceOrderId, taskType) {

    var url = "";
    if (taskType == "退网") {
        url = "/ExitWebTask/ExitWebTaskDetailsHandle";
    } else if (taskType == "报停") {
        url = "/ExitWebTask/TimeOutTaskDetailsHandle";
    } else if (taskType == "恢复使用") {
        url = "/ExitWebTask/RecoverUseTaskDetailsHandle";
    } else if (taskType == "变更车牌") {
        url = "/ExitWebTask/ChangeCarNumTaskDetailsHandle";
    } else if (taskType == "变更客户名称") {
        url = "/ExitWebTask/ChangeCustomerTaskDetailsHandle";
    } else if (taskType == "个人车转行业车") {
        url = "/ExitWebTask/PrivateShiftIndustryTaskDetailsHandle";
    } else if (taskType == "行业车转个人车") {
        url = "/ExitWebTask/IndustryShiftPrivateTaskDetailsHandle";
    }

    parent.layer.open({
        title: "处理" + taskType + "任务单",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: [url + '?batchPlaceOrderId=' + batchPlaceOrderId],
        area: ['90%', '85%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

function Exprot() { //导出
    var importExcelRight = $("#ImportExcelRight").val();
    var filters = new Object();
    filters.CarNum= $("#CarNum").val();
    filters.TerminalID=$("#TerminalID").val();
    filters.CostomerUnit= $("#CostomerUnit").val();
    filters.CostomerType= $("#CostomerTypeName").val();
    filters.EndCreateDateTime= $("#EndCreateDateTime").val();
    filters.StartCreateDateTime= $("#StartCreateDateTime").val();
    filters.HandleState= $("#HandleState").val();
    filters.TaskType = $("#TaskTypeName").val();
    filters.BelongingBusinessId = $("#BelongingBusinessId").val();
    filters.CreatorId = $("#CreatorId").val();

    if (importExcelRight == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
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
            alert("无数据，无法导出！");
        }
    } else {
        layer.msg("没有导出权限，请联系管理员...");
    }
}

function bouncedModel(batchPlaceOrderId, taskType) {

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/IsVerifyExitWebTask',	//这是后端接口的url
        data: { batchPlaceOrderId: batchPlaceOrderId, taskType: taskType },
        success: function (data) {
            if (data.success) {
                parent.layer.open({
                    title: taskType + "退回",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/ExitWebTask/Bounced?batchPlaceOrderId=' + batchPlaceOrderId + "&taskType=" + taskType],
                    area: ['35%', '50%'],
                    closeBtn: 1,
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            } else {
                parent.layer.alert(data.message);
            }
        }
    });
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
        title: taskType + "单详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: [url+'?batchPlaceOrderId=' + batchPlaceOrderId],
        area: ['90%', '85%'],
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
        ChangeCarNum: $("#ChangeCarNum").val(),
    };
}

function setExitWebTaskCount() {
    var carNum = $("#CarNum").val();
    var changeCarNum = $("#ChangeCarNum").val();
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
            carNum: carNum, changeCarNum: changeCarNum, terminalID: terminalID,
            costomerUnit: costomerUnit, costomerType: costomerType, endCreateDateTime: endCreateDateTime,
            startCreateDateTime: startCreateDateTime, handleState: handleState, taskType: taskType,
            belongingBusinessId: belongingBusinessId, creatorId: creatorId
        },
        success: function (data) {
            $("#AllHandleStateCount").text(data.allHandleStateCount);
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
        url: '/ExitWebTask/ExitWebTaskHandleGetListWithPager',
        colNames: ['操作', '处理情况', '业务备注', "任务类型", "客户名称", '客户类型', '所属业务员', '下单人', '下单时间', '车辆数', '处理备注', '批量下单id'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 100, hidden: common.fieldVisible('HandleState') },
            { name: 'remarks', index: 'remarks', width: 350, hidden: common.fieldVisible('Remarks') },
            { name: 'taskType', index: 'taskType', width: 120, hidden: common.fieldVisible('TaskType') },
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
            { name: 'handleRemarks', index: 'handleRemarks', width: 350, hidden: common.fieldVisible('HandleRemarks') },
            { name: 'batchPlaceOrderId', index: 'batchPlaceOrderId', width: 350, hidden: common.fieldVisible('BatchPlaceOrderId'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var batchPlaceOrderId = allRowsInGrid[i].batchPlaceOrderId;
                var taskType = allRowsInGrid[i].taskType;
                var handleState = allRowsInGrid[i].handleState;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (selectHandleRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + batchPlaceOrderId + "','" + taskType + "')\" style='color:#337ab7'>查看</a>";
                }

                if (handleRight == "'True'" && handleState == "待处理") {
                    auditAction += "<a onclick=\"handleModel('" + batchPlaceOrderId + "','" + taskType + "')\" style='color:#337ab7;margin-left:25px'>处理</a>";
                    auditAction += "<a onclick=\"bouncedModel('" + batchPlaceOrderId + "','" + taskType + "')\" style='color:#ed5565;margin-left:25px'>退回</a>";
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