function WriteOffBase(options) {
    this.apiUrl = options.apiUrl;
    this.requestMethod = options.requestMethod || "GET";
    this.uniqueField = options.uniqueField || "id";
    this.selectId = options.selectId || "#ProveSelect";
    this.batchInputId = options.batchInputId || "#batchProveInput";
    this.selectedContainerId = options.selectedContainerId || "#proveContainer";
    this.selectedCountId = options.selectedCountId || "#selectedProveCount";
    this.selectedItems = [];
    this.validatingItems = [];

    this.init();
}

WriteOffBase.prototype.init = function () {
    var self = this;
    self.initSelect();

    // 点击关闭按钮
    $("#btnClose").click(function () {
        if (typeof parent !== 'undefined' && parent.layer) {
            try {
                var index = parent.layer.getFrameIndex(window.name);
                if (index !== undefined && index !== null) {
                    parent.layer.close(index);
                    return;
                }
            } catch (e) { }
        }
        if (window.history && window.history.length > 1) {
            window.history.back();
        } else {
            window.location.href = "/";
        }
    });

    $("#btnSubmit").click(function () {
        self.submitApproval();
    });
};

// 初始化 select2 下拉
WriteOffBase.prototype.initSelect = function () {
    var self = this;
    if ($(self.selectId).data('select2')) {
        $(self.selectId).off('select2:select').select2('destroy');
    }

    $(self.selectId).select2({
        placeholder: "请选择",
        allowClear: true,
        width: 'resolve',
        ajax: {
            url: self.apiUrl,
            dataType: 'json',
            delay: 250,
            data: function (params) {
                return { keyword: params.term || '' };
            },
            processResults: function (data) {
                if (!data) return { results: [], pagination: { more: false } };
                var results = (data || []).map(function (item) {
                    var displayText = item.carNum || '';
                    if (item.proveNumber) displayText += " | 编号:" + item.proveNumber;
                    if (item.serveValidStartDateStr && item.serveValidLastDateStr) displayText += " | 服务时间:" + item.serveValidStartDateStr + "-" + item.serveValidLastDateStr;
                    if (item.money !== undefined) displayText += " | 金额:" + item.money;
                    return { id: item.id || item.Id || '', text: displayText, originalData: item };
                }).filter(function (item) {
                    return !self.selectedItems.some(function (sel) { return sel[self.uniqueField] === item.originalData[self.uniqueField]; });
                });
                return { results: results, pagination: { more: false } };
            },
            cache: true
        },
        minimumInputLength: 0
    }).on('select2:select', function (e) {
        if (e.params.data && e.params.data.originalData) {
            self.validateAndAdd(e.params.data.originalData);
        }
    });
};

// 验证并添加单条
WriteOffBase.prototype.validateAndAdd = function (itemData) {
    var self = this;
    var uniqueValue = itemData[self.uniqueField];
    if (!uniqueValue) return;

    if (self.selectedItems.some(function (x) { return x[self.uniqueField] === uniqueValue; })) {
        layer.msg("已添加");
        return;
    }

    if (self.validatingItems.indexOf(uniqueValue) !== -1) {
        layer.msg("正在验证中，请稍候");
        return;
    }
    self.validatingItems.push(uniqueValue);

    $.ajax({
        url: self.apiUrl,
        type: self.requestMethod,
        data: { keyword: uniqueValue },
        success: function (result) {
            var idx = self.validatingItems.indexOf(uniqueValue);
            if (idx !== -1) self.validatingItems.splice(idx, 1);

            if (result && Array.isArray(result) && result.length > 0) {
                var matched = result.find(function (i) { return i[self.uniqueField] === uniqueValue; });
                if (matched) {
                    self.selectedItems.push(matched);
                    self.updateDisplay();
                    $(self.selectId).val(null).trigger('change');
                    self.initSelect();
                    layer.msg("添加成功");
                } else {
                    layer.msg("未找到匹配数据");
                }
            } else {
                layer.msg("未找到匹配数据");
            }
        },
        error: function () {
            var idx = self.validatingItems.indexOf(uniqueValue);
            if (idx !== -1) self.validatingItems.splice(idx, 1);
            layer.msg("验证失败，请重试");
        }
    });
};

