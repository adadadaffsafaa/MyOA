var selectRight = $("#SelectRight").val();
var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();
var entryRight = $("#EntryRight").val();
var addFinanceSpendingRemarksRight = $("#AddFinanceSpendingRemarksRight").val();

if (entryRight == "'True'" ) {
    $("#btnRecorded").show();
}

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#BelongsPersonId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#EntryPersonId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#StartPurchaseDate').datetimepicker({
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

$('#EndPurchaseDate').datetimepicker({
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

$('#StartExpireDate').datetimepicker({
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

$('#EndExpireDate').datetimepicker({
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
    $("#IsOnAbnormalEntryCount").val("false");
    $("#WillExpire").val("false");
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        CustomerUnit: $("#CustomerUnit").val(),
        EntryType: $("#EntryType").val(),
        StartPurchaseDate: $("#StartPurchaseDate").val(),
        EndPurchaseDate: $("#EndPurchaseDate").val(),
        BelongsPersonId: $("#BelongsPersonId").val(),
        EntryPersonId: $("#EntryPersonId").val(),
        StartExpireDate: $("#StartExpireDate").val(),
        EndExpireDate: $("#EndExpireDate").val(),
        RecordedState: $("#RecordedState").val(),
        WillExpire: $("#WillExpire").val(),
        IsOnAbnormalEntryCount: $("#IsOnAbnormalEntryCount").val(),
    };
}

$("#btnWillExpire").click(function () {
    $("#WillExpire").val("true");
    $("#IsOnAbnormalEntryCount").val("false");
    var json = filterJson();
    XPage.Search(json);
});

$("#btnAbnormalEntry").click(function () {
    $("#IsOnAbnormalEntryCount").val("true");
    $("#WillExpire").val("false");
    var json = filterJson();
    XPage.Search(json);
});

$("#btnRecorded").click(function (e) {
    parent.layer.open({
        title: "保险入账",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/InSurance/OneStopInSuranceEntry'],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "保险入账详情",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InSurance/SelectOneStopInSuranceEntryDetail?Id=' + id],
            area: ['90%', '85%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "保险重新入账",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/InSurance/OneStopInSuranceEntryEdit?Id=' + id],
            area: ['90%', '85%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function deleteModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除车牌号/姓名为" + carNum + "的数据", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/InSurance/InSuranceDelete',	//这是后端接口的url
            data: { id: id },
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                } else {
                    layer.msg("删除失败");
                }
                $("#table_list").trigger("reloadGrid");
            },
        });
    })
}

//添加支出备注操作
function addFinanceSpendingRemarksModel(id) {
    parent.layer.open({
        title: "添加支出备注",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/InSurance/AddFinanceSpendingRemarks?id=' + id],
        area: ['80%', '50%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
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
                url: '/InSurance/ExportExcel',
                data: json,
                success: function (result) {
                    $('#loading').hide();
                    if (result.success) {
                        // 新文件名
                        const newFileName = '保险服务';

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

function followStates() {

    $.ajax({
        url: "/InSurance/GetWillExpireSum",    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#willExpireSum").text(req);
        },
    });
}
$(document).ready(function () {

    followStates();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/InSurance/GetListWithPager',
        colNames: ['操作', '入账状态', "总金额", "总支出金额", "总利润", "客户名称", '车牌号/姓名', '保单金额', '入账金额', '支出金额', '利润', '入账车辆数', '所属人', '入账方式', '下单人', '实际收款人', '购买时间', '到期时间', '备注', '财务支出备注', '入账审核状态备注', "入账异常车辆数（退回）"],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 300, frozen: false, sortable: false },
            { name: 'recordedState', index: 'recordedState', width: 140, hidden: common.fieldVisible('RecordedState') },
            { name: 'totalMoney', index: 'totalMoney', width: 180, hidden: common.fieldVisible('TotalMoney'), hidden: true },
            { name: 'totalSpendingMoney', index: 'totalSpendingMoney', width: 180, hidden: common.fieldVisible('TotalSpendingMoney'), hidden: true },
            { name: 'totalProfit', index: 'totalProfit', width: 180, hidden: common.fieldVisible('TotalProfit'), hidden: true },
            { name: 'customerUnit', index: 'customerUnit', width: 120, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'money', index: 'money', width: 100, hidden: common.fieldVisible('Money') },
            { name: 'entryMoney', index: 'entryMoney', width: 100, hidden: common.fieldVisible('EntryMoney') },
            { name: 'spendingMoney', index: 'spendingMoney', width: 100, hidden: common.fieldVisible('SpendingMoney') },
            { name: 'profit', index: 'profit', width: 100, hidden: common.fieldVisible('Profit') },
            { name: 'entryCarSum', index: 'entryCarSum', width: 100, hidden: common.fieldVisible('EntryCarSum') },
            { name: 'belongsPerson', index: 'belongsPerson', width: 100, hidden: common.fieldVisible('BelongsPerson') },
            { name: 'entryType', index: 'entryType', width: 120, hidden: common.fieldVisible('EntryType') },
            { name: 'entryPerson', index: 'entryPerson', width: 120, hidden: common.fieldVisible('EntryPerson') },
            { name: 'realityCollectionPeople', index: 'realityCollectionPeople', width: 100, hidden: common.fieldVisible('RealityCollectionPeople') },
            {
                name: 'purchaseDate',
                index: 'purchaseDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('PurchaseDate')
            },
            {
                name: 'expireDate',
                index: 'expireDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ExpireDate')
            },
            { name: 'remarks', index: 'remarks', width: 350, hidden: common.fieldVisible('Remarks') },
            { name: 'financeSpendingRemarks', index: 'financeSpendingRemarks', width: 350, hidden: common.fieldVisible('FinanceSpendingRemarks') },
            { name: 'entryAuditStateRemarks', index: 'entryAuditStateRemarks', width: 350, hidden: common.fieldVisible('EentryAuditStateRemarks') },
            { name: 'abnormalEntryCount', index: 'abnormalEntryCount', width: 350, hidden: common.fieldVisible('TotalCar'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            var totalMoney = 0;
            var totalSpendingMoney = 0;
            var totalProfit = 0;
            var abnormalEntryCount = 0;
            if (dataIDs.length > 0) {
                totalMoney = allRowsInGrid[0].totalMoney;
                totalSpendingMoney = allRowsInGrid[0].totalSpendingMoney;
                totalProfit = allRowsInGrid[0].totalProfit;
                abnormalEntryCount = allRowsInGrid[0].abnormalEntryCount;
            }
            $("#TotalMoney").text(totalMoney);
            $("#TotalSpendingMoney").text(totalSpendingMoney);
            $("#TotalProfit").text(totalProfit);
            $("#AbnormalEntryCount").text(abnormalEntryCount);

            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var carNum = allRowsInGrid[i].carNum;
                var recordedState = allRowsInGrid[i].recordedState;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (selectRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + id + "')\" style='color:#337ab7'>查看</a>";
                }
                if (addFinanceSpendingRemarksRight == "'True'") {
                    auditAction += "<a onclick=\"addFinanceSpendingRemarksModel('" + id + "')\" style='color:#337ab7;margin-left:20px'>添加支出备注</a>";
                }
                if (editRight == "'True'" && recordedState != "已审核") {
                    auditAction += "<a onclick=\"editModel('" + id + "')\" style='color:#337ab7;margin-left:20px'>重新入账</a>";
                }
                if (deleteRight == "'True'" && recordedState != "已审核") {
                    auditAction += "<a onclick=\"deleteModel('" + id + "','" + carNum + "')\" style='color:#ed5565;margin-left:20px'>删除</a>";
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