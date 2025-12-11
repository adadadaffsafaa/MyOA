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
        ProveNumber: $("#ProveNumber").val(),
        SimCardNumber: $("#SimCardNumber").val(),
        BatchPlaceAnOrderId: $("#BatchPlaceAnOrderId").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//打印操作(需要填写编号)
function printModel(id, carNum, finalProveNumber) {
    //弹窗提示信息框
    layer.prompt({
        formType: 0,
        value: finalProveNumber,
        title: "是否打印车牌号为" + carNum + "的GPS入网证明",
        btn: ['确定', '取消'], //按钮，
        btnAlign: 'c'
    }, function (value, index) {
        layer.close(index);
        $('#loading').show();
        layer.msg("正在打印中...");
        $.ajax({
            url: '/NetworkAccessProveHandle/PrintGPSNetworkAccessProve?id=' + id + "&proveNumber=" + value,
            dataType: "json",
            async: true,
            type: "Get",
            success: function (result) {
                $('#loading').hide();

                if (result.success) {
                    // 新文件名
                    const newFileName = carNum + 'GPS入网证明-' + value;

                    // 发起fetch请求获取文件
                    fetch(result.fileUrl)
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
                    layer.msg(result.message);
                }
                $("#table_list").trigger("reloadGrid");
            },
            error: function (error) {
                console.error('发生错误:', error);
            }
        });
    });
}

