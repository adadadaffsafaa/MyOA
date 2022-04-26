var setCommissionRight = $("#SetCommissionRight").val();
var setNoCommissionRight = $("#SetNoCommissionRight").val();
var exportRight = $("#ExportRight").val();

if (setCommissionRight == "'False'") {
    $("#btnSetCommission").hide();
}

if (exportRight == "'False'") {
    $("#btnExport").hide();
}

$('#BusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#FirstSignerId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#StartInstallDate').datetimepicker({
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

$('#EndInstallDate').datetimepicker({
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

$('#FirstSigningTime').datetimepicker({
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

$('#ReceivablesTime').datetimepicker({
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

$('#StartCollectionDate').datetimepicker({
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

$('#EndCollectionDate').datetimepicker({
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

$('#DepartmentId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/Department/GetDepartments',
        dataType: 'json'
    }
});

function selectModel(id) {
    var row = JucheapGrid.GetData();
    if (row != null) {
        var controllerName = row.costType == "服务费" ? "ServiceFeeRecords" : "InstallPayment";
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/' + controllerName + '/Select?id=' + row.foreignKeysId],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function editModel(id) {
    var Edit = $("#Edit").val();
    if (Edit == "'False'") {
        alert("没有访问权限,需要请联系管理员！");
        return false;
    }
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/Commission/edit?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要编辑的数据");
    }
}

function setCommission() {
    var delDatas = JucheapGrid.GetDataTableDeleteData();
    if (delDatas.Len > 0 && delDatas.Data.length > 0) {
        parent.layer.confirm("确认要操作这" + delDatas.Len + "条数据？", function () {
            $.ajax({
                url: "/Commission/SetCommission",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(delDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    if (res.flag) {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败：" + res.msg, { icon: 2 });
                    }
                }
            });
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function setNoCommission(id) {
    if (id != null) {
        var arr = new Array(1)
        arr[0] = id;
        parent.layer.confirm("确认要设置为未提成？", function () {
            $.ajax({
                url: "/Commission/SetNoCommission",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(arr),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    if (res.flag) {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败：" + res.msg, { icon: 2 });
                    }
                }
            });
        });
    }
}

function exportExcel() {
    var json = getJsonData();
    var startCollectionDate = $("#StartCollectionDate").val();
    var endCollectionDate = $("#EndCollectionDate").val();
    if (common.isEmpty(startCollectionDate)) {
        layer.msg("开始收款时间不能为空");
        return false;
    }
    if (common.isEmpty(endCollectionDate)) {
        layer.msg("截止收款时间不能为空");
        return false;
    }
    var tableList = jQuery("#table_list");
    var rows = tableList.jqGrid('getRowData');
    if (rows.length > 0) {
        $('#loading').show();
        layer.msg("正在导出");
        $.ajax({
            url: "/Commission/Export",
            type: "POST",
            dataType: "json",
            data: json,
            success: function (res) {
                if (res) {
                    window.location.href = "/UploadFile/" + startCollectionDate + "至" + endCollectionDate + "提成.xls";
                    $('#loading').hide();
                }
            }
        });
    } else {
        alert("无数据，无法导出！");
    }
}

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function searchData() {
    var json = getJsonData();
    XPage.Search(json);
    common.calculateSum('Commission', json);
    document.getElementById("Select").click();
}

function BatchQueryCalculateSum(json) {
    common.calculateSum('Commission', json);
}

function getJsonData() {
    var json = {
        CostomerUnit: $("#CostomerUnit").val(),
        CarNum: $("#CarNum").val(),
        BusinessId: $("#BusinessId").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        FirstSigningTime: $("#FirstSigningTime").val(),
        ReceivablesTime: $("#ReceivablesTime").val(),
        StartCollectionDate: $("#StartCollectionDate").val(),
        EndCollectionDate: $("#EndCollectionDate").val(),
        DepartmentId: $("#DepartmentId").val(),
        CostType: $("#CostType").val(),
        IsCommission: $("#IsCommission").val(),
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };

    return json;
}

$(document).ready(function () {
    common.getField('Commission');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/Commission/GetListWithPager',
        colNames: ['查看', '编辑', '设置未提成', '提成状态', '费用类型', '单位名称', '车牌号', '安装日期', '业务员', '第一签约人', '主键', '外键Id', '部门ID', '业务员ID', '第一签约人ID', '部门', '第一签约时间', '应回款时间', '收款时间', '入账金额', '提成金额', '扣款金额', '部门经费', '市场费', '提成点数', '剩余提成金额', '扣款原因', '备注'],
        colModel: [
            { name: 'Select', index: 'Select', width: 50, sortable: false, frozen: true },
            { name: 'Cancel', index: 'Cancel', width: 60, sortable: false, frozen: true },
            { name: 'Edit', index: 'Edit', width: 90, sortable: false, frozen: true },
            {
                name: 'isCommission', index: 'isCommission', width: 90,
                frozen: true,
                formatter: function (cellvalue, options, rowObject) {
                    if (cellvalue == true) {
                        return "已提成";
                    } else {
                        return '未提成';
                    }
                },
                hidden: common.fieldVisible('IsCommission')
            },
            { name: 'costType', index: 'costType', width: 100, hidden: common.fieldVisible('CostType'), frozen: true },
            { name: 'costomerUnit', index: 'costomerUnit', width: 160, hidden: common.fieldVisible('CostomerUnit'), frozen: true },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum'), frozen: true },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
            { name: 'business', index: 'business', width: 160, hidden: common.fieldVisible('Business') },
            { name: 'firstSigner', index: 'firstSigner', width: 160, hidden: common.fieldVisible('FirstSigner') },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
            { name: 'foreignKeysId', index: 'foreignKeysId', width: 60, hidden: true },
            { name: 'departmentId', index: 'departmentId', width: 60, hidden: true },
            { name: 'businessId', index: 'businessId', width: 60, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 60, hidden: true },
            { name: 'departmentName', index: 'departmentName', width: 200, hidden: common.fieldVisible('DepartmentName') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            {
                name: 'receivablesTime',
                index: 'receivablesTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ReceivablesTime')
            },
            {
                name: 'collectionDate',
                index: 'collectionDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('CollectionDate')
            },
            { name: 'entryAmount', index: 'entryAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('EntryAmount') },
            {
                name: 'commissionAmount', index: 'commissionAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('CommissionAmount'),
                formatter: function (cellvalue, options, rowObject) {
                    return "<a onclick=\"updateCommissionAmount('" + rowObject.id + "')\">" + cellvalue + "</a>";
                }
            },
            { name: 'deductionAmount', index: 'deductionAmount', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('DeductionAmount') },
            { name: 'departmentFee', index: 'departmentFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('DepartmentFee') },
            { name: 'marketFee', index: 'marketFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('MarketFee') },
            { name: 'commissionPoint', index: 'commissionPoint', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('CommissionPoint') },
            { name: 'surplusCommissionAmount', index: 'surplusCommissionAmount', width: 100, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('SurplusCommissionAmount') },
            { name: 'deductionReason', index: 'deductionReason', width: 200, hidden: common.fieldVisible('DeductionReason') },
            { name: 'remarks', index: 'remarks', width: 200, hidden: common.fieldVisible('Remarks') }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var select = "";
                var edit = "";
                var cancel = "";
                if (select == "'select'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                cancel = cancel+"<div class=\"btnexit\" onclick=\"editModel('" + id[0] + "')\"></div>";
                if (setNoCommissionRight == "'True'") {
                    edit = "<div class=\"btnexit\" onclick=\"setNoCommission('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Edit");
                }

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Cancel: cancel });
                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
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

    common.calculateSum('Commission', getJsonData());
});

function updateCommissionAmount(id) {
    if (id != null) {
        parent.layer.open({
            title: "更新提成",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/Commission/ShowCommissionAmount?id=' + id],
            area: ['30%', '30%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}