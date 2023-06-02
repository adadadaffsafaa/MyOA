$(document).ready(function () {
    var id = $("#id").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/TechnicalServiceCommission/SelectDate?id=' + id,
        colNames: ['设备名称', '设备数量', '设备提成'],
        colModel: [
            { name: 'equipmentName', index: 'equipmentName', width: 200, hidden: common.fieldVisible('EquipmentName') },
            { name: 'equipmentNum', index: 'equipmentNum', width: 200, hidden: common.fieldVisible('EquipmentNum') },
            { name: 'equipmentCommission', index: 'equipmentCommission', width: 200, hidden: common.fieldVisible('EquipmentCommission') },
        ],
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
});