//打印操作(不需要填写编号)
function printModelOne(id, carNum) {

    //弹窗提示信息框
    parent.layer.confirm("是否打印车牌号为" + carNum + "的入网证明", {
        title: ['处理操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在打印中...");

        $.ajax({
            url: '/NetworkAccessProveHandle/PrintGPSNetworkAccessProve?id=' + id,
            dataType: "json",
            async: true,
            type: "Get",
            success: function (result) {
                $('#loading').hide();

                if (result.success) {
                    // 新文件名
                    const newFileName = carNum + "入网证明";

                    // 发起fetch请求获取文件
                    fetch(result.fileUrl)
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
                    layer.msg(result.message);
                }
                $("#table_list").trigger("reloadGrid");
            },
            error: function (error) {
                console.error('发生错误:', error);
            }
        });
    });
}


//编辑证明编号
function editProveNumberModel(id, proveNumber) {
    //弹窗提示信息框
    layer.prompt({
        formType: 0,
        value: proveNumber,
        title: "编辑证明编号",
        btn: ['确定', '取消'], //按钮，
        btnAlign: 'c'
    }, function (value, index) {
        layer.close(index);

        $.ajax({
            url: '/NetworkAccessProveHandle/EditGPSProveNumberModel?id=' + id + "&proveNumber=" + value,
            dataType: "json",
            async: true,
            type: "Get",
            success: function (result) {
                layer.msg(result);
                $("#table_list").trigger("reloadGrid");
            },
            error: function (error) {
                console.error('发生错误:', error);
            }
        });
    })
}

//解锁操作方法
function unlockModel(id, carNum) {
    //弹窗提示信息框
    parent.layer.confirm("是否解锁车牌号为" + carNum + "的数据", {
        title: ['解锁操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在解锁中...");

        $.ajax({
            type: 'POST',
            url: '/NetworkAccessProveHandle/UnlockGPSNetworkAccessProve',	//这是后端接口的url
            data: { id: id },
            dataType: 'json',
            success: function (res) {
                $('#loading').hide();

                if (res) {
                    layer.msg("解锁完成");
                    parent.layer.close(index);
                    $("#table_list").trigger("reloadGrid");
                } else {
                    layer.msg("解锁失败");
                    return false;
                }
            }
        });

    });
}

//批量解锁
$("#BatchUnlock").click(function () {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    var idsArray = batchEditDatas.Data;
    if (batchEditDatas.Len > 0 && idsArray.length > 0) {
        //弹窗提示信息框
        parent.layer.confirm("是否解锁这" + idsArray.length + "条数据", {
            title: ['解锁操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
            area: ['400px', '200px'],
            btn: ['确认', '取消']
        }, function (index) {
            parent.layer.close(index);
            $('#loading').show();
            layer.msg("正在解锁中...");

            $.ajax({
                type: 'POST',
                url: '/NetworkAccessProveHandle/BatchUnlockGPSNetworkAccessProve',	//这是后端接口的url
                data: { ids: idsArray },
                dataType: 'json',
                success: function (res) {
                    $('#loading').hide();
                    if (res) {
                        layer.msg("解锁完成");
                        parent.layer.close(index);
                        $("#table_list").trigger("reloadGrid");
                    } else {
                        layer.msg("解锁失败");
                        return false;
                    }
                }
            });
        });
        
    } else {
        parent.layer.alert("请选择要解锁的数据");
    }
});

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
        url: '/NetworkAccessProve/GetGPSNetworkAccessProveList?batchPlaceAnOrderId=' + batchPlaceAnOrderId + "&isPrinted=" + true,
        colNames: ['操作', '处理状态', '备注', '打印人', '打印时间', '证明编号', '所属人', '车牌号', '车载号', '车架号', 'SIM卡号', '设备名称', '入网时间', '车主', '联系人', '联系电话', '车辆类型', '车辆品牌', '车辆型号', '准牵引总质量(Kg)', '核定载质量(Kg)', '核定载客数(人)', '车载终端型号', '生产厂家', '交通运输部公告批次', '卫星定位模块型号', '经办人', '经办人手机', '最后的证明编号'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 200, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 160, hidden: common.fieldVisible('HandleState') },
            { name: 'remarks', index: 'remarks', width: 400, hidden: common.fieldVisible('Remarks') },
            { name: 'printed', index: 'printed', width: 100, hidden: common.fieldVisible('Printed') },
            {
                name: 'printedTime',
                index: 'printedTime',
                width: 100,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('printedTime')
            },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'belongingBusiness', index: 'belongingBusiness', width: 120, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'frameNumber', index: 'FrameNumber', width: 160, hidden: common.fieldVisible('FrameNumber') },
            { name: 'simCardNumber', index: 'simCardNumber', width: 130, hidden: common.fieldVisible('SimCardNumber') },
            { name: 'equipmentName', index: 'equipmentName', width: 250, hidden: common.fieldVisible('EquipmentName') },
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
            { name: 'carType', index: 'carType', width: 120, hidden: common.fieldVisible('CarType') },
            { name: 'carBrand', index: 'carBrand', width: 120, hidden: common.fieldVisible('CarBrand') },
            { name: 'carModel', index: 'carModel', width: 120, hidden: common.fieldVisible('CarModel') },
            { name: 'quasiTractionTotalMass', index: 'quasiTractionTotalMass', width: 120, hidden: common.fieldVisible('QuasiTractionTotalMass') },
            { name: 'approvedLoadCapacity', index: 'approvedLoadCapacity', width: 120, hidden: common.fieldVisible('ApprovedLoadCapacity') },
            { name: 'approvedPassengerCapacity', index: 'approvedPassengerCapacity', width: 120, hidden: common.fieldVisible('ApprovedPassengerCapacity') },
            { name: 'vehicleTerminalModel', index: 'vehicleTerminalModel', width: 120, hidden: common.fieldVisible('VehicleTerminalModel') },
            { name: 'produceFactory', index: 'produceFactory', width: 250, hidden: common.fieldVisible('ProduceFactory') },
            { name: 'announcementBatch', index: 'announcementBatch', width: 150, hidden: common.fieldVisible('AnnouncementBatch') },
            { name: 'gpsDeviceType', index: 'gpsDeviceType', width: 150, hidden: common.fieldVisible('GpsDeviceType') },
            { name: 'handledBy', index: 'handledBy', width: 100, hidden: common.fieldVisible('HandledBy') },
            { name: 'handledByPhone', index: 'handledByPhone', width: 130, hidden: common.fieldVisible('HandledByPhone') },
            { name: 'finalProveNumber', index: 'finalProveNumber', width: 130, hidden: true },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var carNum = allRowsInGrid[i].carNum;
                var proveNumber = allRowsInGrid[i].proveNumber;
                var finalProveNumber = allRowsInGrid[i].finalProveNumber;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                /*auditAction += "<a onclick=\"printModel('" + dataIDs[i] + "','" + carNum + "','" + finalProveNumber + "')\" style='color:#337ab7'>打印</a>";*/
                auditAction += "<a onclick=\"printModelOne('" + dataIDs[i] + "','" + carNum + "')\" style='color:#337ab7'>打印</a>";

                /*auditAction += "<a onclick=\"editProveNumberModel('" + dataIDs[i] + "','" + proveNumber + "')\" style='color:#337ab7; margin-left:15px'>编辑证明编号</a>";*/

                auditAction += "<a onclick=\"unlockModel('" + dataIDs[i] + "','" + carNum + "')\" style='color:#ed5565; margin-left:15px'>解锁</a>";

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