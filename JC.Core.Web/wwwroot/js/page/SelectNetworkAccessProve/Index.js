var selectRight = $("#SelectRight").val();
var editRight = $("#EditRight").val();
var scrapRight = $("#ScrapRight").val();
var proveNumberScrapOrderRight = $("#ProveNumberScrapOrderRight").val();
var exportRight = $("#ExportRight").val();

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

//编辑操作方法
function editModel(id) {
    layer.open({
        title: "补充GPS入网证明信息",
        type: 2,
        area: ['90%', '90%'],
        content: ['/SelectNetworkAccessProve/EditGPSNetworkAccessProve?id=' + id],
        btn: ['保存', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            const res = window["layui-layer-iframe" + index].callbackdata();
            let obj = Object.create(null);
            obj.CarNum = res["CarNum"];
            obj.TerminalID = res["TerminalID"];
            obj.FrameNumber = res["FrameNumber"];
            obj.SimCardNumber = res["SimCardNumber"];
            obj.EquipmentName = res["EquipmentName"];
            obj.NetworkAccessDate = res["NetworkAccessDate"];
            obj.CarOwner = res["CarOwner"];
            obj.Contacts = res["Contacts"];
            obj.ContactPhone = res["ContactPhone"];
            obj.CarType = res["CarType"];
            obj.CarBrand = res["CarBrand"];
            obj.CarModel = res["CarModel"];
            obj.QuasiTractionTotalMass = res["QuasiTractionTotalMass"];
            obj.ApprovedLoadCapacity = res["ApprovedLoadCapacity"];
            obj.ApprovedPassengerCapacity = res["ApprovedPassengerCapacity"];
            obj.VehicleTerminalModel = res["VehicleTerminalModel"];
            obj.ProduceFactory = res["ProduceFactory"];
            obj.AnnouncementBatch = res["AnnouncementBatch"];
            obj.GpsDeviceType = res["GpsDeviceType"];
            obj.GpsDeviceMode = res["GpsDeviceMode"];
            obj.HandledBy = res["HandledBy"];
            obj.HandledByPhone = res["HandledByPhone"];
            obj.Remarks = res["Remarks"];

            $.ajax({
                type: 'POST',
                url: '/SelectNetworkAccessProve/EditGPSNetworkAccessProveData',	//这是后端接口的url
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
}


//编辑操作方法
function intelligentEditModel(id) {
    layer.open({
        title: "补充智能视频入网证明信息",
        type: 2,
        area: ['90%', '90%'],
        content: ['/SelectNetworkAccessProve/EditIntelligentNetworkAccessProve?id=' + id],
        btn: ['保存', '返回'],
        yes: function (index) {
            //当点击‘确定’按钮的时候，获取弹出层返回的值
            const res = window["layui-layer-iframe" + index].callbackdata();
            let obj = Object.create(null);
            obj.CarNum = res["CarNum"];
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

            $.ajax({
                type: 'POST',
                url: '/SelectNetworkAccessProve/EditIntelligentNetworkAccessProveData',	//这是后端接口的url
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
}

//证明编号作废操作方法
$("#ProveNumberScrap").click(function (e) {
    if (proveNumberScrapOrderRight == "'True'") {
        layer.open({
            title: "证明编号作废",
            type: 2,
            area: ['40%', '85%'],
            content: ['/SelectNetworkAccessProve/ProveNumberScrap'],
            btn: ['下单', '返回'],
            yes: function (index) {
                //当点击‘确定’按钮的时候，获取弹出层返回的值
                const res = window["layui-layer-iframe" + index].callbackdata();
                const field = res["Field"];
                const separator = res["Separator"];
                var content = res["Content"];
                //去掉空格,换行，tab键，标点符号
                content = content.replace(/[\s\.,\/#!$%\^&\*;:{}=\-_`~\[\]\\\|！@￥+?><"'|【】；’、。，《》？——！@=·~``……：”‘]/g, '');

                //弹窗提示信息框
                parent.layer.confirm("是否将这些" + content + "编号作废", {
                    title: ['删除操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
                    area: ['400px', '200px'],
                    btn: ['确认', '取消']
                }, function (index1) {
                    $.ajax({
                        type: 'POST',
                        url: '/SelectNetworkAccessProve/ProveNumberScrapOrder',	//这是后端接口的url
                        data: { field: field, separator: separator, content: content },
                        dataType: 'json',
                        success: function (result) {
                            parent.layer.close(index1);
                            layer.msg(result);

                            if (result == "存储成功") {
                                layer.close(index);
                            } 
                            $("#table_list").trigger("reloadGrid");
                        },
                        error: function (error) {
                            console.error('发生错误:', error);
                        }
                    });
                });
            }
        });
    } else {
        layer.msg("没有权限");
    }
});


//导出操作方法
$("#Export").click(function (e) {
    if (exportRight == "'True'") {
        $('#loading').show();
        layer.msg("正在导出...")
        creatorId = $("#CreatorId").val();
        belongingBusinessId = $("#BelongingBusinessId").val();
        handleState = $("#HandleState").val();
        networkAccessProveType = $("#NetworkAccessProveType").val();
        carOwner = $("#CarOwner").val();
        carNum = $("#CarNum").val();
        proveNumber = $("#ProveNumber").val();
        startCreateDateTime = $("#StartCreateDateTime").val();
        endCreateDateTime = $("#EndCreateDateTime").val();

        $.ajax({
            type: 'POST',
            traditional: true,
            url: '/SelectNetworkAccessProve/Export',	//这是后端接口的url
            data: {
                creatorId: creatorId, belongingBusinessId: belongingBusinessId,
                handleState: handleState, networkAccessProveType: networkAccessProveType,
                carOwner: carOwner, carNum: carNum,
                proveNumber: proveNumber, startCreateDateTime: startCreateDateTime,
                endCreateDateTime: endCreateDateTime
            },
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '入网证明';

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
            }
        });
    } else {
        layer.msg("没有权限");
    }
});

//查看操作方法
function selectModel(id, networkAccessProveType) {
    if (networkAccessProveType == "GPS入网证明") {
        parent.layer.open({
            title: "查看GPS入网证明",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/SelectNetworkAccessProve/SelectGPSNetworkAccessProve?id=' + id],
            area: ['50%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    }
    else {
        parent.layer.open({
            title: "查看智能视频入网证明",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/SelectNetworkAccessProve/SelectIntelligentVideoNetworkAccessProve?id=' + id],
            area: ['50%', '75%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    }
}

//证明作废
function scrapModel(id, networkAccessProveType) {
    //弹窗提示信息框
    layer.prompt({
        formType: 0,
        value: "作废理由",
        title: "证明报废",
        btn: ['确定', '取消'], //按钮，
        btnAlign: 'c'
    }, function (value, index) {
        layer.close(index);

        $.ajax({
            url: '/SelectNetworkAccessProve/ScrapNetworkAccessProve?id=' + id + "&networkAccessProveType=" + networkAccessProveType + "&remarks=" + value,
            dataType: "json",
            async: true,
            type: "Get",
            success: function (result) {
                if (result) {
                    layer.msg("作废成功");
                } else {
                    layer.msg("作废失败");
                }
                $("#table_list").trigger("reloadGrid");
            },
            error: function (error) {
                console.error('发生错误:', error);
            }
        });
    })
}

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/SelectNetworkAccessProve/GetListWithPager',
        colNames: ['操作', '处理状态', '编号', '车主', '入网类型', '车牌', '所属业务员', '下单人', '下单时间', '打印人', '打印时间', '批量下单id', '证明类型'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 200, frozen: false, sortable: false },
            { name: 'handleState', index: 'handleState', width: 160, hidden: common.fieldVisible('HandleState') },
            { name: 'proveNumber', index: 'proveNumber', width: 120, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') },
            { name: 'networkAccessProveType', index: 'networkAccessProveType', width: 200, hidden: common.fieldVisible('NetworkAccessProveType') },
            { name: 'carNum', index: 'carNum', width: 150, hidden: common.fieldVisible('CarNum') },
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
            { name: 'proveType', index: 'proveType', width: 350, hidden: common.fieldVisible('ProveType'), hidden: true },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var proveType = allRowsInGrid[i].proveType;
                var networkAccessProveType = allRowsInGrid[i].networkAccessProveType;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (selectRight == "'True'") {
                    auditAction += "<a onclick=\"selectModel('" + dataIDs[i] + "','" + networkAccessProveType + "')\" style='color:#337ab7'>查看</a>";
                }

                if (editRight == "'True'" && (proveType == "不完整信息单" || proveType == "空白单")) {
                    if (networkAccessProveType == "GPS入网证明") {
                        auditAction += "<a onclick=\"editModel('" + dataIDs[i] + "')\" style='color:#337ab7; margin-left:15px'>补充信息</a>";
                    } else if (networkAccessProveType == "智能视频入网证明") {
                        auditAction += "<a onclick=\"intelligentEditModel('" + dataIDs[i] + "')\" style='color:#337ab7; margin-left:15px'>补充信息</a>";
                    }
                }

                if (scrapRight == "'True'" && proveType != "作废单") {
                    auditAction += "<a onclick=\"scrapModel('" + dataIDs[i] + "','" + networkAccessProveType + "')\" style='color:#ed5565; margin-left:15px'>作废</a>";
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