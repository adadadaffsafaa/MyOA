function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ProveNumber: $("#ProveNumber").val(),
        BatchPlaceAnOrderId: $("#BatchPlaceAnOrderId").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//查看详情操作方法
function selectModel(id) {
    parent.layer.open({
        title: "查看GPS入网证明详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/GpsRenewalProve/SelectDetail?id=' + id],
        area: ['50%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$(document).ready(function () {
    var batchPlaceAnOrderId = $("#BatchPlaceAnOrderId").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/GpsRenewalProve/GetGpsRenewalProveList?batchPlaceAnOrderId=' + batchPlaceAnOrderId,
        colNames: ['操作', '打印处理状态', '货运处理状态', '是否作废', '电子档生成状态', '回款状态', '证明编号', '金额', '车牌号', '车载号', '业主/车主', '车载终端型号', '交通运输部公告批次', '生产厂家', '入网时间', '最后上线时间', '服务有效期开始时间', '服务有效期结束时间', '备注（证明打印）', '备注（系统展示）'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 100, frozen: false, sortable: false },
            { name: 'printedHandleState', index: 'printedHandleState', width: 110, hidden: common.fieldVisible('PrintedHandleState') },
            { name: 'freightHandleState', index: 'freightHandleState', width: 110, hidden: common.fieldVisible('FreightHandleState') },
            { name: 'isInvalidatedStr', index: 'isInvalidatedStr', width: 80, hidden: common.fieldVisible('IsInvalidatedStr') },
            { name: 'generatedState', index: 'generatedState', width: 120, hidden: common.fieldVisible('GeneratedState') },
            { name: 'paymentState', index: 'paymentState', width: 80, hidden: common.fieldVisible('PaymentState') },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'money', index: 'money', width: 80, hidden: common.fieldVisible('Money') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carOwner', index: 'carOwner', width: 250, hidden: common.fieldVisible('CarOwner') },
            { name: 'vehicleTerminalModel', index: 'vehicleTerminalModel', width: 120, hidden: common.fieldVisible('VehicleTerminalModel') },
            { name: 'produceFactory', index: 'produceFactory', width: 250, hidden: common.fieldVisible('ProduceFactory') },
            { name: 'announcementBatch', index: 'announcementBatch', width: 150, hidden: common.fieldVisible('AnnouncementBatch') },
            {
                name: 'networkAccessDate',
                index: 'networkAccessDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NetworkAccessDate')
            },
            {
                name: 'lastOnlineDate',
                index: 'lastOnlineDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastOnlineDate')
            },
            {
                name: 'serveValidStartDate',
                index: 'serveValidStartDate',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidStartDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'proveRemarks', index: 'proveRemarks', width: 400, hidden: common.fieldVisible('ProveRemarks') },
            { name: 'remarks', index: 'remarks', width: 400, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"selectModel('" + dataIDs[i] + "')\" style='color:#337ab7'>查看</a>";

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