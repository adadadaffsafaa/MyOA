
function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
    };
}

$(document).ready(function () {
    var id = $("#OneStopInSuranceId").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/InSurance/GteOneStopinSuranceCarData?Id=' + id,
        colNames: ['车牌号', '车载号', '购买保险种类数', '总保费', "返点总金额", "支出总金额", "总利润"],
        colModel: [
            { name: 'carNum', index: 'carNum', width: 150, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            { name: 'purchaseSuranceNum', index: 'purchaseSuranceNum', width: 200, hidden: common.fieldVisible('PurchaseSuranceNum') },
            { name: 'inSuranceTotalFees', index: 'inSuranceTotalFees', width: 150, hidden: common.fieldVisible('InSuranceTotalFees') },
            { name: 'commissionOneMoney', index: 'commissionOneMoney', width: 150, hidden: common.fieldVisible('CommissionOneMoney') },
            { name: 'commissionTwoMoney', index: 'commissionTwoMoney', width: 150, hidden: common.fieldVisible('CommissionTwoMoney') },
            { name: 'profit', index: 'profit', width: 150, hidden: common.fieldVisible('Profit') },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
            }
        },
        subGrid: true, // (1)开启子表格支持
        subGridRowExpanded: function (id, row_id) {  // (2)子表格容器的id和需要展开子表格的行id，将传入此事件函数
            var table_id;
            table_id = id + "_t";   // (3)根据subgrid_id定义对应的子表格的table的id  

            var pager_id;
            pager_id = id + "_pgr"  // (5)根据subgrid_id定义对应的子表格的pager的id  

            // (6)动态添加子报表的table和pager   
            $("#" + id).html("<table id='" + table_id + "' class='scroll'></table><div id='" + pager_id + "' class='scroll'></div>");

            // (7)创建jqGrid对象   
            $("#" + table_id).jqGrid({
                rownumbers: false,  //隐藏序列号
                rownumWidth: 50,　　//序号列宽
                url: "/InSurance/GteOneStopinSuranceTypeData?id=" + row_id ,  // (7)子表格数据对应的url，注意传入的contact.id参数
                datatype: "json",
                colNames: ['保险种类', '保单金额', '返点比例', '返点金额', '支出比例', '支出金额', '利润'],
                colModel: [
                    { name: 'inSuranceTypes', index: 'inSuranceTypes', width: 230, hidden: common.fieldVisible('InSuranceTypes') },
                    { name: 'inSuranceFees', index: 'inSuranceFees', width: 130, hidden: common.fieldVisible('InSuranceFees') },
                    { name: 'commissionOneRatio', index: 'commissionOneRatio', width: 130, hidden: common.fieldVisible('CommissionOneRatio') },
                    { name: 'commissionOneMoney', index: 'commissionOneMoney', width: 130, hidden: common.fieldVisible('CommissionOneMoney') },
                    { name: 'commissionTwoRatio', index: 'commissionTwoRatio', width: 130, hidden: common.fieldVisible('CommissionTwoRatio') },
                    { name: 'commissionTwoMoney', index: 'commissionTwoMoney', width: 130, hidden: common.fieldVisible('CommissionTwoMoney') },
                    { name: 'profit', index: 'profit', width: 130, hidden: common.fieldVisible('Profit') },
                ],
                styleUI: 'Bootstrap',
                prmNames: { search: "search" },
                pager: pager_id,
                viewrecords: true,
                height: "100%",
                rowNum: 5
            });
        }
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});