$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

$('#ShCoordinateId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#OversightPeopleId').select2({
    placeholder: "",
    allowClear: true,
    ajax: {
        url: '/TypeGroup/GetTypes_User',
        dataType: 'json'
    }
});

$('#StartInstallersOrMaintainSelectDate').datetimepicker({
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

$('#EndInstallersOrMaintainSelectDate').datetimepicker({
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

function selectModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "设备提成详情",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/TechnicalServiceCommission/Select?id=' + id],
            area: ['90%', '85%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
}

//时间段上月时间
$("#onMonth").click(function () {
    var onDate = new Date();
    onFullYear = onDate.getFullYear();
    onMont = onDate.getMonth();
    var onFirstDay = new Date(onFullYear, onMont - 1, 1).format('yyyy-MM-dd');
    var onLastDay = new Date(onFullYear, onMont, 0).format('yyyy-MM-dd');
    $("#StartInstallersOrMaintainSelectDate").val(onFirstDay);
    $("#EndInstallersOrMaintainSelectDate").val(onLastDay);
    var json = filterJson();
    XPage.Search(json);
});
//时间段本月时间
$("#rootMonth").click(function () {
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    rootMont = rootDate.getMonth();
    var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
    $("#StartInstallersOrMaintainSelectDate").val(rootFirstDay);
    $("#EndInstallersOrMaintainSelectDate").val(rootLastDay);
    var json = filterJson();
    XPage.Search(json);
});

//时间段上年度时间
$("#onYear").click(function () {
    var onDate = new Date();
    onFullYear = onDate.getFullYear();
    var onFirstDay = new Date(onFullYear - 1, 0, 1).format('yyyy-MM-dd');
    var onLastDay = new Date(onFullYear - 1, 12, 0).format('yyyy-MM-dd');
    $("#StartInstallersOrMaintainSelectDate").val(onFirstDay);
    $("#EndInstallersOrMaintainSelectDate").val(onLastDay);
    var json = filterJson();
    XPage.Search(json);
});

//时间段本年度时间
$("#rootYear").click(function () {
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    var rootFirstDay = new Date(rootFullYear, 0, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, 12, 0).format('yyyy-MM-dd');
    $("#StartInstallersOrMaintainSelectDate").val(rootFirstDay);
    $("#EndInstallersOrMaintainSelectDate").val(rootLastDay);
    var json = filterJson();
    XPage.Search(json);
});

function Exprot() {
    var json = filterJson();

    var o = jQuery("#table_list");
    var rowNum = o.jqGrid('getRowData'); //获取列表行数量
    if (rowNum.length > 0) {
        $('#loading').show();
        layer.msg("正在导出...");
        $.ajax({
            url: '/TechnicalServiceCommission/ExportExcel',
            data: json,
            success: function (result) {
                $('#loading').hide();
                if (result.success) {
                    // 新文件名
                    const newFileName = '技服提成';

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
        alert("无数据，无法导出！");
    }
}


function searchData() {
    var json = filterJson();
    XPage.Search(json);
    document.getElementById("Select").click();
}

function filterJson() {
    return {
        Costomerunit: $("#Costomerunit").val(),
        CarNum: $("#CarNum").val(),
        StartInstallersOrMaintainSelectDate: $("#StartInstallersOrMaintainSelectDate").val(),
        EndInstallersOrMaintainSelectDate: $("#EndInstallersOrMaintainSelectDate").val(),
        CommissionType: $("#CommissionType").val(),
        FrameNumber: $("#FrameNumber").val(),
        ShCoordinateId: $("#ShCoordinateId").val(),
        OversightPeopleId: $("#OversightPeopleId").val(),
    };
}

$(document).ready(function () {

    //默认时间为当月第一天跟最后一天
    var rootDate = new Date();
    rootFullYear = rootDate.getFullYear();
    rootMont = rootDate.getMonth();
    var rootFirstDay = new Date(rootFullYear, rootMont, 1).format('yyyy-MM-dd');
    var rootLastDay = new Date(rootFullYear, rootMont + 1, 0).format('yyyy-MM-dd');
    $("#StartInstallersOrMaintainSelectDate").val(rootFirstDay);
    $("#EndInstallersOrMaintainSelectDate").val(rootLastDay);

    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        rownumbers: true,//显示序列号
        rownumWidth: 60,　　//序号列宽
        url: '/TechnicalServiceCommission/GetListWithPager',
        colNames: ['操作', "总金额", "安装或者维护id", '客户单位名称', '车牌号', '车架号', '安装/维护时间', '提成类型', '审核人', '负责人', '金额占有比例', '金额合计'],
        colModel: [
            { name: 'auditAction', index: 'auditAction', width: 90, frozen: false, sortable: false },
            { name: 'totalMoney', index: 'totalMoney', width: 180, hidden: common.fieldVisible('TotalMoney'), hidden: true },
            { name: 'installOrMaintainSelectId', index: 'installOrMaintainSelectId', width: 180, hidden: common.fieldVisible('InstallOrMaintainSelectId'), hidden: true },
            { name: 'costomerunit', index: 'costomerunit', width: 200, hidden: common.fieldVisible('Costomerunit') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'frameNumber', index: 'frameNumber', width: 120, hidden: common.fieldVisible('FrameNumber') },
            {
                name: 'installersOrMaintainSelectDate',
                index: 'installersOrMaintainSelectDate',
                width: 120,
                formatter: "date",
                formatoptions: { srcformat: 'Y-m-d', newformat: 'Y-m-d' },
                hidden: common.fieldVisible('InstallersOrMaintainSelectDate')
            },
            { name: 'commissionType', index: 'commissionType', width: 120, hidden: common.fieldVisible('CommissionType') },
            { name: 'shCoordinate', index: 'shCoordinate', width: 120, hidden: common.fieldVisible('ShCoordinate') },
            { name: 'oversightPeople', index: 'oversightPeople', width: 120, hidden: common.fieldVisible('OversightPeople') },
            { name: 'moneyRatio', index: 'moneyRatio', width: 120, hidden: common.fieldVisible('MoneyRatio') },
            { name: 'amount', index: 'amount', width: 120, hidden: common.fieldVisible('Amount') },
        ], gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            var allRowsInGrid = jQuery('#table_list').jqGrid('getRowData');
            var totalMoney = 0;
            if (dataIDs.length > 0) {
                 totalMoney = allRowsInGrid[0].totalMoney;
            }
            $("#TotalMoney").text(totalMoney);

            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var commissionType = allRowsInGrid[i].commissionType;
                var installOrMaintainSelectId = allRowsInGrid[i].installOrMaintainSelectId;

                var auditAction = "";
                //更新行的值，rowid为行id。
                //data值格式：{ name1: value1, name2: value2… } name为colModel中名称；
                //cssprop：如果是string则会使用addClass方法将其加入到行的css中，如果是array或者对象 则会直接加到style属性中
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });

                auditAction += "<div style='text-align: center;'>";

                if (commissionType == "安装") {
                    auditAction += "<a onclick=\"selectModel('" + installOrMaintainSelectId + "')\" style='color:#337ab7'>查看</a>";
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