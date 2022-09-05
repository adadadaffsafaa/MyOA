var selectRight = $("#SelectRight").val();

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
    };
    XPage.Search(json);
}

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerAccount/SelectPay?IndustryCustomerAccountId=' + id],
            area: ['75%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerAccount/Edit?id=' + id],
            area: ['75%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function entryModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "入账",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerAccount/entry?id=' + id],
            area: ['75%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        rownumbers: true,
        frozen: true,
        url: '/IndustryCustomerAccount/GetListWithPager',
        colNames: ['查看付款申请', '编辑', '入账', '客户全称', '车辆数', '应收金额(元)','所属集团', '客户类型', '第一签约人', '第一签约时间', '所属人'],
        colModel: [
            { name: 'Select', index: 'Select', width: 110, frozen: true, sortable: false },
            { name: 'Edit', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'Entry', index: 'Entry', width: 50, sortable: false, frozen: true },
            { name: 'customerUnit', index: 'customerUnit', width: 120, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carCount', index: 'carCount', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'money', index: 'money', width: 120, hidden: common.fieldVisible('Money') },
            { name: 'memberShipGroup', index: 'memberShipGroup', width: 120, hidden: common.fieldVisible('MemberShipGroup') },
            { name: 'customerType', index: 'customerType', width: 120, hidden: common.fieldVisible('CustomerType') },
            { name: 'firstSigner', index: 'firstSigner', width: 120, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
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
                var select = "";
                var edit = "";
                var entry = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
                if (selectRight == "'True'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                edit = "<div class=\"btnPrice\" onclick=\"editModel('" + id[0] + "')\"></div>";
                entry = "<div class=\"btnPrice\" onclick=\"entryModel('" + id[0] + "')\"></div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Entry: entry });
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