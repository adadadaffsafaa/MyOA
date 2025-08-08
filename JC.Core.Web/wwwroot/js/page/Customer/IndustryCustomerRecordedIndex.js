var selectRight = $("#SelectRight").val();
var entryRight = $("#EntryRight").val();
var cancelEntryRight = $("#CancelEntryRight").val();
var editFiledRight = $("#EditFiledRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#StartEntryTime').datetimepicker({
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

$('#EndEntryTime').datetimepicker({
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

$('#CostomerUnit').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_Customer',
        dataType: 'json'
    }
});

$("#CostomerUnit").on("change", function (e) {
    var customerUnit = $(this).val();
    if (customerUnit != "" && customerUnit != null) {
        $("#CostomerUnitName").val($("#CostomerUnit").select2("data")[0].text);
    } else {
        $("#CostomerUnitName").val("");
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

$('#RealityCollectionPeopleId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#EntryType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes?q=入账方式',
        dataType: 'json'
    }
});

$("#EntryType").on("change", function (e) {
    var entryType = $(this).val();
    if (entryType != "" && entryType != null) {
        $("#EntryTypeName").val($("#EntryType").select2("data")[0].text);
    }
    else {
        $("#EntryTypeName").val("");
    }
});

$("#btnAbnormalEntry").click(function () {
    $("#IsOnAbnormalEntryCount").val("true");
    var json = filterJson();
    XPage.Search(json);
});

function searchData() {
    $("#IsOnAbnormalEntryCount").val("false");
    var json = filterJson();
    XPage.Search(json);
}


//导出
function Exprot() {
    var json = filterJson();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/IndustryCustomerRecorded/ExportExcel',
            data: json,
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '车辆入账单';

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
}

function filterJson() {
    return {
        CostomerUnit: $("#CostomerUnitName").val(),
        PersonalCostomerUnit: $("#PersonalCostomerUnitName").val(),
        CarNum: $("#CarNum").val(),
        EntryAuditState: $("#EntryAuditState").val(),
        EntryBusinessId: $("#EntryBusinessId").val(),
        RealityCollectionPeopleId: $("#RealityCollectionPeopleId").val(),
        StartEntryTime: $("#StartEntryTime").val(),
        EndEntryTime: $("#EndEntryTime").val(),
        DataSourceStr: $("#DataSourceStr").val(),
        EntryType: $("#EntryTypeName").val(),
        IsOnAbnormalEntryCount: $("#IsOnAbnormalEntryCount").val(),
    };
}

//查看操作
function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerRecorded/Select?id=' + id],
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

//编辑操作
function editFiledModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "编辑付款申请",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerRecorded/EditFiled?id=' + id],
            area: ['90%', '80%'],
            closeBtn: 1,
            success: function (data) {
                localStorage.removeItem("arrayIndustryCarRecorded");
            },
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

//删除操作
function deleteModel(id) {
    parent.layer.confirm("是否删除", {
        btn: ['是', '否']
    }, function () {
        if (id != null) {
            $.ajax({
                url: '/IndustryCustomerRecorded/Delete',
                dataType: "json",
                async: true,
                type: "POST",
                data: { id: id },
                success: function (result) {
                    if (result) {
                        parent.layer.msg('删除成功！');
                        searchData();
                    } else {
                        parent.layer.msg('保存失败！');
                    }
                },
            });
        } else {
            parent.layer.alert("请选择你要删除的车辆");
        }
    })
}

//入账操作
function entryModel(id,feeType) {
    if (id != null) {
        parent.layer.open({
            title: feeType+ "入账",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerRecorded/Entry?id=' + id],
            area: ['75%', '85%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            },
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

//取消入账操作
function cancelEntryModel(industryCustomerAccountId, costomerUnit) {
    var industryCustomerAccountId = industryCustomerAccountId;
    if (cancelEntryRight == "'True'") {
        parent.layer.confirm("是否取消入账客户名称为" + costomerUnit + "的数据", {
            title: ['取消入账操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/IndustryCustomerRecorded/CancelEntry',	//这是后端接口的url
                data: { industryCustomerAccountId: industryCustomerAccountId },
                success: function (data) {
                    if (data) {
                        layer.msg("取消入账完成");
                    } else {
                        layer.msg("取消入账失败，可能入账已被审核");
                    }
                    $("#table_list").trigger("reloadGrid");
                },
            });
        }
        )
    } else {
        parent.layer.alert("没有操作权限");
    }
    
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
        url: '/IndustryCustomerRecorded/GetListWithPager',
        colNames: ['操作', '审核状态', '入账来源', '入账方式', '客户全称', '车辆数', '应收金额（元）', '入账业务员/创建人', '实际收款人', '入账时间', '所属集团', "车辆类型", '客户类型', "费用类型", '第一签约人', '第一签约时间', '所属人', "审核状态备注", "入账总金额", "入账总车辆数", "入账异常车辆数（退回）", "行业入账id"],
        colModel: [
            { name: 'All', index: 'All', width: 250, frozen: false, sortable: false },
            { name: 'entryAuditState', index: 'entryAuditState', width: 130, hidden: common.fieldVisible('AuditState') },
            { name: 'dataSourceStr', index: 'dataSourceStr', width: 80, hidden: common.fieldVisible('DataSourceStr') },
            { name: 'entryType', index: 'entryType', width: 80, hidden: common.fieldVisible('EntryType') },
            { name: 'costomerUnit', index: 'costomerUnit', width: 300, hidden: common.fieldVisible('CostomerUnit') },
            { name: 'carCount', index: 'carCount', width: 90, hidden: common.fieldVisible('CarCount') },
            { name: 'receivablesMoney', index: 'receivablesMoney', width: 120, hidden: common.fieldVisible('ReceivablesMoney') },
            { name: 'entryBusiness', index: 'entryBusiness', width: 150, hidden: common.fieldVisible('EntryBusiness') },
            { name: 'realityCollectionPeople', index: 'realityCollectionPeople', width: 150, hidden: common.fieldVisible('realityCollectionPeople') },
            {
                name: 'entryTime',
                index: 'entryTime',
                width: 130,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('EntryTime')
            },
            { name: 'memberShipGroup', index: 'memberShipGroup', width: 130, hidden: common.fieldVisible('MemberShipGroup') },
            { name: 'carType', index: 'carType', width: 130, hidden: common.fieldVisible('CarType') },
            { name: 'costomerType', index: 'costomerType', width: 130, hidden: common.fieldVisible('CostomerType') },
            { name: 'feeType', index: 'feeType', width: 130, hidden: common.fieldVisible('FeeType')},
            { name: 'firstSigner', index: 'firstSigner', width: 130, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 130,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 110, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'entryAuditStateRemarks', index: 'entryAuditStateRemarks', width: 350, hidden: common.fieldVisible('EntryAuditStateRemarks') },
            { name: 'totalMoney', index: 'totalMoney', width: 350, hidden: common.fieldVisible('TotalMoney'), hidden: true },
            { name: 'totalCar', index: 'totalCar', width: 350, hidden: common.fieldVisible('TotalCar'), hidden: true },
            { name: 'abnormalEntryCount', index: 'abnormalEntryCount', width: 350, hidden: common.fieldVisible('TotalCar'), hidden: true },
            { name: 'industryCustomerAccountId', index: 'industryCustomerAccountId', width: 350, hidden: common.fieldVisible('TotalCar'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");

                var totalMoney = 0;
                var totalCar = 0;
                var abnormalEntryCount = 0;
                if (dataIDs.length > 0) {
                    totalMoney = allRowsInGrid[0].totalMoney;
                    totalCar = allRowsInGrid[0].totalCar;
                    abnormalEntryCount = allRowsInGrid[0].abnormalEntryCount;
                }
                $("#TotalMoney").text(totalMoney);
                $("#TotalCar").text(totalCar);
                $("#AbnormalEntryCount").text(abnormalEntryCount);

                var entryAuditState = allRowsInGrid[i].entryAuditState;
                var costomerUnit = allRowsInGrid[i].costomerUnit;
                var feeType = allRowsInGrid[i].feeType;
                var dataSourceStr = allRowsInGrid[i].dataSourceStr;
                var industryCustomerAccountId = allRowsInGrid[i].industryCustomerAccountId;
                var all = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
               
                all += "<div style='text-align: center;'>"
                
                all += "<a onclick=\"selectModel('" + id + "')\" style='color:#337ab7;'>查看付款申请</a>";
                
                if (entryAuditState == "已入账,未审核" && dataSourceStr == "PC") {
                    
                    all += "<a onclick=\"cancelEntryModel('" + industryCustomerAccountId + "','" + costomerUnit +  "')\" style='color:#ed5565; margin-left:25px'>取消入账</a>";

                }
                else if ((entryAuditState == "未入账" || entryAuditState == "退回" )&& dataSourceStr == "PC") {
                   
                    all += "<a onclick=\"entryModel('" + id + "','" + feeType + "')\" style='color:#337ab7;margin-left:15px'>入账</a>";
                    
                }
               /* if (auditState == "已入账,未审核") {
                    if (selectRight == "'True'") {
                        all += "<a onclick=\"editFiledModel('" + id + "')\" style='color:#337ab7;margin-left:15px;display: none;'>编辑</a>";
                    } else {
                        $("#table_list").setGridParam().hideCol("Select");
                    }
                }*/
                if (entryAuditState == "未入账" || entryAuditState == "退回" && dataSourceStr == "PC"){
                    
                    all += "<a onclick=\"editFiledModel('" + id + "')\" style='color:#337ab7;margin-left:15px'>编辑</a>";
                    all += "<a onclick=\"deleteModel('" + id + "')\" style='color:#337ab7;margin-left:15px'>删除</a>";
                    
                }
                all += "</div>"

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { All: all });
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