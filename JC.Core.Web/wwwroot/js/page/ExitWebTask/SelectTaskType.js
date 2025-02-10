var selectTaskType = "退网";

$("#ExitWeb").click(function () {
    selectTaskType = $("#ExitWeb").val();
});

$("#TimeOut").click(function () {
    selectTaskType = $("#TimeOut").val();
});

$("#RecoverUse").click(function () {
    selectTaskType = $("#RecoverUse").val();
});

$("#CarNumSold").click(function () {
    selectTaskType = $("#CarNumSold").val();
})

$("#ChangeCarNum").click(function () {
    selectTaskType = $("#ChangeCarNum").val();
});

$("#ChangeCustomer").click(function () {
    selectTaskType = $("#ChangeCustomer").val();
});

$("#PrivateShiftIndustry").click(function () {
    selectTaskType = $("#PrivateShiftIndustry").val();
});

$("#IndustryShiftPrivate").click(function () {
    selectTaskType = $("#IndustryShiftPrivate").val();
});

$("#btnSearch").click(function (e) {
    var url = '/ExitWebTask/AddExitTaskConfirm';
    var titleName = "退网下单";

    //根据不同的选项进入不同的入账页面
    if (selectTaskType == "退网") {
        url = '/ExitWebTask/AddExitTaskConfirm';
        titleName = "退网下单";
    } else if (selectTaskType == "报停") {
        url = '/ExitWebTask/AddExitTaskConfirm';
        titleName = "报停下单";
    } else if (selectTaskType == "恢复使用") {
        url = '/ExitWebTask/AddRecoverUseConfirm';
        titleName = "恢复使用下单";
    } else if (selectTaskType == "转卖") {
        url = '/ExitWebTask/AddExitTaskConfirm';
        titleName = "转卖下单";
    } else if (selectTaskType == "变更车牌") {
        url = '/ExitWebTask/AddChangeCarNumConfirm';
        titleName = "变更车牌下单";
    } else if (selectTaskType == "变更客户名称") {
        url = '/ExitWebTask/AddChangeCustomerConfirm';
        titleName = "变更客户名称下单";
    } else if (selectTaskType == "个人车转行业车") {
        url = '/ExitWebTask/AddPrivateShiftIndustryConfirm';
        titleName = "个人车转行业车下单";
    } else if (selectTaskType == "行业车转个人车") {
        url = '/ExitWebTask/AddIndustryShiftPrivateConfirm';
        titleName = "行业车转个人车下单";
    }

    var idArrayString = $("#IdArrayString").val();

    var idArray = idArrayString.split(',');

    $.ajax({
        type: 'POST',
        traditional: true,
        url: '/ExitWebTask/GetCarNumDate',	//这是后端接口的url
        data: { idArray: idArray, selectTaskType: selectTaskType },
        success: function (result) {
            if (!result.success) {
                alert(result.data);
            } else {
                parent.layer.open({
                    title: titleName,
                    offset: 'auto',
                    skin: 'demo-class',
                    type: 2,
                    content: [url + '?idArrayString=' + idArrayString + "&carNumString=" + result.data + "&selectTaskType=" + selectTaskType],
                    area: ['80%', '75%'],
                    closeBtn: 1,
                    end: function () {
                        $("#table_list").trigger("reloadGrid");
                    },
                });
            }
        },
    });
});