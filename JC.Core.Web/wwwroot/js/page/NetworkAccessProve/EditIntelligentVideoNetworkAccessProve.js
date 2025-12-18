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
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        FrameNumber: $("#FrameNumber").val(),
        BatchPlaceAnOrderId: $("#BatchPlaceAnOrderId").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//编辑操作，获取编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
function editModel(id) {
    $.ajax({
        url: '/NetworkAccessProve/GetIntelligentVideoNetworkAccessProve?id=' + id,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (result) {
            layer.open({
                title: "修改GPS入网证明信息",
                type: 2,
                area: ['90%', '90%'],
                content: ['/NetworkAccessProve/EditIntelligentVideoPage?CarNum=' + result.carNum + "&IsPrintedStr=" + result.isPrintedStr + "&LicensePlateColor=" + result.licensePlateColor + "&NetworkAccessType=" + result.networkAccessType + "&InstallPosition=" + result.installPosition + "&ComplyWithSuBiao=" + result.complyWithSuBiao + "&InstallTest=" + result.installTest + "&BelongingBusiness=" + result.belongingBusiness + "&BelongingBusinessId=" + result.belongingBusinessId + "&TerminalID=" + result.terminalID + "&FrameNumber=" + result.frameNumber + "&EquipmentName=" + result.equipmentName + "&NetworkAccessDate=" + result.networkAccessDate + "&CarOwner=" + result.carOwner + "&Contacts=" + result.contacts + "&ContactPhone=" + result.contactPhone + "&MonitoringDeviceModel=" + result.monitoringDeviceModel + "&Manufacturer=" + result.manufacturer + "&AnnouncementBatch=" + result.announcementBatch + "&CameraNum=" + result.cameraNum + "&Remarks=" + result.remarks],
                btn: ['保存', '返回'],
                yes: function (index) {
                    //当点击‘确定’按钮的时候，获取弹出层返回的值
                    const res = window["layui-layer-iframe" + index].callbackdata();
                    let obj = Object.create(null);
                    obj.NetworkAccessDate = res["NetworkAccessDate"];
                    obj.BelongingBusinessId = res["BelongingBusinessId"];
                    obj.BelongingBusiness = res["BelongingBusiness"];
                    obj.FrameNumber = res["FrameNumber"];
                    obj.EquipmentName = res["EquipmentName"];
                    obj.CarOwner = res["CarOwner"];
                    obj.Contacts = res["Contacts"];
                    obj.ContactPhone = res["ContactPhone"];
                    obj.MonitoringDeviceModel = res["MonitoringDeviceModel"];
                    obj.Manufacturer = res["Manufacturer"];
                    obj.AnnouncementBatch = res["AnnouncementBatch"];
                    obj.CameraNum = res["CameraNum"];
                    obj.Remarks = res["Remarks"];
                    obj.InstallTest = res["InstallTest"];
                    obj.ComplyWithSuBiao = res["ComplyWithSuBiao"];
                    obj.InstallPosition = res["InstallPosition"];
                    obj.NetworkAccessType = res["NetworkAccessType"];
                    obj.IsPrintedStr = res["IsPrintedStr"];
                    obj.LicensePlateColor = res["LicensePlateColor"];

                    const rules = [
                        { field: 'BelongingBusiness', msg: '所属业务员不能为空' },
                        { field: 'LicensePlateColor', msg: '车牌颜色不能为空' },
                        { field: 'NetworkAccessType', msg: '是否初始入网不能为空' },
                        { field: 'ComplyWithSuBiao', msg: '是否符合苏标要求不能为空' },
                        { field: 'CarOwner', msg: '车主不能为空' },
                        { field: 'MonitoringDeviceModel', msg: '监控装置型号不能为空' },
                        { field: 'InstallPosition', msg: '摄像头安装位置不能为空' },
                        { field: 'InstallTest', msg: '安装测试不能为空' }
                    ];

                    for (let rule of rules) {
                        if (!obj[rule.field]) {
                            layer.msg(rule.msg);
                            $('#loading').hide();
                            return; // 直接结束当前流程
                        }
                    }

                    $.ajax({
                        type: 'POST',
                        url: '/NetworkAccessProve/EditIntelligentVideoNetworkAccessProveData',	//这是后端接口的url
                        data: { dataStr: JSON.stringify(obj), id: id },
                        dataType: 'json',
                        success: function (res) {
                            if (res) {
                                layer.msg("编辑完成");
                                //最后关闭弹出层
                                layer.close(index);
                                $("#table_list").trigger("reloadGrid");
                            } else {
                                layer.msg("编辑失败");
                                return false;
                            }
                        }
                    });
                }
            });
        },
    });
}

//删除操作方法
function deleteModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除车牌号为" + carNum + "的数据", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        $.ajax({
            type: 'POST',
            url: '/NetworkAccessProve/DeleteIntelligentVideoNetworkAccessProveData',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                if (res) {
                    layer.msg("删除完成");
                    parent.layer.close(index);
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("删除失败");
                    return false;
                }
            }
        });
        
    });
}

