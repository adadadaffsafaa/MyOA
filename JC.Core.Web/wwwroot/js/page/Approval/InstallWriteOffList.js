$(function () {
    WriteOffStartedList.init({
        bizType: "NEW_INSTALL_UNPAID_WRITROFF",
        listTitle: "新装未回款销账-已发起列表",
        addTitle: "新装未回款销账-发起",
        addUrl: "/Approval/InstallWriteOff",
        againUrl: "/Approval/InstallWriteOffAgainInitiate"
    });
});
