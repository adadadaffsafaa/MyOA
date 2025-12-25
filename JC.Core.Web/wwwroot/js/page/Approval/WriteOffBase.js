function WriteOffBase(options) {
    this.apiUrl = options.apiUrl;                   // 查询接口
    this.requestMethod = options.requestMethod || "GET";
    this.uniqueField = options.uniqueField || "id"; // 校验唯一字段：车牌或编号
    this.primaryField = options.primaryField || "id"; // 提交用主键id
    this.selectId = options.selectId || "#selectElement";
    this.batchInputId = options.batchInputId || "#batchInput";
    this.batchAddBtnId = options.batchAddBtnId || "#btnBatchAdd";
    this.selectedContainerId = options.selectedContainerId || "#selectedContainer";
    this.selectedCountId = options.selectedCountId || "#selectedCount";
    this.hiddenIdsInput = options.hiddenIdsInput || null; // 可选，提交同步ID
    this.displayTextFn = options.displayTextFn || function (item) { return item[this.uniqueField]; };

    this.selectedItems = [];
    this.validatingItems = [];

    this.init();
}

WriteOffBase.prototype.init = function () {
    var self = this;

    // 初始化 select2 下拉
    self.initSelect();

    // 批量添加按钮
    if (self.batchAddBtnId) {
        $(self.batchAddBtnId).click(function () { self.batchAdd(); });
    }

    // 初始化隐藏 input
    self.syncHiddenInput();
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
                    return {
                        id: item[self.primaryField] || '',
                        text: self.displayTextFn(item),
                        originalData: item
                    };
                }).filter(function (item) {
                    return !self.selectedItems.some(function (sel) {
                        return sel[self.uniqueField] === item.originalData[self.uniqueField];
                    });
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

// 单条验证并添加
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
    if (!input) { layer.msg("请输入内容"); return; }

    var items = input.split(/[,，\n\r\s]+/).map(function (v) { return v.trim(); }).filter(function (v) { return v.length > 0; });
    items = items.filter(function (v, i, arr) { return arr.indexOf(v) === i; }); // 去重

    var newItems = items.filter(function (v) {
        return !self.selectedItems.some(function (x) { return x[self.uniqueField] === v; });
    });
    if (newItems.length === 0) { layer.msg("所有项已添加"); $(self.batchInputId).val(''); return; }

    var total = newItems.length, done = 0, successCount = 0, failCount = 0, failMsg = [];

    newItems.forEach(function (val) {
        if (self.validatingItems.indexOf(val) !== -1) { done++; failCount++; failMsg.push(val + " 正在验证"); checkDone(); return; }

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
                    else { failCount++; failMsg.push(val + " 未找到"); }
                } else { failCount++; failMsg.push(val + " 未找到"); }
                checkDone();
            },
            error: function () {
                var idx = self.validatingItems.indexOf(val); if (idx !== -1) self.validatingItems.splice(idx, 1);
                done++; failCount++; failMsg.push(val + " 验证失败"); checkDone();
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
};

// 更新显示
WriteOffBase.prototype.updateDisplay = function () {
    var self = this;
    var $container = $(self.selectedContainerId);
    var $count = $(self.selectedCountId);
    $count.text("(" + self.selectedItems.length + "个)");
    $container.empty();

    if (self.selectedItems.length === 0) {
        $container.html('<div style="color:#999;font-style:italic;text-align:center;">暂无选择项</div>');
    }

    self.selectedItems.forEach(function (item) {
        var displayText = self.displayTextFn(item);
        var $div = $('<div style="display:inline-block;margin:5px;padding:8px 12px;background:#fff;border:1px solid #ddd;border-radius:4px;box-shadow:0 1px 2px rgba(0,0,0,0.1)">' +
            '<span style="margin-right:10px;font-weight:500;color:#333;">' + displayText.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</span>' +
            '<button type="button" class="btn btn-xs btn-danger" style="padding:2px 8px;" onclick="window.__writeOffInstance.removeItem(\'' + item[self.uniqueField].replace(/'/g, "\\'") + '\')">' +
            '<i class="fa fa-times"></i> 删除</button></div>');
        $container.append($div);
    });

    self.syncHiddenInput();
};

// 同步隐藏input
WriteOffBase.prototype.syncHiddenInput = function () {
    if (this.hiddenIdsInput) {
        var ids = this.selectedItems.map(function (x) { return x[this.primaryField]; }.bind(this));
        $(this.hiddenIdsInput).val(ids.join(','));
    }
};

// 提交方法
WriteOffBase.prototype.submit = function (options) {
    var self = this;
    var ids = self.selectedItems.map(function (x) { return x[self.primaryField]; });
    if (!ids.length) { layer.msg("请选择项"); return; }
    if (!options.reason || !options.reason.trim()) { layer.msg("请输入原因"); return; }

    var token = $('input[name="__RequestVerificationToken"]').val();
    var $btn = $(options.submitBtn || "#btnSubmit"); var originalHtml = $btn.html();
    $btn.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> 提交中...');

    $.ajax({
        url: options.submitUrl,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ selectIds: ids, Reason: options.reason }),
        headers: { 'RequestVerificationToken': token },
        success: function (data) {
            $btn.removeAttr("disabled").html(originalHtml);
            if (data.success) { options.onSuccess && options.onSuccess(data); }
            else { options.onFail && options.onFail(data.message || "提交失败"); }
        },
        error: function () {
            $btn.removeAttr("disabled").html(originalHtml);
            options.onFail && options.onFail("提交失败，请重试");
        }
    });
};

// 初始化已有模型数据
WriteOffBase.prototype.initializeFromModel = function (modelItems) {
    if (!Array.isArray(modelItems)) return;
    var self = this;
    modelItems.forEach(function (item) {
        if (!self.selectedItems.some(function (x) { return x[self.uniqueField] === item[self.uniqueField]; })) {
            self.selectedItems.push(item);
        }
    });
    self.updateDisplay();
};
