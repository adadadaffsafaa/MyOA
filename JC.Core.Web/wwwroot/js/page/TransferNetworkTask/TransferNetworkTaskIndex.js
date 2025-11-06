var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();
var processRight = $("#ProcessRight").val();
var backRight = $("#BackRight").val();
var deleteRight = $("#DeleteRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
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
        ProcessState: $("#ProcessState").val(),
        CreatorId: $("#CreatorId").val(),
        BackType: $("#BackType").val(),
        BackRemarks: $("#BackRemarks").val(),
        Remarks: $("#Remarks").val(),
        ProcessState: $("#ProcessState").val(),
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
    layer.confirm('确定要处理该转网任务吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $('#loading').show();
        $.ajax({
            url: '/TransferNetworkTask/Process',
            type: 'POST',
            data: { id: id },
            success: function (data) {
                $('#loading').hide();
                if (data.success) {
                    layer.msg('处理成功', { icon: 1 });
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg(data.message, { icon: 2 });
                }
            },
            error: function () {
                $('#loading').hide();
                layer.msg('处理失败', { icon: 2 });
            }
        });
        layer.close(index);
    });
}

// 退回任务
function backTask(id) {
    layer.open({
        type: 1,
        title: '退回任务',
        shadeClose: true,
        shade: 0.3,
        area: ['500px', '400px'],
        content: '<div style="padding:20px;">' +
            '<div class="form-group">' +
            '<label>退回类型：<span class="red">*</span></label>' +
            '<select id="backType" class="form-control">' +
            '<option value="资料不全" selected>资料不全</option>' +
            '<option value="信息错误">信息错误</option>' +
            '<option value="其他">其他</option>' +
            '</select>' +
            '</div>' +
            '<div class="form-group">' +
            '<label>退回原因：<span class="red">*</span></label>' +
            '<textarea id="backRemarks" class="form-control" rows="5" placeholder="请输入退回原因"></textarea>' +
            '</div>' +
            '</div>',
        btn: ['确定', '取消'],
        yes: function (index) {
            var backType = $('#backType').val();
            var backRemarks = $('#backRemarks').val();
            if (!backType) {
                layer.msg('请选择退回类型', { icon: 2 });
                return;
            }
            if (!backRemarks || backRemarks.trim() === '') {
                layer.msg('请输入退回原因', { icon: 2 });
                return;
            }

            var $dlg = $('#layui-layer' + index);
            var $yesBtn = $dlg.find('.layui-layer-btn0');
            $yesBtn.prop('disabled', true).addClass('layui-btn-disabled');
            var loadingIdx = layer.load(1, { shade: [0.3, '#000'] });
            $.ajax({
                url: '/TransferNetworkTask/Back',
                type: 'POST',
                data: { id: id, backType: backType, backRemarks: backRemarks },
                success: function (data) {
                    layer.close(loadingIdx);
                    if (data.success) {
                        layer.msg('退回成功', { icon: 1 });
                        $("#table_list").trigger("reloadGrid");
                        layer.close(index);
                    } else {
                        $yesBtn.prop('disabled', false).removeClass('layui-btn-disabled');
                        layer.msg(data.message, { icon: 2 });
                    }
                },
                error: function () {
                    layer.close(loadingIdx);
                    $yesBtn.prop('disabled', false).removeClass('layui-btn-disabled');
                    layer.msg('退回失败', { icon: 2 });
                }
            });
        }
    });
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

        // 调用后端接口下载压缩包
        var downloadUrl = '/TransferNetworkTask/DownloadAllFiles?id=' + id;
        window.open(downloadUrl, '_blank');
        layer.msg('开始下载附件...');
        $('#loading').hide();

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
            $('#loading').show();

            // 调用后端接口下载压缩包
            var downloadUrl = '/TransferNetworkTask/BatchDownloadFiles?ids=' + idsArray;
            window.open(downloadUrl, '_blank');
            layer.msg('开始下载附件...');
            $('#loading').hide();

            layer.close(index);
        });
    } else {
        parent.layer.alert("请选择要下载的数据");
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
        colNames: ['操作', '主键', '车牌号', '备注', '处理状态', '退回类型', '创建人', '创建时间', '处理人', '处理时间'],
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
            { name: 'processState', index: 'ProcessState', width: 100, hidden: common.fieldVisible('ProcessState') },
            { name: 'backType', index: 'BackType', width: 120, hidden: common.fieldVisible('BackType') },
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
                var processState = allRowsInGrid[i].processState;

                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var auditAction = "";
                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"viewModel('" + id[0] + "')\" style='color:#337ab7;margin-right:10px'>查看</a>";
                auditAction += "<a onclick=\"downloadAllAttachments('" + id[0] + "')\" style='color:#5cb85c;margin-right:10px'>下载附件</a>";

                if (processState == "待处理") {
                    if (processRight == "'True'") {
                        auditAction += "<a onclick=\"processTask('" + id[0] + "')\" style='color:#337ab7;margin-right:10px'>处理</a>";
                    }
                    if (backRight == "'True'") {
                        auditAction += "<a onclick=\"backTask('" + id[0] + "')\" style='color:#f0ad4e;margin-right:10px'>退回</a>";
                    }
                }

                if (processState != "已处理") {
                    if (editRight == "'True'") {
                        auditAction += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-right:10px'>编辑</a>";
                    }
                    if (deleteRight == "'True'") {
                        auditAction += "<a onclick=\"deleteTask('" + id[0] + "')\" style='color:#d9534f;margin-right:10px'>删除</a>";
                    }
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

