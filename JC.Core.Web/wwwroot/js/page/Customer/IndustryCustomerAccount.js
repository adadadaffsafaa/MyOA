var amountReceivable = 0;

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

$('#EntryTime').datetimepicker({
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

$('#EntryBusiness').select2({
    placeholder: "入账业务员",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

function editCar() {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();

    if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if (common.isEmpty(businessContacts)) {
        layer.msg("业务联系人不能为空");
        return false;
    }

    parent.layer.open({
        title: "查看付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomerAccount/EditDetails?IndustryCustomerAccountId=' + industryCustomerAccountId],
        area: ['75%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
            window.location.reload();
        },
    });
}

function previews(id) {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var feeType = $("#FeeType").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();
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
    } else if (industryCustomerAccountId != null) {
        parent.layer.open({
            title: "查看付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerAccount/SelectPay?IndustryCustomerAccountId=' + industryCustomerAccountId + '&FeeType=' + feeType + '&Money=' + money + '&BusinessContacts=' + businessContacts],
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

$("#btnSave").bind("click", function () {
    var feeType = $("#FeeType").val();
    var money = $("#Money").val();
    var businessContacts = $("#BusinessContacts").val();
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var amountReceivable = $("#AmountReceivable").val();
    if (money == 0) {
        layer.msg("应收金额不能为0");
        return false;
    } else if (money < 0) {
        layer.msg("应收金额不能小于0");
        return false;
    } else if (common.isEmpty(businessContacts)) {
        layer.msg("业务联系人不能为空");
        return false;
    } else if (amountReceivable != money) {
        layer.msg("应收金额不等于车辆明细金额总和")
        return false;
    }

    parent.layer.open({
        title: "生成付款申请",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/IndustryCustomerAccount/EditPayApply?FeeType=' + feeType + '&Money=' + money + '&BusinessContacts=' + businessContacts + '&IndustryCustomerAccountId=' + industryCustomerAccountId],
        shadeClose: true,
        area: ['45%', '55%'],
        closeBtn: 1,
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
                $("#table_list").trigger("reloadGrid");
            } else {
                parent.layer.msg('保存失败！');
            }
        }
    });
})

$("#btnBack").bind("click", function () {
    parent.layer.closeAll();
})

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