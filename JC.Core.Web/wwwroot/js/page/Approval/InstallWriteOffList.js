function getFilters() {
    return {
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
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/Approval/GetInstallWriteOffList?BizType=NEW_INSTALL_UNPAID_WRITROFF',
        colNames: ['操作', '状态', '创建时间', '当前审批阶段', '审批人', '审批意见', '内容', '内容缩写', '原因', '是否可以取消'],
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
            { name: 'currentStepName', index: 'currentStepName', width: 120, align: 'CurrentStepName' },
            { name: 'currentAssignees', index: 'currentAssignees', width: 120, align: 'CurrentAssignees' },
            { name: 'approveComment', index: 'approveComment', width: 200, align: 'ApproveComment' },
            { name: 'summary', index: 'summary', width: 180, sortable: false, hidden: common.fieldVisible('Summary') },
            { name: 'summaryExt', index: 'summaryExt', width: 180, sortable: false, hidden: true },
            { name: 'reason', index: 'reason', width: 200, align: 'Reason' },
            { name: 'canCancel', index: 'canCancel', width: 80, align: 'right', formatter: "CanCancel", hidden: true },
        ],
        gridComplete: function () {
            var ids = $("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < ids.length; i++) {
                var all = "";
                var rowData = $("#table_list").jqGrid("getRowData", ids[i]);
                var processInstanceId = ids[i]; // 使用行的 id，即 processInstanceId

                all += "<div style='text-align: center;'>"
                all += "<a href='javascript:void(0)' onclick='viewTimeline(\"" + processInstanceId + "\")' style='color:#337ab7; margin-right: 10px;'>查看审批流</a>";
                if (rowData.canCancel == "true") {
                    all += "<a href='javascript:void(0)' style='color:#337ab7'>删除</a>";
                }
                all += "</div>"

                var summary = "<div title=\'" + rowData["summary"] + "'>" + rowData["summaryExt"] + "</div>";

                jQuery("#table_list").jqGrid('setRowData', ids[i], { All: all });
                jQuery("#table_list").jqGrid('setRowData', ids[i], { summary: summary });
            }
        }
    };

    JucheapGrid.Load(config);

    $("#btnSearch").bind("click", searchData);
    $("#table_list").setGridHeight($(window).height() * 0.7);
    //冻结列
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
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