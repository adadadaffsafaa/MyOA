var selectRight = $("#SelectRight").val();
var editRight = $("#EditRight").val();
var addRight = $("#AddRight").val();
var blankAddRight = $("#BlankAddRight").val();
var notFullAddRight = $("#NotFullAddRight").val();
var deleteRight = $("#DeleteRight").val();
var blankEditRight = $("#BlankEditRight").val();
var blankDeleteRight = $("#BlankDeleteRight").val();

$('#CreatorId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#BelongingBusinessId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#StartCreateDateTime').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$('#EndCreateDateTime').datetimepicker({
    format: 'yyyy-mm-dd',
    language: 'zh-CN',
    weekStart: 1,
    todayBtn: 1,
    autoclose: 1,
    todayHighlight: 1,
    startView: 2,
    minView: 2,
    forceParse: 0
});

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function searchData() {
    var json = {
        CreatorId: $("#CreatorId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        HandleState: $("#HandleState").val(),
        NetworkAccessProveType: $("#NetworkAccessProveType").val(),
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        ProveNumber: $("#ProveNumber").val(),
        StartCreateDateTime: $("#StartCreateDateTime").val(),
        EndCreateDateTime: $("#EndCreateDateTime").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

$("#btnAdd").click(function () {
    if (addRight != "'True'") {
        parent.layer.alert("没有操作权限");
    }
    else {
        window.location.href = "/NetworkAccessProve/Add";
    }
});

$("#btnNotFullAdd").click(function () {
    if (notFullAddRight == "'True'") {
        parent.layer.open({
            title: "选择不完整入网证明类型",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProve/NetworkAccessProveType?idArray=' + null + "&boolFull=" + false],
            area: ['40%', '38%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("没有操作权限");
    }
});

//下单（不完整信息）操作方法
$("#btnBlankAdd").click(function () {
    if (blankAddRight == "'True'") {
        layer.open({
            title: "GPS空白档下单",
            type: 2,
            area: ['90%', '90%'],
            content: ['/NetworkAccessProve/BlankGPSAdd'],
            btn: ['保存', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();
                let obj = Object.create(null);
                obj.BelongingBusiness = res["BelongingBusiness"];
                obj.BelongingBusinessId = res["BelongingBusinessId"];
                obj.VehicleTerminalModel = res["VehicleTerminalModel"];
                obj.ProduceFactory = res["ProduceFactory"];
                obj.AnnouncementBatch = res["AnnouncementBatch"];
                obj.GpsDeviceType = res["GpsDeviceType"];
                obj.GpsDeviceMode = res["GpsDeviceMode"];
                obj.ProveNum = res["ProveNum"];
                obj.PrintedTime = res["PrintedTime"];
                obj.Printed = res["Printed"];
                obj.Remarks = res["Remarks"];

                if (obj.BelongingBusiness == "") {
                    layer.msg("所属人不能为空");
                    return false;
                }

                if (obj.PrintedTime == "") {
                    layer.msg("开出时间不能为空");
                    return false;
                }

                if (obj.ProveNum == "0") {
                    layer.msg("证明数量不能为0");
                    return false;
                }

                $.ajax({
                    type: 'POST',
                    url: '/NetworkAccessProve/StorageBlankGPSData',	//这是后端接口的url
                    data: { dataStr: JSON.stringify(obj) },
                    dataType: 'json',
                    success: function (res) {
                        if (res) {
                            layer.msg("存储完成");
                            //最后关闭弹出层
                            layer.close(index);
                            $("#table_list").trigger("reloadGrid");
                        } else {
                            layer.msg("存储失败");
                            return false;
                        }
                    }
                });
            }
        });
    } else {
        parent.layer.alert("没有操作权限");
    }
});


//下单（不完整信息）操作方法
$("#btnIntelligentBlankAdd").click(function () {
    if (blankAddRight == "'True'") {
        layer.open({
            title: "智能空白档下单",
            type: 2,
            area: ['90%', '90%'],
            content: ['/NetworkAccessProve/BlankIntelligentAdd'],
            btn: ['保存', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();
                let obj = Object.create(null);
                obj.BelongingBusiness = res["BelongingBusiness"];
                obj.BelongingBusinessId = res["BelongingBusinessId"];
                obj.ProveNum = res["ProveNum"];
                obj.PrintedTime = res["PrintedTime"];
                obj.Printed = res["Printed"];
                obj.Remarks = res["Remarks"];

                if (obj.BelongingBusiness == "") {
                    layer.msg("所属人不能为空");
                    return false;
                }

                if (obj.PrintedTime == "") {
                    layer.msg("开出时间不能为空");
                    return false;
                }

                if (obj.ProveNum == "0") {
                    layer.msg("证明数量不能为0");
                    return false;
                }

                $.ajax({
                    type: 'POST',
                    url: '/NetworkAccessProve/StorageBlankIntelligentData',	//这是后端接口的url
                    data: { dataStr: JSON.stringify(obj) },
                    dataType: 'json',
                    success: function (res) {
                        if (res) {
                            layer.msg("存储完成");
                            //最后关闭弹出层
                            layer.close(index);
                            $("#table_list").trigger("reloadGrid");
                        } else {
                            layer.msg("存储失败");
                            return false;
                        }
                    }
                });
            }
        });
    } else {
        parent.layer.alert("没有操作权限");
    }
});

//删除操作方法
function deleteModel(batchPlaceAnOrderId, carOwner, networkAccessProveType) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除车主为" + carOwner + "的数据", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/NetworkAccessProve/DeleteNetworkAccessProve',	//这是后端接口的url
            data: { batchPlaceAnOrderId: batchPlaceAnOrderId, networkAccessProveType: networkAccessProveType },
            success: function (data) {
                parent.layer.close(index);
                if (data) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("该入网证明已有单被处理，无法删除");
                }
            },
        });
    });
}

