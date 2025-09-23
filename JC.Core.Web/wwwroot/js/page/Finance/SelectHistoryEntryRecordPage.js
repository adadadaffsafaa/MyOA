var basicInformationId = $("#BasicInformationId").val();

//查看
function selectModel(ID) {
    var rowData = $("#table_list").jqGrid("getRowData", ID);//根据上面的id获得本行的所有数据
    var val = rowData["costType"]; //获得制定列的值 （auditStatus 为colModel的name）
    if (val == "安装费") {
        if (ID != null) {
            parent.layer.open({
                title: "查看新装入账",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/InstallPayment/Select?id=' + ID],
                area: ['95%', '95%'],
                //关闭了后执行我
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            alert("请选择查看的数据！");
        }
    }
    if (val == "服务费") {
        if (ID != null) {
            parent.layer.open({
                title: "查看服务费入账",
                offset: 'auto',
                skin: 'demo-class',
                type: 2,
                content: ['/ServiceFeeRecords/Select?id=' + ID],
                area: ['95%', '95%'],
                //关闭了后执行我
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            alert("请选择查看的数据！");
        }
    }

}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/SelectEntry/GetListWithPager',
        colNames: ['查看', '审核状态', '单位名称', '车牌', '车载号', '安装日期', '入账业务员', '费用类型', '入账金额', '入账时间', '应回款时间', '入账方式', '下次缴费时间', '主键', '新装表Id', '自编号', '隶属车队', '设备名称', '部门ID', '部门名称', '安装业务员ID', '入账业务员ID', '第一签约人ID', '第一签约人', '第一签约时间', '备注'],
        colModel: [
            { name: 'Select', index: 'Select', width: 90, sortable: false },
            { name: 'checkStatus', index: 'checkStatus', width: 80, sortable: false },
            { name: 'costomerUnit', index: 'costomerUnit', width: 200 },
            { name: 'carNum', index: 'carNum', width: 150 },
            { name: 'terminalID', index: 'terminalID', width: 120 },
            {
                name: 'installDate',
                index: 'installDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },

            { name: 'entryBusiness', index: 'entryBusiness', width: 150 },
            { name: 'costType', index: 'costType', width: 100 },
            { name: 'entryAmount', index: 'entryAmount', width: 100 },
            {
                name: 'entryDate',
                index: 'entryDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            {
                name: 'receivablesTime',
                index: 'receivablesTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ReceivablesTime')
            },
            { name: 'entryType', index: 'entryType', width: 100 },
            {
                name: 'nextTimePayDate',
                index: 'nextTimePayDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            { name: 'id', index: 'id', width: 100, key: true, hidden: true },
            { name: 'installId', index: 'installId', width: 100, hidden: true },
            { name: 'selfMadeNumber', index: 'selfMadeNumber', width: 100 },
            { name: 'motorCade', index: 'motorCade', width: 100 },
            { name: 'equipmentName', index: 'equipmentName', width: 100 },
            { name: 'departmentId', index: 'departmentId', width: 100, hidden: true },
            { name: 'departmentName', index: 'departmentName', width: 200 },
            { name: 'businessId', index: 'businessId', width: 100, hidden: true },
            { name: 'entryBusinessId', index: 'entryBusinessId', width: 100, hidden: true },
            { name: 'firstSignerId', index: 'firstSignerId', width: 100, hidden: true },
            { name: 'firstSigner', index: 'firstSigner', width: 100 },
            {
                name: 'firstSigningTime',
                index: 'firstSigningTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
            },
            { name: 'remarks', index: 'remarks', width: 200 },
        ],
        gridComplete: function () {
            var ids = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < ids.length; i++) {
                //debugger
                var id = ids[i];
                var aaa = id.split("|");
                var select = "";
                var costType = allRowsInGrid[i].costType;
                //查看
                if ('@ViewBag.Select' == "True" && (costType == "安装费" || costType == "服务费")) {
                    select = "<div onclick=\"selectModel('" + aaa[0] + "')\"  style='color:#337ab7'>查看</div>";
                } else {
                    //动态显示列头
                    $("#table_list").setGridParam().hideCol("Select");
                }

                var rowData = $("#table_list").jqGrid("getRowData", id);//根据上面的id获得本行的所有数据
                jQuery("#table_list").jqGrid('setRowData', ids[i], { Select: select });
            }
            var batchQueryId = $("#BatchQueryId").val();
            $("#BatchQueryId").val("");
            if (!common.isEmpty(batchQueryId))
                common.NotFoundCarNums(batchQueryId);

        },
        postData: {
            basicInformationId: basicInformationId
        }
    };
    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
});