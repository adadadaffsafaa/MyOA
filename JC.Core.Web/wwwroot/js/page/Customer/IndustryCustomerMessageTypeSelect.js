var feeType = "服务费";

$("#ServiceFee").click(function () {
    feeType=$("#ServiceFee").val();
});

$("#InstallFee").click(function () {
    feeType = $("#InstallFee").val();
});

$("#btnSearch").click(function (e) {
    var id = $("#Id").val();
    var carType = $("#CarType").val();
    if (id != null) {
        $.ajax({
            type: 'POST',
            url: '/IndustryCustomerMessage/GetCustomer',	//查询该客户下是否已经存在付款申请单
            traditional: true,
            data: { Id: id, FeeType: feeType, CarType: carType},
            dataType: 'json',
            success: function (res) {
                if (res.carCount > 0) {
                    parent.layer.open({
                        title: "生成付款申请",
                        offset: 'auto',
                        skin: 'demo-class',
                        type: 2,
                        content: ['/IndustryCustomerMessage/PaymentFiling?FeeType=' + res.feeType + "&CarCount=" + res.carCount + "&CostomerUnit=" + res.costomerUnit + "&CarType=" + res.carType],
                        area: ['90%', '95%'],
                        closeBtn: 1,
                        end: function () {
                            $("#table_list").trigger("reloadGrid");
                        }
                    });
                } else {
                    layer.msg("该客户下没有新装未回款车辆");

                }
            }
            });
    } else {
        parent.layer.alert("请选择要查看的数据");
    }
});