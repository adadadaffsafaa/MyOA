$(document).ready(function () {
    var carNum = $("#CarNum").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/ExitWebTaskUpdateMoneyHandle/GetBasicInformationDataList?carNum=' + carNum,
        colNames: ['客户名称', '客户类型', "车牌号", '车载号', '所属业务员', '下次缴费时间', '安装费', '服务费', '使用状态'],
        colModel: [
            { name: 'costomerUnit', index: 'costomerUnit', width: 200, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 180, hidden: common.fieldVisible('CostomerType') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            { name: 'installFee', index: 'installFee', width: 120, hidden: common.fieldVisible('InstallFee') },
            { name: 'serviceFee', index: 'serviceFee', width: 120, hidden: common.fieldVisible('ServiceFee') },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
        ]
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});