$(document).ready(function () {
    window.__writeOffInstance = new WriteOffBase({
        apiUrl: "/Approval/GetGpsRenewalProve",        // 下拉搜索接口
        validationUrl: "/Approval/VerifyGpsRenewalProveData", // 单条/批量验证接口
        requestMethod: "GET",
        uniqueField: "proveNumber",                    // 唯一字段为证明编号
        primaryField: "id",                            // 提交使用主键ID
        selectId: "#ProveSelect",
        batchInputId: "#batchProveInput",
        batchAddBtnId: "#btnBatchAddProves",
        selectedContainerId: "#proveContainer",
        selectedCountId: "#selectedProveCount",
        displayTextFn: function (item) {
            var text = item.proveNumber;
            if (item.carNum) text += " | 车牌:" + item.carNum;
            if (item.customerName) text += " | 客户:" + item.customerName;
            if (item.serveValidStartDateStr && item.serveValidLastDateStr) text += " | 服务:" + item.serveValidStartDateStr + "-" + item.serveValidLastDateStr;
            if (item.money !== undefined) text += " | 金额:" + item.money;
            return text;
        }
    });

    var initDataEl = document.getElementById("initData");
    if (initDataEl) {
        var ids = JSON.parse(initDataEl.getAttribute("data-ids"));
        if (ids && ids.length) {
            __writeOffInstance.initSelectedByIds(
                ids,
                "/Approval/GetGpsRenewalProveByIds"
            );
        }
    }

    // 提交按钮
    $("#btnSubmit").click(function () {
        var reason = $("#Reason").val();
        __writeOffInstance.submit({
            submitUrl: "/Approval/SubmitGpsRenewalProveWriteOff",
            hrefUrl: "/Approval/GpsRenewalProveWriteOffList",
            reason: reason,
            btnId: "#btnSubmit",
            onSuccess: function () {
                layer.msg("提交成功", { icon: 1 });
                setTimeout(function () {
                    if (parent.layer) {
                        var index = parent.layer.getFrameIndex(window.name);
                        parent.layer.close(index);
                    } else {
                        window.location.href = "/Approval/GpsRenewalProveWriteOffList";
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
            url: "/Approval/GpsRenewalProveWriteOffList",
        });
    });
});
