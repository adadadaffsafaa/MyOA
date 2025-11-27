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
        ProveNumber: $("#ProveNumber").val(),
        BatchPlaceAnOrderId: $("#BatchPlaceAnOrderId").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//查看详情操作方法
function selectModel(id) {
    parent.layer.open({
        title: "查看GPS入网证明详情",
        offset: 'auto',
        skin: 'demo-class',
        type: 2,
        content: ['/GpsRenewalProve/SelectDetail?id=' + id],
        area: ['50%', '95%'],
        closeBtn: 1,
        end: function () {
            $("#table_list").trigger("reloadGrid");
        }
    });
}

//编辑操作，获取编辑后的数据以及动态生成查询后的数据表格,将可以编辑的字段数据传入页面展示
function editModel(id) {
    $.ajax({
        url: '/GpsRenewalProve/GetGpsRenewalProve?id=' + id,
        dataType: "json",
        async: true,
        type: "Get",
        success: function (data) {
            layer.open({
                title: "修改GPS入网证明信息",
                type: 2,
                area: ['90%', '90%'],
                content: ['/GpsRenewalProve/EditGPSRenewalPage?CarNum=' + data.carNum + "&TerminalID=" + data.terminalID + "&IsPrintedStr=" + data.isPrintedStr + "&IsFreightStr=" + data.isFreightStr + "&Money=" + data.money + "&EquipmentName=" + data.equipmentName + "&NetworkAccessDate=" + data.networkAccessDate + "&CarOwner=" + data.carOwner + "&VehicleTerminalModel=" + data.vehicleTerminalModel + "&ProduceFactory=" + data.produceFactory + "&AnnouncementBatch=" + data.announcementBatch + "&LicensePlateColor=" + data.licensePlateColor + "&GpsDeviceMode=" + data.gpsDeviceMode + "&LastOnlineDate=" + data.lastOnlineDate + "&ServeValidStartDate=" + data.serveValidStartDate + "&ServeValidLastDate=" + data.serveValidLastDate + "&ProveRemarks=" + data.proveRemarks + "&Remarks=" + data.remarks],
                btn: ['保存', '返回'],
                yes: function (index) {
                    //当点击‘确定’按钮的时候，获取弹出层返回的值
                    const res = window["layui-layer-iframe" + index].callbackdata();
                    let obj = Object.create(null);

                    obj.IsPrintedStr = res["IsPrintedStr"];
                    obj.IsFreightStr = res["IsFreightStr"];
                    obj.Money = res["Money"];
                    obj.CarOwner = res["CarOwner"];
                    obj.VehicleTerminalModel = res["VehicleTerminalModel"];
                    obj.ProduceFactory = res["ProduceFactory"];
                    obj.AnnouncementBatch = res["AnnouncementBatch"];
                    obj.LicensePlateColor = res["LicensePlateColor"];
                    obj.GpsDeviceMode = res["GpsDeviceMode"];
                    obj.LastOnlineDate = res["LastOnlineDate"];
                    obj.ServeValidStartDate = res["ServeValidStartDate"];
                    obj.ServeValidLastDate = res["ServeValidLastDate"];
                    obj.ProveRemarks = res["ProveRemarks"];
                    obj.Remarks = res["Remarks"];

                    if (obj.Money < 100) {
                        layer.msg("金额不能小于100");
                        return false;
                    }
                    if ((obj.Money.toString().split('.')[1] || '').length > 2) {
                        layer.msg("金额不能大于两位小数");
                        return false;
                    }
                    if (common.isEmpty(obj.ServeValidStartDate)) {
                        layer.msg("服务有效期开始时间不能为空");
                        return false;
                    }
                    if (common.isEmpty(obj.ServeValidLastDate)) {
                        layer.msg("服务有效期结束时间不能为空");
                        return false;
                    }
                    if (obj.ServeValidStartDate > obj.ServeValidLastDate) {
                        layer.msg("服务有效期开始时间不能大于服务有效期结束时间");
                        return false;
                    }
                    if (common.isEmpty(obj.VehicleTerminalModel)) {
                        layer.msg("车载终端型号不能为空");
                        return false;
                    }
                    if (common.isEmpty(obj.GpsDeviceMode)) {
                        layer.msg("卫星定位装置模式不能为空");
                        return false;
                    }

                    layer.close(index);

                    $('#loading').show();
                    layer.msg("正在存储中...");

                    $.ajax({
                        type: 'POST',
                        url: '/GpsRenewalProve/EditGPSRenewalPageData',	//这是后端接口的url
                        data: { dataStr: JSON.stringify(obj), id: id },
                        dataType: 'json',
                        success: function (res) {
                            $('#loading').hide();
                            if (res) {
                                layer.msg("编辑完成");
                                //最后关闭弹出层
                                $("#table_list").trigger("reloadGrid");
                            } else {
                                layer.msg("编辑失败");
                                return false;
                            }
                        }
                    });
                }
            })
        },
    });
}

