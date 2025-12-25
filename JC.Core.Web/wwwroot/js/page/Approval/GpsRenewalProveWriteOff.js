$(document).ready(function () {
    window.__writeOffInstance = new WriteOffBase({
        apiUrl: "/Approval/GetGpsRenewalProve",
        requestMethod: "GET",
        uniqueField: "proveNumber",
        primaryField: "id",
        selectId: "#ProveSelect",
        batchInputId: "#batchProveInput",
        batchAddBtnId: "#btnBatchAddProve",
        selectedContainerId: "#proveContainer",
        selectedCountId: "#selectedProveCount",
        displayTextFn: function (item) {
            var text = item.proveNumber || '';
            if (item.carNum) text += " | 车牌:" + item.carNum;
            if (item.costomerUnit) text += " | 客户:" + item.costomerUnit;
            if (item.serveValidStartDateStr && item.serveValidLastDateStr) text += " | 服务:" + item.serveValidStartDateStr + "-" + item.serveValidLastDateStr;
            if (item.money !== undefined) text += " | 金额:" + item.money;
            return text;
        }
    });

    if (window.initialModelData) {
        __writeOffInstance.initializeFromModel(window.initialModelData);
    }

    $("#btnSubmit").click(function () {
        __writeOffInstance.submit({
            reason: $("#Reason").val(),
            submitUrl: "/Approval/SubmitGpsRenewalProveWriteOff",
            onSuccess: function () { layer.msg("提交成功"); },
            onFail: function (msg) { layer.msg(msg, { icon: 2 }); }
        });
    });

    $("#btnClose").click(function () {
        // 尝试多种方式关闭窗口
        if (typeof parent !== 'undefined' && parent.layer) {
            try {
                var index = parent.layer.getFrameIndex(window.name);
                if (index !== undefined && index !== null) {
                    parent.layer.close(index);
                    return;
                }
            } catch (e) {
                console.log('关闭layer窗口失败:', e);
            }
        }

        // 如果是在iframe中，尝试关闭父窗口的layer
        if (window.parent && window.parent !== window) {
            try {
                if (window.parent.layer) {
                    var index = window.parent.layer.getFrameIndex(window.name);
                    if (index !== undefined && index !== null) {
                        window.parent.layer.close(index);
                        return;
                    }
                }
            } catch (e) {
                console.log('关闭父窗口layer失败:', e);
            }
        }

        // 回退到上一页
        if (window.history && window.history.length > 1) {
            window.history.back();
        } else {
            // 如果没有历史记录，跳转到列表页
            window.location.href = "/Approval/GpsRenewalProveWriteOffList";
        }
    });
});
