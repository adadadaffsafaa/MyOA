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
        colNames: ['操作', '状态', '创建时间', '当前审批阶段', '审批人', '审批意见', '内容', '内容缩写', '原因', '是否可以取消', '所选数据id集'],
        colModel: [
            { name: 'All', index: 'All', width: 200, frozen: false, sortable: false },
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
            { name: 'correlationIdListStr', index: 'correlationIdListStr', width: 80, align: 'right', formatter: "CorrelationIdListStr", hidden: true },
        ],
        gridComplete: function () {
            var ids = $("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < ids.length; i++) {
                var all = "";
                var rowData = $("#table_list").jqGrid("getRowData", ids[i]);
                var processInstanceId = ids[i]; // 使用行的 id，即 processInstanceId

                all += "<div style='text-align: center;'>"
                all += "<a href='javascript:void(0)' onclick='viewTimeline(\"" + processInstanceId + "\")' style='color:#337ab7;'>查看审批流</a>";
                if (rowData.canCancel == "true") {
                    all += "<a href='javascript:void(0)' onclick='deleteModel(\"" + processInstanceId + "\")' style='color:#337ab7; margin-right: 10px;'>删除</a>";
                }
                if (rowData.status == "拒绝") {
                    all += "<a href='javascript:void(0)' onclick='againInitiate(\"" + processInstanceId + "','" + rowData.correlationIdListStr + "','" + rowData.reason + "\")' style='color:#337ab7; margin-right: 10px;'>重新发起</a>";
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
    parent.layer.open({
        title: "审批流轨迹",
        offset: 'auto',
        type: 2,
        content: ['/Approval/ApprovalTimeline?processInstanceId=' + encodeURIComponent(processInstanceId)],
        area: ['80%', '85%'],
        closeBtn: 1
    });
}

function againInitiate(processInstanceId, correlationIdListStr, reason) {
    parent.layer.open({
        title: "重新发起申请",
        offset: 'auto',
        type: 2,
        content: ['/Approval/InstallWriteOffAgainInitiate?processInstanceId=' + processInstanceId + "&correlationIdListStr" + correlationIdListStr + "&reason" + reason],
        area: ['80%', '85%'],
        closeBtn: 1
    });
}

function deleteModel(processInstanceId) {
    if (processInstanceId != null) {
        //弹窗提示信息框
        parent.layer.confirm("是否要删除该条申请数据", {
            title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $.ajax({
                type: 'POST',
                traditional: true,
                url: '/Approval/Delete?processInstanceId=' + processInstanceId,	//这是后端接口的url
                data: { id: id },
                success: function (data) {
                    if (data.success) {
                        layer.msg("删除完成");
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg(data.message);
                    }
                    $("#table_list").trigger("reloadGrid");

                },
            });
        }
        );
    } else {
        parent.layer.alert("请选择要删除的数据");
    }
}