$('#DepartmentId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/Department/GetDepartments',
        dataType: 'json'
    }
});

$('#Business').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        DepartmentId: $("#DepartmentId").val(),
        BusinessId: $("#Business").val(),
        AbnormalType: $("#AbnormalType").val()
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

function selectModel() {
    var row = JucheapGrid.GetData();
    if (row != null) {
        var controllerName = row.costType == "服务费" ? "ServiceFeeRecords" : "InstallPayment";
        parent.layer.open({
            title: "查看详细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/' + controllerName + '/Select?id=' + row.id],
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
    var ImportExcel = $("#ImportExcel").val();

    var filters = new Object();
    filters.CarNum = $("#CarNum").val();
    filters.DepartmentId = $("#DepartmentId").val();
    filters.BusinessId = $("#Business").val();
    filters.AbnormalType = $("#AbnormalType").val();

    if (ImportExcel == "'True'") {
        var o = jQuery("#table_list");
        var rowNum = o.jqGrid('getRowData'); //获取列表行数量
        if (rowNum.length > 0) {
            $('#loading').show();
            layer.msg("正在导出...");
            $.ajax({
                //url: '@Url.Action("ImportExcel", "BasicInformation")',
                url: '/BasicInformation/ImportExcel_Abnormal',
                data: filters,
                success: function (data) {
                    if (data) {
                        window.location.href = "/UploadFile/异常数据.xls";//数据的文件路径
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

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/BasicInformation/GetAbnormalListWithPager',
        colNames: ['查看', '车牌号', '客户单位名称','主键', '新装表Id', '部门ID', '业务员ID', '第一签约人ID','异常类型', '部门', '业务员', '第一签约人', '应收金额', '入账金额', '入账时间', '优惠金额', '优惠月数', '备注'],
        colModel: [
            { name: 'Select', index: 'Select', width: 50, sortable: false, frozen: true },
            { name: 'carNum', index: 'carNum', width: 120, frozen: true },
            { name: 'costomerUnit', index: 'costomerUnit', width: 200, frozen: true },
            { name: 'id', index: 'id', width: 60, key: true, hidden: true },
            { name: 'installId', index: 'installId', width: 60, hidden: true },
            { name: 'departmentId', index: 'businessId', width: 60, hidden: true },
            { name: 'businessId', index: 'businessId', width: 60, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 60, hidden: true },
            {
                name: 'abnormalType', index: 'abnormalType', width: 100,
                formatter: function (cellvalue, options, rowObject) {
                    var AbnormalType = $("#AbnormalType").val();
                    if (!common.isEmpty(AbnormalType))
                        return AbnormalType;
                    else
                        return cellvalue;
                },
            },
            { name: 'departmentName', index: 'departmentName', width: 200 },
            { name: 'business', index: 'business', width: 160 },
            { name: 'firstSigner', index: 'firstSigner', width: 160 },
            { name: 'receivableAmount', index: 'receivableAmount', width: 80, sorttype: "float", align: 'right', formatter: "number" },
            { name: 'entryAmount', index: 'entryAmount', width: 80, sorttype: "float", align: 'right', formatter: "number" },
            {
                name: 'entryDate',
                index: 'entryDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            { name: 'preferentialAmount', index: 'preferentialAmount', width: 80, sorttype: "float", align: 'right', formatter: "number" },
            { name: 'preferentialMonths', index: 'preferentialMonths', width: 80 },
            { name: 'remarks', index: 'remarks', width: 300 }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var select = "";

                if (select == "'select'") {
                    select = "<div class=\"btnPrice\" onclick=\"selectModel('" + id[0] + "')\"></div>";
                } else {
                    $("#table_list").setGridParam().hideCol("Select");
                }

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Select: select });
                //冻结列：setRowData（rowid,data, cssprop）
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
            }
        },
        autoScroll: false,
        shrinkToFit: false
    };
    JucheapGrid.Load(config);
    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);

    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});