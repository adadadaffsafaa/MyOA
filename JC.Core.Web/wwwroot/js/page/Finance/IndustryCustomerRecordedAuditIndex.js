var auditRight = $("#AuditRight").val();
var cancelAuditRight = $("#CancelAuditRight").val();
var bouncedRight = $("#BouncedRight").val();
var exportRight = $("#ExportRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

//入账时间上月时间
$("#onEndEntryMonth").click(function () {
    var onEndEntryDate = new Date();
    onEndEntryFullYear = onEndEntryDate.getFullYear(),
    onEndEntryMont = onEndEntryDate.getMonth();
    var onEndEntryFirstDay = new Date(onEndEntryFullYear, onEndEntryMont - 1, 1).format('yyyy-MM-dd');
    var onEndEntryLastDay = new Date(onEndEntryFullYear, onEndEntryMont, 0).format('yyyy-MM-dd');
    $("#StartEntryTime").val(onEndEntryFirstDay);
    $("#EndEntryTime").val(onEndEntryLastDay);

});
//入账时间本月时间
$("#rootEndEntryMonth").click(function () {
    var rootEndEntryDate = new Date();
    rootEndEntryFullYear = rootEndEntryDate.getFullYear(),
    rootEndEntryMont = rootEndEntryDate.getMonth();
    var rootEndEntryFirstDay = new Date(rootEndEntryFullYear, rootEndEntryMont, 1).format('yyyy-MM-dd');
    var rootEndEntryLastDay = new Date(rootEndEntryFullYear, rootEndEntryMont + 1, 0).format('yyyy-MM-dd');
    $("#StartEntryTime").val(rootEndEntryFirstDay);
    $("#EndEntryTime").val(rootEndEntryLastDay);
});
$('#CostomerUnit').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_Customer',
        dataType: 'json'
    }
});

$("#CostomerUnit").on("change", function (e) {
    var customerUnit = $(this).val();
    if (customerUnit != "" && customerUnit != null) {
        $("#CostomerUnitName").val($("#CostomerUnit").select2("data")[0].text);
    } else {
        $("#CostomerUnitName").val("");
    }
});

$('#CostomerType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypesCustomer?a=客户类型',
        dataType: 'json'
    }
});

$("#CostomerType").on("change", function (e) {
    var costomerType = $(this).val();
    if (costomerType != "" && costomerType != null) {
        $("#CostomerTypeName").val($("#CostomerType").select2("data")[0].text);
    } else {
        $("#CostomerTypeName").val("");
    }
});


$('#EntryType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=入账方式',
        dataType: 'json'
    }
});

