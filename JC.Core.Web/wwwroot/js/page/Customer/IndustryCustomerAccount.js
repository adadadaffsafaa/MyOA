function ExportExcal() {
    var filters = new Object();
    filters.industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    $('#loading').show();
    layer.msg("正在导出.....");
    $.ajax({
        url: '/IndustryCustomerAccount/SelectPayExport',
        data: filters,
        success: function (data) {
            if (data) {
                window.location.href = "/UploadFile/车辆明细.xls";//数据的文件路径
                $('#loading').hide();
            }
        }
    });
}

$("#btnBack").bind("click", function () {
    parent.layer.closeAll();
});

$(document).ready(function () {
    var IndustryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        rownumbers: true,
        multiselect: false,//不显示复选框
        frozen: true,
        url: "/IndustryCustomerAccount/GetSelectPay?IndustryCustomerAccountId=" + IndustryCustomerAccountId,
        colNames: ['车队名', '车牌号', '车载号', '服务起始时间', '服务截止时间', '月份', '服务费/年', '设备费/年', '金额', '备注'],
        colModel: [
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