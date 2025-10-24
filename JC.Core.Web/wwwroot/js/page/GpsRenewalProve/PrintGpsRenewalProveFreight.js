var printRight = $("#PrintRight").val();

$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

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

function searchData() {
    var json = {
        CreatorId: $("#CreatorId").val(),
        BelongingBusinessId: $("#BelongingBusinessId").val(),
        CarOwner: $("#CarOwner").val(),
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        ProveNumber: $("#ProveNumber").val(),
        PrintedHandleState: $("#PrintedHandleState").val(),
    };
    XPage.Search(json);
    document.getElementById("Select").click();
}

//处理操作方法
function handleModel(id, carNum, printType) {
    var message = "";

    if (printType == "0") {
        message = "续费证明";
    } else {
        message = "主动安全证明";
    }

    //弹窗提示信息框
    parent.layer.confirm("是否打印车牌号为" + carNum + "的" + message, {
        title: ['处理操作', 'font-size:11px;background:#62A1DD'], //背景色为#62A1DD，字体为15px
        area: ['400px', '200px'],
        btn: ['确认', '取消']
    }, function (index) {
        parent.layer.close(index);
        $('#loading').show();
        layer.msg("正在打印中...");

        $.ajax({
            url: '/GpsRenewalProve/PrintGpsRenewalProve' + '?id=' + id + '&printType=' + printType,
            dataType: "json",
            async: true,
            type: "Get",
            success: function (result) {
                $('#loading').hide();

                if (result.success) {
                    // 新文件名
                    const newFileName = carNum + message;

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

$(document).ready(function () {
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: '/GpsRenewalProve/PrintGpsRenewalProveDataList',
        colNames: ['操作', '打印处理状态', '证明编号', '车牌号', '服务有效期开始时间', '服务有效期结束时间', '车牌颜色', '卫星定位装置模式', '车载号', '业主/车主', '所属业务员', '下单业务员', '下单时间'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 200, frozen: false, sortable: false },
            { name: 'printedHandleState', index: 'printedHandleState', width: 120, hidden: common.fieldVisible('PrintedHandleState') },
            { name: 'proveNumber', index: 'proveNumber', width: 100, hidden: common.fieldVisible('ProveNumber') },
            { name: 'carNum', index: 'carNum', width: 100, hidden: common.fieldVisible('CarNum') },
            {
                name: 'serveValidStartDate',
                index: 'serveValidStartDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidStartDate')
            },
            {
                name: 'serveValidLastDate',
                index: 'serveValidLastDate',
                width: 150,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('ServeValidLastDate')
            },
            { name: 'licensePlateColor', index: 'licensePlateColor', width: 120, hidden: common.fieldVisible('LicensePlateColor') },
            { name: 'gpsDeviceMode', index: 'gpsDeviceMode', width: 150, hidden: common.fieldVisible('GpsDeviceMode') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'carOwner', index: 'carOwner', width: 200, hidden: common.fieldVisible('CarOwner') },{ name: 'belongingBusiness', index: 'belongingBusiness', width: 100, hidden: common.fieldVisible('BelongingBusiness') },
            { name: 'creator', index: 'creator', width: 100, hidden: common.fieldVisible('Creator') },
            { name: 'createDateTime', index: 'createDateTime', width: 150, hidden: common.fieldVisible('CreateDateTime') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            for (var i = 0; i < dataIDs.length; i++) {
                var printedHandleState = allRowsInGrid[i].printedHandleState;
                var carNum = allRowsInGrid[i].carNum;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                if (printRight == "'True'") {
                    auditAction += "<a onclick=\"handleModel('" + dataIDs[i] + "','" + carNum + "','" + 0 + "')\" style='color:#337ab7; margin-left:15px'>打印证明</a>";
                    auditAction += "<a onclick=\"handleModel('" + dataIDs[i] + "','" + carNum + "','" + 1 + "')\" style='color:#337ab7; margin-left:15px'>打印主动安全</a>";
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
