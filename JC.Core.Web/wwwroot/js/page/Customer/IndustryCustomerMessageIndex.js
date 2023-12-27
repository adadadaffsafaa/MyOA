var selectRight = $("#SelectRight").val();
var typeSelectRight = $("#TypeSelectRight").val();

$('#CustomerUnit').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_Customer',
        dataType: 'json'
    }
});

$("#CustomerUnit").on("change", function (e) {
    var customerUnit = $(this).val();
    if (customerUnit != "" && customerUnit != null) {
        $("#CustomerUnitName").val($("#CustomerUnit").select2("data")[0].text);
    } else {
        $("#CustomerUnitName").val("");
    }
});

$('#PersonalCostomerUnit').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_PersonalCustomer',
        dataType: 'json'
    }
});

$("#PersonalCostomerUnit").on("change", function (e) {
    var personalCustomerUnit = $(this).val();
    if (personalCustomerUnit != "" && personalCustomerUnit != null) {
        $("#PersonalCostomerUnitName").val($("#PersonalCostomerUnit").select2("data")[0].text);
    } else {
        $("#PersonalCostomerUnitName").val("");
    }
});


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

function selectModel(id, carType) {
        if (id != null) {
            parent.layer.open({
                title: "查看车辆明细",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/IndustryCustomerMessage/Select?Id=' + id + "&CarType=" + carType],
                area: ['90%', '85%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            parent.layer.alert("请选择要查看的数据");
        }
    
}

function typeSelectModel(id, carType, fromType) {

    if (id != null) {
        parent.layer.open({
            title: "选择收款类型",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerMessage/TypeSelect?Id=' + id + "&CarType=" + carType + "&fromType=" + fromType],
            area: ['30%', '28%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }

}

$("#Iselect").click(function () {
    $("#CarType").val("行业车");
    document.getElementById('Iselect').style.backgroundColor = '#3aa0ff'; //修改按钮颜色
    document.getElementById('Pselect').style.backgroundColor = '#f7f7f7';
    $("#CustomerTd1").show();
    $("#CustomerTd2").show();
    $("#PersonalTd1").hide();
    $("#PersonalTd2").hide();
    var json = filterJson();
    XPage.Search(json);
});

$("#Pselect").click(function () {
    $("#CarType").val("个人车辆");
    document.getElementById('Pselect').style.backgroundColor = '#3aa0ff'; //修改按钮颜色
    document.getElementById('Iselect').style.backgroundColor = '#f7f7f7';
    $("#CustomerTd1").hide();
    $("#CustomerTd2").hide();
    $("#PersonalTd1").show();
    $("#PersonalTd2").show();
    var json = filterJson();
    XPage.Search(json);
});

function searchData() {
    var json = filterJson();
    XPage.Search(json);
}

function filterJson() {
    return {
        CustomerUnit: $("#CustomerUnitName").val(),
        State: $("#State").val(),
        StartFirstExpireTime: $("#StartFirstExpireTime").val(),
        EndFirstExpireTime: $("#EndFirstExpireTime").val(),
        CarType: $("#CarType").val(),
        Field: $("#Field").val,
        Separator: $("#Separator").val,
        Content: $("#Content").val,
        PersonalCostomerUnit: $("#PersonalCostomerUnitName").val(),

    };
}

$(document).ready(function () {


    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/IndustryCustomerMessage/GetListWithPager',
        colNames: ['操作', '客户全称', '车辆数', '最早到期时间', '状态', '所属集团', '客户类型', '第一签约人', '第一签约时间', '所属人'],
        colModel: [
            { name: 'All', index: 'All', width: 250, frozen: false, sortable: false },
            { name: 'customerUnit', index: 'customerUnit', width: 300, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carCount', index: 'carCount', width: 60, hidden: common.fieldVisible('CarCount') },
            {
                name: 'firstExpireTime',
                index: 'firstExpireTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstExpireTime')
            },
            { name: 'state', index: 'state', width: 80, hidden: common.fieldVisible('State') },
            { name: 'memberShipGroup', index: 'memberShipGroup', width: 130, hidden: common.fieldVisible('MemberShipGroup') },
            { name: 'customerType', index: 'customerType', width: 90, hidden: common.fieldVisible('CustomerType') },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
        ], gridComplete: function () {
            var carType = $("#CarType").val();
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var all = "";
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });//将行对齐
                all += "<div style='text-align: center;'>"

                all += "<a onclick=\"selectModel('" + id[0] + "','" + carType + "')\" style='color:#337ab7'>查看</a>";

                all += "<a onclick=\"typeSelectModel('" + id[0] + "','" + carType + "','" + "付款申请单" + "')\" style='color:#337ab7;margin-left:25px'>生成付款申请</a>";

                all += "<a onclick=\"typeSelectModel('" + id[0] + "','" + carType + "','" + "入账单" + "')\" style='color:#337ab7;margin-left:25px'>生成入帐单</a>";

                all += "</div>"
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });

            }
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
