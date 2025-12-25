$(document).ready(function () {
    window.__writeOffInstance = new WriteOffBase({
        apiUrl: "/Approval/GetGpsRenewalProve",
        requestMethod: "GET",
        uniqueField: "proveNumber",
        selectId: "#ProveSelect",
        batchInputId: "#batchProveInput",
        selectedContainerId: "#proveContainer",
        selectedCountId: "#selectedProveCount"
    });

    console.log("续费核销组件已初始化", window.__writeOffInstance);
});
