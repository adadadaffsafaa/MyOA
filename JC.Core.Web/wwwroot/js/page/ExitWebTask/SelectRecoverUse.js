
$(document).ready(function () {
    var batchPlaceOrderId = $("#BatchPlaceOrderId").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/ExitWebTask/SelectData?batchPlaceOrderId=' + batchPlaceOrderId,
        colNames: ['处理状态', '任务类型', '变更前客户名称', '变更后客户名称', '客户类型', "变更前车牌号", "变更后车牌号", '车载号', '变更前所属业务员', '变更后所属业务员', '变更前车类型', '变更后车类型', '车主', '车主联系方式', '使用状态'],
        colModel: [
            { name: 'handleState', index: 'handleState', width: 100, hidden: common.fieldVisible('HandleState') },
            { name: 'taskType', index: 'taskType', width: 120, hidden: common.fieldVisible('TaskType') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 230, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'changeCostomerUnit', index: 'changeCostomerUnit', width: 250, hidden: common.fieldVisible('ChangeCostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 150, hidden: common.fieldVisible('CostomerType') },
            { name: 'carNum', index: 'carNum', width: 150, hidden: common.fieldVisible('CarNum') },
            { name: 'changeCarNum', index: 'changeCarNum', width: 150, hidden: common.fieldVisible('ChangeCarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 150, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'changeBelongingBusiness', index: 'changeBelongingBusiness', width: 150, hidden: common.fieldVisible('ChangeBelongingBusiness') },
            { name: 'carType', index: 'carType', width: 180, hidden: common.fieldVisible('CarType') },
            { name: 'changeCarType', index: 'changeCarType', width: 180, hidden: common.fieldVisible('ChangeCarType') },
            { name: 'owners', index: 'owners', width: 180, hidden: common.fieldVisible('Owners') },
            { name: 'ownersContact', index: 'ownersContact', width: 180, hidden: common.fieldVisible('OwnersContact') },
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