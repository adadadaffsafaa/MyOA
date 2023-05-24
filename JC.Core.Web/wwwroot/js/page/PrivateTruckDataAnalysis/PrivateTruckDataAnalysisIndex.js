$('#DateStart').datetimepicker({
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
$('#DateEnd').datetimepicker({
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
//时间段上月时间
$("#onMonth").click(function () {
    var onDate = new Date();
    onFullYear = onDate.getFullYear();
    onMont = onDate.getMonth();
    var onFirstDay = new Date(onFullYear, onMont - 1, 1).format('yyyy-MM-dd');
    var onLastDay = new Date(onFullYear, onMont, 0).format('yyyy-MM-dd');
    $("#DateStart").val(onFirstDay);
    $("#DateEnd").val(onLastDay);
    followStates();
});
//时间段本月时间
$("#rootMonth").click(function () {
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    rootMont = rootDate.getMonth();
    var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
    $("#DateStart").val(rootFirstDay);
    $("#DateEnd").val(rootLastDay);
    followStates();
});

//时间段上年度时间
$("#onYear").click(function () {
    var onDate = new Date();
    onFullYear = onDate.getFullYear();
    var onFirstDay = new Date(onFullYear-1, 0, 1).format('yyyy-MM-dd');
    var onLastDay = new Date(onFullYear-1, 12, 0).format('yyyy-MM-dd');
    $("#DateStart").val(onFirstDay);
    $("#DateEnd").val(onLastDay);
    followStates();
});

//时间段本年度时间
$("#rootYear").click(function () {
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    var rootFirstDay = new Date(rootFullYear, 0, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, 12, 0).format('yyyy-MM-dd');
    $("#DateStart").val(rootFirstDay);
    $("#DateEnd").val(rootLastDay);
    followStates();
});

// 查询
$("#btnSearch").click(function () {
    followStates();
});

function followStates() {

    var dateStart = $("#DateStart").val();
    var dateEnd = $("#DateEnd").val();

    if (common.isEmpty(dateStart)) {
        layer.msg("开始时间不能为空");
        return false;
    }

    if (common.isEmpty(dateEnd)) {
        layer.msg("结束时间不能为空");
        return false;
    }
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationTypeCount?type=" +"报废"+ "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#ScrapTotal").text(req);
        },
    });
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationTypeCount?type=" + "暂停" + "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#SuspendedTotal").text(req);
        },
    });
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationTypeCount?type=" + "转卖" + "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#ResaleTotal").text(req);
        },
    });
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationTypeCount?type=" + "退网" + "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#ExitWebTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetBasicInformationTypeCount?type=" + "退网" + "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#ExitWebTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetRecordEntryFoundationCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#RenewalTotal").text(req);
        },
    });

     $.ajax({
         url: "/PrivateTruckDataAnalysis/GetOneStopInSuranceCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#InSuranceTotal").text(req);
        },
     });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetOneStopTransferCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#TransferTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetOneStopAnnualDetectionCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#AnnualDetectionTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetOneStopAnnualAuditCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#AnnualAuditTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetOneStopQualificationCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#QualificationTotal").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetOneStopBusinessLicenseCount?dateStart=" + dateStart + "&&dateEnd=" + dateEnd,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#BusinessLicenseTotal").text(req);
        },
    });
}

function onAwaitFollowUp(month) {
    if (month != null) {
        parent.layer.open({
            title: month+"月份待跟进统计页面",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruckDataAnalysis/AwaitFollowUpStatsPage?month=' + month],
            area: ['60%', '55%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }

}

$(document).ready(function () {

    //默认时间为当月第一天跟最后一天
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    rootMont = rootDate.getMonth();
    var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
    $("#DateStart").val(rootFirstDay);
    $("#DateEnd").val(rootLastDay);

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruckDataAnalysis/GetListWithPager',
        colNames: ['月份', '待跟进', '待跟进数量', '已跟进', '退网', '报废', '暂停', '转卖', '续费', '保险', '过户', '年审', '年检', '从业资格证', '工商营业执照'],
        colModel: [
            { name: 'month', index: 'month', width: 80, hidden: common.fieldVisible('Month') },
            { name: 'awaitFollowUp', index: 'awaitFollowUp', width: 80, frozen: false, sortable: false },
            { name: 'awaitFollowUpCount', index: 'awaitFollowUpCount', width: 80, hidden: true },
            { name: 'alreadyFollowUpCount', index: 'alreadyFollowUpCount', width: 80, hidden: common.fieldVisible('AlreadyFollowUpCount') },
            { name: 'exitWebCount', index: 'exitWeb', width: 90, hidden: common.fieldVisible('ExitWebCount') },
            { name: 'scrapCount', index: 'scrapCount', width: 90, hidden: common.fieldVisible('ScrapCount') },
            { name: 'suspendedCount', index: 'suspendedCount', width: 90, hidden: common.fieldVisible('SuspendedCount') },
            { name: 'resaleCount', index: 'resaleCount', width: 90, hidden: common.fieldVisible('ResaleCount') },
            { name: 'renewalCount', index: 'renewalCount', width: 90, hidden: common.fieldVisible('RenewalCount') },
            { name: 'inSuranceCount', index: 'inSuranceCount', width: 90, hidden: common.fieldVisible('InSuranceCount') },
            { name: 'transferCount', index: 'transferCount', width: 90, hidden: common.fieldVisible('TransferCount') },
            { name: 'annualAuditCount', index: 'annualAuditCount', width: 90, hidden: common.fieldVisible('AnnualAuditCount') },
            { name: 'annualDetectionCount', index: 'annualDetectionCount', width: 90, hidden: common.fieldVisible('AnnualDetectionCount') },
            { name: 'qualificationCount', index: 'qualificationCount', width: 100, hidden: common.fieldVisible('QualificationCount') },
            { name: 'businessLicenseCount', index: 'businessLicenseCount', width: 100, hidden: common.fieldVisible('BusinessLicenseCount') },
        ],
        gridComplete: function () {

            followStates();

            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');

            for (var i = 0; i < dataIDs.length; i++) {
                var awaitFollowUpCount = allRowsInGrid[i].awaitFollowUpCount;
                var month = allRowsInGrid[i].month;
                var awaitFollowUp = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                awaitFollowUp += "<div style='text-align: center;'>";
               
                awaitFollowUp += "<a onclick=\"onAwaitFollowUp('" + month + "')\" style='color:green'>" + awaitFollowUpCount + "</a>";

                awaitFollowUp += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { awaitFollowUp: awaitFollowUp });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});