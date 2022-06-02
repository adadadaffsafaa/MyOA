var addRight = $("#AddRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
}

function addModel() {
    parent.layer.open({
        title: "添加",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/Add'],
        shadeClose: true,
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/CustomerArchives/GetListWithPager',
        colNames: ['客户单位', '所属集团'],
        colModel: [
            { name: 'customerUnit', index: 'customerUnit', width: 120, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'memberShipGroup', index: 'memberShipGroup', width: 120, hidden: common.fieldVisible('MemberShipGroup') },
        ],
        gridComplete: function () {
        },
    };
    JucheapGrid.Load(config);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});