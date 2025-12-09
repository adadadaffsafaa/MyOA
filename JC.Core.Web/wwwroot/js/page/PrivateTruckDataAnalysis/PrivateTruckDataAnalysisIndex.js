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

$('#FollowUserId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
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

//默认时间为当月第一天跟最后一天
var rootDate = new Date();
rootFullYear = rootDate.getFullYear();
rootMont = rootDate.getMonth();
var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
$("#DateStart").val(rootFirstDay);
$("#DateEnd").val(rootLastDay);

followStates();

// 查询
$("#btnSearch").click(function () {
    var json = filterJson();
    XPage.Search(json);

    followStates();
});

function filterJson() {
    return {
        FollowUserId: $("#FollowUserId").val()
    };
}

function followStates() {

    var dateStart = $("#DateStart").val();
    var dateEnd = $("#DateEnd").val();
    var followUserId = $("#FollowUserId").val();

    if (common.isEmpty(dateStart)) {
        layer.msg("开始时间不能为空");
        return false;
    }

    if (common.isEmpty(dateEnd)) {
        layer.msg("结束时间不能为空");
        return false;
    }
    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetPrivateFollowTypeCount?type=" + "电话" + "&dateStart=" + dateStart + "&dateEnd=" + dateEnd + "&followUserId=" + followUserId,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#totalPhoneFollow").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetPrivateFollowTypeCount?type=" + "微信" + "&&dateStart=" + dateStart + "&&dateEnd=" + dateEnd + "&&followUserId=" + followUserId,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#totalWeChatFollow").text(req);
        },
    });

    $.ajax({
        url: "/PrivateTruckDataAnalysis/GetPrivateFollowHistoryCount?followUserId=" + followUserId,    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#yesterDayPhoneFollow").text(req.yesterDayPhoneFollowCount);
            $("#yesterDayWeChatFollow").text(req.yesterDayWeChatFollowCount);
            $("#toDayPhoneFollow").text(req.toDayPhoneFollowCount);
            $("#toDayWeChatFollow").text(req.toDayWeChatFollowCount);
        },
    });
}

