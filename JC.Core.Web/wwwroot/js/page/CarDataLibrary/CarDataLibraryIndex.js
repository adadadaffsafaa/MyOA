var addRight = $("#AddRight").val();
var editRight = $("#EditRight").val();

if (addRight == "'False'") {
    $("#btnAdd").hide();
    $("#btnBatchUpload").hide();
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
        Remarks: $("#Remarks").val(),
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
        title: "添加车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/Add'],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 批量上传模型
function batchUploadModel() {
    parent.layer.open({
        title: "批量上传车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/BatchUpload'],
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
        title: "编辑车辆资料",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/CarDataLibrary/Edit?id=' + id],
        area: ['60%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

// 下载全部附件
function downloadAllAttachments(id) {
    layer.confirm('确定要下载该车辆的所有附件吗？', {
        btn: ['确定', '取消']
    }, function (index) {
        $('#loading').show();
        var downloadUrl = '/CarDataLibrary/DownloadAllFiles?id=' + id;
        downloadZipOrShowError(downloadUrl);
    });
}

// 批量下载
function batchDownload() {

    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        layer.confirm('确定要下载选中的 ' + idsArray.length + ' 个车辆的所有附件吗？', {
            btn: ['确定', '取消']
        }, function (index) {
            layer.close(index);
            $('#loading').show();
            var downloadUrl = '/CarDataLibrary/BatchDownloadFiles?ids=' + idsArray;
            downloadZipOrShowError(downloadUrl);
        });
    } else {
        parent.layer.alert("请选择要下载的数据");
    }
}

// 统一下载处理：若返回zip则下载；若返回JSON错误则提示
async function downloadZipOrShowError(url) {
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
        // 检测到zip：交给浏览器直接下载，不做任何重命名
        if (contentType.indexOf('application/zip') !== -1 || contentType.indexOf('application/octet-stream') !== -1) {
            window.open(url, '_blank');
            layer.msg('开始下载附件...');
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
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/CarDataLibrary/GetListWithPager',
        colNames: ['操作', '主键', '车牌号', '客户名称', '车类型', '创建人', '创建时间', '更新人', '更新时间', '备注'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 150, frozen: false, sortable: false },
            { name: 'Id', index: 'Id', width: 60, hidden: true },
            { name: 'carNum', index: 'CarNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'customerUnit', index: 'CustomerUnit', width: 180, hidden: common.fieldVisible('CustomerUnit') },
            { name: 'carType', index: 'CarType', width: 100, hidden: common.fieldVisible('CarType') },
            { name: 'creator', index: 'Creator', width: 120, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('createDateTime')
            },
            { name: 'updater', index: 'Updater', width: 120, hidden: common.fieldVisible('Updater') },
            {
                name: 'updateTime',
                index: 'updateTime',
                width: 200,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d H:i:s', newformat: 'Y-m-d H:i:s' },
                hidden: common.fieldVisible('updateTime')
            },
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
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var arcovenantNum = allRowsInGrid[i].arcovenantNum;
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                var auditAction = "";

                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"downloadAllAttachments('" + id[0] + "')\" style='color:#5cb85c'>下载附件</a>";

                if (editRight == "'True'") {
                    auditAction += "<a onclick=\"editModel('" + id[0] + "')\" style='color:#337ab7;margin-left:15px'>编辑</a>";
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