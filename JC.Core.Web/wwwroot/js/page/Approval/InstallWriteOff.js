$(document).ready(function () {
    window.__writeOffInstance = new WriteOffBase({
        apiUrl: "/Approval/GetInstallAccounts",
        requestMethod: "GET",
        uniqueField: "carNum",
        primaryField: "id", // 提交用主键ID
        selectId: "#CarNums",
        batchInputId: "#batchCarNumInput",
        batchAddBtnId: "#btnBatchAddCarNums",
        selectedContainerId: "#carNumsContainer",
        selectedCountId: "#selectedCarNumsCount",
        hiddenIdsInput: "#InstallAccountIds",
        displayTextFn: function (item) {
            var text = item.carNum || '';
            if (item.costomerUnit) text += " | 客户:" + item.costomerUnit;
            if (item.carType) text += " | 类型:" + item.carType;
            if (item.installDateStr) text += " | 安装:" + item.installDateStr;
            if (item.notReceivedAmount !== undefined) text += " | 未收:" + item.notReceivedAmount;
            return text;
        }
    });

    if (window.initialModelData) {
        __writeOffInstance.initializeFromModel(window.initialModelData);
    }

    $("#btnSubmit").click(function () {
        __writeOffInstance.submit({
            reason: $("#Reason").val(),
            submitUrl: "/Approval/SubmitInstallWriteOff",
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
            window.location.href = "/Approval/InstallWriteOffList";
        }
    });
});