function onAwaitFollowUp(year, month) {
    if (month != null) {
        parent.layer.open({
            title: month+"月份待跟进统计页面",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruckDataAnalysis/AwaitFollowUpStatsPage?month=' + month + "&year=" + year],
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

$("#onTotalPhoneFollow").click(function () {
    var dateStart = $("#DateStart").val();
    var dateEnd = $("#DateEnd").val();
    var followUserId = $("#FollowUserId").val();

    parent.layer.open({
        title: "电话已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
            content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "电话" + "&dateStart=" + dateStart + "&dateEnd=" + dateEnd + "&followUserId=" + followUserId + "&year=" + rootFullYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#onTotalWeChatFollow").click(function () {
    var dateStart = $("#DateStart").val();
    var dateEnd = $("#DateEnd").val();
    var followUserId = $("#FollowUserId").val();

    parent.layer.open({
        title: "微信已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
            content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "微信" + "&dateStart=" + dateStart + "&dateEnd=" + dateEnd + "&followUserId=" + followUserId + "&year=" + rootFullYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#onToDayPhoneFollow").click(function () {
    var followUserId = $("#FollowUserId").val();
    var currentYear = new Date().getFullYear();

    parent.layer.open({
        title: "今天电话已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "电话" + '&timeType=' + "今天" + "&followUserId=" + followUserId + "&year=" + currentYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#onToDayWeChatFollow").click(function () {
    var followUserId = $("#FollowUserId").val();
    var currentYear = new Date().getFullYear();

    parent.layer.open({
        title: "今天微信已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "微信" + '&timeType=' + "今天" + "&followUserId=" + followUserId + "&year=" + currentYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#onYesterDayPhoneFollow").click(function () {
    var followUserId = $("#FollowUserId").val();
    var currentYear = new Date().getFullYear();

    parent.layer.open({
        title: "昨天电话已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "电话" + '&timeType=' + "昨天" + "&followUserId=" + followUserId + "&year=" + currentYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#onYesterDayWeChatFollow").click(function () {
    var followUserId = $("#FollowUserId").val();
    var currentYear = new Date().getFullYear();

    parent.layer.open({
        title: "昨天微信已跟进列表",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + 1 + '&followUpType=' + "微信" + '&timeType=' + "昨天" + "&followUserId=" + followUserId + "&year=" + currentYear],
        area: ['95%', '90%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});


function onAlreadyFollowUp(year, month, followUpType) {
    if (month != null) {
        var followUserId = $("#FollowUserId").val();

        parent.layer.open({
            title: month + "月份" + followUpType + "已跟进列表",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruckDataAnalysis/AlreadyFollowUpPage?month=' + month + '&followUpType=' + followUpType + "&followUserId=" + followUserId + "&year=" + year ],
            area: ['95%', '90%'],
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

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruckDataAnalysis/GetListWithPager',
        colNames: ['年月','年份', '月份', '待跟进', '待跟进数量', '已跟进', '已跟进数量', '电话已跟进', '电话已跟进数量', '微信已跟进', '微信已跟进数量', '退网', '报废', '暂停', '转卖', '续费'],
        colModel: [
            { name: 'yearMonth', index: 'yearMonth', width: 140, hidden: false },
            { name: 'year', index: 'year', width: 90, hidden: true },
            { name: 'month', index: 'month', width: 120, hidden: true },
            { name: 'awaitFollowUp', index: 'awaitFollowUp', width: 100, frozen: false, sortable: false },
            { name: 'awaitFollowUpCount', index: 'awaitFollowUpCount', width: 100, hidden: true },
            { name: 'alreadyFollowUp', index: 'alreadyFollowUp', width: 100, frozen: false, sortable: false },
            { name: 'alreadyFollowUpCount', index: 'alreadyFollowUpCount', width: 100, hidden: true },
            { name: 'phoneFollow', index: 'phoneFollow', width: 150, frozen: false, sortable: false },
            { name: 'phoneFollowCount', index: 'phoneFollowCount', width: 150, hidden: true },
            { name: 'weChatFollow', index: 'weChatFollow', width: 150, frozen: false, sortable: false },
            { name: 'weChatFollowCount', index: 'weChatFollowCount', width: 150, hidden: true },
            { name: 'exitWebCount', index: 'exitWeb', width: 90, hidden: common.fieldVisible('ExitWebCount') },
            { name: 'scrapCount', index: 'scrapCount', width: 90, hidden: common.fieldVisible('ScrapCount') },
            { name: 'suspendedCount', index: 'suspendedCount', width: 90, hidden: common.fieldVisible('SuspendedCount') },
            { name: 'resaleCount', index: 'resaleCount', width: 90, hidden: common.fieldVisible('ResaleCount') },
            { name: 'renewalCount', index: 'renewalCount', width: 90, hidden: common.fieldVisible('RenewalCount') },
        ],
        gridComplete: function () {

            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');

            for (var i = 0; i < dataIDs.length; i++) {
                var awaitFollowUpCount = allRowsInGrid[i].awaitFollowUpCount;
                var alreadyFollowUpCount = allRowsInGrid[i].alreadyFollowUpCount;
                var phoneFollowCount = allRowsInGrid[i].phoneFollowCount;
                var weChatFollowCount = allRowsInGrid[i].weChatFollowCount;
                var month = allRowsInGrid[i].month;
                var year = allRowsInGrid[i].year;
                var yearMonth = allRowsInGrid[i].yearMonth;
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var awaitFollowUp = "<div style='text-align: center;'>" + "<a onclick=\"onAwaitFollowUp('" + year + "','" + month + "')\" style='color:green'>" + awaitFollowUpCount + "</a>" + "</div>";
                var alreadyFollowUp = "<div style='text-align: center;'>" + "<a onclick=\"onAlreadyFollowUp('" + year + "','" + month + "','" + "" + "')\" style='color:green'>" + alreadyFollowUpCount + "</a>" + "</div>";
                var phoneFollow = "<div style='text-align: center;'>" + "<a onclick=\"onAlreadyFollowUp('" + year + "','" + month + "','" + "电话" + "')\" style='color:green'>" + phoneFollowCount + "</a>" + "</div>";
                var weChatFollow = "<div style='text-align: center;'>" + "<a onclick=\"onAlreadyFollowUp('" + year + "','" + month + "','" + "微信" + "')\" style='color:green'>" + weChatFollowCount + "</a>" + "</div>";


                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { awaitFollowUp: awaitFollowUp });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { alreadyFollowUp: alreadyFollowUp });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { phoneFollow: phoneFollow });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { weChatFollow: weChatFollow });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
});