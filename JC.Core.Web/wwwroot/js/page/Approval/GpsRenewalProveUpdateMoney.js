$(function () {

    // 初始化基础实例
    window.__updateMoneyInstance = new UpdateMoneyBase({
        apiUrl: "/Approval/GetGpsRenewalProve",           // 下拉搜索完整数据
        submitUrl: "/Approval/SubmitGpsRenewalProveUpdateMoney",
        hrefUrl: "/Approval/GpsRenewalProveUpdateMoneyList",
        selectId: "#ProveSelect",
        batchInputId: "#batchProveInput",
        tableId: "#selectedTable",

        primaryField: "id",
        moneyField: "money",

        displayTextFn: function (item) {
            var text = item.proveNumber;
            if (item.carNum) text += " | 车牌:" + item.carNum;
            if (item.customerName) text += " | 客户:" + item.customerName;
            if (item.serveValidStartDateStr && item.serveValidLastDateStr) text += " | 服务:" + item.serveValidStartDateStr + "-" + item.serveValidLastDateStr;
            if (item.money !== undefined) text += " | 金额:" + item.money;
            return text;
        },

        columns: [
            { title: "证明编号", field: "proveNumber" },
            { title: "车牌号", field: "carNum" },
            { title: "服务开始期", field: "serveValidStartDateStr" },
            { title: "服务结束期", field: "serveValidLastDateStr" },
            { title: "原金额", field: "money" },
            { title: "修改后金额", field: "newMoney" , editable: true }
        ]
    });

    // 单条批量修改金额输入框
    $("#btnBatchSetMoney").click(function () {
        var v = $("#batchNewMoney").val();
        if (!v) return layer.msg("请输入金额");
        __updateMoneyInstance.batchSetMoney(v);
    });

    // 批量添加证明编号
    $("#btnBatchAdd").click(function () {
        var input = $("#batchProveInput").val().trim();
        if (!input) { layer.msg("请输入编号"); return; }

        var values = input.split(/[,，\n\r\s]+/).map(x => x.trim()).filter(x => x);
        if (!values.length) { layer.msg("没有有效编号"); return; }

        // 去重
        values = values.filter((v, i, arr) => arr.indexOf(v) === i);

        var total = values.length, done = 0, successIds = [], failCount = 0, failMsg = [];

        values.forEach(function (val) {
            // 已选项跳过
            if (__updateMoneyInstance.selectedItems.some(x => x.proveNumber === val)) {
                done++; failCount++; failMsg.push(val + " 已存在"); checkDone(); return;
            }

            // 调用校验接口
            $.get("/Approval/VerifyGpsRenewalProveData", { value: val }, function (res) {
                done++;
                if (res.success) {
                    successIds.push(val); // 校验通过收集编号
                } else {
                    failCount++; failMsg.push(val + "：" + (res.message || "验证失败"));
                }
                checkDone();
            }).fail(function () {
                done++; failCount++; failMsg.push(val + " 验证失败"); checkDone();
            });
        });

        function checkDone() {
            if (done >= total) {
                if (successIds.length) {
                    // 调用获取完整对象接口
                    $.ajax({
                        url: "/Approval/GetGpsRenewalProveByNumbers",
                        type: "GET",
                        traditional: true,
                        data: { numbers: successIds },
                        success: function (list) {
                            list.forEach(function (item) {
                                // 添加到 UpdateMoneyBase 实例
                                __updateMoneyInstance.addItem(item);
                            });
                            // 渲染表格
                            __updateMoneyInstance.renderBody();

                            // 清空输入框
                            $("#batchProveInput").val('');
                            // 提示结果
                            var msg = "批量完成，成功: " + successIds.length + "，失败: " + failCount;
                            if (failMsg.length) msg += "\n" + failMsg.slice(0, 3).join("; ") + (failMsg.length > 3 ? "（还有 " + (failMsg.length - 3) + " 条）" : "");
                            layer.msg(msg, { time: 5000 });
                        }
                    });
                }
            }
        }
    });

    var initDataEl = document.getElementById("initData");
    if (initDataEl) {
        var selectedItems = JSON.parse(initDataEl.getAttribute("data-ids"));
        if (selectedItems && selectedItems.length) {
            __updateMoneyInstance.initSelectedByIds(
                selectedItems
            );
        }
    }

    // 提交
    $("#btnSubmit").click(function () {
        var reason = $("#Reason").val();

        __updateMoneyInstance.submit({
            reason: reason,
            btnId: "#btnSubmit",
            onFail: function (msg) {
                layer.msg(msg, { icon: 2 });
            }
        });
    });

    // 关闭
    $("#btnClose").click(function () {
        __updateMoneyInstance.close();
    });

});
