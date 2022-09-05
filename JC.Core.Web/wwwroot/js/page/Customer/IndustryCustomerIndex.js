var editRight = $("#EditRight").val();

function editModel(ids) {
    var model = jQuery("#table_list").jqGrid('getRowData',ids)
    var carCount = model.carCount;
    if (carCount != 0) {
        if (ids != null) {
            parent.layer.open({
                title: "查看车辆明细",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/IndustryCustomer/Edit?id=' + ids],
                area: ['75%', '95%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            parent.layer.alert("请选择你要查看的车辆");
            $("#table_list").trigger("reloadGrid");
        }
    } else {
        parent.layer.alert("当前客户名下没有车辆");
        $("#table_list").trigger("reloadGrid");
    }
}

$('#StartFirstExpireTime').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#EndFirstExpireTime').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#CustomerUnit').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_Customer',
        dataType: 'json'
    }
});

function searchData() {
    var json = {
        CustomerUnitId: $("#CustomerUnit").val(),
        State: $("#State").val(),
        StartFirstExpireTime: $("#StartFirstExpireTime").val(),
        EndFirstExpireTime: $("#EndFirstExpireTime").val()
    };
    XPage.Search(json);
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        rownumbers: true,
        frozen: true,
        url: '/IndustryCustomer/GetListWithPager',
        colNames: ['查看车辆明细', '客户全称', '车辆数', '最早到期时间', '状态', '所属集团', '客户类型', '第一签约人', '第一签约时间', '所属人'],
        colModel: [
            { name: 'Edit', index: 'Edit', width: 110, frozen: true, sortable: false },
            { name: 'customerUnit', index: 'customerUnit', width: 180, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carCount', index: 'carCount', width: 100, hidden: common.fieldVisible('CarNum') },
            {
                name: 'firstExpireTime',
                index: 'firstExpireTime',
                width: 120,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstExpireTime')
            },
            { name: 'state', index: 'state', width: 100, hidden: common.fieldVisible('State') },
            { name: 'memberShipGroup', index: 'memberShipGroup', width: 180, hidden: common.fieldVisible('MemberShipGroup') },
            { name: 'customerType', index: 'customerType', width: 120, hidden: common.fieldVisible('CustomerType') },
            { name: 'firstSigner', index: 'firstSigner', width: 120, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 120,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var edit = "";
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });//将行对齐
                if (editRight == "'True'") {
                    edit = "<div class=\"btnPrice\" onclick=\"editModel('" + ids + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Edit");
                }
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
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