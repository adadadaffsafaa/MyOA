/**
 * UpdateMoneyBase.js - 修改金额基础组件
 * options:
 *   apiUrl: 下拉搜索接口
 *   validationUrl: 单条/批量验证接口
 *   submitUrl: 提交接口
 *   selectId: 下拉元素ID
 *   batchInputId: 批量输入框ID
 *   tableId: 已选表格ID
 *   primaryField: 主键字段
 *   moneyField: 原金额字段
 *   columns: 表格列配置 [{title, field, editable}]
 *   displayTextFn: 下拉显示文本函数(item)=>string
 */
function UpdateMoneyBase(options) {
    this.apiUrl = options.apiUrl;
    this.validationUrl = options.validationUrl;
    this.submitUrl = options.submitUrl;
    this.hrefUrl = options.hrefUrl;

    this.selectId = options.selectId;
    this.batchInputId = options.batchInputId;
    this.tableId = options.tableId;

    this.columns = options.columns;
    this.primaryField = options.primaryField || "id";
    this.moneyField = options.moneyField || "money";
    this.displayTextFn = options.displayTextFn || function (item) { return item.proveNumber; };

    this.selectedItems = [];
    this.init();
}

UpdateMoneyBase.prototype.init = function () {
    this.initSelect();
    this.renderHeader();
};

// 初始化 select2，下拉选项剔除已选
UpdateMoneyBase.prototype.initSelect = function () {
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
            delay: 200,
            data: params => ({ keyword: params.term }),
            processResults: function (data) {
                if (!data) return { results: [], pagination: { more: false } };
                var results = (data || []).map(function (item) {
                    return { id: item[self.primaryField], text: self.displayTextFn(item), originalData: item };
                }).filter(function (item) {
                    return !self.selectedItems.some(x => x[self.primaryField] === item.originalData[self.primaryField]);
                });
                return { results: results, pagination: { more: false } };
            },
            cache: true
        }
    }).on("select2:select", function (e) {
        self.addItem(e.params.data.originalData);
        // 清空下拉选中值
        $(self.selectId).val(null).trigger('change');
    });
};

// 添加选中项
UpdateMoneyBase.prototype.addItem = function (item) {
    if (this.selectedItems.some(x => x[this.primaryField] === item[this.primaryField])) {
        layer.msg("已存在");
        return;
    }
    item.newMoney = item[this.moneyField];
    this.selectedItems.push(item);
    this.renderBody();
};

// 渲染表头
UpdateMoneyBase.prototype.renderHeader = function () {
    var html = "<tr>";
    this.columns.forEach(c => html += `<th>${c.title}</th>`);
    html += "<th>操作</th></tr>";
    $(`${this.tableId} thead`).html(html);
};

// 渲染表体
UpdateMoneyBase.prototype.renderBody = function () {
    var self = this;
    var html = "";

    self.selectedItems.forEach(function (item, idx) {
        html += "<tr>";
        self.columns.forEach(function (c) {
            if (c.editable) {
                html += `<td><input type="number" class="form-control input-sm" value="${item.newMoney}" 
                          onchange="window.__updateMoneyInstance.setMoney(${idx}, this.value)" /></td>`;
            } else {
                html += `<td>${item[c.field] || ''}</td>`;
            }
        });
        html += `<td><a href="javascript:;" style="color:red;" onclick="window.__updateMoneyInstance.remove(${idx})">删除</a></td></tr>`;
    });

    $(`${self.tableId} tbody`).html(html);
    self.initSelect(); // 保证下拉剔除已选项
};

// 设置单条金额
UpdateMoneyBase.prototype.setMoney = function (index, value) {
    this.selectedItems[index].newMoney = value;
};

// 批量修改金额
UpdateMoneyBase.prototype.batchSetMoney = function (money) {
    this.selectedItems.forEach(x => x.newMoney = money);
    this.renderBody();
    // 批量输入框清空
    $("#batchNewMoney").val('');
};

// 删除
UpdateMoneyBase.prototype.remove = function (index) {
    this.selectedItems.splice(index, 1);
    this.renderBody();
};

// 提交
UpdateMoneyBase.prototype.submit = function (options) {
    if (!options.reason || !options.reason.trim()) { layer.msg("请填写原因"); return; }

    var data = this.selectedItems.map(x => ({ id: x[this.primaryField], newMoney: x.newMoney }));

    var token = $('input[name="__RequestVerificationToken"]').val();
    var $btn = $(options.btnId); var originalHtml = $btn.html();
    $btn.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> 提交中...');
    var baseHrefUrl = this.hrefUrl;
    $.ajax({
        url: this.submitUrl,
        type: "POST",
        contentType: "application/json",
        headers: { 'RequestVerificationToken': token },
        data: JSON.stringify({ items: data, reason: options.reason }),
        success: function (res) {
            // 恢复按钮状态
            $btn.removeAttr("disabled").html(originalHtml);

            if (res.success) {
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
                    window.location.href = baseHrefUrl;
                }, 800);
            } else {
                layer.msg(res.message || '提交失败', { icon: 2 });
            }
        },
        error: function () {
            $btn.removeAttr("disabled").html(originalHtml);
            if (options.onFail) options.onFail("提交失败，请重试");
        }
    });
};

// 关闭方法
UpdateMoneyBase.prototype.close = function (options) {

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
        window.location.href = this.hrefUrl;
    }
};

// 初始化已选数据（用于重新发起编辑时）
UpdateMoneyBase.prototype.initSelectedByIds = function (selectedItems) {
    var self = this;
    if (!selectedItems || !selectedItems.length) return;

    self.selectedItems = selectedItems.map(function (item) {
        return {
            id: item.Id,
            carNum: item.CarNum,
            serveValidStartDateStr: item.ServeValidStartDateStr,
            serveValidLastDateStr: item.ServeValidLastDateStr,
            proveNumber: item.ProveNumber,
            money: item.Money,
            serveValidDate: item.ServeValidDate,
            newMoney: item.NewMoney
        };
    });

    // 完成初始化后，更新显示
    self.renderBody();  // 通过 renderBody 更新数据表格
    self.initSelect();   // 重新初始化 select2 下拉框，避免重复项
};
