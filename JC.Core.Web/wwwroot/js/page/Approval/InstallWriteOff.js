$(document).ready(function () {
    window.__writeOffInstance = new WriteOffBase({
        apiUrl: "/Approval/GetInstallAccounts",          // 下拉搜索接口
        validationUrl: "/Approval/VerifyInstallAccountsData",  // 单条/批量验证接口
        requestMethod: "GET",
        uniqueField: "carNum",                           // 唯一字段为车牌
        primaryField: "id",                              // 提交使用主键ID
        selectId: "#CarNums",
        batchInputId: "#batchCarNumInput",
        batchAddBtnId: "#btnBatchAddCarNums",
        selectedContainerId: "#carNumsContainer",
        selectedCountId: "#selectedCarNumsCount",
        hiddenIdsInput: "#InstallAccountIds",
        displayTextFn: function (item) {                // 自定义显示文本
            var text = item.carNum;
            if (item.costomerUnit) text += " | " + item.costomerUnit;
            if (item.carType) text += " | " + item.carType;
            if (item.installDateStr) text += " | 安装:" + item.installDateStr;
            if (item.notReceivedAmount !== undefined) text += " | 未收:" + item.notReceivedAmount;
            return text;
        }
    });

    var initDataEl = document.getElementById("initData");
    if (initDataEl) {
        var ids = JSON.parse(initDataEl.getAttribute("data-ids"));
        if (ids && ids.length) {
            __writeOffInstance.initSelectedByIds(
                ids,
                "/Approval/GetInstallAccountsByIds"
            );
        }
    }

    // 提交按钮
    $("#btnSubmit").click(function () {
        var reason = $("#Reason").val();
        __writeOffInstance.submit({
            submitUrl: "/Approval/SubmitInstallWriteOff",
            hrefUrl: "/Approval/InstallWriteOffList", 
            reason: reason,
            btnId: "#btnSubmit",
            onSuccess: function () {
                layer.msg("提交成功", { icon: 1 });
                setTimeout(function () {
                    if (parent.layer) {
                        var index = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(index);
                    } else {
                        window.location.href = "/Approval/InstallWriteOffList";
                    }
                }, 800);
            },
            onFail: function (msg) {
                layer.msg(msg, { icon: 2 });
            }
        });
    });

    $("#btnClose").click(function () {
        __writeOffInstance.close({
            url: "/Approval/InstallWriteOffList",
        });
    });
});
