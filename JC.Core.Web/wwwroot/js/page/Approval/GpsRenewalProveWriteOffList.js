$(function () {
    WriteOffStartedList.init({
        processDefinitionKey: "renewal_prove_writeoff",
        listTitle: "续费证明销账-已发起列表",
        addTitle: "续费证明销账-发起",
        addUrl: "/Approval/GpsRenewalProveWriteOff",
        againUrl: "/Approval/GpsRenewalProveWriteOffAgainInitiate"
    });
});
