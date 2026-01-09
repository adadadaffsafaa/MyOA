$(function () {
    WriteOffStartedList.init({
        processDefinitionKey: "renewal_prove_update_money",
        listTitle: "续费证明价格修改-已发起列表",
        addTitle: "续费证明价格修改-发起",
        addUrl: "/Approval/GpsRenewalProveUpdateMoney",
        againUrl: "/Approval/GpsRenewalProveUpdateMoneyAgainInitiate"
    });
});
