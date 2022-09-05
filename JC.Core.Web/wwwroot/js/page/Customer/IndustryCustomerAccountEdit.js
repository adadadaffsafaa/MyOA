$("#Select").click(function (e) {
    if ($("#SelectDiv").attr("style") == "display: none;") {
        $("#table_list").setGridHeight($(window).height() * 0.7 - $("#SelectDiv").height());
    } else {
        $("#table_list").setGridHeight($(window).height() * 0.7);
    }
    $("#SelectDiv").toggle();
});

function deleteModel(id) {
    parent.layer.confirm("是否删除", {
        btn: ['是', '否']
    }, function () {
        if (id != null) {
            $.ajax({
                url: '/IndustryCustomerAccount/DeleteCarPay',
                dataType: "json",
                async: true,
                type: "POST",
                data: { id: id },
                success: function (result) {
                    if (result) {
                        parent.layer.msg('删除成功！');
                        searchData();
                    } else {
                        parent.layer.msg('保存失败！');
                    }
                },
            });
        } else {
            parent.layer.alert("请选择你要删除的车辆");
        }
    })
}

$('#ServiceBeginTime').datetimepicker({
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

$('#ServiceEndTime').datetimepicker({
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

$('#StartNextTimePayDate').datetimepicker({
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

$('#EndNextTimePayDate').datetimepicker({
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

function editModel(id) {
    if (id != null) {
        parent.layer.open({
            title: "查看车辆明细",
            offset: 'auto',
            skin: 'demo-class',
            type: 2,
            content: ['/IndustryCustomerAccount/EditCarPay?id=' + id],
            area: ['75%', '95%'],
            closeBtn: 1,
            end: function () {
                $("#table_list").trigger("reloadGrid");
            }
        });
    } else {
        parent.layer.alert("请选择你要编辑的车辆");
    }
}

function batchEdit() {
    var batchEditDatas = JucheapGrid.GetDataTableDeleteData();
    if (batchEditDatas.Len > 0 && batchEditDatas.Data.length > 0) {
        $.ajax({
            url: "/IndustryCustomerAccount/BatchEdit",
            type: "POST",
            dataType: "json",
            data: JSON.stringify(batchEditDatas.Data),
            contentType: "application/json, charset=utf-8",
            success: function (res) {
                if (common.isString(res)) {
                    parent.layer.msg("操作失败：" + res, { icon: 2 });
                } else {
                    parent.layer.open({
                        title: "批量编辑",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/IndustryCustomerAccount/BatchEdits'],
                        area: ['70%', '75%'],
                        closeBtn: 1,
                        success: function (dom) {
                            var a = $(dom[0]).find("iframe").eq(0).contents();
                            a.find("#Remarks").val(res.remarks);
                            a.find("#Ids").val(res.ids);
                        },
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                }
            }
        });
    } else {
        parent.layer.alert("请选择要操作的数据！");
    }
}

$("#btnSave").click(function () {
    $.ajax({
        url: '/IndustryCustomerAccount/EditSaveCarPay',
        dataType: "json",
        async: true,
        type: "POST",
        data: $('#FromIndustryCustomerAccountEditCarPay').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBatchSave").click(function () {
    var motorCade = $("#MotorCade").val(); //车队名
    var month = $("#Month").val(); //月份
    var serviceBeginTime = $("#ServiceBeginTime").val(); //服务起始时间
    var serviceEndTime = $("#ServiceEndTime").val(); //服务截止时间
    var serviceFee = $("#ServiceFee").val(); //服务费
    var installFee = $("#InstallFee").val(); //设备费
    var money = $("#Money").val(); //金额
    var remarks = $("#Remarks").val(); //备注

    if (common.isEmpty(motorCade) && month == 0 && common.isEmpty(serviceBeginTime) && common.isEmpty(serviceEndTime) && common.isEmpty(serviceFee) && common.isEmpty(installFee) && common.isEmpty(money) && common.isEmpty(remarks)) {
        layer.msg("不能全部都为空");
        return false;
    }

    $.ajax({
        url: '/IndustryCustomerAccount/SaveBatchEdit',
        dataType: "json",
        type: "POST",
        data: $('#FromIndustryCustomerAccountAddEdit').serialize(),
        success: function (result) {
            if (result) {
                parent.layer.msg('保存成功！');
                var index = parent.layer.getFrameIndex(window.name);
                parent.layer.close(index);
                $("#table_list").trigger("reloadGrid");
            } else {
                parent.layer.msg('保存失败！');
            }
        },
    });
});

$("#btnBack").bind("click", function () {
    parent.layer.close(parent.layer.getFrameIndex(window.name));
})

function searchData() {
    var json = {
        CarNum: $("#CarNum").val(),
        TerminalID: $("#TerminalID").val(),
        StartNextTimePayDate: $("#StartNextTimePayDate").val(),
        EndNextTimePayDate: $("#EndNextTimePayDate").val(),
    };
    XPage.Search(json);
};

$(document).ready(function () {
    var industryCustomerAccountId = $("#IndustryCustomerAccountId").val();
    var config = {
        title: '列表',
        shrinkToFit: false,//当为ture时，调整列宽度不会改变表格的宽度。当shrinkToFit 为false时，此属性会被忽略
        autowidth: true,//如果为ture时，则当表格在首次被创建时会根据父元素比例重新调整表格宽度
        autoScroll: false,
        frozen: true,
        url: "/IndustryCustomerAccount/GetCarPayEdit?IndustryCustomerAccountId=" + industryCustomerAccountId,
        colNames: ['编辑', '删除', '车队名', '车牌号', '车载号', '服务起始时间', '服务截止时间', '月份', '服务费/年', '设备费/年', '金额', '备注'],
        colModel: [
            { name: 'Edit', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'Deletes', index: 'Edit', width: 50, frozen: true, sortable: false },
            { name: 'motorCade', index: 'motorCade', width: 120, hidden: common.fieldVisible('MotorCade') },
            { name: 'carNum', index: 'carNum', width: 120, hidden: common.fieldVisible('CarNum') },
            { name: 'terminalID', index: 'terminalID', width: 120, hidden: common.fieldVisible('TerminalID') },
            { name: 'serviceBeginTimeEx', index: 'serviceBeginTimeEx', width: 120, hidden: common.fieldVisible('ServiceBeginTimeEx') },
            { name: 'serviceEndTimeEx', index: 'serviceEndTimeEx', width: 120, hidden: common.fieldVisible('ServiceEndTimeEx') },
            { name: 'month', index: 'month', width: 70, hidden: common.fieldVisible('Month') },
            { name: 'serviceFee', index: 'serviceFee', width: 120, hidden: common.fieldVisible('ServiceFee') },
            { name: 'installFee', index: 'installFee', width: 120, hidden: common.fieldVisible('InstallFee') },
            { name: 'money', index: 'money', width: 120, hidden: common.fieldVisible('Money') },
            { name: 'remarks', index: 'remarks', width: 120, hidden: common.fieldVisible('Remarks') },
        ],
        gridComplete: function () {
            var dataIDs = jQuery("#table_list").jqGrid('getDataIDs');
            for (var i = 0; i < dataIDs.length; i++) {
                var ids = dataIDs[i];
                var id = ids.split("|");
                var edit = "";
                var deletes = "";
                jQuery("#table_list").setRowData(dataIDs[i], false, { height: 55 });//将行对齐
                edit = "<div class=\"btnPrice\" onclick=\"editModel('" + id[0] + "')\"></div>";
                deletes = "<div class=\"btnPrice\" onclick=\"deleteModel('" + id[0] + "')\"></div>";
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Edit: edit });
                jQuery("#table_list").jqGrid('setRowData', dataIDs[i], { Deletes: deletes });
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