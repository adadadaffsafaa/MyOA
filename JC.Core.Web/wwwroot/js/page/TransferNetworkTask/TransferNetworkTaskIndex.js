var addRight = $("#AddRight").val();
var batchAddRight = $("#BatchAddRight").val();
var editRight = $("#EditRight").val();
var processRight = $("#ProcessRight").val();
var backRight = $("#BackRight").val();
var deleteRight = $("#DeleteRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
    $("#btnBatchAdd").hide();
}

if (processRight == "'False'") {
    $("#btnBatchProcess").hide();
}

$('#CreatorId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_UserExt',
        dataType: 'json'
    }
});

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

// 搜索数据
function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        CreatorId: $("#CreatorId").val(),
        BackRemarks: $("#BackRemarks").val(),
        Remarks: $("#Remarks").val(),
        SubmitStatus: $("#SubmitStatus").val(),
        DataIntegrity: $("#DataIntegrity").val(),
        ResultStatus: $("#ResultStatus").val(),
        BatchQueryId: "",
        Field: "",
        Separator: "",
        Content: ""
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

// 添加模型
function addModel() {
    parent.layer.open({
        title: "添加转网任务",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/TransferNetworkTask/Add'],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 批量下单
function batchAddModel() {
    parent.layer.open({
        title: "批量转网任务下单",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/TransferNetworkTask/BatchAdd'],
        area: ['70%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 编辑模型
function editModel(id) {
    parent.layer.open({
        title: "编辑转网任务",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/TransferNetworkTask/Edit?id=' + id],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 查看模型
function viewModel(id) {
    parent.layer.open({
        title: "查看转网任务",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/TransferNetworkTask/SelectDetail?id=' + id],
        area: ['60%', '95%'],
        closeBtn: 1
    });
}

// 处理任务
function processTask(id) {
    parent.layer.open({
        title: "处理转网任务",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/TransferNetworkTask/Process?id=' + id],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 批量处理任务
function batchProcessTask() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        var ids = idsArray.join(',');
        $.ajax({
            url: '/TransferNetworkTask/ValidateBatchProcessCarNum',
            type: 'GET',
            data: {
                ids: ids,
            },
            success: function (result) {
                if (result.success) {
                    parent.layer.open({
                        title: "批量处理转网任务",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/TransferNetworkTask/BatchProcess?ids=' + ids],
                        area: ['60%', '95%'],
                        closeBtn: 1,
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                } else {
                    layer.msg(result.message);
                }
            },
        });

    } else {
        parent.layer.alert("请选择要处理的数据");
    }
}

// 删除任务
function deleteTask(id) {
    layer.confirm('确定要删除该转网任务吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $.ajax({
            url: '/TransferNetworkTask/Delete',
            type: 'POST',
            data: { id: id },
            success: function (data) {
                if (data.success) {
                    layer.msg('删除成功', { icon: 1 });
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg(data.message, { icon: 2 });
                }
            },
            error: function () {
                layer.msg('删除失败', { icon: 2 });
            }
        });
        layer.close(index);
    });
}

// 下载全部附件
function downloadAllAttachments(id) {
    layer.confirm('确定要下载该转网任务的所有附件吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $('#loading').show();
        var downloadUrl = '/TransferNetworkTask/DownloadAllFiles?id=' + id;
        downloadZipOrShowError_TNT(downloadUrl);
        layer.close(index);
    });
}

// 批量下载
function batchDownload() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        layer.confirm('确定要下载选中的 ' + idsArray.length + ' 个转网任务的所有附件吗？', {
            btn: ['确定', '取消']
        }, function (index) {
            layer.close(index);
            $('#loading').show();
            // 使用POST请求，避免URL过长，并支持大文件下载
            batchDownloadFiles_TNT(idsArray);
        });
    } else {
        parent.layer.alert("请选择要下载的数据");
    }
}

// 批量下载文件（使用POST请求和blob下载，支持大文件）
async function batchDownloadFiles_TNT(idsArray) {
    try {
        const formData = new FormData();
        formData.append('ids', idsArray.join(','));

        const resp = await fetch('/TransferNetworkTask/BatchDownloadFiles', {
            method: 'POST',
            body: formData,
            credentials: 'include'
        });

        const contentType = resp.headers.get('content-type') || '';

        if (!resp.ok) {
            let msg = '下载失败';
            try {
                const data = await resp.json();
                if (data && data.message) msg = data.message;
            } catch (e) { }
            layer.msg(msg, { icon: 2 });
            $('#loading').hide();
            return;
        }

        // 检测到zip：使用blob下载
        if (contentType.indexOf('application/zip') !== -1 || contentType.indexOf('application/octet-stream') !== -1) {
            const blob = await resp.blob();
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;

            // 从响应头获取文件名，如果没有则使用默认名称
            const contentDisposition = resp.headers.get('content-disposition');
            let fileName = '批量转网任务附件.zip';
            if (contentDisposition) {
                const fileNameMatch = contentDisposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
                if (fileNameMatch && fileNameMatch[1]) {
                    fileName = fileNameMatch[1].replace(/['"]/g, '');
                    // 处理UTF-8编码的文件名
                    if (fileName.startsWith('UTF-8\'\'')) {
                        fileName = decodeURIComponent(fileName.replace('UTF-8\'\'', ''));
                    }
                }
            }

            a.download = fileName;
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(url);
            layer.msg('开始下载附件...', { icon: 1 });
        } else {
            // 非zip：当作JSON错误提示
            let msg = '未获取到压缩包';
            try {
                const data = await resp.json();
                if (data && data.message) msg = data.message;
            } catch (e) { }
            layer.msg(msg, { icon: 2 });
        }
    } catch (err) {
        console.error('下载错误:', err);
        layer.msg('网络异常，下载失败: ' + err.message, { icon: 2 });
    } finally {
        $('#loading').hide();
    }
}

// 统一下载处理（转网任务）：若返回zip则下载；若返回JSON错误则提示（用于单个文件下载）
async function downloadZipOrShowError_TNT(url) {
    try {
        const resp = await fetch(url, { method: 'GET', credentials: 'include' });
        const contentType = resp.headers.get('content-type') || '';
        if (!resp.ok) {
            let msg = '下载失败';
            try {
                const data = await resp.json();
                if (data && data.message) msg = data.message;
            } catch (e) { }
            layer.msg(msg, { icon: 2 });
            $('#loading').hide();
            return;
        }
        // 检测到zip：使用blob下载
        if (contentType.indexOf('application/zip') !== -1 || contentType.indexOf('application/octet-stream') !== -1) {
            const blob = await resp.blob();
            const downloadUrl = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = downloadUrl;

            // 从响应头获取文件名
            const contentDisposition = resp.headers.get('content-disposition');
            let fileName = '附件.zip';
            if (contentDisposition) {
                const fileNameMatch = contentDisposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
                if (fileNameMatch && fileNameMatch[1]) {
                    fileName = fileNameMatch[1].replace(/['"]/g, '');
                    if (fileName.startsWith('UTF-8\'\'')) {
                        fileName = decodeURIComponent(fileName.replace('UTF-8\'\'', ''));
                    }
                }
            }

            a.download = fileName;
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(downloadUrl);
            layer.msg('开始下载附件...', { icon: 1 });
        } else {
            // 非zip：当作JSON错误提示
            let msg = '未获取到压缩包';
            try {
                const data = await resp.json();
                if (data && data.message) msg = data.message;
            } catch (e) { }
            layer.msg(msg, { icon: 2 });
        }
    } catch (err) {
        layer.msg('网络异常，下载失败', { icon: 2 });
    } finally {
        $('#loading').hide();
    }
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,
        autowidth: true,
        autoScroll: false,
        frozen: true,
        url: '/TransferNetworkTask/GetListWithPager',
        colNames: ['操作', '主键', '车牌号', '备注', '处理备注', '平台提交状态', '资料完整性', '结果状态', '车类型', '客户名称', '联系方式', '创建人', '创建时间', '处理人', '处理时间'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 280, frozen: false, sortable: false },
            { name: 'Id', index: 'Id', width: 60, hidden: true },
            { name: 'carNum', index: 'CarNum', width: 120, hidden: common.fieldVisible('CarNum') },
            {
                name: 'remarks',
                index: 'Remarks',
                width: 250,
                hidden: common.fieldVisible('Remarks'),
                formatter: function (cellValue) {
                    if (!cellValue) return '';
                    var full = String(cellValue);
                    var firstLine = full.split(/\r?\n/)[0];
                    var escapeHtml = function (s) {
                        return String(s)
                            .replace(/&/g, '&amp;')
                            .replace(/</g, '&lt;')
                            .replace(/>/g, '&gt;')
                            .replace(/"/g, '&quot;')
                            .replace(/'/g, '&#39;');
                    };
                    return '<span title="' + escapeHtml(full) + '">' + escapeHtml(firstLine) + '</span>';
                }
            },
            { name: 'backRemarks', index: 'BackRemarks', width: 250, hidden: common.fieldVisible('BackRemarks') },
            { name: 'submitStatus', index: 'SubmitStatus', width: 120, hidden: common.fieldVisible('SubmitStatus') },
            { name: 'dataIntegrity', index: 'DataIntegrity', width: 120, hidden: common.fieldVisible('DataIntegrity') },
            { name: 'resultStatus', index: 'ResultStatus', width: 120, hidden: common.fieldVisible('ResultStatus') },
            { name: 'carType', index: 'CarType', width: 100, hidden: false },
            { name: 'customerUnit', index: 'CustomerUnit', width: 180, hidden: false },
            { name: 'contactNumber', index: 'ContactNumber', width: 150, hidden: false },
            { name: 'creator', index: 'Creator', width: 120, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('createDateTime')
            },
            { name: 'processName', index: 'ProcessName', width: 120, hidden: common.fieldVisible('ProcessName') },
            {
                name: 'processTime',
                index: 'ProcessTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('processTime')
            },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var resultStatus = allRowsInGrid[i].resultStatus;
                var submitStatus = allRowsInGrid[i].submitStatus;

                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var auditAction = "";
                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"viewModel('" + id[0] + "')\" style='color:#337ab7;margin-right:10px'>查看</a>";
                auditAction += "<a onclick=\"downloadAllAttachments('" + id[0] + "')\" style='color:#5cb85c;margin-right:10px'>下载附件</a>";

                if (resultStatus != "完成" && resultStatus != "退回") {
                    if (processRight == "'True'") {
                        auditAction += "<a onclick=\"processTask('" + id[0] + "')\" style='color:#d9534f;margin-right:10px'>处理</a>";
                    }
                }

                // ResultStatus不等于完成 且 SubmitStatus不等于已提交，都可以编辑以及删除
                // SubmitStatus等于已提交，可以编辑不能删除
                var canEdit = true;
                var canDelete = true;

                if (resultStatus == "完成" || resultStatus == "待完成") {
                    canEdit = false;
                }

                if (submitStatus == "已提交") {
                    canDelete = false;
                }

                if (canEdit == true && editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-right:10px'>编辑</a>";
                }
                if (canDelete == true && deleteRight == "'True'") {
                    auditAction += "<a onclick=\"deleteTask('" + id[0] + "')\" style='color:#d9534f;margin-right:10px'>删除</a>";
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