$("#BatchEdit").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {

        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "编辑" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    showRemarks = "此次批量操作了" + idsArray.length + "辆车";
                    layer.open({
                        title: "批量编辑",
                        type: 2,
                        area: ['90%', '90%'],
                        content: ['/GpsRenewalProve/BatchEditGPSRenewalPage?ShowRemarks=' + showRemarks],
                        btn: ['保存', '返回'],
                        yes: function (index) {
                            //当点击‘确定’按钮的时候，获取弹出层返回的值
                            const res = window["layui-layer-iframe" + index].callbackdata();

                            if (res["IsPrintedStr"] == "" && res["IsFreightStr"] == "" && res["Money"] == "" && res["CarOwner"] == "" && res["LastOnlineDate"] == "" && res["ServeValidStartDate"] == "" && res["ServeValidLastDate"] == "" && res["VehicleTerminalModel"] == "" && res["ProveRemarks"] == "" && res["Remarks"] == "" && res["LicensePlateColor"] == "" && res["GpsDeviceMode"] == "") {
                                layer.msg("不能全都为空");
                                return false;
                            } else {
                                let obj = Object.create(null);

                                if (res["IsPrintedStr"] != "") {
                                    obj.IsPrintedStr = res["IsPrintedStr"];
                                }
                                if (res["IsFreightStr"] != "") {
                                    obj.IsFreightStr = res["IsFreightStr"];
                                }
                                if (res["Money"] != "") {
                                    obj.Money = res["Money"];

                                    if (obj.Money < 100) {
                                        layer.msg("金额不能小于100");
                                        return false; 
                                    }
                                    if ((obj.Money.toString().split('.')[1] || '').length > 2) {
                                        layer.msg("金额不能大于两位小数");
                                        return false;
                                    }
                                }
                                if (res["CarOwner"] != "") {
                                    obj.CarOwner = res["CarOwner"];
                                }
                                if (res["LastOnlineDate"] != "") {
                                    obj.LastOnlineDate = res["LastOnlineDate"];
                                }
                                if (res["ServeValidStartDate"] != "") {
                                    obj.ServeValidStartDate = res["ServeValidStartDate"];
                                }
                                if (res["ServeValidLastDate"] != "") {
                                    obj.ServeValidLastDate = res["ServeValidLastDate"];
                                }
                                if (res["ServeValidStartDate"] != "" && res["ServeValidLastDate"] != "") {
                                    if (obj.ServeValidStartDate > obj.ServeValidLastDate) {
                                        layer.msg("服务有效期开始时间不能大于服务有效期结束时间");
                                        return false;
                                    }
                                }
                                if (res["VehicleTerminalModel"] != "") {
                                    obj.VehicleTerminalModel = res["VehicleTerminalModel"];
                                    obj.ProduceFactory = res["ProduceFactory"];
                                    obj.AnnouncementBatch = res["AnnouncementBatch"];
                                }
                                if (res["ProveRemarks"] != "") {
                                    obj.ProveRemarks = res["ProveRemarks"];
                                }
                                if (res["Remarks"] != "") {
                                    obj.Remarks = res["Remarks"];
                                }
                                if (res["GpsDeviceMode"] != "") {
                                    obj.GpsDeviceMode = res["GpsDeviceMode"];
                                }
                                if (res["LicensePlateColor"] != "") {
                                    obj.LicensePlateColor = res["LicensePlateColor"];
                                }
                                layer.close(index);

                                $('#loading').show();
                                layer.msg("正在存储中...");

                                $.ajax({
                                    type: 'POST',
                                    url: '/GpsRenewalProve/BatchEditGpsRenewalProveData',	//这是后端接口的url
                                    data: { dataStr: JSON.stringify(obj), idsArray: idsArray },
                                    dataType: 'json',
                                    success: function (res) {
                                        $('#loading').hide();
                                        if (res) {
                                            layer.msg("编辑完成");
                                            //最后关闭弹出层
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
                else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要编辑的数据");
    }
});

//删除操作方法
function deleteModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否删除车牌号为" + carNum + "的证明", {
        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在删除中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/DeleteGpsRenewalProveData',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res) {
                    layer.msg("删除完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("删除失败");
                    return false;
                }
            }
        });

    });
}

