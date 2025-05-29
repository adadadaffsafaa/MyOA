var followRight = $("#FollowRight").val();
var historyRight = $("#HistoryRight").val();
var batchFollowRight = $("#BatchFollowRight").val();
var exportExcelRight = $("#ExportExcelRight").val();

$('#NextTimePayDateStart').datetimepicker({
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

//下次缴费时间上月时间
$("#onNextTimePayMonth").click(function () {
    var onNextTimePayDate = new Date();
    onNextTimePayFullYear = onNextTimePayDate.getFullYear(),
    onNextTimePayMont = onNextTimePayDate.getMonth();
    var onNextTimePayFirstDay = new Date(onNextTimePayFullYear, onNextTimePayMont - 1, 1).format('yyyy-MM-dd');
    var onNextTimePayLastDay = new Date(onNextTimePayFullYear, onNextTimePayMont, 0).format('yyyy-MM-dd');
    $("#NextTimePayDateStart").val(onNextTimePayFirstDay);
    $("#NextTimePayDateEnd").val(onNextTimePayLastDay);

});
//下次缴费时间本月时间
$("#rootNextTimePayMonth").click(function () {
    var rootNextTimePayDate = new Date();
    rootNextTimePayFullYear = rootNextTimePayDate.getFullYear(),
    rootNextTimePayMont = rootNextTimePayDate.getMonth();
    var rootNextTimePayFirstDay = new Date(rootNextTimePayFullYear, rootNextTimePayMont, 1).format('yyyy-MM-dd');
    var rootNextTimePayLastDay = new Date(rootNextTimePayFullYear, rootNextTimePayMont + 1, 0).format('yyyy-MM-dd');
    $("#NextTimePayDateStart").val(rootNextTimePayFirstDay);
    $("#NextTimePayDateEnd").val(rootNextTimePayLastDay);
});

//下次跟进时间上月时间
$("#onNextFollowMonth").click(function () {
    var onNextFollowDate = new Date();
    onNextFollowFullYear = onNextFollowDate.getFullYear(),
    onNextFollowMont = onNextFollowDate.getMonth();
    var onNextFollowFirstDay = new Date(onNextFollowFullYear, onNextFollowMont - 1, 1).format('yyyy-MM-dd');
    var onNextFollowLastDay = new Date(onNextFollowFullYear, onNextFollowMont, 0).format('yyyy-MM-dd');
    $("#NextFollowTimeStart").val(onNextFollowFirstDay);
    $("#NextFollowTimeEnd").val(onNextFollowLastDay);

});
//下次跟进时间本月时间
$("#rootNextFollowMonth").click(function () {
    var rootNextFollowDate = new Date();
    rootNextFollowFullYear = rootNextFollowDate.getFullYear(),
    rootNextFollowMont = rootNextFollowDate.getMonth();
    var rootNextFollowFirstDay = new Date(rootNextFollowFullYear, rootNextFollowMont, 1).format('yyyy-MM-dd');
    var rootNextFollowLastDay = new Date(rootNextFollowFullYear, rootNextFollowMont + 1, 0).format('yyyy-MM-dd');
    $("#NextFollowTimeStart").val(rootNextFollowFirstDay);
    $("#NextFollowTimeEnd").val(rootNextFollowLastDay);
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

$('#NextTimePayDateEnd').datetimepicker({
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

$('#EndFollowTimeStart').datetimepicker({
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

$('#EndFollowTimeEnd').datetimepicker({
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

$('#NextFollowTimeStart').datetimepicker({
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

$('#NextFollowTimeEnd').datetimepicker({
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

$('#LicenseExpirationTimeStart').datetimepicker({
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

$('#LicenseExpirationTimeEnd').datetimepicker({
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

//导出
function Exprot() {
    if (exportExcelRight === "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }

    var json = filterJson();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/PrivateTruck/ExportExcel',
            data: json,
            success: function (data) {
                if (data) {
                    window.location.href = "/UploadFile/个人货车表.xls";//数据的文件路径
                    $('#loading').hide();
                }
            }
        });
    } else {
        alert("无数据，无法导出！");
    }
}

function followModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "跟进",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruck/follow?id=' + id],
            area: ['55%', '80%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择你要跟进的车辆");
    }
}

$("#btnBatchFollow").click(function (e) {
    if (batchFollowRight === "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length>0) {
        $.ajax({
            type: 'POST',
            url: '/PrivateTruck/GetBatchFollowFiled',	//这是后端接口的url
            traditional: true,
            data: { batchFollowIdArrays: batchEditDatas.Data },
            dataType: 'json',
            success: function (res) {
                parent.layer.open({
                    title: "批量跟进",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/PrivateTruck/BatchFollow'],
                    closeBtn: 1,
                    area: ['55%', '70%'],
                    success: function (dom) {
                        var iframe = $(dom[0]).find("iframe").eq(0).contents();
                        iframe.find("#BatchFollowCarNum").val(res.batchFollowCarNum);
                        iframe.find("#BatchFollowTerminalID").val(res.batchFollowTerminalID);
                        iframe.find("#ContactMode").val(res.contactMode);
                        iframe.find("#UseState").val(res.useState);
                        iframe.find("#BatchFollowIdArrays").val(res.batchFollowIdArrays);
                        iframe.find("#NextFollowTime").val(res.nextFollowTimeStr);
                    },
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    }
                });
            },
           
        });

    } else {
        parent.layer.alert("请选择你要跟进的车辆");
    }
});

function historyModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看历史",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruck/history?id=' + id],
            area: ['55%', '70%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择你要查看的车辆");
    }
}

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

// 查询
function searchData() {
    var json = filterJson();
    XPage.Search(json);
    followStates();
}

// 全部
function searchAllTruck() {
    $("#Filter").val("");
    var json = filterJson();
    XPage.Search(json);
}

// 超期未跟进
function searchExceed() {
    $("#Filter").val("0");
    var json = filterJson();
    XPage.Search(json);
}

// 近三月到期
function searchWillThreeMonth() {
    $("#Filter").val("1");
    var json = filterJson();
    XPage.Search(json);
}

// 退网
function searchQuit() {
    $("#Filter").val("2");
    var json = filterJson();
    XPage.Search(json);
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: $("#Filter").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        NextTimePayDateStart: $("#NextTimePayDateStart").val(),
        NextTimePayDateEnd: $("#NextTimePayDateEnd").val(),
        EndFollowTimeStart: $("#EndFollowTimeStart").val(),
        EndFollowTimeEnd: $("#EndFollowTimeEnd").val(),
        NextFollowTimeStart: $("#NextFollowTimeStart").val(),
        NextFollowTimeEnd: $("#NextFollowTimeEnd").val(),
        LicenseExpirationTimeStart: $("#LicenseExpirationTimeStart").val(),
        LicenseExpirationTimeEnd: $("#LicenseExpirationTimeEnd").val(),
        CostomerType: $("#CostomerTypeName").val(),
        FollowRecord: $("#FollowRecord").val(),
    };
}

function followStates() {

    var costomerType = $("#CostomerTypeName").val();
    $.ajax({
        url: "/PrivateTruck/FollowStates?costomerType=" + costomerType,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            var arr = req.split(";");
            $("#fontAllTruck").text(arr[0]);
            $("#fontExceed").text(arr[1]);
            $("#fontWillThreeMonth").text(arr[2]);
            $("#fontQuit").text(arr[3]);
        },
    });
}

//发送短信
function sendSMS(dataId, carnum, driverTel) {
    parent.layer.open({
        title: "发送短信",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/SMSData/SendSMS?dataId=' + dataId + '&carnum=' + carnum + '&phone=' + driverTel],
        area: ['80%', '60%'],
        success: function (layero, index) {
            layer.iframeAuto(index);
        }, end: function () {
            jQuery("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {

    //客户类型默认是普通物流货运车
    var option = new Option('普通物流货运车', true);
    $("#CostomerType").append(option);
    $("#CostomerType").trigger('change')

    followStates();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruck/GetListWithPager',
        colNames: ['操作', '最后跟进时间', '客户全称', '车牌号', '车载号', '一站式购买记录', '所属业务员', '车主联系方式', '下次缴费时间', '续费结束时间', '最近三次跟进状态', '最近三次跟进状态缩写', '下次跟进时间', '行驶证到期时间', '跟进状态', '客户类型', '最后开证明时间', '最后回款时间', '使用状态'],
        colModel: [
            { name: 'All', index: 'All', width: 220, frozen: false, sortable: false },
            {
                name: 'endFollowTime',
                index: 'endFollowTime',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EndFollowTime')
            },
            { name: 'costomerUnit', index: 'costomerUnit', width: 180, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 140, hidden: common.fieldVisible('TerminalID') },
            { name: 'buyOneStopRecord', index: 'buyOneStopRecord', width: 160, hidden: common.fieldVisible('BuyOneStopRecord') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'contactMode', index: 'contactMode', width: 160, hidden: common.fieldVisible('ContactMode') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'followRecord', index: 'followRecord', width: 180, sortable: false, hidden: common.fieldVisible('FollowRecord') },
            { name: 'followRecordExt', index: 'followRecordExt', width: 180, sortable: false, hidden: true },
            {
                name: 'nextFollowTime',
                index: 'nextFollowTime',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextFollowTime')
            },
            {
                name: 'licenseExpirationTime',
                index: 'licenseExpirationTime',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LicenseExpirationTime')
            },
            { name: 'followState', index: 'followState', width: 80, sortable: false, hidden: common.fieldVisible('FollowState') },
            { name: 'costomerType', index: 'costomerType', width: 180, hidden: common.fieldVisible('CustomerType') },
            {
                name: 'endCertifyTime',
                index: 'endCertifyTime',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EndCertifyTime')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 110,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 80, hidden: common.fieldVisible('UseState') },
           
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var rowData = $("#table_list").jqGrid('getRowData', id);
                var carNum = rowData.carNum; // 直接获取车牌号
                var driverTel = rowData.contactMode; // 直接获取司机电话
                var all = "";
                var history = "";
                var followrecord = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                /*if (followRight == "'True'") {
                    follow = "<div class=\"btnexit\" onclick=\"followModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Follow");
                }
                if (historyRight == "'True'") {
                    history = "<div class=\"btnPrice\" onclick=\"historyModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("History");
                }*/
                all += "<div style='text-align: center;'>"

                if (followRight == "'True'") {
                    all += "<a onclick=\"followModel('" + id[0] + "')\" style='color:#337ab7'>跟进</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("Follow");
                }
                if (historyRight == "'True'") {
                    all += "<a onclick=\"historyModel('" + id[0] + "')\" style='color:#337ab7;margin-left:25px'> 查看历史</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("History");
                }
                all += "<a onclick=\"sendSMS('" + id[0] + "','" + carNum + "', '" + driverTel + "')\" style='color:#337ab7;margin-left:25px'> 发送短信</a>";
                all += "</div>"
                followrecord = "<div title=\'" + rowData["followRecord"] + "'>" + rowData["followRecordExt"] + "</div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });
               // jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { history: history });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { followRecord: followrecord });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#btnAllTruck").bind("click", searchAllTruck);
    $("#btnExceed").bind("click", searchExceed);
    $("#btnWillThreeMonth").bind("click", searchWillThreeMonth);
    $("#btnQuit").bind("click", searchQuit);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});