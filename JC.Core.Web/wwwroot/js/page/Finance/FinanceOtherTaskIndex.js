var handleRight = $("#HandleRight").val();
var selectRight = $("#SelectRight").val();
var dataLogRight = $("#DataLogRight").val();
var importExcelRight = $("#ImportExcelRight").val();

if (importExcelRight == "'False'") {
    $("#btnInpor").hide();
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

$('#EntryBusinessId').select2({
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

$('#InstallationMode').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=安装模式',
        dataType: 'json'
    }
});

$("#InstallationMode").on("change", function (e) {
    var useState = $(this).val();
    if (useState != "" && useState != null) {
        $("#InstallationModeName").val($("#InstallationMode").select2("data")[0].text);
    }
    else {
        $("#InstallationModeName").val("");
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

function selectModel1(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: '50px',
            skin: 'demo-class',
            type: 2,
            content: ['/FinanceOtherTask/Select?id=' + id],
            area: ['90%', '45%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function selectModel(id,Ishide) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: '50px',
            skin: 'demo-class',
            type: 2,
            content: ['/FinanceOtherTask/Select?id=' + id + '&IsHide=' + Ishide],
            area: ['90%', '45%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function selectBasics(carNum) {
    if (carNum != null) {
        parent.layer.open({
            title: "查看基础资料",
            offset: '370px',
            shade: 0,
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/SelectBasics?carNum=' + carNum],
            area: ['90%', '45%'],
            closeBtn: 1,
            end: function () {
                $("table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}


function handle(id) {
    var arr = common.GetSelected(id);
    parent.layer.confirm("确认要处理这条数据？",  function () {
        $.ajax({
            url: "/FinanceOtherTask/Handle",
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

function edit(carNum,id) {
    if (carNum != null) {
        parent.layer.open({
            title: "编辑基础资料",
            offset: '350px',
            shade:0,
            skin: 'demo-class',
            type: 2,
            content: ['/BasicInformation/ShowEdit?carNum=' + carNum + '&OtherTaskid=' + id],
            area: ['90%', '45%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }           
        });
        //parent.layer.closeAll();
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

function cancelHandle(id) {
    var arr = common.GetSelected(id);
    parent.layer.confirm("确认要取消处理这条数据？", function () {
        $.ajax({
            url: "/FinanceOtherTask/CancelHandle",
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

//导出
function Exprot() {
    var filters = getJsonData();
    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/FinanceOtherTask/ImportExcel',
            data: filters,
            success: function (data) {
                if (data) {
                    window.location.href = "/UploadFile/其他任务资料.xls";//数据的文件路径
                    $('#loading').hide();
                }
            }
        });
    } else {
        alert("无数据，无法导出！");
    }
}

function searchData() {
    XPage.Search(getJsonData());
    document.getElementById("Select").click();
}

function getJsonData() {
    var json = {
        CarNum: $("#CarNum").val(),
        CostomerUnit: $("#CostomerUnit").val(),
        CostomerType: $("#CostomerTypeName").val(),
        BusinessId: $("#BusinessId").val(),
        EntryBusinessId: $("#EntryBusinessId").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartInstallDate: $("#StartInstallDate").val(),
        EndInstallDate: $("#EndInstallDate").val(),
        DepartmentId: $("#DepartmentId").val(),
        PaymentMode: $("#PaymentModeName").val(),
        UseState: $("#UseStateName").val(),
        InstallationMode: $("#InstallationModeName").val(),
        HandleStatus: $("#HandleStatus").val(),
        Field: "",
        Separator: "",
        Content: ""
    };

    return json;
}

$(document).ready(function () {
    common.getField('FinanceOtherTask');
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/FinanceOtherTask/GetListWithPager',
        colNames: ['查看', '处理', '处理状态', '操作记录', '安装模式', '客户名称', '车牌号', '主键', '新装表Id', '部门Id', '安装业务员ID', '入账业务员ID', '第一签约人ID', '车载号', '安装日期', '安装业务员', '入账业务员', '第一签约人', '下次缴费时间', '车架号', '使用状态', '第二车牌号', '自编号', '客户类型', 'SIM 卡号','隶属车队', '设备名称',  '部门名称', '第一签约时间', '平台类型', '服务费', '服务费单位', '缴费方式', '安装费', '上次缴费时间', '最后入账时间',  '退网/暂停时间', '车主联系方式', '市场费', '备注'],
        colModel: [
            { name: 'Select', index: 'Select', width: 50, frozen: true, sortable: false },
            { name: 'Handle', index: 'Handle', width: 70, frozen: true, sortable: false },
            {
                name: 'handleStatus', index: 'handleStatus', width: 80, frozen: true, sortable: false,
                formatter: function (value, options, row) {
                    if (value == "已处理") {
                        return "已处理";
                    } else {
                        return '未处理'; 
                    }
                }
            },
            { name: 'DataLog', index: 'DataLog', width: 70, frozen: true, sortable: false },
            { name: 'installationMode', index: 'installationMode', width: 80, frozen: true },
            { name: 'costomerUnit', index: 'costomerUnit', width: 100, frozen: true },
            { name: 'carNum', index: 'carNum', width: 80, frozen: true },
            { name: 'id', index: 'id', width: 100, key: true, hidden: true },
            { name: 'installId', index: 'installId', width: 100, hidden: true },
            { name: 'departmentId', index: 'departmentId', width: 100, hidden: true },
            { name: 'businessId', index: 'businessId', width: 100, hidden: true },
            { name: 'entryBusinessId', index: 'entryBusinessId', width: 100, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 100, hidden: true },
            { name: 'terminalID', index: 'terminalID', width: 100, hidden: common.fieldVisible('TerminalID')},
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('Business'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            { name: 'business', index: 'business', width: 100, hidden: common.fieldVisible('Business')},
            { name: 'entryBusiness', index: 'entryBusiness', width: 100, hidden: common.fieldVisible('EntryBusiness') },
            { name: 'firstSigner', index: 'firstSigner', width: 100, hidden: common.fieldVisible('FirstSigner')},
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('NextTimePayDate'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            { name: 'frameNumber', index: 'frameNumber', width: 100, hidden: common.fieldVisible('FrameNumber') },
            { name: 'useState', index: 'useState', width: 100, hidden: common.fieldVisible('UseState')},
            { name: 'secondCarNum', index: 'secondCarNum', width: 100, hidden: common.fieldVisible('SecondCarNum')},
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 80, hidden: common.fieldVisible('SelfMadeNumber')},
            { name: 'costomerType', index: 'costomerType', width: 100, hidden: common.fieldVisible('CostomerType')},
            { name: 'simID', index: 'simID', width: 100, hidden: common.fieldVisible('SimID')},
            { name: 'motorCade', index: 'motorCade', width: 100, hidden: common.fieldVisible('MotorCade')},
            { name: 'equipmentName', index: 'equipmentName', width: 100, hidden: common.fieldVisible('EquipmentName')},
            { name: 'departmentName', index: 'departmentName', width: 100, hidden: common.fieldVisible('DepartmentName')},
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('FirstSigningTime'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            { name: 'platformType', index: 'platformType', width: 100, hidden: common.fieldVisible('PlatformType')},
            { name: 'serviceFee', index: 'serviceFee', width: 100, hidden: common.fieldVisible('ServiceFee')},
            { name: 'serviceFeeUnit', index: 'serviceFeeUnit', width: 100, hidden: common.fieldVisible('ServiceFeeUnit')},
            { name: 'paymentMode', index: 'paymentMode', width: 100, hidden: common.fieldVisible('PaymentMode') },
            { name: 'installFee', index: 'installFee', width: 100, hidden: common.fieldVisible('InstallFee')},
            {
                name: 'thisTimePayDate',
                index: 'thisTimePayDate',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('ThisTimePayDate'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            {
                name: 'lastPayDate',
                index: 'lastPayDate',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('LastPayDate'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            {
                name: 'useStateDate',
                index: 'useStateDate',
                width: 100,
                formatter: "date",
                hidden: common.fieldVisible('UseStateDate'),
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            { name: 'contactMode', index: 'contactMode', width: 100, hidden: common.fieldVisible('ContactMode')},
            { name: 'marketFee', index: 'marketFee', width: 100, hidden: common.fieldVisible('MarketFee')},
            { name: 'remarks', index: 'remarks', width: 100, hidden: common.fieldVisible('Remarks') }
        ],
        gridComplete: function () {
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (i = 0; i < allRowsInGrid.length; i++) {
                var id = allRowsInGrid[i].id;
                var carNum = allRowsInGrid[i].carNum;
                var handleStatus = allRowsInGrid[i].handleStatus;
                var select = "";
                var handle = "";
                var datalog = "";
                var Ishide = "true";
                if (selectRight == "'True'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id + "','" + Ishide + "');selectBasics('" + carNum + "') \"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }
                if (handleRight == "'True'") {
                    if (handleStatus == "未处理" || handleStatus == "")
                        handle = "<div style='text-align: center;'><a onclick=\"selectModel1('" + id + "');edit('" + carNum + "','" + id + "')\" style='color:#ed5565;'>处理</a></div>";
                    else
                        handle = "<div style='text-align: center;'><a onclick=\"cancelHandle('" + id + "')\" style='color:#337ab7;'>取消处理</a></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("handleStatus");
                }
                if (dataLogRight == "'True'") {
                    datalog = "<div class=\"btnPrice\" onclick=\"getDataLog('" + id + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("DataLog");
                }
                jQuery("#table_list").jqGrid('setRowData', id, { Select: select });
                jQuery("#table_list").jqGrid('setRowData', id, { Handle: handle });
                jQuery("#table_list").jqGrid('setRowData', id, { DataLog: datalog });

                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(id, false, { height: 55 });
            }
        },
    };
    JucheapGrid.Load(config);

    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
});

