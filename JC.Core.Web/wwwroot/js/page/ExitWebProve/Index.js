var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();
var auditRight = $("#AuditRight").val();
var deleteRight = $("#DeleteRight").val();
var invalidatedRight = $("#InvalidatedRight").val();
var printedRight = $("#PrintedRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
}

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
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        ProveNumber: $("#ProveNumber").val(),
        AuditState: $("#AuditState").val(),
        PrintedHandleState: $("#PrintedHandleState").val(),
        IsInvalidatedStr: $("#IsInvalidatedStr").val(),
        CreatorId: $("#CreatorId").val(),
        Remarks: $("#Remarks").val(),
        StartCreateDateTime: $("#StartCreateDateTime").val(),
        EndCreateDateTime: $("#EndCreateDateTime").val(),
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
        title: "查看退网证明详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/ExitWebProve/SelectDetail?id=' + id],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//下载证明操作方法
function downloadMode(id) {
    parent.layer.open({
        title: "下载证明",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/ExitWebProve/DownloadProve?id=' + id],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//打印证明操作方法
function printedModel(id) {
    parent.layer.open({
        title: "打印证明",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/ExitWebProve/PrintedProve?id=' + id],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//编辑操作方法
function editModel(id) {
    parent.layer.open({
        title: "编辑退网证明",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/ExitWebProve/Edit?id=' + id],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$("#btnAdd").click(function () {
    if (addRight == "'True'") {
        parent.layer.open({
            title: "退网证明下单",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/ExitWebProve/Add'],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("没有操作权限");
    }
});

function deleteModel(id) {
    if (id != null) {
        //弹窗提示信息框
        parent.layer.confirm("是否要删除该条数据", {
            title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/ExitWebProve/Delete?id=' + id,	//这是后端接口的url
                data: { id: id },
                success: function (data) {
                    if (data.success) {
                        layer.msg("删除完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg(data.message);
                    }
                    $("#table_list").trigger("reloadGrid");

                },
            });
        }
        );
    } else {
        parent.layer.alert("请选择要删除的数据");
    }
}

function auditModel(id) {
    if (id != null) {
        //弹窗提示信息框
        parent.layer.confirm("是否要审核该条数据", {
            title: ['审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();

            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/ExitWebProve/Audit?id=' + id,	//这是后端接口的url
                data: { id: id },
                success: function (data) {
                    $('#loading').hide();
                    if (data.success) {
                        layer.msg("审核完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg(data.message);
                    }
                    $("#table_list").trigger("reloadGrid");

                },
            });
        }
        );
    } else {
        parent.layer.alert("请选择要审核的数据");
    }
}


function cancelAuditModel(id) {
    if (id != null) {
        parent.layer.confirm("是否要取消审核该条数据", {
            title: ['取消审核操作', 'font-size:11px;background:#62A1DD'],
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/ExitWebProve/CancelAudit?id=' + id,
                data: { id: id },
                success: function (data) {
                    $('#loading').hide();
                    if (data.success) {
                        layer.msg("取消审核完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg(data.message);
                    }
                    $("#table_list").trigger("reloadGrid");
                },
            });
        });
    } else {
        parent.layer.alert("请选择要取消审核的数据");
    }
}

function invalidatedModel(id) {
    if (id != null) {
        layer.prompt({
            formType: 2,
            value: "",
            title: "是否对该证明进行作废",
            area: ['400px', '200px'],
            btn: ['确定', '取消'],
            btnAlign: 'c',
            success: function (layero) {
                // 设置占位符文本颜色
                layero.find(".layui-layer-input").attr("placeholder", "请输入作废原因(必填)");
            }
        }, function (value, index) {
            layer.close(index);
            $('#loading').show();
            layer.msg("正在处理中...");
            $.ajax({
                type: 'POST',
                url: '/ExitWebProve/Invalidated',	//这是后端接口的url
                data: { id: id, invalidatedRemarks: value },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res.success) {
                        layer.msg("作废完成");
                    } else {
                        layer.msg(res.message);
                    }
                    $("#table_list").trigger("reloadGrid");
                }
            });
        });
    } else {
        parent.layer.alert("请选择要作废的数据");
    }
}

function returnModel(id) {
    if (id != null) {
        layer.prompt({
            formType: 2,
            value: "",
            title: "是否对该证明进行退回",
            area: ['400px', '200px'],
            btn: ['确定', '取消'],
            btnAlign: 'c',
            success: function (layero) {
                // 设置占位符文本颜色
                layero.find(".layui-layer-input").attr("placeholder", "请输入退回原因(必填)");
            }
        }, function (value, index) {
            layer.close(index);
            $('#loading').show();
            layer.msg("正在处理中...");
            $.ajax({
                type: 'POST',
                url: '/ExitWebProve/ReturnProve',	//这是后端接口的url
                data: { id: id, auditRemarks: value },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res.success) {
                        layer.msg("退回完成");
                    } else {
                        layer.msg(res.message);
                    }
                    $("#table_list").trigger("reloadGrid");
                }
            });
        });
    } else {
        parent.layer.alert("请选择要作废的数据");
    }
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowList: [10, 15, 50, 100, 200, 500],
        url: '/ExitWebProve/GetListWithPager',
        colNames: ['操作', '是否作废', '审核状态', '打印状态', '电子章', '证明编号', '车牌号', '业主/车主', '入网时间', '退网时间', '下单业务员', '下单时间', '备注'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 260, frozen: false, sortable: false },
            { name: 'isInvalidatedStr', index: 'isInvalidatedStr', width: 80, hidden: common.fieldVisible('IsInvalidatedStr') },
            { name: 'auditState', index: 'auditState', width: 100, hidden: common.fieldVisible('AuditState') },
            { name: 'printedHandleState', index: 'printedHandleState', width: 100, hidden: common.fieldVisible('PrintedHandleState') },
            { name: 'electronicSealUse', index: 'electronicSealUse', width: 100, hidden: common.fieldVisible('ElectronicSealUse') },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'carOwner', index: 'carOwner', width: 250, hidden: common.fieldVisible('CarOwner') },
            {
                name: 'networkAccessDate',
                index: 'networkAccessDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NetworkAccessDate')
            },
            {
                name: 'lastOnlineDate',
                index: 'lastOnlineDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastOnlineDate')
            },
            { name: 'creator', index: 'creator', width: 100, hidden: common.fieldVisible('Creator') },
            { name: 'createDateTime', index: 'createDateTime', width: 150, hidden: common.fieldVisible('CreateDateTime') },
            { name: 'remarks', index: 'remarks', width: 250, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var isInvalidated = allRowsInGrid[i].isInvalidatedStr;
                var auditState = allRowsInGrid[i].auditState;

                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                let btns = [];
                let id = dataIDs[i];

                btns.push("<a onclick=\"selectModel('" + dataIDs[i] + "')\" style='color:#337ab7'>查看</a>");

                if (editRight == "'True'" && auditState != "已审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"editModel('" + dataIDs[i] + "')\" style='color:#337ab7;margin-left:15px'>编辑</a>");
                }
                if (deleteRight == "'True'" && auditState != "已审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"deleteModel('" + dataIDs[i] + "')\" style='color:#ed5565;margin-left:15px'>删除</a>");
                }
                if (invalidatedRight == "'True'" && auditState == "已审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"invalidatedModel('" + dataIDs[i] + "')\" style='color:#ed5565;margin-left:15px'>作废</a>");
                }
                if (printedRight == "'True'" && auditState == "已审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"printedModel('" + dataIDs[i] + "')\" style='color:#337ab7;margin-left:15px'>打印</a>");
                }
                if (auditState == "已审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"downloadMode('" + dataIDs[i] + "')\" style='color:#337ab7;margin-left:15px'>下载</a>");
                }
                if (auditRight == "'True'" && auditState == "待审核" && isInvalidated == "否") {
                    btns.push("<a onclick=\"auditModel('" + dataIDs[i] + "')\" style='color:#ed5565;margin-left:15px'>审核</a>");
                    btns.push("<a onclick=\"returnModel('" + dataIDs[i] + "')\" style='color:#ed5565;margin-left:15px'>退回</a>");
                }
                if (auditRight == "'True'" && auditState == "已审核") {
                    btns.push("<a onclick=\"cancelAuditModel('" + dataIDs[i] + "')\" style='color:#ed5565;margin-left:15px'>取消审核</a>");
                }

                let auditAction = `<div style="text-align:center;">${btns.join("")}</div>`;

                jQuery("#table_list").jqGrid('setRowData', id, { auditAction: auditAction });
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
