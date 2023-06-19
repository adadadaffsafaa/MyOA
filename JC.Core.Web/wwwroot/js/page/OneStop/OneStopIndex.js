var selectRight = $("#SelectRight").val();
var editRight = $("#EditRight").val();
var deleteRight = $("#DeleteRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#BelongsPersonId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#EntryPersonId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#StartPurchaseDate').datetimepicker({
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

$('#EndPurchaseDate').datetimepicker({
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

$('#StartExpireDate').datetimepicker({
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

$('#EndExpireDate').datetimepicker({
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

function searchData() {
    $("#IsOnAbnormalEntryCount").val("false");
    $("#WillExpire").val("false");
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        CarNum: $("#CarNum").val(),
        EntryType: $("#EntryType").val(),
        StartPurchaseDate: $("#StartPurchaseDate").val(),
        EndPurchaseDate: $("#EndPurchaseDate").val(),
        ServiceTypes: $("#ServiceTypes").val(),
        BelongsPersonId: $("#BelongsPersonId").val(),
        EntryPersonId: $("#EntryPersonId").val(),
        StartExpireDate: $("#StartExpireDate").val(),
        EndExpireDate: $("#EndExpireDate").val(),
        RecordedState: $("#RecordedState").val(),
        WillExpire: $("#WillExpire").val(),
        IsOnAbnormalEntryCount: $("#IsOnAbnormalEntryCount").val(),
    };
}

$("#btnWillExpire").click(function () {
    $("#WillExpire").val("true");
    $("#IsOnAbnormalEntryCount").val("false");
    var json = filterJson();
    XPage.Search(json);
});

$("#btnAbnormalEntry").click(function () {
    $("#IsOnAbnormalEntryCount").val("true");
    $("#WillExpire").val("false");
    var json = filterJson();
    XPage.Search(json);
});

$("#btnRecorded").click(function () {
    parent.layer.open({
        title: "选择一站式类型",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/OneStop/OneStopType'],
        area: ['35%', '38%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

$("#btnBatchRecorded").click(function () {
    parent.layer.open({
        title: "选择一站式批量入账类型",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/OneStop/OneStopBatchRecordedType'],
        area: ['30%', '28%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
});

function selectModel(id, serviceTypes) {
    if (id != null) {
        var url = '/OneStop/SelectOneStopQualificationEntryDetail';
        var titleName = "一站式服务从业资格证入账详情";

        //根据不同的选项进入不同的入账详情页面
        if (serviceTypes == "从业资格证") {
            url = '/OneStop/SelectOneStopQualificationEntryDetail';
            titleName = "一站式服务从业资格证入账详情";

        } else if (serviceTypes == "保险") {
            url = '/OneStop/SelectOneStopInSuranceEntryDetail';
            titleName = "一站式服务保险入账详情";

        } else if (serviceTypes == "年检") {
            url = '/OneStop/SelectOneStopAnnualDetectionEntryDetail';
            titleName = "一站式服务年检入账详情";

        } else if (serviceTypes == "工商营业执照") {
            url = '/OneStop/SelectOneStopBusinessLicenseEntryDetail';
            titleName = "一站式服务工商营业执照入账详情";

        } else if (serviceTypes == "过户") {
            url = '/OneStop/SelectOneStopTransferEntryDetail';
            titleName = "一站式服务过户入账详情";

        } else if (serviceTypes == "年审") {
            url = '/OneStop/SelectOneStopAnnualAuditEntryDetail';
            titleName = "一站式服务年审入账详情";
        }

        parent.layer.open({
            title:  titleName,
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: [url + '?Id=' + id],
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

$("#btnBatchEditRecorded").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;

    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        var serviceTypes = JucheapGrid.GetData().serviceTypes;
        $.ajax({
            type: 'POST',
            url: '/OneStop/GetSelectIsTypeEqual',	//查询该客户下是否已经存在付款申请单
            traditional: true,
            data: { ids: idsArray, serviceTypes: serviceTypes },
            dataType: 'json',
            success: function (res) {
                if (res) {
                   /* var url = '/OneStop/OneStopQualificationEntryEdit';
                    var titleName = "一站式服务从业资格证批量重新入账";
*/
                    //根据不同的选项进入不同的入账详情页面
                   /* if (serviceTypes == "从业资格证") {
                        url = '/OneStop/OneStopQualificationEntryEdit';
                        titleName = "一站式服务从业资格证批量重新入账";

                    } else */if (serviceTypes == "保险") {
                        url = '/OneStop/OneStopInSuranceEntryBatchEdit';
                        titleName = "一站式服务保险批量重新入账";

                    } /*else if (serviceTypes == "年检") {
                        url = '/OneStop/OneStopAnnualDetectionEntryEdit';
                        titleName = "一站式服务年检批量重新入账";

                    } else if (serviceTypes == "工商营业执照") {
                        url = '/OneStop/OneStopBusinessLicenseEntryEdit';
                        titleName = "一站式服务工商营业执照批量重新入账";

                    } else if (serviceTypes == "过户") {
                        url = '/OneStop/OneStopTransferEntryEdit';
                        titleName = "一站式服务过户批量重新入账";

                    }*/ else if (serviceTypes == "年审") {
                        url = '/OneStop/OneStopAnnualAuditEntryBatchEdit';
                        titleName = "一站式服务年审批量重新入账";
                    }

                    parent.layer.open({
                        title: titleName,
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: [url + '?ids=' + idsArray],
                        area: ['90%', '85%'],
                        closeBtn: 1,
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                } else {
                    parent.layer.alert("请选择一站式类型相同的数据！");
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
});

function editModel(id, serviceTypes) {
    if (id != null) {
        var url = '/OneStop/OneStopQualificationEntryEdit';
        var titleName = "一站式服务从业资格证入账重新入账";

        //根据不同的选项进入不同的入账详情页面
        if (serviceTypes == "从业资格证") {
            url = '/OneStop/OneStopQualificationEntryEdit';
            titleName = "一站式服务从业资格证入账重新入账";

        } else if (serviceTypes == "保险") {
            url = '/OneStop/OneStopInSuranceEntryEdit';
            titleName = "一站式服务保险入账重新入账";

        } else if (serviceTypes == "年检") {
            url = '/OneStop/OneStopAnnualDetectionEntryEdit';
            titleName = "一站式服务年检入账重新入账";

        } else if (serviceTypes == "工商营业执照") {
            url = '/OneStop/OneStopBusinessLicenseEntryEdit';
            titleName = "一站式服务工商营业执照入账重新入账";

        } else if (serviceTypes == "过户") {
            url = '/OneStop/OneStopTransferEntryEdit';
            titleName = "一站式服务过户入账重新入账";

        } else if (serviceTypes == "年审") {
            url = '/OneStop/OneStopAnnualAuditEntryEdit';
            titleName = "一站式服务年审入账重新入账";
        }

        parent.layer.open({
            title: titleName,
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: [url + '?Id=' + id],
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

function deleteModel(id, serviceTypes,carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除车牌号/姓名为" + carNum + "的数据", {
        title: ['审核操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/OneStop/OneStopDelete',	//这是后端接口的url
            data: { id: id, serviceTypes: serviceTypes },
            success: function (data) {
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                }
            },
        });
    })
}
function followStates() {

    $.ajax({
        url: "/OneStop/GetWillExpireSum",    //请求的url地址
        dataType: "json",   //返回格式为json
        async: true,//请求是否异步，默认为异步，这也是ajax重要特性
        type: "GET",   //请求方式
        success: function (req) {
            $("#willExpireSum").text(req);
        },
    });
}
$(document).ready(function () {

    followStates();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/OneStop/GetListWithPager',
        colNames: ['操作', '入账状态', "总金额", '服务类型', '车牌号/姓名', '金额', '入账金额', '所属人', '入账方式', '下单人', '实际收款人', '购买时间', '到期时间', '入账审核状态备注', "入账异常车辆数（退回）"],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 180, frozen: false, sortable: false },
            { name: 'recordedState', index: 'recordedState', width: 140, hidden: common.fieldVisible('RecordedState') },
            { name: 'totalMoney', index: 'totalMoney', width: 180, hidden: common.fieldVisible('TotalMoney'), hidden: true },
            { name: 'serviceTypes', index: 'serviceTypes', width: 100, hidden: common.fieldVisible('ServiceTypes') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'money', index: 'money', width: 70, hidden: common.fieldVisible('Money') },
            { name: 'entryMoney', index: 'entryMoney', width: 70, hidden: common.fieldVisible('EntryMoney') },
            { name: 'belongsPerson', index: 'belongsPerson', width: 100, hidden: common.fieldVisible('BelongsPerson') },
            { name: 'entryType', index: 'entryType', width: 120, hidden: common.fieldVisible('EntryType') },
            { name: 'entryPerson', index: 'entryPerson', width: 120, hidden: common.fieldVisible('EntryPerson') },
            { name: 'realityCollectionPeople', index: 'realityCollectionPeople', width: 100, hidden: common.fieldVisible('RealityCollectionPeople') },
            {
                name: 'purchaseDate',
                index: 'purchaseDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('PurchaseDate')
            },
            {
                name: 'expireDate',
                index: 'expireDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ExpireDate')
            },
            { name: 'entryAuditStateRemarks', index: 'entryAuditStateRemarks', width: 350, hidden: common.fieldVisible('EentryAuditStateRemarks') },
            { name: 'abnormalEntryCount', index: 'abnormalEntryCount', width: 350, hidden: common.fieldVisible('TotalCar'), hidden: true },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            var totalMoney = 0;
            var abnormalEntryCount = 0;
            if (dataIDs.length > 0) {
                totalMoney = allRowsInGrid[0].totalMoney;
                abnormalEntryCount = allRowsInGrid[0].abnormalEntryCount;
            }
            $("#TotalMoney").text(totalMoney);
            $("#AbnormalEntryCount").text(abnormalEntryCount);

            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var serviceTypes = allRowsInGrid[i].serviceTypes;
                var carNum = allRowsInGrid[i].carNum;
                var recordedState = allRowsInGrid[i].recordedState;
               
                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (selectRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + id + "','" + serviceTypes + "')\" style='color:#337ab7'>查看</a>";
                }
                if (editRight == "'True'" && recordedState != "已审核") {
                    auditAction += "<a onclick=\"editModel('" + id + "','" + serviceTypes + "')\" style='color:#337ab7;margin-left:20px'>重新入账</a>";
                }
                if (deleteRight == "'True'" && recordedState != "已审核") {
                    auditAction += "<a onclick=\"deleteModel('" + id + "','" + serviceTypes + "','" + carNum + "')\" style='color:#337ab7;margin-left:20px'>删除</a>";
                }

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