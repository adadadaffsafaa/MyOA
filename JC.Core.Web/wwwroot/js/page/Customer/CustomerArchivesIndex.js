var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();
var selectRight = $("#SelectRight").val();
var batchAccountRight = $("#BatchAccountRight").val();
var dataLogRight = $("#DataLogRight").val();
var checkRight = $("#CheckRight").val();
var batchCheckRight = $("#BatchCheckRight").val();
var exportExcel = $("#ExportExcel").val();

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

function Exprot() { //导出
    //debugger;
    var ImportExcel = $("#ImportExcel").val();
    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.CostomerUnit = $("#CostomerUnit").val();
    filters.CostomerType = $("#CostomerTypeName").val();
    filters.BusinessId = $("#BusinessId").val();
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
                success: function (data) {
                    if (data) {
                        window.location.href = "/UploadFile/财务基础资料.xls";//数据的文件路径
                        $('#loading').hide();
                    }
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

function searchData() {
    var json = {
        CustomerUnit: $("#CustomerUnit").val(),
        MmeberShipGroup: $("#MmeberShipGroup").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}
$(document).ready(function () {
    common.getField('CustomerArchives');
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

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});