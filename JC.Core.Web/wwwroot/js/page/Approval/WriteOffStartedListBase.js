var WriteOffStartedList = (function () {

    function getFilters() {
        return {
            Status: $("#Status").val()
        };
    }

    function searchData() {
        $("#table_list").jqGrid('setGridParam', {
            postData: getFilters(),
            page: 1
        }).trigger("reloadGrid");
    }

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

    function againInitiate(config, processInstanceId, correlationIdListStr, approveComment, reason, approvalContent) {
        parent.layer.open({
            title: "重新发起申请",
            offset: 'auto',
            type: 2,
            content: [
                config.againUrl +
                '?processInstanceId=' + processInstanceId +
                '&correlationIdListStr=' + encodeURIComponent(correlationIdListStr) +
                '&approveComment=' + encodeURIComponent(approveComment) +
                '&reason=' + encodeURIComponent(reason) +
                '&approvalContent=' + encodeURIComponent(approvalContent)
            ],
            area: ['80%', '85%'],
            closeBtn: 1
        });
    }

    function deleteModel(processInstanceId) {
        if (!processInstanceId) {
            parent.layer.alert("请选择要删除的数据");
            return;
        }

        parent.layer.confirm("是否要删除该条申请数据", {
            title: ['删除操作', 'font-size:11px;background:#62A1DD'],
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            window.$('#loading').show();
            $.ajax({
                type: 'POST',
                url: '/Approval/Delete?processInstanceId=' + processInstanceId,
                success: function (data) {
                    window.$('#loading').hide();
                    layer.msg(data.success ? "删除完成" : data.message);
                    $("#table_list").trigger("reloadGrid");
                }
            });
        });
    }

    function init(config) {

        $("#btnToggleSearch").click(function () {
            if ($("#SelectDiv").is(":visible")) {
                $("#SelectDiv").hide();
                $("#table_list").setGridHeight($(window).height() * 0.7);
            } else {
                $("#table_list").setGridHeight($(window).height() * 0.6);
                $("#SelectDiv").show();
            }
        });

        $("#btnSearch").click(searchData);

        $("#btnAdd").click(function () {
            parent.layer.open({
                title: config.addTitle,
                offset: 'auto',
                type: 2,
                content: [config.addUrl],
                area: ['70%', '85%'],
                closeBtn: 1,
                end: function () {
                    $("#table_list").trigger("reloadGrid");
                }
            });
        });

        var gridConfig = {
            title: config.listTitle,
            shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
            autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
            autoScroll: false,
            frozen: true,
            rowList: [10, 15, 20, 25, 30, 40, 50, 500],
            url: '/Approval/GetStartedList?processDefinitionKey=' + config.processDefinitionKey,
            postData: getFilters(),
            colNames: [
                '操作', '状态', '创建时间', '当前审批阶段',
                '审批人', '审批意见', '内容',
                '原因', '是否可以取消', '所选数据id集', '数据内容'
            ],
            colModel: [
                { name: 'All', width: 180, sortable: false },
                { name: 'status', width: 80 },
                {
                    name: 'createDateTime',
                    width: 160,
                    formatter: "date",
                    formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' }
                },
                { name: 'currentStepName', width: 120 },
                { name: 'currentAssignees', width: 80 },
                { name: 'approveComment', width: 200 },
                { name: 'summary', width: 320 },
                { name: 'reason', width: 220 },
                { name: 'canCancel', hidden: true },
                { name: 'correlationIdListStr', hidden: true },
                { name: 'approvalContent', hidden: true }
            ],
            gridComplete: function () {
                var ids = $("#table_list").jqGrid('getDataIDs');
                for (var i = 0; i < ids.length; i++) {
                    var rowData = $("#table_list").jqGrid("getRowData", ids[i]);
                    var pid = ids[i];

                    var all = "<div style='text-align:center'>";
                    all += "<a style='color:#337ab7' href='javascript:void(0)' onclick='WriteOffStartedList.view(\"" + pid + "\")'>查看审批流</a>";

                    if (rowData.canCancel === "true") {
                        all += " | <a style='color:#ed5565' href='javascript:void(0)' onclick='WriteOffStartedList.del(\"" + pid + "\")'>删除</a>";
                    }

                    if (rowData.status === "拒绝") {
                        all += " | <a style='color:#337ab7' href='javascript:void(0)' " +
                            "onclick='WriteOffStartedList.again(" +
                            JSON.stringify(pid) + "," +
                            JSON.stringify(rowData.correlationIdListStr) + "," +
                            JSON.stringify(rowData.approveComment) + "," +
                            JSON.stringify(rowData.reason) + "," +
                            JSON.stringify(rowData.approvalContent) +
                            ")'>重新发起</a>";
                    }

                    all += "</div>";

                    $("#table_list").jqGrid('setRowData', pid, {
                        All: all,
                    });
                }
            }
        };

        JucheapGrid.Load(gridConfig);
        $("#table_list").setGridHeight($(window).height() * 0.7);
        //冻结列
        $("#table_list").jqGrid('setFrozenColumns');
        $(".frozen-div").css("top", "0px");
        $(".frozen-bdiv").css("top", "38.5px");

        // 暴露给 grid 内 onclick 使用
        WriteOffStartedList.view = viewTimeline;
        WriteOffStartedList.del = deleteModel;
        WriteOffStartedList.again = function (pid, ids, approveComment, reason, approvalContent) {
            againInitiate(config, pid, ids, approveComment, reason, approvalContent);
        };
    }

    return {
        init: init
    };
})();
