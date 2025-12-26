$(function () {
    WriteOffStartedList.init({
        processDefinitionKey: "new_install_unpaid_writeoff",
        listTitle: "新装未回款销账-已发起列表",
        addTitle: "新装未回款销账-发起",
        addUrl: "/Approval/InstallWriteOff",
        againUrl: "/Approval/InstallWriteOffAgainInitiate"
    });
});