$("#BatchEdit").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/NetworkAccessProve/IntelligentVideoProveIsNotProcessedData',	//这是后端接口的url
            data: { idsArray: idsArray },
            dataType: 'json',
            success: function (res) {
                if (res) {
                    layer.msg("所选数组存在不能编辑的数据如：已处理，作废");
                    return false;
                } else {
                    showRemarks = "此次批量操作了" + idsArray.length + "辆车";
                    layer.open({
                        title: "批量编辑",
                        type: 2,
                        area: ['90%', '90%'],
                        content: ['/NetworkAccessProve/BatchEditIntelligentVideoPage?ShowRemarks=' + showRemarks],
                        btn: ['保存', '返回'],
                        yes: function (index) {
                            //当点击‘确定’按钮的时候，获取弹出层返回的值
                            const res = window["layui-layer-iframe" + index].callbackdata();

                            if (res["InstallTest"] == "" && res["ComplyWithSuBiao"] == "" && res["InstallPosition"] == "" && res["NetworkAccessType"] == "" && res["IsPrintedStr"] == "" && res["LicensePlateColor"] == "" && res["NetworkAccessDate"] == "" && res["BelongingBusiness"] == "" && res["CarOwner"] == "" && res["Contacts"] == "" && res["ContactPhone"] == "" && res["MonitoringDeviceModel"] == "" && res["CameraNum"] == "0" && res["Remarks"] == "") {
                                layer.msg("不能全都为空");
                                return false;
                            } else {
                                let obj = Object.create(null);
                                if (res["NetworkAccessDate"] != "") {
                                    obj.NetworkAccessDate = res["NetworkAccessDate"];
                                }
                                if (res["CarOwner"] != "") {
                                    obj.CarOwner = res["CarOwner"];
                                }
                                if (res["Contacts"] != "") {
                                    obj.Contacts = res["Contacts"];
                                }
                                if (res["ContactPhone"] != "") {
                                    obj.ContactPhone = res["ContactPhone"];
                                }
                                if (res["MonitoringDeviceModel"] != "") {
                                    obj.MonitoringDeviceModel = res["MonitoringDeviceModel"];
                                    obj.Manufacturer = res["Manufacturer"];
                                    obj.AnnouncementBatch = res["AnnouncementBatch"];
                                }
                                if (res["BelongingBusiness"] != "") {
                                    obj.BelongingBusiness = res["BelongingBusiness"];
                                    obj.BelongingBusinessId = res["BelongingBusinessId"];
                                }
                                if (res["CameraNum"] != "0") {
                                    obj.CameraNum = res["CameraNum"];
                                }
                                if (res["Remarks"] != "") {
                                    obj.Remarks = res["Remarks"];
                                }
                                if (res["InstallTest"] != "") {
                                    obj.InstallTest = res["InstallTest"];
                                }
                                if (res["ComplyWithSuBiao"] != "") {
                                    obj.ComplyWithSuBiao = res["ComplyWithSuBiao"];
                                }
                                if (res["InstallPosition"] != "") {
                                    obj.InstallPosition = res["InstallPosition"];
                                }
                                if (res["NetworkAccessType"] != "") {
                                    obj.NetworkAccessType = res["NetworkAccessType"];
                                }
                                if (res["IsPrintedStr"] != "") {
                                    obj.IsPrintedStr = res["IsPrintedStr"];
                                }
                                if (res["LicensePlateColor"] != "") {
                                    obj.LicensePlateColor = res["LicensePlateColor"];
                                }

                                $.ajax({
                                    type: 'POST',
                                    url: '/NetworkAccessProve/BatchEditIntelligentVideoNetworkAccessProveData',	//这是后端接口的url
                                    data: { dataStr: JSON.stringify(obj), idsArray: idsArray },
                                    dataType: 'json',
                                    success: function (res) {
                                        if (res) {
                                            layer.msg("编辑完成");
                                            //最后关闭弹出层
                                            layer.close(index);
                                            $("#table_list").trigger("reloadGrid");
                                        } else {
                                            layer.msg("编辑失败");
                                            return false;
                                        }
                                    }
                                });
                            }
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要编辑的数据");
    }
});


// 打开下载弹窗
function openDownloadDialog(ids) {
    var dialogHtml = "<div style='padding:10px 20px;'>" +
        "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='owner' checked> 业户（车主）联</label>" +
        "<label style='display:block;margin-bottom:8px;'><input type='radio' name='gpsDownloadType' value='manage'> 运营机构联</label>" +
        "<label style='display:block;'><input type='radio' name='gpsDownloadType' value='all'> 全部</label>" +
        "</div>";

    layer.open({
        title: "下载智能视频入网证明",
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
            await downloadGpsProve(ids, downloadType);
        }
    });
}

$("#BatchDownload").click(function () {
    var selected = JucheapGrid.GetDataTableDeleteData();
    var idsArray = selected.Data;
    if (!selected || selected.Len === 0 || idsArray.length === 0) {
        parent.layer.alert("请选择要下载的数据");
        return;
    }

    openDownloadDialog(idsArray);
});

function downloadSingle(id) {
    openDownloadDialog([id]);
}

// 入网证明下载（当前页下载并带加载提示）
async function downloadGpsProve(ids, downloadType) {
    var queryParams = [];
    var url;

    if (ids && ids.length > 0) {
        queryParams.push('ids=' + encodeURIComponent(ids.join(',')));
    }
    if (downloadType) {
        queryParams.push('downloadType=' + encodeURIComponent(downloadType));
    }
    url = '/NetworkAccessProve/DownloadIntelligentProve' + (queryParams.length ? '?' + queryParams.join('&') : '');

    var loadingIndex = layer.load(2);
    try {
        const response = await fetch(url, { method: 'GET', credentials: 'include' });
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
        const downloadUrl = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = downloadUrl;

        // 解析文件名
        const disposition = response.headers.get('content-disposition');
        let fileName = resolveFileName(disposition, '智能视频入网证明.zip');
        link.download = fileName;

        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(downloadUrl);

        layer.msg("开始下载，请稍候...", { icon: 1 });
    } catch (error) {
        layer.msg("网络异常，下载失败:" + error.message, { icon: 2 });
    } finally {
        layer.close(loadingIndex);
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

$(document).ready(function () {

    var batchPlaceAnOrderId = $("#BatchPlaceAnOrderId").val();

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/NetworkAccessProve/GetIntelligentVideoNetworkAccessProveList?batchPlaceAnOrderId=' + batchPlaceAnOrderId,
        colNames: ['操作', '处理状态', '是否需要打印实体', '证明编号', '所属人', '车牌号', '车牌颜色', '车载号', '车架号', '设备名称', '入网类型', '是否符合苏标要求', '入网时间', '车主', '联系人', '联系电话', '监控装置型号', '生产厂家', '公告批次', '摄像头安装位置', '安装测试', '摄像头数量', '打印人', '打印时间', '备注'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 160, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 160, hidden: common.fieldVisible('HandleState') },
            { name: 'isPrintedStr', index: 'isPrintedStr', width: 160, hidden: common.fieldVisible('IsPrintedStr') },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'licensePlateColor', index: 'licensePlateColor', width: 120, hidden: common.fieldVisible('LicensePlateColor') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'frameNumber', index: 'FrameNumber', width: 160, hidden: common.fieldVisible('FrameNumber') },
            { name: 'equipmentName', index: 'equipmentName', width: 250, hidden: common.fieldVisible('EquipmentName') },
            { name: 'networkAccessType', index: 'networkAccessType', width: 180, hidden: common.fieldVisible('NetworkAccessType') },
            { name: 'complyWithSuBiao', index: 'complyWithSuBiao', width: 200, hidden: common.fieldVisible('ComplyWithSuBiao') },
            {
                name: 'networkAccessDate',
                index: 'networkAccessDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NetworkAccessDate')
            },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') },
            { name: 'contacts', index: 'contacts', width: 100, hidden: common.fieldVisible('Contacts') },
            { name: 'contactPhone', index: 'contactPhone', width: 130, hidden: common.fieldVisible('ContactPhone') },
            { name: 'monitoringDeviceModel', index: 'monitoringDeviceModel', width: 120, hidden: common.fieldVisible('MonitoringDeviceModel') },
            { name: 'manufacturer', index: 'manufacturer', width: 250, hidden: common.fieldVisible('Manufacturer') },
            { name: 'announcementBatch', index: 'announcementBatch', width: 250, hidden: common.fieldVisible('AnnouncementBatch') },
            { name: 'installPosition', index: 'installPosition', width: 250, hidden: common.fieldVisible('InstallPosition') },
            { name: 'installTest', index: 'installTest', width: 250, hidden: common.fieldVisible('InstallTest') },
            { name: 'cameraNum', index: 'cameraNum', width: 130, hidden: common.fieldVisible('CameraNum') },
            { name: 'printed', index: 'printed', width: 100, hidden: common.fieldVisible('Printed') },
            {
                name: 'printedTime',
                index: 'printedTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('printedTime')
            },
            { name: 'remarks', index: 'remarks', width: 400, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var handleState = allRowsInGrid[i].handleState;
                var carNum = allRowsInGrid[i].carNum;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (handleState == "已下单,未处理" || handleState == "无需处理") {
                    auditAction += "<a onclick=\"editModel('" + dataIDs[i] + "')\" style='color:#337ab7'>编辑</a>";
                }

                if (handleState != "已处理") {
                    auditAction += "<a onclick=\"deleteModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#ed5565; margin-left:15px'>删除</a>";
                }

                auditAction += "<a onclick=\"downloadSingle('" + dataIDs[i] + "')\" style='color:#337ab7; margin-left:15px'>下载</a>";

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