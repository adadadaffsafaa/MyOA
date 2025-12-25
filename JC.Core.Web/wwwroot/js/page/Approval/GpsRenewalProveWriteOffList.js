$(function () {
    WriteOffStartedList.init({
        bizType: "RENEWAL_PROVE_WRITROFF",
        listTitle: "续费证明销账-已发起列表",
        addTitle: "续费证明销账-发起",
        addUrl: "/Approval/GpsRenewalProveWriteOff",
        againUrl: "/Approval/GpsRenewalProveWriteOffAgainInitiate"
    });
});