// 下载操作
function downloadModel(batchPlaceAnOrderId, networkAccessProveType) {
    if (networkAccessProveType == "GPS入网证明") {
        var dialogHtml = "<div style='padding:10px 20px;'>" +
            "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='owner' checked> 业户（车主）联</label>" +
            "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='manage'> 管理部门联</label>" +
            "<label style='display:block;'><input type='radio' name='gpsDownloadType' value='all'> 全部</label>" +
            "</div>";

        layer.open({
            title: "下载入网证明",
            type: 1,
            area: ['320px', '240px'],
            content: dialogHtml,
            btn: ['下载', '取消'],
            yes: async function (index) {
                var downloadType = $("input[name='gpsDownloadType']:checked").val();
                if (!downloadType) {
                    layer.msg("请选择下载类型");
                    return;
                }
                layer.close(index);
                await downloadGpsProve({ batchId: batchPlaceAnOrderId, downloadType: downloadType });
            }
        });
    } else {
        var dialogHtml = "<div style='padding:10px 20px;'>" +
            "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='owner' checked> 业户（车主）联</label>" +
            "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='manage'> 运营机构联</label>" +
            "<label style='display:block;'><input type='radio' name='gpsDownloadType' value='all'> 全部</label>" +
            "</div>";

        layer.open({
            title: "下载入网证明",
            type: 1,
            area: ['320px', '240px'],
            content: dialogHtml,
            btn: ['下载', '取消'],
            yes: async function (index) {
                var downloadType = $("input[name='gpsDownloadType']:checked").val();
                if (!downloadType) {
                    layer.msg("请选择下载类型");
                    return;
                }
                layer.close(index);
                await downloadIntelligentProve({ batchId: batchPlaceAnOrderId, downloadType: downloadType });
            }
        });
    }
}

// 入网证明下载（保持在当前页并展示加载态）
async function downloadGpsProve(params) {
    var queryParams = [];
    var downloadUrl;
    if (params.batchId) {
        queryParams.push('batchPlaceAnOrderId=' + encodeURIComponent(params.batchId));
    }
    if (params.ids && params.ids.length > 0) {
        queryParams.push('ids=' + encodeURIComponent(params.ids.join(',')));
    }
    if (params.downloadType) {
        queryParams.push('downloadType=' + encodeURIComponent(params.downloadType));
    }
    downloadUrl = '/NetworkAccessProve/DownloadGPSProve' + (queryParams.length ? '?' + queryParams.join('&') : '');

    $("#loading").show();
    try {
        const response = await fetch(downloadUrl, { method: 'GET', credentials: 'include' });
        const contentType = response.headers.get('content-type') || '';

        // 如果返回json或状态异常，提示失败信息
        if (!response.ok || contentType.indexOf('application/json') !== -1) {
            let msg = "下载失败";
            try {
                const data = await response.json();
                if (data && data.message) {
                    msg = data.message;
                }
            } catch (err) { /* ignore json parse error */ }
            layer.msg(msg, { icon: 2 });
            return;
        }

        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;

        // 解析文件名
        const disposition = response.headers.get('content-disposition');
        let fileName = resolveFileName(disposition, 'GPS入网证明.zip');
        link.download = fileName;

        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);

        layer.msg("开始下载，请稍候...", { icon: 1 });
    } catch (error) {
        layer.msg("网络异常，下载失败:" + error.message, { icon: 2 });
    } finally {
        $("#loading").hide();
    }
}

// 智能证明下载（保持在当前页并展示加载态）
async function downloadIntelligentProve(params) {
    var queryParams = [];
    var downloadUrl;
    if (params.batchId) {
        queryParams.push('batchPlaceAnOrderId=' + encodeURIComponent(params.batchId));
    }
    if (params.ids && params.ids.length > 0) {
        queryParams.push('ids=' + encodeURIComponent(params.ids.join(',')));
    }
    if (params.downloadType) {
        queryParams.push('downloadType=' + encodeURIComponent(params.downloadType));
    }
    downloadUrl = '/NetworkAccessProve/DownloadIntelligentProve' + (queryParams.length ? '?' + queryParams.join('&') : '');

    $("#loading").show();
    try {
        const response = await fetch(downloadUrl, { method: 'GET', credentials: 'include' });
        const contentType = response.headers.get('content-type') || '';

        // 如果返回json或状态异常，提示失败信息
        if (!response.ok || contentType.indexOf('application/json') !== -1) {
            let msg = "下载失败";
            try {
                const data = await response.json();
                if (data && data.message) {
                    msg = data.message;
                }
            } catch (err) { /* ignore json parse error */ }
            layer.msg(msg, { icon: 2 });
            return;
        }

        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;

        // 解析文件名
        const disposition = response.headers.get('content-disposition');
        let fileName = resolveFileName(disposition, '智能视频入网证明.zip');
        link.download = fileName;

        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);

        layer.msg("开始下载，请稍候...", { icon: 1 });
    } catch (error) {
        layer.msg("网络异常，下载失败:" + error.message, { icon: 2 });
    } finally {
        $("#loading").hide();
    }
}

