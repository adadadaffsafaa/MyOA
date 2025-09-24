var customerUnit = $("#CustomerUnit").val();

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

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/CustomerArchives/GetListWithPager',
        colNames: ['操作', '合同数量', '客户单位', '车辆数', '总回款', '总欠款', '服务费欠款', '安装费欠款', '合同开始时间', '合同结束时间', '客户分类', '客户级别', '客户类型', '负责人姓名', '负责人电话', '负责人职务', '第一签约人', '第一签约时间', '所属业务员', '地址'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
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

                var auditAction = "<div style='text-align: center;'>";
                auditAction += "<a onclick=\"selectModel('" + id[0] + "')\" style='color:#337ab7'>查看</a>";
                auditAction += "<a onclick=\"viewContracts('" + id[0] + "')\" style='color:#28a745;margin-left:25px'>" + viewContractsName + "</a>";
                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }
        },
        postData: {
            customerUnit: customerUnit
        }
    };
    JucheapGrid.Load(config);

    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});