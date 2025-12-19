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
        colNames: ['操作', '状态', '创建时间', '申请人', '当前审批阶段', '审批人', '内容', '原因', '是否可以取消'],
        colModel: [
            { name: 'All', index: 'All', width: 150, frozen: false, sortable: false },
            { name: 'status', index: 'status', width: 80, align: 'Status' },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' }
            },
            { name: 'applicantName', index: 'applicantName', width: 120, align: 'center' },
            { name: 'currentStepName', index: 'currentStepName', width: 120, align: 'CurrentStepName' },
            { name: 'currentAssignees', index: 'currentAssignees', width: 120, align: 'CurrentAssignees' },
            { name: 'summary', index: 'Summary', width: 120, align: 'Summary' },
            { name: 'reason', index: 'reason', width: 120, align: 'Reason' },
            { name: 'canCancel', index: 'canCancel', width: 80, align: 'right', formatter: "CanCancel", hidden: true },
        ],
        gridComplete: function () {
            var ids = $("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < ids.length; i++) {
                var all = "";
                var rowData = $("#table_list").jqGrid("getRowData", ids[i]);
                var processInstanceId = ids[i]; // 使用行的 id，即 processInstanceId

                all += "<div style='text-align: center;'>"
                all += "<a href='javascript:void(0)' onclick='viewTimeline(\"" + processInstanceId + "\")' style='color:#337ab7; margin-right: 10px;'>查看轨迹</a>";
                if (rowData.canCancel == "true") {
                    all += "<a href='javascript:void(0)' style='color:#337ab7'>删除</a>";
                }
                all += "</div>"

                jQuery("#table_list").jqGrid('setRowData', ids[i], { All: all });
            }
        }
    };

    JucheapGrid.Load(config);
});

function viewTimeline(processInstanceId) {
    if (parent.layer) {
        parent.layer.open({
            title: "审批流轨迹",
            offset: 'auto',
            type: 2,
            content: ['/Approval/ApprovalTimeline?processInstanceId=' + encodeURIComponent(processInstanceId)],
            area: ['80%', '85%'],
            closeBtn: 1
        });
    } else {
        window.location.href = "/Approval/ApprovalTimeline?processInstanceId=" + encodeURIComponent(processInstanceId);
    }
}