// 解析 content-disposition 中的文件名，优先使用 UTF-8 的 filename*
function resolveFileName(disposition, defaultName) {
    if (!disposition) return defaultName;
    // 收集所有 filename / filename* / filename_ 段，取最后出现的（通常 UTF-8）
    const matches = [...disposition.matchAll(/filename\*?=([^;]+)/gi)];
    if (matches.length === 0) return defaultName;
    let raw = matches[matches.length - 1][1].trim();
    // 移除 UTF-8'' 前缀和首尾引号
    raw = raw.replace(/^UTF-8''/i, '').replace(/^"+|"+$/g, '');
    try {
        return decodeURIComponent(raw);
    } catch (e) {
        return raw || defaultName;
    }
}

//编辑操作方法
function editModel(batchPlaceAnOrderId, networkAccessProveType) {
    if (networkAccessProveType == "GPS入网证明") {
        parent.layer.open({
            title: "编辑GPS入网证明",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProve/EditGPSNetworkAccessProve?batchPlaceAnOrderId=' + batchPlaceAnOrderId],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    }
    else {
        parent.layer.open({
            title: "编辑智能视频入网证明",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/NetworkAccessProve/EditIntelligentVideoNetworkAccessProve?batchPlaceAnOrderId=' + batchPlaceAnOrderId],
            area: ['90%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    }
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/NetworkAccessProve/GetListWithPager',
        colNames: ['操作', '处理状态', '车主', '入网类型', '车辆数', '所属业务员', '下单人', '下单时间', '打印人', '打印时间', '批量下单id'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 180, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 160, hidden: common.fieldVisible('HandleState') },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') },
            { name: 'networkAccessProveType', index: 'networkAccessProveType', width: 200, hidden: common.fieldVisible('NetworkAccessProveType') },
            { name: 'carSum', index: 'carSum', width: 150, hidden: common.fieldVisible('CarSum') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 120, hidden: common.fieldVisible('Creator') },
            {
                name: 'createDateTime',
                index: 'createDateTime',
                width: 120,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('CreateDateTime')
            },
            { name: 'printed', index: 'printed', width: 120, hidden: common.fieldVisible('Printed') },
            {
                name: 'printedTime',
                index: 'printedTime',
                width: 120,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('PrintedTime')
            },
            { name: 'batchPlaceAnOrderId', index: 'batchPlaceAnOrderId', width: 350, hidden: common.fieldVisible('BatchPlaceAnOrderId'), hidden: true },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var batchPlaceAnOrderId = allRowsInGrid[i].batchPlaceAnOrderId;
                var handleState = allRowsInGrid[i].handleState;
                var carOwner = allRowsInGrid[i].carOwner;
                var networkAccessProveType = allRowsInGrid[i].networkAccessProveType;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (editRight == "'True'") {
                    if (handleState == "已下单,未处理") {
                        auditAction += "<a onclick=\"editModel('" + batchPlaceAnOrderId + "','" + networkAccessProveType + "')\" style='color:#337ab7'>编辑</a>";
                    } else if (handleState == "已处理") {
                        auditAction += "<a onclick=\"editModel('" + batchPlaceAnOrderId + "','" + networkAccessProveType + "')\" style='color:#337ab7'>查看</a>";
                    }
                }
                if (deleteRight == "'True'" && handleState == "已下单,未处理") {
                    auditAction += "<a onclick=\"deleteModel('" + batchPlaceAnOrderId + "','" + carOwner + "','" + networkAccessProveType + "')\" style='color:#ed5565; margin-left:15px'>删除</a>";
                }

                if (blankEditRight == "'True'" && handleState == "无需处理") {
                    auditAction += "<a onclick=\"editModel('" + batchPlaceAnOrderId + "','" + networkAccessProveType + "')\" style='color:#337ab7'>编辑</a>";
                }
                if (blankDeleteRight == "'True'" && handleState == "无需处理") {
                    auditAction += "<a onclick=\"deleteModel('" + batchPlaceAnOrderId + "','" + carOwner + "','" + networkAccessProveType + "')\" style='color:#ed5565; margin-left:15px'>删除</a>";
                }

                auditAction += "<a onclick=\"downloadModel('" + batchPlaceAnOrderId + "','" + networkAccessProveType + "')\" style='color:#337ab7; margin-left:15px'>下载全部</a>";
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