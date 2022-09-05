$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#StartNextTimePayDate').datetimepicker({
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

$("#btnBack").bind("click", function () {
    parent.layer.closeAll();
});

function createPayExcel() {
        $('#loading').show();
        layer.msg("正在导出.....");
        $.ajax({
            url: '/IndustryCustomer/ExportPay',
            success: function (data) {
                if (data) {
                    window.location.href = "/UploadFile/车辆明细.xls";//数据的文件路径
                    $('#loading').hide();
                }
            }
        });
}

function createPay() {
    var amountReceivable = $("#AmountReceivable").val()
    var feeType = $("#FeeType").val();
    var carCount = $("#CarCount").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();
    if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if (parseFloat(amountReceivable) != parseFloat(money) && amountReceivable != 0) {
        layer.msg("应收金额不等于车辆明细中的金额总和");
        return false;
    }
    parent.layer.close(parent.layer.getFrameIndex(window.name));
    parent.layer.open({
        title: "生成付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/AddApply?FeeType=' + feeType + '&CarCount=' + carCount + '&Money=' + money + '&BusinessContacts=' + businessContacts],
        shadeClose: true,
        area: ['45%', '55%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function allCarPay() {
    var customerUnit = $("#CustomerUnit").val();
    parent.layer.open({
        title: "全部车辆生成付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/AllCarPay?customerUnit=' + customerUnit],
        shadeClose: true,
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function previews() {
    var feeType = $("#FeeType").val();
    var carCount = $("#CarCount").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();
    if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    }

    parent.layer.open({
        title: "预览",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/Preview?FeeType=' + feeType + '&CarCount=' + carCount + '&Money=' + money + '&BusinessContacts=' + businessContacts],
        area: ['75%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function create() {
    var feeType = $("#FeeType").val();
    var carCount = $("#CarCount").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();

    parent.layer.open({
        title: "生成支付明细",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/Create?FeeType=' + feeType + '&CarCount=' + carCount + '&Money=' + money + '&BusinessContacts' + businessContacts],
        area: ['75%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function selectCarPay() {
    var carPayIds = JucheapGrid.GetDataTableDeleteData();
    if (carPayIds.Len > 0 && carPayIds.Data.length > 0) {
        $.ajax({
            url: "/IndustryCustomer/BatchSelectCar",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(carPayIds.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "所选车辆生成付款申请",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/IndustryCustomer/SelectCarPay'],
                        shadeClose: true,
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        },
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function editCar() {
    var feeType = $("#FeeType").val();
    var carCount = $("#CarCount").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();
    
    if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    }

    if (common.isEmpty(businessContacts)) {
        layer.msg("业务联系人不能为空");
        return false;
    }

    parent.layer.open({
        title: "查看付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomer/editCar?FeeType=' + feeType + '&CarCount=' + carCount + '&Money=' + money + '&BusinessContacts=' + businessContacts],
        area: ['75%', '95%'],
        closeBtn: 1,
        end: function () {
            parent.layer.close(parent.layer.getFrameIndex(window.name));
            parent.layer.open({
                title: "所选车辆生成付款申请",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/IndustryCustomer/SelectCarPay?whether=' + "yes"],
                shadeClose: true,
                area: ['90%', '95%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                },
            });
        },
    });
}

$('#EndNextTimePayDate').datetimepicker({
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

function ExportExcel() {//导出
    var filters = new Object();

    filters.CarNum = $("#CarNum").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.StartNextTimePayDate = $("StartNextTimePayDate").val();
    filters.EndNextTimePayDate = $("#EndNextTimePayDate").val();
    filters.CustomerUnit = $("#CustomerUnit").val();
    filters.Field = $("#Field").val();
    filters.Separator = $("#Separator").val();
    filters.Content = $("#Content").val();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData');
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出.....");
        $.ajax({
            url: '/IndustryCustomer/Export',
            data: filters,
            success: function (data) {
                if (data) {
                    window.location.href = "/UploadFile/车辆明细.xls";//数据的文件路径
                    $('#loading').hide();
                }
            }
        });
    } else {
        alert("无数据，无法导出！");
    }
}

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        Field: "",
        Content: "",
        Separator: "",
    };
    $("#Field").val("");
    $("#Separator").val("");
    $("#Content").val("");
    XPage.Search(json);
    document.getElementById("Select").click();
}

$(document).ready(function () {
    var CustomerUnit = $("#CustomerUnit").val();
    $("#fontCustomerUnit").text(CustomerUnit);
    $("#fontCarCount").text($("#CarCount").val());
    common.getField('IndustryCustomer');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        rowNum : 4000,
        frozen: true,
        url: "/IndustryCustomer/GetBasicInformation?customerUnit=" + CustomerUnit,
        colNames: ['序号','车牌号', '自编号', '车载号', '下次缴费时间', '最后回款时间', '使用状态'],
        colModel: [
            { name: 'serialNumber', index: 'serialNumber', width: 180, hidden: common.fieldVisible('SerialNumber') },
            { name: 'carNum', index: 'carNum', width: 180, hidden: common.fieldVisible('CarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 180, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 180, hidden: common.fieldVisible('UseState') },
        ],
        gridComplete: function () {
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