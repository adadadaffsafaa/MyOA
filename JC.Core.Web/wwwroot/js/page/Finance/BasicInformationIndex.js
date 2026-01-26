var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();
var selectRight = $("#SelectRight").val();
var batchAccountRight = $("#BatchAccountRight").val();
var dataLogRight = $("#DataLogRight").val();
var checkRight = $("#CheckRight").val();
var batchCheckRight = $("#BatchCheckRight").val();
var exportExcel = $("#ExportExcel").val();
var chargeRight = $("#ChargeRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
}

if (deleteRight == "'False'") {
    $("#btnDel").hide();
}

if (batchAccountRight == "'False'") {
    $("#btnBatchAccount").hide();
}

if (batchCheckRight == "'False'") {
    $("#btnBatchCheck").hide();
}
if (exportExcel == "'False'") {
    $("#btnUp").hide();
}

function addModel() {
    parent.layer.open({
        title: "添加",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/BasicInformation/Add'],
        shadeClose: true,
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        },
    });
}

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/edit?id=' + id],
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

//查看操作记录
function getDataLog(ID) {
    if (ID != null) {
        parent.layer.open({
            title: "操作记录",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/OperateDataLog/DataLogIndex?modelName=BasicInformation&entityKey=' + ID],
            area: ['60%', '65%'],
        });
    } else {
        layer.msg('请选择查看记录的数据');
    }
}

