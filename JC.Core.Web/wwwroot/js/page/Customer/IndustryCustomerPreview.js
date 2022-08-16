$(document).ready(function () {
    $("#fontCustomerUnit").text($("#CustomerUnit").val());
    $("#fontNowTime").text($("#NowTime").val());
    $("#fontNowTimeYear").text($("#NowTimeYear").val());
    $("#fontAllMoney").text($("#AllMoney").val());
    $("#fontFeeType").text($("#FeeType").val());
    $("#fontBusinessContacts").text($("#BusinessContacts").val());
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: "/IndustryCustomer/GetCarPayEdit",
        colNames: ['序号', '编辑', '删除', '车队名', '车牌号', '车载号', '服务起始时间', '服务截止时间', '月份', '服务费/年', '设备费/年', '金额', '备注'],
        colModel: [
            { name: 'serialNumber', index: 'serialNumber', width: 80, hidden: common.fieldVisible('SerialNumber') },
            { name: 'Edit', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'Deletes', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'motorCade', index: 'motorCade', width: 120, hidden: common.fieldVisible('MotorCade') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'serviceBeginTimeEx', index: 'serviceBeginTimeEx', width: 120, hidden: common.fieldVisible('ServiceBeginTimeEx') },
            { name: 'serviceEndTimeEx', index: 'serviceEndTimeEx', width: 120, hidden: common.fieldVisible('ServiceEndTimeEx') },
            { name: 'month', index: 'month', width: 70, hidden: common.fieldVisible('Month') },
            { name: 'serviceFee', index: 'serviceFee', width: 120, hidden: common.fieldVisible('ServiceFee') },
            { name: 'installFee', index: 'installFee', width: 120, hidden: common.fieldVisible('InstallFee') },
            { name: 'money', index: 'money', width: 120, hidden: common.fieldVisible('Money') },
            { name: 'remarks', index: 'remarks', width: 120, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var edit = "";
                var deletes = "";
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });//将行对齐
                edit = "<div class=\"btnPrice\" onclick=\"editModel('" + id[0] + "')\"></div>";
                deletes = "<div class=\"btnPrice\" onclick=\"editDelete('" + id[0] + "')\"></div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Deletes: deletes });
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