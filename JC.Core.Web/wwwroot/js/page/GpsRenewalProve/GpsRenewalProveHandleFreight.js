var handleRight = $("#HandleRight").val();
var invalidatedRight = $("#InvalidatedRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#CreatorId').select2({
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

function searchData() {
    var json = {
        CreatorId: $("#CreatorId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ProveNumber: $("#ProveNumber").val(),
        FreightHandleState: $("#FreightHandleState").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//处理操作方法
function handleModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否已经更改车牌号为" + carNum + "的货运时间了", {
        title: ['处理操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在处理中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/HandleGpsRenewalProveFreightData',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res) {
                    layer.msg("处理完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("处理失败");
                    return false;
                }
            }
        });
    });
}

//批量处理操作方法
$("#BatchHandle").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "处理" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    parent.layer.confirm("是否已经更改选中" + idsArray.length + "条证明的货运时间", {
                        title: ['处理操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                        area: ['400px', '200px'],
                        btn: ['确认', '取消']
                    }, function (index) {
                        parent.layer.close(index);

                        $('#loading').show();
                        layer.msg("正在处理中...");
                        $.ajax({
                            type: 'POST',
                            url: '/GpsRenewalProve/HandleGpsRenewalProveFreightData',	//这是后端接口的url
                            data: { idArray: idsArray },
                            dataType: 'json',
                            success: function (res) {
                                $('#loading').hide();
                                if (res) {
                                    layer.msg("处理完成");
                                    $("#table_list").trigger("reloadGrid");
                                } else {
                                    layer.msg("处理失败");
                                    return false;
                                }
                            }
                        });
                    });
                } else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要处理的数据");
    }
});

//作废操作方法
function invalidatedModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否作废车牌号为" + carNum + "的证明", {
        title: ['处理操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在处理中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/InvalidatedGpsRenewalProveData',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res) {
                    layer.msg("处理完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("处理失败");
                    return false;
                }
            }
        });
    });
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/GpsRenewalProve/GpsRenewalProveHandleFreightDataList',
        colNames: ['操作', '货运处理状态', '证明编号', '车牌号', '原服务有效期时间', '服务有效期开始时间', '服务有效期结束时间', '是否作废', '车载号', '业主/车主', '所属业务员', '下单业务员'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 120, frozen: false, sortable: false },
            { name: 'freightHandleState', index: 'freightHandleState', width: 120, hidden: common.fieldVisible('FreightHandleState') },
            { name: 'proveNumber', index: 'proveNumber', width: 100, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            {
                name: 'oldServeValidLastDate',
                index: 'oldServeValidLastDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('OldServeValidLastDate')
            },
            {
                name: 'serveValidStartDate',
                index: 'serveValidStartDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidStartDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'isInvalidatedStr', index: 'isInvalidatedStr', width: 80, hidden: common.fieldVisible('IsInvalidatedStr') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') },{ name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 100, hidden: common.fieldVisible('Creator') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var freightHandleState = allRowsInGrid[i].freightHandleState;
                var carNum = allRowsInGrid[i].carNum;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";
                if (invalidatedRight == "'True'") {
                    auditAction += "<a onclick=\"invalidatedModel('" + dataIDs[i] + "','" + carNum  + "')\" style='color:#ed5565'>作废</a>";
                }

                if (handleRight == "'True'" && freightHandleState == "待处理") {
                    auditAction += "<a onclick=\"handleModel('" + dataIDs[i] + "','" + carNum  + "')\" style='color:#337ab7; margin-left:15px'>处理</a>";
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
