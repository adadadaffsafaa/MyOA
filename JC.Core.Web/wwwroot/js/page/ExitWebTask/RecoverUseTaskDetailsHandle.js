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
        HandleState: $("#HandleState").val(),
    };
}

$("#onBatchHandle").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {

        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/ExitWebTask/IsHandleExitWebTask',	//这是后端接口的url
            data: { ids: idsArray },
            success: function (data) {
                if (data) {
                    parent.layer.confirm("是否将选中的车辆进行恢复使用操作", {
                        title: ['车辆恢复使用操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                        area: ['400px', '200px'],
                        btn: ['确认', '取消']
                    }, function (index) {
                        parent.layer.close(index);
                        $.ajax({
                            type: 'POST',
                            traditional: true,
                            url: '/ExitWebTask/BatchHandleRecoverUseTaskOperate',	//这是后端接口的url
                            data: { ids: idsArray },
                            success: function (data) {
                                if (data) {
                                    $.ajax({
                                        type: 'POST',
                                        traditional: true,
                                        url: '/ExitWebTask/BatchCustomerTransferIntention',	//这是后端接口的url
                                        data: { ids: idsArray, taskType: "恢复使用" },
                                        success: function (data) {
                                            parent.layer.alert("处理完成");
                                            $("#table_list").trigger("reloadGrid");
                                        },
                                    });
                                } else {
                                    parent.layer.alert("处理失败");
                                }
                            },
                        });
                    }
                    );
                } else {
                    parent.layer.alert("存在已处理的车辆，请不要重复处理");
                }
            },
        });
    } else {
        parent.layer.alert("请选择要处理的数据");
    }
});

function handleModel(id, carNum) {
    parent.layer.confirm("是否将" + carNum + "进行恢复使用操作", {
        title: ['车辆恢复使用操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'Get',
            traditional: true,
            url: '/ExitWebTask/HandleRecoverUseTaskOperate?id=' + id,	//这是后端接口的url
            success: function (data) {
                if (data) {
                    $.ajax({
                        type: 'Get',
                        traditional: true,
                        url: '/ExitWebTask/CustomerTransferIntention?id=' + id + "&taskType=" + "恢复使用",	//这是后端接口的url
                        success: function (data) {
                            parent.layer.alert("处理完成");
                            $("#table_list").trigger("reloadGrid");
                        },
                    });
                } else {
                    parent.layer.alert("处理失败");
                }
            },
        });
    }
    );
}

$(document).ready(function () {
    var batchPlaceOrderId = $("#BatchPlaceOrderId").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        rowList: [10, 15, 20, 25, 30, 40, 50, 100],
        url: '/ExitWebTask/ExitWebTaskDetailsHandleData?batchPlaceOrderId=' + batchPlaceOrderId,
        colNames: ['操作', '处理状态', '任务类型', '变更前客户名称', '变更后客户名称', '客户类型', "变更前车牌号", "变更后车牌号", '车载号', '变更前所属业务员', '变更后所属业务员', '变更前车类型', '变更后车类型', '车主', '车主联系方式', '使用状态'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 100, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 140, hidden: common.fieldVisible('HandleState') },
            { name: 'taskType', index: 'taskType', width: 120, hidden: common.fieldVisible('TaskType') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 250, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'changeCostomerUnit', index: 'changeCostomerUnit', width: 250, hidden: common.fieldVisible('ChangeCostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 180, hidden: common.fieldVisible('CostomerType') },
            { name: 'carNum', index: 'carNum', width: 150, hidden: common.fieldVisible('CarNum') },
            { name: 'changeCarNum', index: 'changeCarNum', width: 150, hidden: common.fieldVisible('ChangeCarNum') },
            { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 180, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'changeBelongingBusiness', index: 'changeBelongingBusiness', width: 180, hidden: common.fieldVisible('ChangeBelongingBusiness') },
            { name: 'carType', index: 'carType', width: 180, hidden: common.fieldVisible('CarType') },
            { name: 'changeCarType', index: 'changeCarType', width: 180, hidden: common.fieldVisible('ChangeCarType') },
            { name: 'owners', index: 'owners', width: 180, hidden: common.fieldVisible('Owners') },
            { name: 'ownersContact', index: 'ownersContact', width: 180, hidden: common.fieldVisible('OwnersContact') },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var handleState = allRowsInGrid[i].handleState;
                var carNum = allRowsInGrid[i].carNum;
                var ids = dataIDs[i];
                var id = ids.split("|");

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (handleState == "待处理") {
                    auditAction += "<a onclick=\"handleModel('" + id + "','" + carNum + "')\" style='color:#337ab7'>处理</a>";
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