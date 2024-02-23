var entryRight = $("#EntryRight").val();
var writeOffRight = $("#WriteOffRight").val();
var exportRight = $("#ExportRight").val();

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
        PrintedHandleState: $("#PrintedHandleState").val(),
        GeneratedState: $("#GeneratedState").val(),
        PaymentState: $("#PaymentState").val(),
        IsInvalidatedStr: $("#IsInvalidatedStr").val(),
        Remarks: $("#Remarks").val(),
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//查看详情操作方法
function selectModel(id) {
    parent.layer.open({
        title: "查看GPS入网证明详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/GpsRenewalProve/SelectDetail?id=' + id],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//批量入账
$("#batchEntry").click(function () {
    if (entryRight != "'True'") {
        parent.layer.alert("没有操作权限");
    }
    else {
        var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
        var idsArray = batchEditDatas.Data;
        if (batchEditDatas.Len > 0 && idsArray.length > 0) {
            $.ajax({
                type: 'POST',
                url: '/GpsRenewalProve/IsVerifyEntryData',	//这是后端接口的url
                data: { ids: idsArray},
                dataType: 'json',
                success: function (res) {
                    if (res.success) {
                        parent.layer.open({
                            title: "服务费入账",
                            offset: 'auto',
                            skin: 'demo-class',
                            type: 2,
                            content: ['/GpsRenewalProve/Entry?idsArrayStr=' + idsArray],
                            area: ['75%', '85%'],
                            closeBtn: 1,
                            end: function () {
                                $("#table_list").trigger("reloadGrid");
                            },
                        });
                    } else {
                        layer.msg(res.message);
                    }
                }
            });
        } else {
            parent.layer.alert("请选择要入账的数据");
        }
    }
});

//核销回款操作
$("#writeOff").click(function () {
    if (writeOffRight != "'True'") {
        parent.layer.alert("没有操作权限");
    }
    else {
        var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
        var idsArray = batchEditDatas.Data;
        if (batchEditDatas.Len > 0 && idsArray.length > 0) {
            $.ajax({
                type: 'POST',
                url: '/GpsRenewalProve/IsVerifyWriteOffData',	//这是后端接口的url
                data: { ids: idsArray },
                dataType: 'json',
                success: function (res) {
                    if (res.success) {
                        layer.prompt({
                            formType: 2,
                            value: "",
                            title: "是否对车牌号为" + res.data + "的车辆进行核销回款",
                            area: ['400px', '200px'],
                            btn: ['确定', '取消'],
                            btnAlign: 'c',
                            success: function (layero) {
                                // 设置占位符文本颜色
                                layero.find(".layui-layer-input").attr("placeholder", "请输入备注(必填)");
                            }
                        }, function (value, index) {
                            layer.close(index);
                            $('#loading').show();
                            layer.msg("正在处理中...");
                            $.ajax({
                                type: 'POST',
                                url: '/GpsRenewalProve/WriteOffGpsRenewalProveData',	//这是后端接口的url
                                data: { ids: idsArray, invalidatedRemarks: value },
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
            parent.layer.alert("请选择要核销的数据");
        }
    }
});

//导出操作方法
$("#export").click(function (e) {
    if (exportRight == "'True'") {
        $('#loading').show();
        layer.msg("正在导出...")
        creatorId = $("#CreatorId").val();
        belongingBusinessId = $("#BelongingBusinessId").val();
        carOwner = $("#CarOwner").val();
        carNum = $("#CarNum").val();
        terminalID = $("#TerminalID").val();
        proveNumber = $("#ProveNumber").val();
        freightHandleState = $("#FreightHandleState").val();
        printedHandleState = $("#PrintedHandleState").val();
        generatedState = $("#GeneratedState").val();
        paymentState = $("#PaymentState").val();
        isInvalidatedStr = $("#IsInvalidatedStr").val();
        batchQueryId = $("#BatchQueryId").val();
        field = $("#Field").val();
        separator = $("#Separator").val();
        content = $("#Content").val();
        remarks = $("#Remarks").val();

        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/GpsRenewalProve/Export',	//这是后端接口的url
            data: {
                creatorId: creatorId, belongingBusinessId: belongingBusinessId,
                carOwner: carOwner, carNum: carNum,
                terminalID: terminalID, proveNumber: proveNumber,
                freightHandleState: freightHandleState, printedHandleState: printedHandleState,
                generatedState: generatedState,
                paymentState: paymentState,
                isInvalidatedStr: isInvalidatedStr,
                batchQueryId: batchQueryId,
                field: field,
                separator: separator,
                content: content,
                remarks: remarks,
            },
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '续费证明';

                    // 发起fetch请求获取文件
                    fetch(result.url)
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

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/GpsRenewalProve/GpsRenewalProveSelectDataList',
        colNames: ['操作', '是否作废', '入账状态', '回款状态', '证明编号', '车牌号', '车载号', '金额', '业主/车主', '服务有效期开始时间', '服务有效期结束时间', '所属业务员', '下单业务员', '下单时间', '打印处理状态', '货运处理状态', '电子档生成状态', '备注'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 80, frozen: false, sortable: false },
            { name: 'isInvalidatedStr', index: 'isInvalidatedStr', width: 80, hidden: common.fieldVisible('IsInvalidatedStr') },
            { name: 'entryState', index: 'entryState', width: 100, hidden: common.fieldVisible('EntryState') },
            { name: 'paymentState', index: 'paymentState', width: 100, hidden: common.fieldVisible('PaymentState') },
            { name: 'proveNumber', index: 'proveNumber', width: 100, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'money', index: 'money', width: 80, hidden: common.fieldVisible('Money') },
            { name: 'carOwner', index: 'carOwner', width: 250, hidden: common.fieldVisible('CarOwner') },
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
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 100, hidden: common.fieldVisible('Creator') },
            { name: 'createDateTime', index: 'createDateTime', width: 150, hidden: common.fieldVisible('CreateDateTime') },
            { name: 'printedHandleState', index: 'printedHandleState', width: 120, hidden: common.fieldVisible('PrintedHandleState') },
            { name: 'freightHandleState', index: 'freightHandleState', width: 120, hidden: common.fieldVisible('FreightHandleState') },
            { name: 'generatedState', index: 'generatedState', width: 120, hidden: common.fieldVisible('GeneratedState') },
            { name: 'remarks', index: 'remarks', width: 250, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"selectModel('" + dataIDs[i] + "')\" style='color:#337ab7'>查看</a>";

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }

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
