var selectedInstallAccounts = []; // 已选择的安装账户列表，格式: [{id: 'xxx', carNum: 'xxx', ...}, ...]
var validatingCarNums = []; // 正在验证的车牌号列表，防止重复验证

$(document).ready(function () {
    initCarNumsSelect();
    // 初始化已选择车牌号显示
    updateCarNumsDisplay();
    
    // 如果有初始模型数据，进行初始化
    if (window.initialModelData) {
        initializeFromModel();
    }

    $("#btnSubmit").click(function () {
        submitApproval();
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

// 初始化车辆选择下拉框（select2单选）
function initCarNumsSelect() {
    // 如果已经初始化过，先销毁并移除事件监听器
    if ($("#CarNums").data('select2')) {
        $("#CarNums").off('select2:select'); // 先移除事件监听器
        $("#CarNums").select2('destroy');
    }

    $("#CarNums").select2({
        placeholder: "请选择车辆",
        allowClear: true,
        width: 'resolve',
        ajax: {
            url: '/Approval/GetInstallAccounts',
            dataType: 'json',
            delay: 250,
            data: function (params) {
                return { keyword: params.term || '' };
            },
            processResults: function (data) {
                // 确保 data 存在
                if (!data) {
                    return {
                        results: [],
                        pagination: {
                            more: false
                        }
                    };
                }

                // 确保每个项目都有 id 和 text 属性，并过滤已选择的
                var results = (data || []).map(function (item) {
                    if (typeof item === 'string') {
                        return { id: item, text: item };
                    }
                    var carNum = item.carNum;
                    var displayText = carNum;
                    if (item.costomerUnit) {
                        displayText += " | " + item.costomerUnit;
                    }
                    if (item.carType) {
                        displayText += " | " + item.carType;
                    }
                    if (item.installDateStr ) {
                        displayText += " | 安装:" + item.installDateStr;
                    }
                    if (item.notReceivedAmount !== undefined) {
                        displayText += " | 未收:" + item.notReceivedAmount;
                    }
                    return {
                        id: item.id || item.Id || '',
                        text: displayText,
                        carNum: carNum,
                        originalData: item
                    };
                }).filter(function (item) {
                    // 过滤掉已选择的车牌号（通过ID判断）
                    return !selectedInstallAccounts.some(function (selected) {
                        return selected.id === item.id;
                    });
                });

                return {
                    results: results,
                    pagination: {
                        more: false
                    }
                };
            },
            cache: true
        },
        minimumInputLength: 0
    }).on('select2:select', function (e) {
        // 用户选中车牌号后自动添加
        var selectedData = e.params.data;
        if (selectedData && selectedData.originalData) {
            validateAndAddInstallAccount(selectedData.originalData);
        }
    });
}

// 验证并添加安装账户
function validateAndAddInstallAccount(accountData) {
    var accountId = accountData.id || accountData.Id || '';
    var carNum = accountData.carNum || accountData.CarNum || '';

    if (!accountId || !carNum) {
        layer.msg('数据不完整，无法添加');
        return;
    }

    // 检查是否已存在
    if (selectedInstallAccounts.some(function (item) { return item.id === accountId; })) {
        layer.msg('该车牌号已添加');
        return;
    }

    // 检查是否正在验证中
    if (validatingCarNums.indexOf(carNum) !== -1) {
        layer.msg('该车牌号正在验证中，请稍候');
        return;
    }

    // 添加到正在验证列表
    validatingCarNums.push(carNum);

    // 验证安装账户是否存在（通过API再次确认）
    $.ajax({
        url: '/Approval/GetInstallAccounts',
        type: 'GET',
        data: { keyword: carNum },
        success: function (result) {
            // 从正在验证列表中移除
            var validatingIndex = validatingCarNums.indexOf(carNum);
            if (validatingIndex !== -1) {
                validatingCarNums.splice(validatingIndex, 1);
            }

            if (result && Array.isArray(result)) {
                // 查找匹配的账户
                var matchedAccount = result.find(function (item) {
                    return (item.id || item.Id) === accountId;
                });

                if (matchedAccount) {
                    // 再次检查是否已存在（防止并发问题）
                    if (!selectedInstallAccounts.some(function (item) { return item.id === accountId; })) {
                        // 添加安装账户
                        selectedInstallAccounts.push({
                            id: accountId,
                            carNum: carNum,
                            carType: matchedAccount.carType || matchedAccount.CarType || '',
                            installDate: matchedAccount.installDate || matchedAccount.InstallDate || '',
                            notReceivedAmount: matchedAccount.notReceivedAmount || matchedAccount.NotReceivedAmount || 0
                        });
                        updateCarNumsDisplay();
                        // 清空选择框并刷新select2
                        $("#CarNums").val(null).trigger('change');
                        // 重新初始化select2以刷新下拉列表（过滤已选择的）
                        if ($("#CarNums").data('select2')) {
                            $("#CarNums").select2('destroy');
                        }
                        initCarNumsSelect();
                        layer.msg('添加成功');
                    } else {
                        layer.msg('该车牌号已添加');
                    }
                } else {
                    layer.msg('车牌号不存在或不匹配');
                }
            } else {
                layer.msg('验证失败，请重试');
            }
        },
        error: function () {
            // 从正在验证列表中移除
            var validatingIndex = validatingCarNums.indexOf(carNum);
            if (validatingIndex !== -1) {
                validatingCarNums.splice(validatingIndex, 1);
            }
            layer.msg('验证失败，请重试');
        }
    });
}

// 删除安装账户
function removeInstallAccount(accountId) {
    var index = selectedInstallAccounts.findIndex(function (item) { return item.id === accountId; });
    if (index !== -1) {
        selectedInstallAccounts.splice(index, 1);
        updateCarNumsDisplay();
        // 重新初始化select2以刷新下拉列表（使已删除的车牌号重新出现）
        if ($("#CarNums").data('select2')) {
            $("#CarNums").select2('destroy');
        }
        initCarNumsSelect();
        layer.msg('删除成功');
    }
}

// 更新车牌号显示
function updateCarNumsDisplay() {
    var $container = $("#carNumsContainer");
    var $count = $("#selectedCarNumsCount");

    // 更新计数
    if ($count.length > 0) {
        $count.text('(' + selectedInstallAccounts.length + '个)');
    }

    $container.empty();

    if (selectedInstallAccounts.length === 0) {
        $container.html('<div style="color: #999; font-style: italic; text-align: center;">暂无选择的车牌号</div>');
        return;
    }

    selectedInstallAccounts.forEach(function (account) {
        var displayText = account.carNum;
        if (account.carType) {
            displayText += ' | ' + account.carType;
        }
        if (account.notReceivedAmount !== undefined) {
            displayText += ' | 未收:' + account.notReceivedAmount;
        }
        var $item = $('<div style="display: inline-block; margin: 5px; padding: 8px 12px; background: #fff; border: 1px solid #ddd; border-radius: 4px; box-shadow: 0 1px 2px rgba(0,0,0,0.1);">' +
            '<span style="margin-right: 10px; font-weight: 500; color: #333;">' + displayText.replace(/</g, '&lt;').replace(/>/g, '&gt;') + '</span>' +
            '<button type="button" class="btn btn-xs btn-danger" onclick="removeInstallAccount(\'' + account.id.replace(/'/g, "\\'") + '\')" style="padding: 2px 8px;"><i class="fa fa-times"></i> 删除</button>' +
            '</div>');
        $container.append($item);
    });
}

// 批量添加车牌号
function batchAddCarNums() {
    var input = $("#batchCarNumInput").val().trim();
    if (!input) {
        layer.msg('请输入车牌号');
        return;
    }

    // 分割车牌号（支持逗号、换行、空格分隔）
    var carNums = input.split(/[,，\n\r\s]+/).map(function (item) {
        return item.trim();
    }).filter(function (item) {
        return item.length > 0;
    });

    if (carNums.length === 0) {
        layer.msg('未找到有效的车牌号');
        return;
    }

    // 去重
    carNums = carNums.filter(function (item, index) {
        return carNums.indexOf(item) === index;
    });

    // 过滤已存在的
    var newCarNums = carNums.filter(function (carNum) {
        return !selectedInstallAccounts.some(function (item) {
            return item.carNum === carNum;
        });
    });

    if (newCarNums.length === 0) {
        layer.msg('所有车牌号都已添加');
        $("#batchCarNumInput").val('');
        return;
    }

    // 批量验证并添加
    var validatedCount = 0;
    var failedCount = 0;
    var failedMessages = {};
    var completedCount = 0;
    var totalCount = newCarNums.length;

    // 逐个验证车牌号
    if (totalCount === 0) {
        layer.msg('没有需要验证的车牌号');
        return;
    }

    newCarNums.forEach(function (carNum) {
        // 检查是否正在验证中
        if (validatingCarNums.indexOf(carNum) !== -1) {
            completedCount++;
            failedCount++;
            if (!failedMessages['正在验证中']) {
                failedMessages['正在验证中'] = [];
            }
            failedMessages['正在验证中'].push(carNum);
            checkBatchComplete();
            return;
        }

        validatingCarNums.push(carNum);

        $.ajax({
            url: '/Approval/GetInstallAccounts',
            type: 'GET',
            data: { keyword: carNum },
            success: function (result) {
                // 从正在验证列表中移除
                var validatingIndex = validatingCarNums.indexOf(carNum);
                if (validatingIndex !== -1) {
                    validatingCarNums.splice(validatingIndex, 1);
                }

                completedCount++;

                if (result && Array.isArray(result) && result.length > 0) {
                    // 查找精确匹配的车牌号
                    var matchedAccount = null;
                    for (var i = 0; i < result.length; i++) {
                        var item = result[i];
                        var itemCarNum = item.carNum || item.CarNum || '';
                        if (itemCarNum === carNum) {
                            matchedAccount = item;
                            break;
                        }
                    }

                    if (matchedAccount) {
                        var accountId = matchedAccount.id || matchedAccount.Id || '';
                        // 检查是否已存在
                        var exists = false;
                        for (var j = 0; j < selectedInstallAccounts.length; j++) {
                            if (selectedInstallAccounts[j].id === accountId) {
                                exists = true;
                                break;
                            }
                        }
                        if (!exists) {
                            selectedInstallAccounts.push({
                                id: accountId,
                                carNum: carNum,
                                carType: matchedAccount.carType || matchedAccount.CarType || '',
                                installDate: matchedAccount.installDate || matchedAccount.InstallDate || '',
                                notReceivedAmount: matchedAccount.notReceivedAmount || matchedAccount.NotReceivedAmount || 0
                            });
                            validatedCount++;
                        } else {
                            failedCount++;
                            if (!failedMessages['已添加']) {
                                failedMessages['已添加'] = [];
                            }
                            failedMessages['已添加'].push(carNum);
                        }
                    } else {
                        failedCount++;
                        if (!failedMessages['未找到匹配的安装账户']) {
                            failedMessages['未找到匹配的安装账户'] = [];
                        }
                        failedMessages['未找到匹配的安装账户'].push(carNum);
                    }
                } else {
                    failedCount++;
                    if (!failedMessages['未找到匹配的安装账户']) {
                        failedMessages['未找到匹配的安装账户'] = [];
                    }
                    failedMessages['未找到匹配的安装账户'].push(carNum);
                }

                checkBatchComplete();
            },
            error: function () {
                // 从正在验证列表中移除
                var validatingIndex = validatingCarNums.indexOf(carNum);
                if (validatingIndex !== -1) {
                    validatingCarNums.splice(validatingIndex, 1);
                }
                completedCount++;
                failedCount++;
                if (!failedMessages['验证失败']) {
                    failedMessages['验证失败'] = [];
                }
                failedMessages['验证失败'].push(carNum);
                checkBatchComplete();
            }
        });
    });

    // 检查批量验证是否完成
    function checkBatchComplete() {
        if (completedCount >= totalCount) {
            updateCarNumsDisplay();
            $("#batchCarNumInput").val('');

            // 重新初始化select2以刷新下拉列表（过滤已选择的）
            if ($("#CarNums").data('select2')) {
                $("#CarNums").select2('destroy');
            }
            initCarNumsSelect();

            var message = '批量添加完成。成功: ' + validatedCount + ' 个';
            if (failedCount > 0) {
                message += '，失败: ' + failedCount + ' 个';
                var failedMsgParts = [];
                for (var msg in failedMessages) {
                    if (failedMessages.hasOwnProperty(msg)) {
                        var carNums = failedMessages[msg] || [];
                        if (carNums.length > 0) {
                            failedMsgParts.push(msg + ': ' + carNums.join(', '));
                        }
                    }
                }
                if (failedMsgParts.length > 0) {
                    var failedMsg = failedMsgParts.join('; ');
                    // 如果错误信息太长，只显示前3条
                    if (failedMsgParts.length > 3) {
                        var shownMsg = failedMsgParts.slice(0, 3).join('; ');
                        failedMsg = shownMsg + '（还有 ' + (failedMsgParts.length - 3) + ' 种错误）';
                    }
                    layer.msg(message + '\n' + failedMsg, { time: 5000 });
                } else {
                    layer.msg(message);
                }
            } else {
                layer.msg(message);
            }
        }
    }
}

function submitApproval() {
    var ids = selectedInstallAccounts.map(function (item) { return item.id; });
    var reason = $("#Reason").val();
    if (!ids || ids.length === 0) {
        layer.msg("请选择车牌", { icon: 2 });
        return;
    }
    if (!reason || reason.trim() === "") {
        layer.msg("请填写销账原因", { icon: 2 });
        // 聚焦到销账原因输入框
        $("#Reason").focus();
        // 添加错误样式提示
        $("#Reason").addClass("error-border");
        setTimeout(function() {
            $("#Reason").removeClass("error-border");
        }, 2000);
        return;
    }

    var token = $('input[name="__RequestVerificationToken"]').val();
    var $btnSubmit = $('#btnSubmit');
    var originalHtml = $btnSubmit.html();
    
    // 设置加载状态
    $btnSubmit.attr("disabled", "disabled");
    $btnSubmit.html('<i class="fa fa-spinner fa-spin"></i> 提交中...');
    
    $.ajax({
        url: '/Approval/SubmitInstallWriteOff',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ InstallAccountIds: ids, Reason: reason }),
        headers: { 'RequestVerificationToken': token },
        success: function (data) {
            // 恢复按钮状态
            $btnSubmit.removeAttr("disabled");
            $btnSubmit.html(originalHtml);
            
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
                    window.location.href = "/Approval/InstallWriteOffList";
                }, 800);
            } else {
                layer.msg(data.message || '提交失败', { icon: 2 });
            }
        },
        error: function (xhr, status, error) {
            // 恢复按钮状态
            $btnSubmit.removeAttr("disabled");
            $btnSubmit.html(originalHtml);
            
            var errorMsg = '提交失败';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                errorMsg = xhr.responseJSON.message;
            } else if (error) {
                errorMsg = '提交失败: ' + error;
            }
            layer.msg(errorMsg, { icon: 2 });
        }
    });
}

