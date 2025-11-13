var addRight = $("#AddRight").val();
var deleteRight = $("#DeleteRight").val();
var editRight = $("#EditRight").val();
var partFieldEditRight = $("#PartFieldEditRight").val();
var selectRight = $("#SelectRight").val();
var batchEditRight = $("#BatchEditRight").val();
var exportRight = $("#ExportRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
}

if (deleteRight == "'False'") {
    $("#btnDel").hide();
}

$('#StartFirstSigningTime').datetimepicker({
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

$('#EndFirstSigningTime').datetimepicker({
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

$('#ContractStartDate').datetimepicker({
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

$('#ContractExpireDate').datetimepicker({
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

$('#CustomerType').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypesCustomer?a=客户类型',
        dataType: 'json'
    }
});

$("#CustomerType").on("change", function (e) {
    var customerType = $(this).val();
    if (customerType != "" && customerType != null) {
        $("#CustomerTypeName").val($("#CustomerType").select2("data")[0].text);
    } else {
        $("#CustomerTypeName").val("");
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

$('#MemberShipGroup').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypesCustomer?a=所属集团',
        dataType: 'json'
    }
});

$("#MemberShipGroup").on("change", function (e) {
    var memberShipGroup = $(this).val();
    if (memberShipGroup != "" && memberShipGroup != null) {
        $("#MemberShipGroupName").val($("#MemberShipGroup").select2("data")[0].text);
    } else {
        $("#MemberShipGroupName").val("");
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

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/CustomerArchives/edit?id=' + id],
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

function partFieldEditModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "编辑",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/CustomerArchives/PartFieldEdit?id=' + id],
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

//批量操作方法
function batchEditModel() {
    if (batchEditRight == "'False'") {
        layer.msg("没有操作权限,需要请联系管理员！");
        return false;
    }
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        layer.open({
            title: "批量编辑",
            type: 2,
            area: ['90%', '90%'],
            content: ['/CustomerArchives/BatchEdit'],
            btn: ['保存', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();
                customerType = res["CustomerType"];
                belongingBusiness = res["BelongingBusiness"];
                belongingBusinessId = res["BelongingBusinessId"];
                firstSigningTime = res["FirstSigningTime"];
                contractStartDate = res["ContractStartDate"];
                contractExpireDate = res["ContractExpireDate"];
                firstSigner = res["FirstSigner"];
                firstSignerId = res["FirstSignerId"];
                customerLevelStr = res["CustomerLevelStr"];
                isIntentionStr = res["IsIntentionStr"];

                if (res["CustomerType"] == "" && res["BelongingBusiness"] == "" && res["FirstSigningTime"] == "" && res["ContractStartDate"] == "" && res["ContractExpireDate"] == "" && res["FirstSigner"] == "" && res["CustomerLevelStr"] == "" && res["IsIntentionStr"] == "") {
                    layer.msg("不能全都为空");
                    return false;
                } else {
                    $.ajax({
                        type: 'POST',
                        url: '/CustomerArchives/BatchEditData',	//这是后端接口的url
                        data: {
                            idArrayStr: JSON.stringify(batchEditDatas.Data), customerType: customerType,
                            belongingBusiness: belongingBusiness, belongingBusinessId: belongingBusinessId,
                            firstSigningTime: firstSigningTime, firstSigner: firstSigner,
                            contractStartDate: contractStartDate, contractExpireDate: contractExpireDate,
                            firstSignerId: firstSignerId, customerLevelStr: customerLevelStr,
                            isIntentionStr: isIntentionStr
                        },
                        dataType: 'json',
                        success: function (res) {
                            if (res) {
                                layer.msg("编辑完成");
                                //最后关闭弹出层
                                layer.close(index);
                                $("#table_list").trigger("reloadGrid");
                            } else {
                                layer.msg("编辑失败");
                                return false;
                            }
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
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

function batchSelectModel() {
    layer.open({
        title: "批量查询",
        type: 2,
        area: ['30%', '65%'],
        content: ['/CustomerArchives/BatchQuery'],
        btn: ['查询', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            var res = window["layui-layer-iframe" + index].callbackdata();
            var field = res["Field"];
            var separator = res["Separator"];
            var content = res["Content"];
            //去掉空格,换行，tab键，标点符号
            content = content.replace(/[\s\.\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。《》？——！@=·~``……：”‘]/g, '');
            $("#Content").val(content);

            var json = {
                Field: field,
                Separator: separator,
                Content: content
            };

            XPage.Search(json);

            //最后关闭弹出层
            layer.close(index);
        },
        cancel: function () {
            //右上角关闭回调
        }
    });
};

function exportModel() {
    var filters = new Object();
    filters.CustomerUnit = $("#CustomerUnit").val();
    filters.CustomerType = $("#CustomerTypeName").val();
    filters.MemberShipGroup = $("#MemberShipGroupName").val();
    filters.BelongingBusinessId = $("#BelongingBusinessId").val();
    filters.FirstSignerId = $("#FirstSignerId").val();
    filters.StartFirstSigningTime = $("#StartFirstSigningTime").val();
    filters.EndFirstSigningTime = $("#EndFirstSigningTime").val();
    filters.ContractStartDate = $("#ContractStartDate").val();
    filters.ContractExpireDate = $("#ContractExpireDate").val();
    filters.IsIntention = $("#IsIntention").val();
    filters.CustomerLevel = $("#CustomerLevel").val();

    filters.Content = $("#Content").val();
    if (exportRight == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                url: '/CustomerArchives/Export',
                data: filters,
                success: function (result) {
                    $('#loading').hide();
                    if (result.success) {
                        // 新文件名
                        const newFileName = '客户档案';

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

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/CustomerArchives/select?id=' + id],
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

function delData() {
    XPage.DelData("/CustomerArchives/Delete");
}

function searchData() {
    var json = {
        CustomerUnit: $("#CustomerUnit").val(),
        CustomerType: $("#CustomerTypeName").val(),
        MemberShipGroup: $("#MemberShipGroupName").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        FirstSignerId: $("#FirstSignerId").val(),
        StartFirstSigningTime: $("#StartFirstSigningTime").val(),
        EndFirstSigningTime: $("#EndFirstSigningTime").val(),
        ContractStartDate: $("#ContractStartDate").val(),
        ContractExpireDate: $("#ContractExpireDate").val(),
        IsIntention: $("#IsIntention").val(),
        CustomerLevel: $("#CustomerLevel").val(),
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

function showCarSumDetail(value) {
    parent.layer.open({
        title: "查看车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/selectBasicInformationPage?customerUnit=' + value + "&&isSelectExpirat=" + false],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

function showServiceExpirationCarDetail(value) {
    parent.layer.open({
        title: "查看服务费欠款资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/selectBasicInformationPage?customerUnit=' + value + "&&isSelectExpirat=" + true],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

function showInstallExpirationCarDetail(value) {
    parent.layer.open({
        title: "查看服务费欠款资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/selectInstallExpirationCarDetailPage?customerUnit=' + value],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 查看合同函数
function viewContracts(customerArchivesId) {
    parent.layer.open({
        title: "查看合同",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/ViewContracts?customerArchivesId=' + customerArchivesId],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 查看附件
function viewAttachments(customerArchivesId) {
    parent.layer.open({
        title: "附件管理",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/AttachmentPage?id=' + customerArchivesId],
        area: ['90%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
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
        colNames: ['操作', '合同数量', '客户单位', '车辆数', '总回款', '总欠款', '服务费欠款', '安装费欠款', '客户分类', '客户级别', '客户类型', '负责人姓名', '负责人电话', '负责人职务', '第一签约人', '第一签约时间', '合同开始时间', '合同结束时间', '所属业务员', '地址'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 220, frozen: false, sortable: false },
            { name: 'arcovenantNum', index: 'arcovenantNum', width: 180, hidden: true },
            { name: 'customerUnit', index: 'customerUnit', width: 180, hidden: common.fieldVisible('CustomerUnit') },
            {
                name: 'carSum',
                index: 'carSum',
                width: 100,
                hidden: common.fieldVisible('CarSum'),
                formatter: function (cellvalue, options, rowObject) {
                    return '<a href="javascript:void(0)" onclick="showCarSumDetail(\'' + rowObject.customerUnit + '\')" style="color: #1E9FFF;text-decoration:underline;">' + cellvalue + '</a>';
                }
            },
            { name: 'allPaymentFee', index: 'allPaymentFee', width: 100, hidden: common.fieldVisible('AllPaymentFee') },
            { name: 'allExpiratFee', index: 'allExpiratFee', width: 100, hidden: common.fieldVisible('AllExpiratFee') },
            {
                name: 'serviceExpirationFee',
                index: 'serviceExpirationFee',
                width: 100,
                hidden: common.fieldVisible('ServiceExpirationFee'),
                formatter: function (cellvalue, options, rowObject) {
                    return '<a href="javascript:void(0)" onclick="showServiceExpirationCarDetail(\'' + rowObject.customerUnit + '\')" style="color: #1E9FFF;text-decoration:underline;">' + cellvalue + '</a>';
                }
            },
            {
                name: 'installExpirationFee',
                index: 'installExpirationFee',
                width: 100,
                hidden: common.fieldVisible('InstallExpirationFee'),
                formatter: function (cellvalue, options, rowObject) {
                    return '<a href="javascript:void(0)" onclick="showInstallExpirationCarDetail(\'' + rowObject.customerUnit + '\')" style="color: #1E9FFF;text-decoration:underline;">' + cellvalue + '</a>';
                }
            },
            { name: 'isIntentionStr', index: 'isIntentionStr', width: 120, hidden: common.fieldVisible('IsIntentionStr') },
            { name: 'customerLevelStr', index: 'customerLevelStr', width: 120, hidden: common.fieldVisible('CustomerLevelStr') },
            { name: 'customerType', index: 'customerType', width: 120, hidden: common.fieldVisible('CustomerType') },
            { name: 'principal', index: 'principal', width: 120, hidden: common.fieldVisible('Principal') },
            { name: 'principalPhone', index: 'principalPhone', width: 120, hidden: common.fieldVisible('PrincipalPhone') },
            { name: 'principalDuty', index: 'principalDuty', width: 120, hidden: common.fieldVisible('PrincipalDuty') },
            { name: 'firstSigner', index: 'firstSigner', width: 120, hidden: common.fieldVisible('FirstSigner') },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('FirstSigningTime')
            },
            {
                name: 'contractStartDate',
                index: 'contractStartDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('contractStartDate')
            },
            {
                name: 'contractExpireDate',
                index: 'contractExpireDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('contractExpireDate')
            },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'address', index: 'address', width: 200, hidden: common.fieldVisible('Address') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var arcovenantNum = allRowsInGrid[i].arcovenantNum;
                var viewContractsName = arcovenantNum > 0 ? "查看合同" : "上传合同";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var auditAction = "";

                auditAction += "<div style='text-align: center;'>";

                if (selectRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + id[0] + "')\" style='color:#337ab7'>查看</a>";
                }

                if (editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-left:15px'>编辑</a>";
                }

                if (partFieldEditRight == "'True'") {
                    auditAction += "<a onclick=\"partFieldEditModel('" + id[0] + "')\" style='color:#337ab7;margin-left:15px'>编辑</a>";
                }

                auditAction += "<a onclick=\"viewContracts('" + id[0] + "')\" style='color:#28a745;margin-left:15px'>" + viewContractsName + "</a>";

                auditAction += "<a onclick=\"viewAttachments('" + id[0] + "')\" style='color:#5cb85c;margin-left:15px'>附件</a>";

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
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