//批量删除操作方法
$("#BatchDelete").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "删除" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    parent.layer.confirm("是否删除选中的" + idsArray.length + "条证明", {
                        title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                        area: ['400px', '200px'],
                        btn: ['确认', '取消']
                    }, function (index) {
                        parent.layer.close(index);

                        $('#loading').show();
                        layer.msg("正在删除中...");
                        $.ajax({
                            type: 'POST',
                            url: '/GpsRenewalProve/DeleteGpsRenewalProveData',	//这是后端接口的url
                            data: { idArray: idsArray },
                            dataType: 'json',
                            success: function (res) {
                                $('#loading').hide();
                                if (res) {
                                    layer.msg("删除完成");
                                    $("#table_list").trigger("reloadGrid");
                                } else {
                                    layer.msg("删除失败");
                                    return false;
                                }
                            }
                        });
                    });
                } else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要删除的数据");
    }
});

//生成电子档操作方法
function generatedModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否生成车牌号为" + carNum + "的电子档", {
        title: ['生成电子档操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);

        $('#loading').show();
        layer.msg("正在生成中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/GeneratedGpsRenewalProve',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res.success) {
                    layer.msg("生成完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg(res.message);
                    return false;
                }
            }
        });

    });
}

//批量生成操作方法
$("#BatchGenerated").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "生成" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    parent.layer.confirm("是否生成选中的" + idsArray.length + "条证明", {
                        title: ['生成操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                        area: ['400px', '200px'],
                        btn: ['确认', '取消']
                    }, function (index) {
                        parent.layer.close(index);

                        $('#loading').show();
                        layer.msg("正在生成中...");
                        $.ajax({
                            type: 'POST',
                            url: '/GpsRenewalProve/GeneratedGpsRenewalProve',	//这是后端接口的url
                            data: { idArray: idsArray },
                            dataType: 'json',
                            success: function (res) {
                                $('#loading').hide();
                                if (res.success) {
                                    layer.msg("生成完成");
                                    $("#table_list").trigger("reloadGrid");
                                } else {
                                    layer.msg(res.message);
                                    return false;
                                }
                            }
                        });
                    });
                } else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要生成的数据");
    }
});

//批量下载证明电子档操作方法
$("#BatchDownloadPdf").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        batchDownloadModel(idsArray, "pdf");
    } else {
        parent.layer.alert("请选择要生成的数据");
    }
    
});

//批量下载证明图片操作方法
$("#BatchDownloadImage").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        batchDownloadModel(idsArray, "image");
    } else {
        parent.layer.alert("请选择要生成的数据");
    }

});

