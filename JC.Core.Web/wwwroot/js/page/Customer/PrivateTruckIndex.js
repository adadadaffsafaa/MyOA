var followRight = $("#FollowRight").val();
var historyRight = $("#HistoryRight").val();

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

function historyModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看历史",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/PrivateTruck/history?id=' + id],
            area: ['55%', '80%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择你要查看的车辆");
    }
}

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
    };
    XPage.Search(json);
}

function searchAll() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: null,
    };
    XPage.Search(json);
}

function searchExceeds() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: "0",
    };
    XPage.Search(json);
}

function searchFuture() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: "1",
    };
    XPage.Search(json);
}

function searchExpires() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: "2",
    };
    XPage.Search(json);
}

function searchExits() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ContactMode: $("#ContactMode").val(),
        FollowState: $("#FollowState").val(),
        Filter: "3",
    };
    XPage.Search(json);
}

$(document).ready(function () {

        $.ajax({
            url: "/PrivateTruck/FollowStates",    //请求的url地址
            dataType: "json",   //返回格式为json
            async: false,//请求是否异步，默认为异步，这也是ajax重要特性
            //data: { "id": "value" },    //参数值
            type: "GET",   //请求方式
            success: function (req) {
                var arr = req.split(";");
                $("#TruckAll").text(arr[0]);
                $("#Exceed").text(arr[1]);
                $("#Will").text(arr[2]);
                $("#Expire").text(arr[3]);
                $("#Exit").text(arr[4]);

            },
        });

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/PrivateTruck/GetListWithPager',
        colNames: ['跟进', '查看历史', '跟进状态', '最后跟进时间', '客户全称', '客户类型', '车牌号', '车载号', '车主联系方式', '下次缴费时间', '最后开证明时间', '最后回款时间', '使用状态', '最近三次跟进状态','最近三次跟进状态缩写'],
        colModel: [
            { name: 'Follow', index: 'Follow', width: 50, frozen: true, sortable: false },
            { name: 'History', index: 'History', width: 50, frozen: true, sortable: false },
            { name: 'followState', index: 'followState', width: 180, hidden: common.fieldVisible('FollowState') },
            {
                name: 'endFollowTime',
                index: 'endFollowTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EndFollowTime')
            },
            { name: 'costomerUnit', index: 'costomerUnit', width: 180, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 180, hidden: common.fieldVisible('CustomerType') },
            { name: 'carNum', index: 'carNum', width: 180, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 180, hidden: common.fieldVisible('TerminalID') },
            { name: 'contactMode', index: 'contactMode', width: 180, hidden: common.fieldVisible('ContactMode') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'endCertifyTime',
                index: 'endCertifyTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EndCertifyTime')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
            { name: 'followRecord', index: 'followRecord', width: 180, hidden: common.fieldVisible('FollowRecord') },
            { name: 'followRecordEx', index: 'followRecordEx', width: 180, hidden: true}
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var rowData = $("#table_list").jqGrid('getRowData', id);
                var follow = "";
                var history = "";
                var followrecord = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                if (followRight == "'True'") {
                    follow = "<div class=\"btnexit\" onclick=\"followModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Follow");
                }
                if (historyRight == "'True'") {
                    history = "<div class=\"btnPrice\" onclick=\"historyModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("History");
                }
                followrecord = "<div title=\'" + rowData["followRecord"] + "'>" + rowData["followRecordEx"] + "</div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Follow: follow });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { History: history });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { followRecord: followrecord });
            }
        },
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#AllTruck").bind("click", searchAll);
    $("#Exceeds").bind("click", searchExceeds);
    $("#Future").bind("click", searchFuture);
    $("#Expires").bind("click", searchExpires);
    $("#Exits").bind("click", searchExits);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});