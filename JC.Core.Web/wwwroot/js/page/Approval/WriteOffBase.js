/**
 * WriteOffBase.js - 核销基础组件
 * options:
 *   apiUrl: 下拉搜索接口
 *   validationUrl: 单条/批量验证接口（返回 { success, message }）
 *   requestMethod: GET/POST
 *   uniqueField: 唯一字段（车牌/编号）
 *   primaryField: 提交时使用的主键字段
 *   selectId: 下拉元素ID
 *   batchInputId: 批量输入框ID
 *   batchAddBtnId: 批量添加按钮ID
 *   selectedContainerId: 已选项容器ID
 *   selectedCountId: 已选数量显示ID
 *   hiddenIdsInput: 隐藏提交ID input（可选）
 *   displayTextFn: 函数(item) => string，自定义显示文本
 */
function WriteOffBase(options) {
    this.apiUrl = options.apiUrl;
    this.validationUrl = options.validationUrl;
    this.requestMethod = options.requestMethod || "GET";
    this.uniqueField = options.uniqueField || "id";
    this.primaryField = options.primaryField || "id";
    this.selectId = options.selectId;
    this.batchInputId = options.batchInputId;
    this.batchAddBtnId = options.batchAddBtnId;
    this.selectedContainerId = options.selectedContainerId;
    this.selectedCountId = options.selectedCountId;
    this.hiddenIdsInput = options.hiddenIdsInput;
    this.displayTextFn = options.displayTextFn || function (item) { return item[self.uniqueField]; };

    this.selectedItems = [];
    this.validatingItems = [];

    this.init();
}

// 初始化
WriteOffBase.prototype.init = function () {
    var self = this;

    // 初始化 select2 下拉
    self.initSelect();

    // 批量添加按钮
    if (self.batchAddBtnId) {
        $(self.batchAddBtnId).click(function () {
            self.batchAdd();
        });
    }

    // 隐藏提交 input
    self.updateHiddenInput();
};

// 初始化下拉 select2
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
                    return { id: item[self.uniqueField], text: self.displayTextFn(item), originalData: item };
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

// 单条验证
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
        url: self.validationUrl,
        type: 'GET',
        data: { id: itemData.id }, // 单条验证传入 id
        success: function (res) {
            var idx = self.validatingItems.indexOf(uniqueValue);
            if (idx !== -1) self.validatingItems.splice(idx, 1);

            if (res.success) {
                self.selectedItems.push(itemData);
                self.updateDisplay();
                $(self.selectId).val(null).trigger('change');
                self.initSelect();
                layer.msg("添加成功");
            } else {
                layer.msg(res.message || "验证失败");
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
            url: self.validationUrl,
            type: 'GET',
            data: { value: val }, // 批量验证传入 value
            success: function (res) {
                var idx = self.validatingItems.indexOf(val); if (idx !== -1) self.validatingItems.splice(idx, 1);
                done++;
                if (res.success) {
                    self.selectedItems.push({ [self.uniqueField]: val, id: val }); // 如果后端没有返回完整对象，可先存 val
                    successCount++;
                } else {
                    failCount++; failMsg.push(val + ": " + res.message);
                }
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
            self.updateHiddenInput();
            var msg = "批量完成，成功: " + successCount + "，失败: " + failCount;
            if (failMsg.length > 0) msg += "\n" + failMsg.slice(0, 3).join("; ") + (failMsg.length > 3 ? "（还有 " + (failMsg.length - 3) + " 条）" : "");
            layer.msg(msg, { time: 5000 });
        }
    }
};

// 删除已选项
WriteOffBase.prototype.removeItem = function (uniqueValue) {
    var self = this;
    self.selectedItems = self.selectedItems.filter(function (x) { return x[self.uniqueField] !== uniqueValue; });
    self.updateDisplay();
    self.initSelect();
    self.updateHiddenInput();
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
        $container.html('<div style="color:#999;font-style:italic;text-align:center;">暂无选择项</div>');
        return;
    }

    self.selectedItems.forEach(function (item) {
        var text = self.displayTextFn(item);
        var $div = $('<div style="display:inline-block;margin:5px;padding:8px 12px;background:#fff;border:1px solid #ddd;border-radius:4px;box-shadow:0 1px 2px rgba(0,0,0,0.1)">' +
            '<span style="margin-right:10px;font-weight:500;color:#333;">' + text.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</span>' +
            '<button type="button" class="btn btn-xs btn-danger" style="padding:2px 8px;" onclick="window.__writeOffInstance.removeItem(\'' + item[self.uniqueField].replace(/'/g, "\\'") + '\')">' +
            '<i class="fa fa-times"></i> 删除</button></div>');
        $container.append($div);
    });

    self.updateHiddenInput();
};

// 更新隐藏 input（提交用主键）
WriteOffBase.prototype.updateHiddenInput = function () {
    var self = this;
    if (self.hiddenIdsInput) {
        var ids = self.selectedItems.map(function (x) { return x[self.primaryField]; });
        $(self.hiddenIdsInput).val(ids.join(','));
    }
};

// 提交方法
WriteOffBase.prototype.submit = function (options) {
    var self = this;
    var ids = self.selectedItems.map(function (x) { return x[self.primaryField]; });
    if (!ids.length) { layer.msg("请选择项"); return; }
    if (!options.reason || !options.reason.trim()) { layer.msg("请填写原因"); return; }

    var token = $('input[name="__RequestVerificationToken"]').val();
    var $btn = $(options.btnId); var originalHtml = $btn.html();
    $btn.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> 提交中...');

    $.ajax({
        url: options.submitUrl,
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ selectIds: ids, Reason: options.reason }),
        headers: { 'RequestVerificationToken': token },
        success: function (data) {
            // 恢复按钮状态
            $btn.removeAttr("disabled").html(originalHtml);

            if (data.success) {
                layer.msg('提交成功', { icon: 1 });
                setTimeout(function () {
                    if (typeof parent !== 'undefined' && parent.layer) {
                        try {
                            var index = parent.layer.getFrameIndex(window.name);
                            if (index !== undefined && index !== null) {
                                parent.layer.close(index);
                                if (parent.$ && parent.$("#table_list").length > 0) {
                                    parent.$("#table_list").trigger("reloadGrid");
                                }
                                return;
                            }
                        } catch (e) {
                            console.log('关闭layer窗口失败:', e);
                        }
                    }
                    window.location.href = options.hrefUrl;
                }, 800);
            } else {
                layer.msg(data.message || '提交失败', { icon: 2 });
            }
        },
        error: function () {
            $btn.removeAttr("disabled").html(originalHtml);
            if (options.onFail) options.onFail("提交失败，请重试");
        }
    });
};

// 关闭方法
WriteOffBase.prototype.close = function (options) {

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
        window.location.href = options.url;
    }
};

// 初始化已选数据（重新发起用）
WriteOffBase.prototype.initSelectedByIds = function (ids, fetchUrl) {
    var self = this;
    if (!ids || !ids.length) return;

    $.ajax({
        url: fetchUrl,
        type: "GET",
        traditional: true,
        data: { ids: ids },
        success: function (list) {
            if (!list || !list.length) return;

            list.forEach(function (item) {
                if (!self.selectedItems.some(x => x[self.uniqueField] === item[self.uniqueField])) {
                    self.selectedItems.push(item);
                }
            });

            self.updateDisplay();
            self.initSelect();
        }
    });
};