//批量下载电子档操作
function batchDownloadModel(idsArray, type) {

    $.ajax({
        type: 'POST',
        url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
        data: { ids: idsArray, operateType: "下载" },
        dataType: 'json',
        success: function (res) {
            if (res.success) {
                parent.layer.confirm("是否下载选中的" + idsArray.length + "条证明", {
                    title: ['下载操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                    area: ['400px', '200px'],
                    btn: ['确认', '取消']
                }, function (index) {
                    parent.layer.close(index);

                    $('#loading').show();
                    layer.msg("正在下载中...");
                    $.ajax({
                        type: 'POST',
                        url: '/GpsRenewalProve/BatchDownload',	//这是后端接口的url
                        data: { idArray: idsArray, type: type },
                        dataType: 'json',
                        success: function (res) {
                            $('#loading').hide();

                            if (res.success) {
                                // 新文件名
                                const newFileName = 'GPS续费证明';
                                const url = res.url;

                                // 发起fetch请求获取文件
                                fetch(url)
                                    .then(response => response.blob())
                                    .then(blob => {
                                        // 创建一个下载链接
                                        const url = window.URL.createObjectURL(blob);
                                        const a = document.createElement('a');
                                        a.href = url;
                                        a.download = newFileName;

                                        // 模拟点击下载链接
                                        a.click();

                                        // 释放URL对象
                                        window.URL.revokeObjectURL(url);
                                    })
                                    .catch(error => {
                                        console.error('下载文件时出错:', error);
                                    });
                            } else {
                                layer.msg(res.message);
                                return false;
                            }
                        },
                        error: function (xhr, status, error) {
                            $('#loading').hide();
                            console.error('Error:', error);
                        }
                    });
                });
            } else {
                layer.msg(res.message);
            }
        }
    });
}

//下载电子档操作
function downloadModel(id, carNum, type) {
    $('#loading').show();
    layer.msg("正在下载中...");
    $.ajax({
        type: 'POST',
        url: '/GpsRenewalProve/GetProveUrlAddress',	//这是后端接口的url
        data: { id: id, type: type },
        dataType: 'json',
        success: function (res) {
            $('#loading').hide();
            // 新文件名
            const newFileName = carNum + 'GPS续费证明';

            var fileUrl = res;
            var fullUrl = window.location.origin + fileUrl;
            var link = document.createElement('a');
            link.href = fullUrl;
            link.download = newFileName + '.' + fileUrl.split('.').pop();
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);

            /*// 发起fetch请求获取文件
            fetch(res)
                .then(response => response.blob())
                .then(blob => {
                    // 创建一个下载链接
                    const url = window.URL.createObjectURL(blob);
                    const a = document.createElement('a');
                    a.href = url;
                    a.download = newFileName;

                    // 模拟点击下载链接
                    a.click();

                    // 释放URL对象
                    window.URL.revokeObjectURL(url);
                })
                .catch(error => {
                    console.error('下载文件时出错:', error);
                });*/
        }
    });
}

//申请作废操作方法
function invalidatedModel(id, carNum) {
    //弹窗提示信息框
    layer.prompt({
        formType: 2,
        value: "",
        title: "是否申请作废车牌号为" + carNum + "的证明",
        area: ['400px', '200px'],
        /*placeholder: '请输入申请作废理由（必填）',*/
        btn: ['确定', '取消'],
        btnAlign: 'c',
        success: function (layero) {
            // 设置占位符文本颜色
            layero.find(".layui-layer-input").attr("placeholder", "请输入申请作废理由（必填）");
        }
    }, function (value, index) {
        layer.close(index);
        $('#loading').show();
        layer.msg("正在申请作废中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/InvalidatedGpsRenewalProveData',	//这是后端接口的url
            data: { id: id, InvalidatedRemarks: value},
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res) {
                    layer.msg("申请作废完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("申请作废失败");
                    return false;
                }
            }
        });
    });
}

