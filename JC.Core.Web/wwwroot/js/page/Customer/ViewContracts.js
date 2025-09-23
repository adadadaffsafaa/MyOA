var customerArchivesId = $("#CustomerArchivesId").val();//客户名称

// 上传合同
function uploadContract() {
    parent.layer.open({
        title: "上传合同",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CustomerArchives/UploadContract?customerArchivesId=' + customerArchivesId],
        area: ['80%', '70%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 下载合同
function downloadContract(id) {
    // 直接触发下载
    window.open('/CustomerArchives/DownloadContract?id=' + id, '_blank');
}

// 删除合同
function deleteContract(id) {
    parent.layer.confirm('确定要删除这个合同吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $.ajax({
            type: 'POST',
            url: '/CustomerArchives/DeleteContract',
            data: JSON.stringify([id]),
            contentType: 'application/json',
            success: function (result) {
                if (result.flag) {
                    parent.layer.msg('删除成功');
                    $("#table_list").trigger("reloadGrid");
                } else {
                    parent.layer.msg('删除失败');
                }
            },
            error: function () {
                parent.layer.msg('删除失败');
            }
        });
        parent.layer.close(index);
    });
}

$(document).ready(function () {
    var config = {
        title: '合同列表',
        shrinkToFit: false,
        autowidth: true,
        autoScroll: false,
        frozen: true,
        url: '/CustomerArchives/GetContractList',
        colNames: ['操作', '合同名称', '合同开始时间', '合同截至时间', '创建人', '创建时间'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
            { name: 'covenantName', index: 'covenantName', width: 350 },
            {
                name: 'covenantStartDate',
                index: 'covenantStartDate',
                width: 180,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            {
                name: 'covenantExpireDate',
                index: 'covenantExpireDate',
                width: 180,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' }
            },
            { name: 'creator', index: 'creator', width: 150 },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 180,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' }
            }
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");

                var auditAction = "";
                auditAction += "<div style='text-align: center;'>";
                auditAction += "<a onclick=\"downloadContract('" + id[0] + "')\" style='color:#337ab7'>下载</a>";
                auditAction += "<a onclick=\"deleteContract('" + id[0] + "')\" style='color:#dc3545;margin-left:25px'>删除</a>";
                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });
            }
        },
        postData: {
            customerArchivesId: customerArchivesId
        }
    };

    JucheapGrid.Load(config);
    $("#table_list").setGridHeight($(window).height() * 0.6);
    $("#table_list").jqGrid('setFrozenColumns');
    $(".frozen-div").css("top", "0px");
    $(".frozen-bdiv").css("top", "38.5px");
});