// 批量添加
WriteOffBase.prototype.batchAdd = function () {
    var self = this;
    var input = $(self.batchInputId).val().trim();
    if (!input) { layer.msg("请输入编号"); return; }

    var items = input.split(/[,，\n\r\s]+/).map(function (v) { return v.trim(); }).filter(function (v) { return v.length > 0; });
    items = items.filter(function (v, i, arr) { return arr.indexOf(v) === i; }); // 去重

    var newItems = items.filter(function (v) {
        return !self.selectedItems.some(function (x) { return x[self.uniqueField] === v; });
    });
    if (newItems.length === 0) { layer.msg("所有编号已添加"); $(self.batchInputId).val(''); return; }

    var total = newItems.length, done = 0, successCount = 0, failCount = 0, failMsg = [];

    newItems.forEach(function (val) {
        if (self.validatingItems.indexOf(val) !== -1) {
            done++; failCount++; failMsg.push(val + "正在验证"); checkDone(); return;
        }
        self.validatingItems.push(val);

        $.ajax({
            url: self.apiUrl,
            type: self.requestMethod,
            data: { keyword: val },
            success: function (result) {
                var idx = self.validatingItems.indexOf(val); if (idx !== -1) self.validatingItems.splice(idx, 1);
                done++;
                if (result && Array.isArray(result) && result.length > 0) {
                    var matched = result.find(function (i) { return i[self.uniqueField] === val; });
                    if (matched) { self.selectedItems.push(matched); successCount++; }
                    else { failCount++; failMsg.push(val + "未找到"); }
                } else { failCount++; failMsg.push(val + "未找到"); }
                checkDone();
            },
            error: function () {
                var idx = self.validatingItems.indexOf(val); if (idx !== -1) self.validatingItems.splice(idx, 1);
                done++; failCount++; failMsg.push(val + "验证失败"); checkDone();
            }
        });
    });

    function checkDone() {
        if (done >= total) {
            self.updateDisplay();
            $(self.batchInputId).val('');
            self.initSelect();
            var msg = "批量完成，成功: " + successCount + "，失败: " + failCount;
            if (failMsg.length > 0) msg += "\n" + failMsg.slice(0, 3).join("; ") + (failMsg.length > 3 ? "（还有 " + (failMsg.length - 3) + " 条）" : "");
            layer.msg(msg, { time: 5000 });
        }
    }
};

// 删除
WriteOffBase.prototype.removeItem = function (uniqueValue) {
    var self = this;
    self.selectedItems = self.selectedItems.filter(function (x) { return x[self.uniqueField] !== uniqueValue; });
    self.updateDisplay();
    self.initSelect();
    layer.msg("删除成功");
};

// 更新显示
WriteOffBase.prototype.updateDisplay = function () {
    var self = this;
    var $container = $(self.selectedContainerId);
    var $count = $(self.selectedCountId);
    $count.text("(" + self.selectedItems.length + "个)");
    $container.empty();

    if (self.selectedItems.length === 0) {
        $container.html('<div style="color:#999;font-style:italic;text-align:center;">暂无选择的证明</div>');
        return;
    }

    self.selectedItems.forEach(function (item) {
        var displayText = item.carNum || '';
        if (item.proveNumber) displayText += " | 编号:" + item.proveNumber;
        if (item.serveValidStartDateStr && item.serveValidLastDateStr) displayText += " | 服务时间:" + item.serveValidStartDateStr + "-" + item.serveValidLastDateStr;
        if (item.money !== undefined) displayText += " | 金额:" + item.money;
        var $div = $('<div style="display:inline-block;margin:5px;padding:8px 12px;background:#fff;border:1px solid #ddd;border-radius:4px;box-shadow:0 1px 2px rgba(0,0,0,0.1)">' +
            '<span style="margin-right:10px;font-weight:500;color:#333;">' + displayText.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</span>' +
            '<button type="button" class="btn btn-xs btn-danger" style="padding:2px 8px;" onclick="window.__writeOffInstance.removeItem(\'' + item[self.uniqueField].replace(/'/g, "\\'") + '\')">' +
            '<i class="fa fa-times"></i> 删除</button></div>');
        $container.append($div);
    });
};

// 提交
WriteOffBase.prototype.submitApproval = function () {
    var self = this;
    var ids = self.selectedItems.map(function (x) { return x[self.uniqueField]; });
    var reason = $("#Reason").val();
    if (!ids.length) { layer.msg("请选择证明"); return; }
    if (!reason || reason.trim() === "") { $("#Reason").focus().addClass("error-border"); setTimeout(function () { $("#Reason").removeClass("error-border"); }, 2000); layer.msg("请填写核销原因"); return; }

    var token = $('input[name="__RequestVerificationToken"]').val();
    var $btn = $("#btnSubmit"); var originalHtml = $btn.html();
    $btn.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> 提交中...');
    $.ajax({
        url: '/Approval/SubmitRenewalWriteOff',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ ProveIds: ids, Reason: reason }),
        headers: { 'RequestVerificationToken': token },
        success: function (data) {
            $btn.removeAttr("disabled").html(originalHtml);
            if (data.success) {
                layer.msg("提交成功", { icon: 1 });
                setTimeout(function () {
                    if (parent.layer) {
                        try {
                            var index = parent.layer.getFrameIndex(window.name);
                            if (index !== undefined) { parent.layer.close(index); return; }
                        } catch (e) { }
                    }
                    window.location.href = "/Approval/InstallWriteOffList";
                }, 800);
            } else { layer.msg(data.message || "提交失败", { icon: 2 }); }
        },
        error: function () { $btn.removeAttr("disabled").html(originalHtml); layer.msg("提交失败，请重试", { icon: 2 }); }
    });
};