function addOwnersPhone() {
    var addOwnersPhone = $("#AddOwnersPhoneRight").val();
    if (addOwnersPhone == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        layer.prompt({
            formType: 0,
            value: '',
            title: '请输入车主联系电话',
            btn: ['确定', '取消'], //按钮，
            btnAlign: 'c'
        }, function (value, index) {
            layer.close(index);
            var ownerPhone = value; // 获取输入框的值
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/BasicInformation/addOwnersPhone',	//这是后端接口的url
                data: { ids: idsArray, ownerPhone: ownerPhone},
                success: function (data) {
                    if (data) {
                        layer.msg("补充完成");
                        $("#table_list").trigger("reloadGrid");
                    }
                },
            });
        }
        );
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function batchEdit() {
    var batchEdit = $("#BatchEdit").val();
    if (batchEdit == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        $.ajax({
            url: "/BasicInformation/BatchEdit",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(batchEditDatas.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "批量编辑",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/BasicInformation/AddEdit'],
                        area: ['70%', '75%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#Remarks").val(res.remarks);
                            a.find("#Ids").val(res.ids);
                        },
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function batchCheck() {
    var batchCheckDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchCheckDatas.Len > 0 && batchCheckDatas.Data.length > 0) {
        parent.layer.confirm("确认要操作这" + batchCheckDatas.Len + "条数据？", function () {
            var btn = $("#btnBatchCheck");
            btn.button('loading');
            $.ajax({
                url: "/BasicInformation/BatchCheck",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(batchCheckDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res != "ok" && res != "no") {
                        parent.layer.msg("操作失败：" + res, { icon: 2 });
                    }
                    else if (res == "ok") {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败", { icon: 2 });
                    }
                }
            });
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function check(id, status) {
    if (status == "审核") {
        selectCheck(id);
    } else {
        cancelCheck(common.GetSelected(id));
    }
}

function selectCheck(id) {
    if (id != null) {
        parent.layer.open({
            title: "审核",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/EditCheck?id=' + id],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要审核的数据");
    }
}

function cancelCheck(arr) {
    parent.layer.confirm("确认要取消审核这条数据？", function () {
        $.ajax({
            url: "/BasicInformation/CancelCheck",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(arr.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (res != "ok" && res != "no") {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                }
                else if (res == "ok") {
                    parent.layer.msg("操作成功", { icon: 1 });
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg("操作失败", { icon: 2 });
                }
            }
        });
    });
}

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/select?id=' + id],
            area: ['50%', '90%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function Exprot() { //导出
    //debugger;
    var ImportExcel = $("#ImportExcel").val();
    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.CostomerUnit = $("#CostomerUnit").val();
    filters.CostomerType = $("#CostomerTypeName").val();
    filters.BusinessId = $("#BusinessId").val();
    filters.BelongingBusinessId = $("#BelongingBusinessId").val();
    filters.StartInstallDate = $("#StartInstallDate").val();
    filters.EndInstallDate = $("#EndInstallDate").val();
    filters.StartNextTimePayDate = $("#StartNextTimePayDate").val();
    filters.EndNextTimePayDate = $("#EndNextTimePayDate").val();
    filters.PlatformType = $("#PlatformTypeName").val();
    filters.FirstSignerId = $("#FirstSignerId").val();
    filters.DepartmentId = $("#DepartmentId").val();
    filters.PaymentMode = $("#PaymentModeName").val();
    filters.UseState = $("#UseStateName").val();
    filters.IsOnAccount = $("#IsOnAccount").val();
    filters.InstallId = $("#InstallId").val();
    filters.StartEntryDate = $("#StartEntryDate").val();
    filters.EndEntryDate = $("#EndEntryDate").val();
    filters.TerminalID = $("#TerminalID").val();
    filters.CheckStatus = $("#CheckStatus").val();
    filters.CarType = $("#CarTypeName").val();
    filters.DebtSituation = $("#DebtSituation").val();

    filters.Field = $("#Field").val();
    filters.Separator = $("#Separator").val();
    filters.Content = $("#Content").val();
    if (!common.isEmpty(filters.Field) && !common.isEmpty(filters.Separator) && !common.isEmpty(filters.Content)) {
        filters.CheckStatus = $("#BatchCheckStatus").val();
    }

    if (ImportExcel == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                url: '/BasicInformation/ImportExcel',
                data: filters,
                success: function (result) {
                    $('#loading').hide();
                    if (result.success) {
                        // 新文件名
                        const newFileName = '基础资料';

                        // 发起fetch请求获取文件
                        fetch(result.fileUrl)
                            .then(response => response.blob())
                            .then(blob => {
                                // 创建一个下载链接
                                const url = window.URL.createObjectURL(blob);
                                const a = document.createElement('a');
                                a.href = url;
                                a.download = newFileName;

                                // 模拟点击下载链接
                                a.click();

                                // 释放URL对象
                                window.URL.revokeObjectURL(url);
                            })
                            .catch(error => {
                                console.error('下载文件时出错:', error);
                            });
                    } else {
                        layer.msg(result.message);
                    }
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            alert("无数据，无法导出！");
        }
    } else {
        layer.msg("没有导出权限，请联系管理员...");
    }
}

function delData() {
    XPage.DelData("/BasicInformation/Delete");
}

function batchAccount() {
    var batchAccountDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchAccountDatas.Len > 0 && batchAccountDatas.Data.length > 0) {
        parent.layer.confirm("确认要操作这" + batchAccountDatas.Len + "条数据？", function () {
            var btn = $("#btnBatchAccount");
            btn.button('loading');
            $.ajax({
                url: "/InstallBatchAccount/BatchAccount",
                type: "POST",
                dataType: "json",
                data: JSON.stringify(batchAccountDatas.Data),
                contentType: "application/json, charset=utf-8",
                success: function (res) {
                    btn.button('reset');
                    if (res != "ok" && res != "no") {
                        parent.layer.msg("操作失败：" + res, { icon: 2 });
                    }
                    else if (res == "ok") {
                        parent.layer.msg("操作成功", { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        parent.layer.msg("操作失败", { icon: 2 });
                    }
                }
            });
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

function charge(id) {

    if (id != null) {
        parent.layer.open({
            title: "收费",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/Charge?id=' + id],
            area: ['50%', '55%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择数据");
    }
}

$('#CostomerType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=客户类型',
        dataType: 'json'
    }
});

$("#CostomerType").on("change", function (e) {
    var costomerType = $(this).val();
    if (costomerType != "" && costomerType != null) {
        $("#CostomerTypeName").val($("#CostomerType").select2("data")[0].text);
    }
    else {
        $("#CostomerTypeName").val("");
    }
});

$('#BusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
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

$('#StartNextTimePayDate').datetimepicker({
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

$('#EndNextTimePayDate').datetimepicker({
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

$('#StartEntryDate').datetimepicker({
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

$('#EndEntryDate').datetimepicker({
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

$('#PlatformType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=平台名称',
        dataType: 'json'
    }
});

$("#PlatformType").on("change", function (e) {
    var platformType = $(this).val();
    if (platformType != "" && platformType != null) {
        $("#PlatformTypeName").val($("#PlatformType").select2("data")[0].text);
    }
    else {
        $("#PlatformTypeName").val("");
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

$('#DepartmentId').select2({
    placeholder: "",
    ajax: {
        url: '/Department/GetDepartments',
        dataType: 'json'
    }
});

$('#PaymentMode').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=缴费方式',
        dataType: 'json'
    }
});

$("#PaymentMode").on("change", function (e) {
    var paymentMode = $(this).val();
    if (paymentMode != "" && paymentMode != null) {
        $("#PaymentModeName").val($("#PaymentMode").select2("data")[0].text);
    }
    else {
        $("#PaymentModeName").val("");
    }
});

$('#InstallationMode').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=安装模式',
        dataType: 'json'
    }
});

$("#InstallationMode").on("change", function (e) {
    var installationMode = $(this).val();
    if (installationMode != "" && installationMode != null) {
        $("#InstallationModeName").val($("#InstallationMode").select2("data")[0].text);
    }
    else {
        $("#InstallationModeName").val("");
    }
});

$('#CarType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=车类型',
        dataType: 'json'
    }
});

$("#CarType").on("change", function (e) {
    var carType = $(this).val();
    if (carType != "" && carType != null) {
        $("#CarTypeName").val($("#CarType").select2("data")[0].text);
    }
    else {
        $("#CarTypeName").val("");
    }
});

$('#UseState').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=使用状态',
        dataType: 'json'
    }
});

$("#UseState").on("change", function (e) {
    var useState = $(this).val();
    if (useState != "" && useState != null) {
        $("#UseStateName").val($("#UseState").select2("data")[0].text);
    }
    else {
        $("#UseStateName").val("");
    }
});

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$("#btnSearch").click(function (e) {
    searchData("");
});

function searchData(uploadFilesIds) {
    var json = getJsonData(uploadFilesIds);

    XPage.Search(json);
    common.calculateSum('BasicInformation', json);
    document.getElementById("Select").click();
}

function getJsonData(uploadFilesIds) {
    var json = {
        CarNum: $("#CarNum").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        BusinessId: $("#BusinessId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
        PlatformType: $("#PlatformTypeName").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartEntryDate: $("#StartEntryDate").val(),
        EndEntryDate: $("#EndEntryDate").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        DepartmentId: $("#DepartmentId").val(),
        PaymentMode: $("#PaymentModeName").val(),
        UseState: $("#UseStateName").val(),
        IsOnAccount: $("#IsOnAccount").val(),
        InstallId: $("#InstallId").val(),
        TerminalID: $("#TerminalID").val(),
        InstallationMode: $("#InstallationModeName").val(),
        CarType: $("#CarTypeName").val(),
        DebtSituation: $("#DebtSituation").val(),
        UploadFilesIds: uploadFilesIds,
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };

    return json;
}


function BatchQueryCalculateSum(json) {
    common.calculateSum('BasicInformation', json);
}

$(document).ready(function () {
    common.getField('BasicInformation');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rowList: [10, 15, 20, 25, 30, 40, 50, 500],
        url: '/BasicInformation/GetListWithPager',
        colNames: ['操作', '收费状态', '安装模式', '车类型', '客户单位名称', '数据来源', '是否挂账', '车牌号', '车载号', '安装日期', '安装业务员', '入账业务员', '所属业务员', '第一签约人', '主键', '部门ID', '业务员ID', '第一签约人ID', '创建者', '更新人', '更新时间', '添加时间', '第二车牌号', '自编号', '客户类型', 'SIM 卡号', '车架号', '隶属车队', '设备名称', '部门', '第一签约时间', '平台名称', '服务费', '累计欠款', '服务费单位', '缴费方式', '安装费', '上次缴费时间', '下次缴费时间', '证明最后服务时间', '最后入账时间', '使用状态', '退网/暂停时间', '车主联系方式', '市场费', '变更内容'],
        colModel: [
            { name: 'All', index: 'All', width: 150, frozen: false, sortable: false },
           /* { name: 'Charge', index: 'Charge', width: 80, frozen: false, sortable: false },*/
            { name: 'chargeStatus', index: 'chargeStatus', width: 80, hidden: true, frozen: false, sortable: false },
            /*{ name: 'DataLog', index: 'DataLog', width: 70, frozen: true, sortable: false },*/
            { name: 'installationMode', index: 'installationMode', width: 80, frozen: false },
            { name: 'carType', index: 'carType', width: 80, frozen: false },
            { name: 'costomerUnit', index: 'costomerUnit', width: 100, frozen: false, hidden: common.fieldVisible('CostomerUnit') },
            {
                name: 'installId', index: 'installId', width: 115,
                formatter: function (cellvalue, options, rowObject) {
                    if (common.isEmpty(cellvalue)) {
                        return "手动录入";
                    } else {

                        return '新装结单';
                        
                    }
                },
                frozen: false
            },
            {
                name: 'isOnAccount', index: 'isOnAccount', width: 90,
                formatter: function (cellvalue, options, rowObject) {
                    if (cellvalue == true) {
                        return "已挂账";
                    } else {
                        return '未挂账';
                    }
                },
                frozen: false,
                hidden: common.fieldVisible('IsOnAccount')
            },
            { name: 'carNum', index: 'carNum', width: 80, hidden: common.fieldVisible('CarNum'), frozen: false },
            { name: 'terminalID', index: 'terminalID', width: 150, hidden: common.fieldVisible('TerminalID') },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallDate')
            },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business') },
            { name: 'entryBusiness', index: 'entryBusiness', width: 100, hidden: common.fieldVisible('EntryBusiness') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 100 },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner') },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
            { name: 'departmentId', index: 'businessId', width: 60, hidden: true },
            { name: 'businessId', index: 'businessId', width: 60, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 60, hidden: true },
            { name: 'creator', index: 'creator', width: 60, hidden: true },
            { name: 'updater', index: 'updater', width: 60, hidden: true },
            {
                name: 'updateTime',
                index: 'updateTime',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: true
            },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: true
            },
            { name: 'secondCarNum', index: 'secondCarNum', width: 120, hidden: common.fieldVisible('SecondCarNum') },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 120, hidden: common.fieldVisible('SelfMadeNumber') },
            { name: 'costomerType', index: 'costomerType', width: 260, hidden: common.fieldVisible('CostomerType') },
            { name: 'simID', index: 'simID', width: 120, hidden: common.fieldVisible('SimID') },
            { name: 'frameNumber', index: 'frameNumber', width: 160, hidden: common.fieldVisible('FrameNumber') },
            { name: 'motorCade', index: 'motorCade', width: 160, hidden: common.fieldVisible('MotorCade') },
            { name: 'equipmentName', index: 'equipmentName', width: 160, hidden: common.fieldVisible('EquipmentName') },
            { name: 'departmentName', index: 'departmentName', width: 200, hidden: common.fieldVisible('DepartmentName') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'platformType', index: 'platformType', width: 160, hidden: common.fieldVisible('PlatformType') },
            { name: 'serviceFee', index: 'serviceFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('ServiceFee') },
            { name: 'accumulatedArrears', index: 'accumulatedArrears', width: 80, align: 'right', formatter: "number", hidden: false },
            { name: 'serviceFeeUnit', index: 'serviceFeeUnit', width: 100, hidden: common.fieldVisible('ServiceFeeUnit') },
            { name: 'paymentMode', index: 'paymentMode', width: 100, hidden: common.fieldVisible('PaymentMode') },
            { name: 'installFee', index: 'installFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('InstallFee') },
            {
                name: 'thisTimePayDate',
                index: 'thisTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ThisTimePayDate')
            },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NextTimePayDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 130,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastPayDate')
            },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState') },
            {
                name: 'useStateDate',
                index: 'useStateDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('UseStateDate')
            },
            { name: 'contactMode', index: 'contactMode', width: 160, hidden: common.fieldVisible('ContactMode') },
            { name: 'marketFee', index: 'marketFee', width: 80, sorttype: "float", align: 'right', formatter: "number", hidden: common.fieldVisible('MarketFee') },
            { name: 'modifiedContents', index: 'modifiedContents', width: 400, hidden: common.fieldVisible('ModifiedContents') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var checkStatus = allRowsInGrid[i].checkStatus;
                var chargeStatus = allRowsInGrid[i].chargeStatus;
                var all = "";
                var datalog = "";
                var charge = "";

                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                /*if (chargeRight == "'True'") {
                    if (chargeStatus == "不收费" || checkStatus == "" || checkStatus == undefined)
                        charge = "<div style='text-align: center;'><a onclick=\"charge('" + id + "')\" style='color:#ed5565;'>" + chargeStatus + "</a></div>";
                    else
                        charge = "<div style='text-align: center;'><a onclick=\"charge('" + id + "')\">" + chargeStatus + "</a></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Charge");
                }*/
                all +="<div style='text-align: center;'>"
                if (selectRight == "'True'") {
                    all += "<a onclick=\"selectModel('" + id[0] + "')\" style='color:#337ab7'>查看</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }

                if (editRight == "'True'") {
                    all += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-left:25px'>编辑</a>";
                } else {
                    $("#table_list").setGridParam().hideCol("Edit");
                }
                all += "</div>"

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });
                jQuery("#table_list").jqGrid('setRowData', id, { Charge: charge });
                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
               
            }
            var batchQueryId = $("#BatchQueryId").val();
            var field = $("#Field").val();
            $("#BatchQueryId").val("");
            if (!common.isEmpty(batchQueryId)) {
                if (field == "ID") {
                    common.NotFoundTerminalId(batchQueryId);
                } else {
                    common.NotFoundCarNums(batchQueryId);
                }
            }
        },
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");

    common.calculateSum('BasicInformation', getJsonData(""));
});

//回调函数
//批量查询车牌号时会回调这个方法，提示未发现的车牌号
function SetBatchQueryData(json) {
    $("#BatchQueryId").val(json.BatchQueryId);
    $("#Field").val(json.Field);
    $("#Separator").val(json.Separator);
    $("#BatchCheckStatus").val(json.CheckStatus);
    $("#Content").val(json.Content);
}

//导入
function Upload() {
    $("#btnUpload1").show();
    $("#btnUpload").hide();
    var height = $(window).height();
    var width = $(window).width();
    var htmlValue = '<div class="loading_masker" style="height:' + height + 'px;width:' + width + 'px;position:fixed;top:0px;left:0px;text-align:center;verticle-align:middle;"><img style="margin-top:400px;" src="https://hf.egongli.net/js/plugins/layer/skin/default/loading-0.gif"><div>';
    $("#aaa").append(htmlValue);

    var fileUpload = $("#input-b9").get(0);
    var files = fileUpload.files;
    var data = new FormData();
    for (var i = 0; i < files.length; i++) {
        data.append(files[i].name, files[i]);
    }

    $.ajax({
        type: "POST",
        url: "/BasicInformation/UploadFiles",
        contentType: false,
        processData: false,
        data: data,
        success: function (message) {
            var str1 = message.indexOf("-ids:");
            var result = "";

            if (str1 != -1) { // 存在-ids字样说明是导入成功了，需要切割除两个字段，第一个字段result是本次导入的基础资料id，第二个字段message是用于展示给业务员看的
                let index = message.indexOf("-ids:");
                result = message.substr(index + 5, message.length);

                message = message.substr(0, index);
            }
            alert(message);
            //console.log("返回的信息：" + message);
            $("#btnUpload").show();
            $("#btnUpload1").hide();
            var str = message.indexOf("导入成功");
            if (str != -1) {
                searchData(result);
            }
        },
        error: function () {
            //debugger
            $("#btnUpload").show();
            $("#btnUpload1").hide();
            alert("文件上传错误");
        }
    });
}