function getFilters() {
    return {
        BizNo: $("#BizNo").val(),
        ApplicantName: $("#ApplicantName").val(),
        Status: $("#Status").val()
    };
}

function searchData() {
    $("#table_list").jqGrid('setGridParam', {
        postData: getFilters(),
        page: 1
    }).trigger("reloadGrid");
}

$(document).ready(function () {
    $("#btnToggleSearch").click(function () {
        if ($("#SelectDiv").is(":visible")) {
            $("#SelectDiv").hide();
            $("#table_list").setGridHeight($(window).height() * 0.7);
        } else {
            $("#table_list").setGridHeight($(window).height() * 0.6);
            $("#SelectDiv").show();
        }
    });

    $("#btnSearch").click(function () {
        searchData();
    });

    $("#btnAdd").click(function () {
        if (parent.layer) {
            parent.layer.open({
                title: "新装未回款销账-发起",
                offset: 'auto',
                type: 2,
                content: ['/Approval/InstallWriteOff'],
                area: ['70%', '85%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        } else {
            window.location.href = "/Approval/InstallWriteOff";
        }
    });

    var config = {
        title: '新装未回款销账-已发起列表',
        url: '/Approval/GetInstallWriteOffList',
        mtype: "GET",
        datatype: "json",
        postData: getFilters(),
        rowNum: 15,
        height: $(window).height() * 0.7,
        colNames: ['单号', '摘要', '销账原因', '金额', '状态', '申请人', '流程实例', '创建时间'],
        colModel: [
            { name: 'bizNo', index: 'bizNo', width: 150, align: 'center' },
            { name: 'summary', index: 'summary', width: 320, formatter: function (value) { return value ? value.replace(/\n/g, '<br/>') : ''; } },
            { name: 'reason', index: 'reason', width: 200 },
            { name: 'amount', index: 'amount', width: 100, sorttype: "float", align: 'right', formatter: "number" },
            { name: 'status', index: 'status', width: 100, align: 'center' },
            { name: 'applicantName', index: 'applicantName', width: 120, align: 'center' },
            { name: 'processInstanceId', index: 'processInstanceId', width: 180 },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' }
            }
        ],
        gridComplete: function () {
            var ids = $("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < ids.length; i++) {
                var rowData = $("#table_list").jqGrid("getRowData", ids[i]);
                if (rowData.status && rowData.status.indexOf("失败") >= 0) {
                    $("#table_list").jqGrid('setCell', ids[i], 'status', '', { 'color': 'red' });
                }
            }
        }
    };

    JucheapGrid.Load(config);
});