//批量申请作废操作方法
$("#BatchInvalidated").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/IsVerifyGpsRenewalProve',	//这是后端接口的url
            data: { ids: idsArray, operateType: "作废" },
            dataType: 'json',
            success: function (res) {
                if (res.success) {
                    //弹窗提示信息框
                    layer.prompt({
                        formType: 2,
                        value: "",
                        title: "是否申请作废选中的" + idsArray.length + "条证明",
                        area: ['400px', '200px'],
                        btn: ['确定', '取消'],
                        btnAlign: 'c',
                        success: function (layero) {
                            // 设置占位符文本颜色
                            layero.find(".layui-layer-input").attr("placeholder", "请输入申请作废理由（必填）");
                        }
                    }, function (value, index) {
                        layer.close(index);
                        $('#loading').show();
                        layer.msg("正在申请作废中...");
                        $.ajax({
                            type: 'POST',
                            url: '/GpsRenewalProve/InvalidatedGpsRenewalProveData',	//这是后端接口的url
                            data: { idArray: idsArray, InvalidatedRemarks: value },
                            dataType: 'json',
                            success: function (res) {
                                $('#loading').hide();
                                if (res) {
                                    layer.msg("申请作废完成");
                                    $("#table_list").trigger("reloadGrid");
                                } else {
                                    layer.msg("申请作废失败");
                                    return false;
                                }
                            }
                        });
                    });
                } else {
                    layer.msg(res.message);
                }
            }
        });
    } else {
        parent.layer.alert("请选择要申请作废的数据");
    }
});