// 从模型数据初始化表单
function initializeFromModel() {
    var modelData = window.initialModelData;
    if (!modelData) {
        return;
    }
    
    // 填充销账原因
    if (modelData.Reason) {
        $("#Reason").val(modelData.Reason);
    }
    
    // 如果有安装账户ID列表，需要加载账户信息
    if (modelData.InstallAccountIds && Array.isArray(modelData.InstallAccountIds) && modelData.InstallAccountIds.length > 0) {
        loadInstallAccountsByIds(modelData.InstallAccountIds);
    }
}

// 根据ID列表加载安装账户信息
function loadInstallAccountsByIds(accountIds) {
    if (!accountIds || accountIds.length === 0) {
        return;
    }
    
    var loadedCount = 0;
    var failedCount = 0;
    var totalCount = accountIds.length;
    
    // 逐个加载账户信息
    accountIds.forEach(function(accountId) {
        if (!accountId) {
            loadedCount++;
            checkLoadComplete();
            return;
        }
        
        // 通过ID搜索账户（GetInstallAccounts API支持通过keyword搜索）
        $.ajax({
            url: '/Approval/GetInstallAccounts',
            type: 'GET',
            data: { keyword: accountId },
            success: function (result) {
                loadedCount++;
                
                if (result && Array.isArray(result) && result.length > 0) {
                    // 查找精确匹配的账户ID
                    var matchedAccount = null;
                    for (var i = 0; i < result.length; i++) {
                        var item = result[i];
                        var itemId = item.id || item.Id || '';
                        if (itemId === accountId) {
                            matchedAccount = item;
                            break;
                        }
                    }
                    
                    if (matchedAccount) {
                        // 检查是否已存在
                        var exists = selectedInstallAccounts.some(function(item) {
                            return item.id === accountId;
                        });
                        
                        if (!exists) {
                            var carNum = matchedAccount.carNum || matchedAccount.CarNum || '';
                            selectedInstallAccounts.push({
                                id: accountId,
                                carNum: carNum,
                                carType: matchedAccount.carType || matchedAccount.CarType || '',
                                installDate: matchedAccount.installDate || matchedAccount.InstallDate || '',
                                notReceivedAmount: matchedAccount.notReceivedAmount || matchedAccount.NotReceivedAmount || 0
                            });
                        }
                    } else {
                        failedCount++;
                    }
                } else {
                    failedCount++;
                }
                
                checkLoadComplete();
            },
            error: function () {
                loadedCount++;
                failedCount++;
                checkLoadComplete();
            }
        });
    });
    
    // 检查是否所有账户都已加载完成
    function checkLoadComplete() {
        if (loadedCount >= totalCount) {
            // 更新显示
            updateCarNumsDisplay();
            
            // 重新初始化select2以刷新下拉列表（过滤已选择的）
            if ($("#CarNums").data('select2')) {
                $("#CarNums").select2('destroy');
            }
            initCarNumsSelect();
            
            // 显示加载结果
            if (failedCount > 0) {
                layer.msg('已加载 ' + (totalCount - failedCount) + ' 个账户，' + failedCount + ' 个加载失败', { icon: 1 });
            } else {
                layer.msg('已加载 ' + totalCount + ' 个账户', { icon: 1, time: 1500 });
            }
        }
    }
}