$("#EntryType").on("change", function (e) {
    var entryType = $(this).val();
    if (entryType != "" && entryType != null) {
        $("#EntryTypeName").val($("#EntryType").select2("data")[0].text);
    }
    else {
        $("#EntryTypeName").val("");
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

$('#RealityCollectionPeopleId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#StartEntryTime').datetimepicker({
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

$('#EndEntryTime').datetimepicker({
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
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CostomerUnit: $("#CostomerUnitName").val(),
        PersonalCostomerUnit: $("#PersonalCostomerUnitName").val(),
        CostomerType: $("#CostomerTypeName").val(),
        FeeType: $("#FeeType").val(),
        DetailAuditState: $("#DetailAuditState").val(),
        EntryType: $("#EntryTypeName").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        RealityCollectionPeopleId: $("#RealityCollectionPeopleId").val(),
        StartEntryTime: $("#StartEntryTime").val(),
        EndEntryTime: $("#EndEntryTime").val(),
        IsNotInvoice: $("#IsNotInvoice").val(),
        CarNum: $("#CarNum").val()
    };
}

//批量审核
function batchAuditCheck() {
    var batchAuditCheck = $("#BatchCancelCheckRight").val();
    if (batchAuditCheck == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchCancelCheckDatas = JucheapGrid.GetDataTableDeleteData();
    var ids = batchCancelCheckDatas.Data;

    if (batchCancelCheckDatas.Len > 0 && ids.length > 0) {

        parent.layer.confirm("是否审核这" + ids.length + "条数据", {
            title: ['审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            layer.msg("数据正在审核中...");
           

            var gpsDataList = [];
            var oneStopDataList = [];

            for (var i = 0; i < ids.length; i++) {
                var id = ids[i].split("|");
                var rowData = $("#table_list").jqGrid('getRowData', id);
                var feeType = rowData["feeType"];
                var industryCustomerAccountId = rowData["industryCustomerAccountId"];
                var entryAuditState = rowData["entryAuditState"];

                if (entryAuditState != "已入账,未审核") {
                    $('#loading').hide();
                    parent.layer.alert("选中的数据中存在已审核或者退回的数据，请不要重复审核");
                    return false;
                }

                if (feeType == "服务费" || feeType == "安装费") {
                    let gpsData = Object.create(null);
                    gpsData.IndustryCustomerAccountId = industryCustomerAccountId;
                    gpsData.FeeType = feeType;

                    gpsDataList.push(gpsData); //存储要审核的Gps数据
                } else {
                    let oneStopData = Object.create(null);
                    oneStopData.Id = ids[i];
                    oneStopData.FeeType = feeType;

                    oneStopDataList.push(oneStopData);//存储要审核的一站式数据
                }
            }

            if (gpsDataList.length > 0 || oneStopDataList.length >0) {
                $.ajax({
                    type: 'POST',
                    url: '/IndustryCustomerRecordedAudit/BatchAudit',	//这是后端接口的url
                    data: { gpsDataListStr: JSON.stringify(gpsDataList), oneStopDataListStr: JSON.stringify(oneStopDataList)},
                    dataType: 'json',
                    success: function (res) {
                        $('#loading').hide();
                        if (res) {
                            layer.msg("审核完成");
                        } else {
                            layer.msg("审核失败");
                        }
                        $("#table_list").trigger("reloadGrid");
                    }
                });
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

//退回操作
function bouncedModel(id, feeType, industryCustomerAccountId) {
    parent.layer.open({
        title: "退回",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomerRecordedAudit/Bounced?id=' + id + "&feeType=" + feeType + "&industryCustomerAccountId=" + industryCustomerAccountId],
        area: ['35%', '50%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

//审核操作
function auditModel(industryCustomerAccountId, costomerUnit) {
    if (auditRight == "'True'") {
        //弹窗提示信息框
        parent.layer.confirm("是否审核客户名称为" + costomerUnit + "的数据", {
            title: ['审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            layer.msg("正在审核中...");
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/IndustryCustomerRecordedAudit/Audit',	//这是后端接口的url
                data: { industryCustomerAccountId: industryCustomerAccountId },
                success: function (data) {
                    $('#loading').hide();
                    if (data) {
                        layer.msg("审核完成");
                    } else {
                        layer.msg("审核失败，可能业务员已取消入账");
                    }
                    $("#table_list").trigger("reloadGrid");
                },
            });
        }
        );
    } else {
        parent.layer.alert("没有操作权限")
    }
}

//审核操作
function oneStopAuditModel(id, feeType) {
    var auditId = id;
    if (auditRight == "'True'") {
        //弹窗提示信息框
        parent.layer.confirm("是否审核该" + feeType + "的数据", {
            title: ['审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            layer.msg("正在审核中...");
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/OneStop/Audit',	//这是后端接口的url
                data: { id: auditId, feeType: feeType},
                success: function (data) {
                    $('#loading').hide();
                    if (data) {
                        layer.msg("审核完成");
                    } else {
                        layer.msg("审核失败，可能业务员已取消入账");
                    }
                    $("#table_list").trigger("reloadGrid");
                },
            });
        }
        );
    } else {
        parent.layer.alert("没有操作权限")
    }
}

//回款查询
function selectModel(id) {
    var model = jQuery("#table_list").jqGrid('getRowData', id);
    var feeType = model.feeType;
    var costomerUnit = model.costomerUnit;
    var carCount = model.carCount;
    var industryCustomerAccountId = model.industryCustomerAccountId;
        if (feeType != "服务费") {
            if (id != null) {
                parent.layer.open({
                    title: "回款查询",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/IndustryCustomerRecordedAudit/InstallPaymentPage?Id=' + industryCustomerAccountId + '&carSum=' + carCount + '&costomerUnit=' + costomerUnit],
                    area: ['99%', '95%'],
                    closeBtn: 1,
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            } else {
                parent.layer.alert("请选择要查看的数据");
            }
        } else {
            if (id != null) {
                parent.layer.open({
                    title: "回款查询",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/IndustryCustomerRecordedAudit/ServiceFeeRecordsPage?Id=' + industryCustomerAccountId + '&carSum=' + carCount + '&costomerUnit=' + costomerUnit],
                    area: ['99%', '95%'],
                    closeBtn: 1,
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            } else {
                parent.layer.alert("请选择要查看的数据");
            }
        }
}

//取消审核操作
function cancelAuditModel(industryCustomerAccountId,costomerUnit) {
    if (cancelAuditRight == "'True'") {
        parent.layer.confirm("是否取消审核客户名称为" + costomerUnit + "的数据", {
            title: ['取消审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/IndustryCustomerRecordedAudit/CancelAudit',	//这是后端接口的url
                data: { industryCustomerAccountId: industryCustomerAccountId },
                success: function (data) {
                    $('#loading').hide();
                    if (data) {
                        layer.msg("取消审核完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg("该客户下车辆存在已审核,无法取消审核");
                    }
                },
            });
        }
        )
    } else {
        parent.layer.alert("没有操作权限")
    }
}

//取消审核操作
function oneCancelStopAuditModel(id, feeType) {
    var cancelAuditId = id;
    if (cancelAuditRight == "'True'") {
        parent.layer.confirm("是否取消该" + feeType + "的数据", {
            title: ['取消审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/OneStop/CancelAudit',	//这是后端接口的url
                data: { Id: cancelAuditId, feeType: feeType },
                success: function (data) {
                    $('#loading').hide();
                    if (data) {
                        layer.msg("取消审核完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg("该客户下车辆存在已审核,无法取消审核");
                    }
                },
            });
        }
        )
    } else {
        parent.layer.alert("没有操作权限")
    }
}

//导出
function Exprot() {
    var exportRight = $("#ExportRight").val();
    var json = filterJson();

    if (exportRight == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                url: '/IndustryCustomerRecordedAudit/ExportExcel',
                data: json,
                success: function (result) {
                    $('#loading').hide();
                    if (result.success) {
                        // 新文件名
                        const newFileName = '行业入账审核';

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

function showCustomerArchives(value) {
    parent.layer.open({
        title: "查看客户档案资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/SelectCustomerArchivesDetailPage?customerUnit=' + value],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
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
        url: '/IndustryCustomerRecordedAudit/GetListWithPager',
        colNames: ['金额审核', '明细审核', '客户全称', '客户全称', '车牌号', '回款类型', '入账方式', '入账时间', '入账车辆总数', '入账总金额（元）', '优惠总金额(元)', '优惠总月数', '所属业务员', '实际收款人', '业务员入账备注', '下次缴费时间', '是否开票', '客户类型', '审核状态备注', '行业入账ID', '入账审核状态', '入账总金额'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 120, frozen: false, sortable: false },
            { name: 'detailAuditState', index: 'detailAuditState', width: 100, hidden: common.fieldVisible('DetailAuditState') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 250, hidden: true },
            {
                name: 'customerUnit',
                index: 'customerUnit',
                width: 250,
                hidden: common.fieldVisible('CustomerUnit'),
                formatter: function (cellvalue, options, rowObject) {
                    if (rowObject.customerUnit) {
                        if (rowObject.carNumString) {
                            return '<span>' + rowObject.customerUnit + '</span>';
                        } else {
                            return '<a href="javascript:void(0)" onclick="showCustomerArchives(\'' + rowObject.customerUnit + '\')" style="color: #1E9FFF;text-decoration:underline;">' + cellvalue + '</a>';
                        }
                    } else {
                        return '<span></span>';
                    }
                }
            },
            { name: 'carNumString', index: 'carNumString', width: 250, hidden: common.fieldVisible('CarNumString') },
            { name: 'feeType', index: 'feeType', width: 80, hidden: common.fieldVisible('FeeType') },
            { name: 'entryType', index: 'entryType', width: 80, hidden: common.fieldVisible('EntryType') },
            {
                name: 'entryTime',
                index: 'entryTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EntryTime')
            },
            { name: 'carCount', index: 'carCount', width: 100, hidden: common.fieldVisible('CarCount') },
            { name: 'entryMoney', index: 'entryMoney', width: 120, hidden: common.fieldVisible('EntryMoney') },
            { name: 'preferentialAmount', index: 'preferentialAmount', width: 120, hidden: common.fieldVisible('PreferentialAmount') },
            { name: 'preferentialMonths', index: 'preferentialMonths', width: 100, hidden: common.fieldVisible('PreferentialMonths') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'realityCollectionPeople', index: 'realityCollectionPeople', width: 100, hidden: common.fieldVisible('RealityCollectionPeople') },
            { name: 'entryRemarks', index: 'entryRemarks', width: 300, hidden: common.fieldVisible('EntryRemarks') },
            {
                name: 'serviceEndTime',
                index: 'serviceEndTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServiceEndTime')
            },
            { name: 'isNotInvoiceStr', index: 'isNotInvoiceStr', width: 80, hidden: common.fieldVisible('IsNotInvoiceStr') },
            { name: 'costomerType', index: 'costomerType', width: 100, hidden: common.fieldVisible('CostomerType') },
            { name: 'entryAuditStateRemarks', index: 'entryAuditStateRemarks', width: 300, hidden: common.fieldVisible('EntryAuditStateRemarks') },
            { name: 'industryCustomerAccountId', index: 'industryCustomerAccountId', width: 180, hidden: true },
            { name: 'entryAuditState', index: 'entryAuditState', width: 180, hidden: true },
            { name: 'entryMoneySum', index: 'entryMoneySum', width: 350, hidden: common.fieldVisible('EntryMoneySum'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');

            var entryMoneySum = 0;
            if (dataIDs.length > 0) {
                entryMoneySum = allRowsInGrid[0].entryMoneySum;
            }
            $("#EntryMoneySum").text(entryMoneySum);

            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var detailAuditState = allRowsInGrid[i].detailAuditState;
                var costomerUnit = allRowsInGrid[i].costomerUnit;
                var feeType = allRowsInGrid[i].feeType;
                var entryAuditState = allRowsInGrid[i].entryAuditState;
                var industryCustomerAccountId = allRowsInGrid[i].industryCustomerAccountId;
                var auditAction = "";
                var auditStates = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";
                auditStates += "<div style='text-align: center;'>";

                if (detailAuditState == "已审核") {
                    auditAction += "<a onclick=\"cancelAuditModel('" + industryCustomerAccountId + "','" + costomerUnit + "')\" style='color:#ed5565;margin-left:15px'>取消审核</a>";
                    auditStates += "<a onclick=\"selectModel('" + id + "','" + costomerUnit + "')\" style='color:#337ab7;margin-left:15px'>已审核</a>";
                } else if (detailAuditState == "部分未审核") {
                    auditAction += "<a onclick=\"cancelAuditModel('" + industryCustomerAccountId + "','" + costomerUnit + "')\" style='color:#ed5565;margin-left:15px'>取消审核</a>";
                    auditStates += "<a onclick=\"selectModel('" + id + "','" + costomerUnit + "')\" style='color:#337ab7;margin-left:15px'>部分未审核</a>";
                } else if (detailAuditState == "未审核") {
                    auditAction += "<a onclick=\"cancelAuditModel('" + industryCustomerAccountId + "','" + costomerUnit + "')\" style='color:#ed5565;margin-left:15px'>取消审核</a>";
                    auditStates += "<a onclick=\"selectModel('" + id + "','" + costomerUnit + "')\" style='color:#337ab7;margin-left:15px'>未审核</a>";
                } else if (detailAuditState == "金额未审核" && entryAuditState  != "退回") {
                    auditAction += "<a onclick=\"auditModel('" + industryCustomerAccountId + "','" + costomerUnit + "')\" style='color:#337ab7; margin-left:7px'>审核</a>";
                    auditAction += "<a onclick=\"bouncedModel('" + id + "','" + feeType + "','" + industryCustomerAccountId + "')\" style='color:#ed5565;margin-left:15px'>退回</a>";
                    auditStates += "<div style='margin-left:15px'>金额未审核</div>";
                } else if (entryAuditState == "退回") {
                    auditAction += "<span)\" style='color:#337ab7; margin-left:7px'>已退回</span>"
                }else if (detailAuditState == "" && entryAuditState == "已入账,未审核") { //一站式的数据
                    auditAction += "<a onclick=\"oneStopAuditModel('" + id + "','" + feeType + "')\" style='color:#337ab7; margin-left:7px'>审核</a>";
                    auditAction += "<a onclick=\"bouncedModel('" + id + "','" + feeType + "','" + industryCustomerAccountId + "')\" style='color:#ed5565;margin-left:15px'>退回</a>";
                } else if (detailAuditState == "" && entryAuditState == "已审核") { //一站式的数据
                    auditAction += "<a onclick=\"oneCancelStopAuditModel('" + id + "','" + feeType + "')\" style='color:#337ab7; margin-left:7px'>取消审核</a>";
                }
                
                auditAction += "</div>";
                auditStates += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { detailAuditState: auditStates });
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