//添加备注操作方法
function addRemarksModel(id) {
    layer.prompt({
        formType: 2,
        value: "",
        title: "对证明进行备注",
        area: ['400px', '200px'],
        btn: ['确定', '取消'],
        btnAlign: 'c',
        success: function (layero) {
            // 设置占位符文本颜色
            layero.find(".layui-layer-input").attr("placeholder", "请输入备注(必填)");
        }
    }, function (value, index) {
        layer.close(index);
        $('#loading').show();
        layer.msg("正在处理中...");
        $.ajax({
            type: 'POST',
            url: '/GpsRenewalProve/AddRemarks',	//这是后端接口的url
            data: { id: id, remarks: value },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();
                if (res) {
                    layer.msg("处理完成");
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("处理失败");
                    return false;
                }
            }
        });
    });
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
        rowList: [10, 15, 25, 50, 100, 500],
        url: '/GpsRenewalProve/GetGpsRenewalProveList?batchPlaceAnOrderId=' + batchPlaceAnOrderId,
        colNames: ['操作', '是否作废', '回款状态', '申请作废状态', '是否需要打印', '打印处理状态', '是否需要修改货运', '货运处理状态', '电子档生成状态', '回款状态', '证明编号', '金额', '车牌号', '车载号', '业主/车主', '车载终端型号', '生产厂家', '交通运输部公告批次', '车牌颜色', '卫星定位装置模式', '入网时间', '最后上线时间', '服务有效期开始时间', '服务有效期结束时间', '备注（证明打印）', '备注（系统展示）'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 300, frozen: false, sortable: false },
            { name: 'isInvalidatedStr', index: 'isInvalidatedStr', width: 80, hidden: common.fieldVisible('IsInvalidatedStr') },
            { name: 'paymentState', index: 'paymentState', width: 80, hidden: common.fieldVisible('PaymentState') },
            { name: 'invalidatedState', index: 'invalidatedState', width: 110, hidden: common.fieldVisible('invalidatedState') },
            { name: 'isPrintedStr', index: 'isPrintedStr', width: 110, hidden: common.fieldVisible('IsPrintedStr') },
            { name: 'printedHandleState', index: 'printedHandleState', width: 110, hidden: common.fieldVisible('PrintedHandleState') },
            { name: 'isFreightStr', index: 'isFreightStr', width: 130, hidden: common.fieldVisible('IsFreightStr') },
            { name: 'freightHandleState', index: 'freightHandleState', width: 110, hidden: common.fieldVisible('FreightHandleState') },
            { name: 'generatedState', index: 'generatedState', width: 120, hidden: common.fieldVisible('GeneratedState') },
            { name: 'paymentState', index: 'paymentState', width: 80, hidden: common.fieldVisible('PaymentState') },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'money', index: 'money', width: 80, hidden: common.fieldVisible('Money') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carOwner', index: 'carOwner', width: 250, hidden: common.fieldVisible('CarOwner') },
            { name: 'vehicleTerminalModel', index: 'vehicleTerminalModel', width: 120, hidden: common.fieldVisible('VehicleTerminalModel') },
            { name: 'produceFactory', index: 'produceFactory', width: 250, hidden: common.fieldVisible('ProduceFactory') },
            { name: 'announcementBatch', index: 'announcementBatch', width: 150, hidden: common.fieldVisible('AnnouncementBatch') },
            { name: 'licensePlateColor', index: 'licensePlateColor', width: 150, hidden: common.fieldVisible('LicensePlateColor') },
            { name: 'gpsDeviceMode', index: 'gpsDeviceMode', width: 150, hidden: common.fieldVisible('GpsDeviceMode') },
            {
                name: 'networkAccessDate',
                index: 'networkAccessDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('NetworkAccessDate')
            },
            {
                name: 'lastOnlineDate',
                index: 'lastOnlineDate',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('LastOnlineDate')
            },
            {
                name: 'serveValidStartDate',
                index: 'serveValidStartDate',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidStartDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 160,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'proveRemarks', index: 'proveRemarks', width: 400, hidden: common.fieldVisible('ProveRemarks') },
            { name: 'remarks', index: 'remarks', width: 400, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var printedHandleState = allRowsInGrid[i].printedHandleState;
                var paymentState = allRowsInGrid[i].paymentState;
                var freightHandleState = allRowsInGrid[i].freightHandleState;
                var isInvalidatedStr = allRowsInGrid[i].isInvalidatedStr;
                var invalidatedState = allRowsInGrid[i].invalidatedState;
                var generatedState = allRowsInGrid[i].generatedState;
                var carNum = allRowsInGrid[i].carNum;

                var auditAction = "";

                auditAction += "<div style='text-align: center;'>";

                auditAction += "<a onclick=\"selectModel('" + dataIDs[i] + "')\" style='color:#337ab7'>查看</a>";

                auditAction += "<a onclick=\"addRemarksModel('" + dataIDs[i] + "')\" style='color:#337ab7;margin-left:15px'>备注</a>";

                //作废后或者正在申请作废中不能进行任何操作
                if (isInvalidatedStr == "否" && invalidatedState != "待处理" && invalidatedState != "已处理") {
                    if (generatedState == "待生成") {
                        //证明没有打印并且没有处理货运以及没有生成电子档的数据才能继续编辑或者删除
                        if (printedHandleState != "已处理" && freightHandleState != "已处理") {
                            auditAction += "<a onclick=\"editModel('" + dataIDs[i] + "')\" style='color:#337ab7; margin-left:15px''>编辑</a>";
                            auditAction += "<a onclick=\"deleteModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#ed5565; margin-left:15px''>删除</a>";
                        }

                        auditAction += "<a onclick=\"generatedModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#337ab7; margin-left:15px''>生成电子档</a>";
                    }
                    else if (generatedState == "已生成") {

                        auditAction += "<a onclick=\"downloadModel('" + dataIDs[i] + "','" + carNum + "','" + 'pdf' + "')\" style='color:#337ab7; margin-left:15px''>下载PDF</a>";

                        auditAction += "<a onclick=\"downloadModel('" + dataIDs[i] + "','" + carNum + "','" + 'image' + "')\" style='color:#337ab7; margin-left:15px''>下载图片</a>";

                        if (paymentState == "未回款") {
                            auditAction += "<a onclick=\"invalidatedModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#ed5565; margin-left:15px''>申请作废</a>";
                        }
                    }
                }

                auditAction += "</div>";

                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { auditAction: auditAction });

                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });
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