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

$('#UseState').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=使用状态',
        dataType: 'json'
    }
});

$("#UseState").on("change", function (e) {
    var useState = $(this).val();
    if (useState != "" && useState != null) {
        $("#UseStateName").val($("#UseState").select2("data")[0].text);
    }
    else {
        $("#UseStateName").val("");
    }
});

function allCarFiled() {
    var costomerUnit = $("#CostomerUnit").val();
    var feeType = $("#FeeType").val();
    var carType = $("#CarType").val();
    $.ajax({
        type: 'POST',
        url: '/IndustryCustomerMessage/ExistRequestList',	//查询该客户下是否已经存在付款申请单
        traditional: true,
        data: { costomerUnit: costomerUnit, carType: carType},
        dataType: 'json',
        success: function (res) {
            if (res) {
                parent.layer.open({
                    title: "全部车辆生成付款申请",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/IndustryCustomerMessage/AllCarFiled?costomerUnit=' + costomerUnit + "&feeType=" + feeType + "&carType=" + carType],
                    area: ['90%', '95%'],
                    closeBtn: 1,
                    shadeClose: true,
                    success: function (data) {
                        //将旧的本地数组清除
                        localStorage.removeItem("arrayIndustryCarMessage");
                    },
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            } else {
                //弹窗提示信息框
                parent.layer.confirm("该客户已经存在入账单，你是否要继续生成入账单", {
                    title: ['生成付款申请', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                    area: ['420px', '200px'],
                    btn: ['确认', '取消']
                }, function (index) {
                    parent.layer.close(index); {
                        parent.layer.open({
                            title: "全部车辆生成付款申请",
                            offset: 'auto',
                            skin: 'demo-class',
                            type: 2,
                            content: ['/IndustryCustomerMessage/AllCarFiled?costomerUnit=' + costomerUnit + "&feeType=" + feeType + "&carType=" + carType],
                            area: ['90%', '95%'],
                            closeBtn: 1,
                            shadeClose: true,
                            success: function (data) {
                                //将旧的本地数组清除
                                localStorage.removeItem("arrayIndustryCarMessage");
                            },
                            end: function () {
                                $("#table_list").trigger("reloadGrid");
                            },
                        });
                    }
                });
            }
        }
    });
}

function selectedCarFiled() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var costomerUnit = $("#CostomerUnit").val();
    var idsArray = batchEditDatas.Data;
    var feeType = $("#FeeType").val();
    var carType = $("#CarType").val();
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/IndustryCustomerMessage/ExistRequestList',	//查询该客户下是否已经存在付款申请单
            traditional: true,
            data: { costomerUnit: costomerUnit, carType: carType},
            dataType: 'json',
            success: function (res) {
                if (res) {
                    $.ajax({
                        type: 'POST',
                        url: '/IndustryCustomerMessage/GetSelectedCarFiled',	//这是后端接口的url
                        traditional: true,
                        data: { ids: idsArray, costomerUnit: costomerUnit, feeType: feeType, carType: carType},
                        dataType: 'json',
                        success: function (res) {
                            parent.layer.open({
                                title: "所选车辆生成付款申请",
                                offset: 'auto',
                                skin: 'demo-class',
                                type: 2,
                                content: ['/IndustryCustomerMessage/SelectedCarFiled'],
                                closeBtn: 1,
                                area: ['90%', '95%'],
                                success: function (dom) {
                                    var a = $(dom[0]).find("iframe").eq(0).contents();
                                    a.find("#CostomerUnit").val(res.costomerUnit);
                                    a.find("#MemberShipGroup").val(res.memberShipGroup);
                                    a.find("#CostomerType").val(res.costomerType);
                                    a.find("#CarCount").val(res.carCount);
                                    a.find("#SelectedCarMessage").val(res.selectedCarMessage);
                                    a.find("#SelectedIdArray").val(res.selectedIdArray);
                                    a.find("#BusinessContacts").val(res.businessContacts);
                                    a.find("#IndustryCustomerAccountId").val(res.industryCustomerAccountId);
                                    a.find("#FeeType").val(res.feeType);
                                    a.find("#CarType").val(res.carType);
                                    a.find("#ReceivableAmoneySum").val(res.receivableAmoneySum);
                                    //将旧的本地数组清除
                                    localStorage.removeItem("arrayIndustryCarMessage");
                                },
                                end: function () {
                                    $("#table_list").trigger("reloadGrid");
                                },
                            });
                        }
                    });
                } else {
                    parent.layer.confirm("该客户已经存在入账单，你是否要继续生成入账单", {
                        title: ['生成付款申请', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                        area: ['420px', '200px'],
                        btn: ['确认', '取消']
                    }, function (index) {
                          parent.layer.close(index); 
                          $.ajax({
                            type: 'POST',
                            url: '/IndustryCustomerMessage/GetSelectedCarFiled',	//这是后端接口的url
                            traditional: true,
                            data: { ids: idsArray, costomerUnit: costomerUnit, feeType: feeType, carType: carType},
                            dataType: 'json',
                            success: function (res) {
                                parent.layer.open({
                                    title: "所选车辆生成付款申请",
                                    offset: 'auto',
                                    skin: 'demo-class',
                                    type: 2,
                                    content: ['/IndustryCustomerMessage/SelectedCarFiled'],
                                    closeBtn: 1,
                                    area: ['90%', '95%'],
                                    success: function (dom) {
                                        var a = $(dom[0]).find("iframe").eq(0).contents();
                                        a.find("#CostomerUnit").val(res.costomerUnit);
                                        a.find("#MemberShipGroup").val(res.memberShipGroup);
                                        a.find("#CostomerType").val(res.costomerType);
                                        a.find("#CarCount").val(res.carCount);
                                        a.find("#SelectedCarMessage").val(res.selectedCarMessage);
                                        a.find("#SelectedIdArray").val(res.selectedIdArray);
                                        a.find("#BusinessContacts").val(res.businessContacts);
                                        a.find("#IndustryCustomerAccountId").val(res.industryCustomerAccountId);
                                        a.find("#FeeType").val(res.feeType);
                                        a.find("#CarType").val(res.carType);
                                        a.find("#ReceivableAmoneySum").val(res.receivableAmoneySum);
                                        //将旧的本地数组清除
                                        localStorage.removeItem("arrayIndustryCarMessage");
                                    },
                                    end: function () {
                                        $("#table_list").trigger("reloadGrid");
                                    },
                                });
                            }
                        });
                       }
                    )
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}


function exportExcal() {
    var costomerUnit = $("#CostomerUnit").val();
    var carType = $("#CarType").val(); //车类型
    layer.msg("正在导出...")
    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/IndustryCustomerMessage/ExportExcal',	//这是后端接口的url
        data: { costomerUnit: costomerUnit, carType: carType },
        success: function (data) {
            if (data) {
                window.location.href = "/UploadFile/" + data;//数据的文件路径
                layer.msg("导出完毕")
            }
        }
    });
}

//全部车辆导入付款申请
function exportAllCarPaymentRequestForm() {
   
    parent.layer.confirm("导出付款申请单是否附带自编号", {
        title: ['生成付款申请', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['420px', '200px'],
        btn: ['不附带', '附带']
    }, function (index) {
        exportPaymentRequestForm(false, null, index);
    }, function (index) {
        exportPaymentRequestForm(true, null, index);
    });
}

//所选车辆导出付款申请
function exportSelectedCarPaymentRequestForm() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        parent.layer.confirm("导出付款申请单是否附带自编号", {
            title: ['导出付款申请', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['420px', '200px'],
            btn: ['不附带', '附带']
        }, function (index) {
            exportPaymentRequestForm(false, idsArray, index);
        }, function (index) {
            exportPaymentRequestForm(true, idsArray, index);
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function exportPaymentRequestForm(isDownloadSelfMadeNumber, idsArray, index) {
    parent.layer.close(index);

    $('#loading').show();
    layer.msg("正在导出...")
    var costomerUnit = $("#CostomerUnit").val();
    var feeType = $("#FeeType").val();

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/IndustryCustomerMessage/ExportPaymentRequestForm',	//这是后端接口的url
        data: { ids: idsArray, costomerUnit: costomerUnit, feeType: feeType, isDownloadSelfMadeNumber: isDownloadSelfMadeNumber },
        success: function (data) {
            $('#loading').hide();
            if (data) {
                window.location.href = "/UploadFile/" + data;//数据的文件路径
                layer.msg("导出完毕")
            }
        }
    });
}
function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        UseState: $("#UseStateName").val(),
        Field: "",
        Content:"",
        Separator:"",
    };
}

$(document).ready(function () {
    var CostomerUnit = $("#CostomerUnit").val();//客户名称
    var CarCount = $("#CarCount").val(); //车辆数
    var feeType = $("#FeeType").val(); //服务类型
    var carType = $("#CarType").val(); //车类型
    $("#fontCustomerUnit").text($("#CostomerUnit").val());
    $("#fontCarCount").text($("#CarCount").val());
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowNum: CarCount,//设置页面展示的数量，车辆数是多少就一页展示多少条
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: "/IndustryCustomerMessage/GetBasicInformation?CostomerUnit=" + CostomerUnit + "&FeeType=" + feeType + "&CarType=" + carType,
        colNames: ['车牌号', '自编号', '车载号', '下次缴费时间', '最后回款时间', '服务费', '安装费', '使用状态', '车辆数'],
        colModel: [
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 120, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'terminalID', index: 'terminalID', width: 200, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'serviceFee', index: 'serviceFee', width: 120, hidden: common.fieldVisible('ServiceFee') },
            { name: 'installFee', index: 'installFee', width: 120, hidden: common.fieldVisible('InstallFee') },
            { name: 'useState', index: 'useState', width: 120, hidden: common.fieldVisible('UseState') },
            { name: 'carCount', index: 'carCount', width: 120, hidden: true },
        ],
        gridComplete: function () {
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            if (allRowsInGrid.length > 0) {
                var carCount = allRowsInGrid[0].carCount;
                $("#fontCarCount").text(carCount);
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

