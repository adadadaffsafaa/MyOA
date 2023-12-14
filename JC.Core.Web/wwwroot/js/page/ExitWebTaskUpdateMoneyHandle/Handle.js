function editModel(id) {

    parent.layer.open({
        title: "处理",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/ExitWebTaskUpdateMoneyHandle/Edit?id=' + id],
        area: ['90%', '85%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

$("#btnSave").click(function () {
    var id = $("#Id").val();

    $.ajax({
        url: '/ExitWebTaskUpdateMoneyHandle/UpdateExitWebTask',
        dataType: "json",
        async: true,
        type: "POST",
        data: { id: id },
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function (e) {
    var index = parent.layer.getFrameIndex(window.name); //先得到当前iframe层的索引
    parent.layer.close(index); //再执行关闭
});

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
        colNames: ['操作','客户名称', '客户类型', "车牌号", '车载号', '所属业务员', '下次缴费时间', '安装费', '服务费', '使用状态'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 100, frozen: false, sortable: false },
            { name: 'costomerUnit', index: 'costomerUnit', width: 200, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'costomerType', index: 'costomerType', width: 180, hidden: common.fieldVisible('CostomerType') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            { name: 'serviceFee', index: 'serviceFee', width: 100, hidden: common.fieldVisible('ServiceFee') },
            { name: 'installFee', index: 'installFee', width: 100, hidden: common.fieldVisible('InstallFee') },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"editModel('" + dataIDs[i] + "')\" style='color:#337ab7'>编辑</a>";

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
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