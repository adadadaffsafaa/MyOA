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

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function followModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "跟进",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruckDataAnalysis/follow?id=' + id],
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

function historyModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看历史",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruckDataAnalysis/history?id=' + id],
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

$("#btnBatchFollow").click(function (e) {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/PrivateTruckDataAnalysis/GetBatchFollowFiled',	//这是后端接口的url
            traditional: true,
            data: { batchFollowIdArrays: batchEditDatas.Data },
            dataType: 'json',
            success: function (res) {
                parent.layer.open({
                    title: "批量跟进",
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: ['/PrivateTruckDataAnalysis/BatchFollow'],
                    closeBtn: 1,
                    area: ['55%', '70%'],
                    success: function (dom) {
                        var iframe = $(dom[0]).find("iframe").eq(0).contents();
                        iframe.find("#BatchFollowCarNum").val(res.batchFollowCarNum);
                        iframe.find("#BatchFollowTerminalID").val(res.batchFollowTerminalID);
                        iframe.find("#ContactMode").val(res.contactMode);
                        iframe.find("#UseState").val(res.useState);
                        iframe.find("#BatchFollowIdArrays").val(res.batchFollowIdArrays);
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

// 查询
function searchData() {
    var json = filterJson();
    XPage.Search(json);
}

function filterJson() {
    return {
        Month: $("#Month").val(),
        FrontFewYear: $("#FrontFewYear").val(),
        IsOnNextTimePayDate: $("#IsOnNextTimePayDate").val(),
        Year: $("#Year").val(),
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        CarState: $("#CarState").val(),
        FollowState: $("#FollowState").val(),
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
    };
}

//发送短信
function sendSMS(dataId,carnum, driverTel) {
    parent.layer.open({
        title: "发送短信",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/SMSData/SendSMS?dataId=' + dataId +'&carnum=' + carnum + '&phone=' + driverTel],
        area: ['80%', '60%'],
        success: function (layero, index) {
            layer.iframeAuto(index);
        }, end: function () {
            jQuery("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {

    month = $("#Month").val();
    frontFewYear= $("#FrontFewYear").val();
    isOnNextTimePayDate= $("#IsOnNextTimePayDate").val();
    year= $("#Year").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruckDataAnalysis/GetAwaitFollowUpDetailsDate?Month=' + month + "&&FrontFewYear=" + frontFewYear + "&&IsOnNextTimePayDate=" + isOnNextTimePayDate + "&&Year=" + year,
        colNames: ['操作', '跟进状态', '最后跟进时间', '客户全称', '车牌号', '车载号', '一站式购买记录', '车主联系方式', '下次缴费时间', '续费结束时间', '最近三次跟进状态', '最近三次跟进状态缩写', '下次跟进时间', '行驶证到期时间', '车辆状态', '客户类型', '最后开证明时间', '最后回款时间', '使用状态'],
        colModel: [
            { name: 'All', index: 'All', width: 220, frozen: false, sortable: false },
            { name: 'followState', index: 'followState', width: 180, hidden: common.fieldVisible('FollowState') },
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
            { name: 'carState', index: 'carState', width: 80, sortable: false, hidden: common.fieldVisible('CarState') },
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
                var followrecord = "";
                //更新行的值，rowid为行id。
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                all += "<div style='text-align: center;'>"
                all += "<a onclick=\"followModel('" + id[0] + "')\" style='color:#337ab7'>跟进</a>";
                all += "<a onclick=\"historyModel('" + id[0] + "')\" style='color:#337ab7;margin-left:25px'> 查看历史</a>";
                all += "<a onclick=\"sendSMS('" + id[0] + "','" + carNum + "', '" + driverTel + "')\" style='color:#337ab7;margin-left:25px'> 发送短信</a>";
                all += "</div>"
                followrecord = "<div title=\'" + rowData["followRecord"] + "'>" + rowData["followRecordExt"] + "</div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { followRecord: followrecord });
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