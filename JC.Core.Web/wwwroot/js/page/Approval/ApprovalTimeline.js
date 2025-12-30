$(document).ready(function () {
    var processInstanceId = getUrlParameter('processInstanceId');

    if (!processInstanceId) {
        $('#timelineContainer').html('<div class="alert alert-danger">流程实例ID不能为空</div>');
        return;
    }

    loadTimeline(processInstanceId);
});

function loadTimeline(processInstanceId) {
    $.ajax({
        url: '/Approval/GetApprovalTimeline',
        type: 'GET',
        data: { processInstanceId: processInstanceId },
        dataType: 'json',
        success: function (response) {
            if (response.success && response.data) {
                renderTimeline(response.data);
            } else {
                $('#timelineContainer').html('<div class="alert alert-danger">加载失败：' + (response.message || '未知错误') + '</div>');
            }
        },
        error: function (xhr, status, error) {
            $('#timelineContainer').html('<div class="alert alert-danger">加载失败：' + error + '</div>');
        }
    });
}

function renderTimeline(data) {
    if (!data || data.length === 0) {
        $('#timelineContainer').html('<div class="alert alert-info">暂无时间线数据</div>');
        return;
    }

    var html = '';
    for (var i = 0; i < data.length; i++) {
        var item = data[i];
        var status = getItemStatus(item);
        var statusText = getStatusText(item); // 状态文本（同意/拒绝）

        html += '<div class="timeline-item ' + status + '">';
        html += '<div class="timeline-icon"></div>';
        html += '<div class="timeline-content">';

        var taskId = item.taskId || item.TaskId || '';
        var stepCode = item.stepCode || item.StepCode || '';
        var taskName = item.taskName || item.TaskName || '未知节点';
        var assigneeName = item.assigneeName || item.AssigneeName;
        var startTime = item.startTime || item.StartTime;
        var endTime = item.endTime || item.EndTime;

        // 判断是否是发起申请的节点（taskId 或 stepCode 为 "START"，或 taskName 包含"发起申请"）
        var isInitiator = (taskId === 'START' || stepCode === 'START' || taskName === '发起申请' || taskName.indexOf('发起申请') !== -1);
        var roleLabel = isInitiator ? '申请人' : '审批人';

        // 发起申请节点不展示评论和审批状态
        if (!isInitiator) {
            html += '<div class="timeline-title">' + taskName + ' <span class="timeline-status ' + getStatusClass(item) + '">' + statusText + '</span></div>';
        } else {
            html += '<div class="timeline-title">' + taskName + '</div>';
        }

        if (assigneeName) {
            html += '<div class="timeline-info"><i class="fa fa-user"></i> ' + roleLabel + '：' + assigneeName + '</div>';
        } else {
            html += '<div class="timeline-info"><i class="fa fa-user"></i> ' + roleLabel + '：未分配</div>';
        }

        if (startTime) {
            html += '<div class="timeline-time"><i class="fa fa-clock-o"></i> 开始时间：' + formatDateTime(startTime) + '</div>';
        } else {
            html += '<div class="timeline-time"><i class="fa fa-clock-o"></i> 开始时间：流程还未流转到此节点</div>';
        }

        if (endTime) {
            html += '<div class="timeline-time"><i class="fa fa-check-circle"></i> 审批时间：' + formatDateTime(endTime) + '</div>';
        } else {
            if (startTime) {
                html += '<div class="timeline-time"><i class="fa fa-hourglass-half"></i> 审批时间：待审批</div>';
            } else {
                html += '<div class="timeline-time"><i class="fa fa-hourglass-half"></i> 审批时间：-</div>';
            }
        }

        // 发起申请节点展示提交概要与原因
        if (isInitiator && item.transVariables) {
            if (item.transVariables.summary) {
                html += '<div class="timeline-approve-comment"><i class="fa fa-file-text-o"></i>' + formatMultiline("内容：\r\n" + item.transVariables.summary) + '</div>';
            }
            if (item.transVariables.reason) {
                html += '<div class="timeline-approve-comment"><i class="fa fa-info-circle"></i> 原因：' + formatMultiline(item.transVariables.reason) + '</div>';
            }
        }

        // 判断approveAction，如果是"REJECT"或"APPROVE"，展示对应的审批评论
        if (!isInitiator && item.transVariables) {
            var approveComment = item.transVariables.approveComment;

            // 展示审批评论
            if (approveComment) {
                html += '<div class="timeline-approve-comment"><i class="fa fa-comment"></i> 评论：' + approveComment + '</div>';
            }
        }

        html += '</div>';
        html += '</div>';
    }

    $('#timelineContainer').html(html);
}

function getItemStatus(item) {
    // 支持 camelCase 和 PascalCase
    var endTime = item.endTime || item.EndTime;
    var startTime = item.startTime || item.StartTime;

    if (endTime) {
        return 'completed';
    } else if (startTime) {
        return 'pending';
    } else {
        return 'not-started';
    }
}

function getStatusText(item) {
    // 获取审批状态文本（同意/拒绝），返回状态文本
    var approveAction = item.transVariables ? item.transVariables.approveAction : null;

    if (approveAction === 'REJECT') {
        return '拒绝';  // 红色背景
    } else if (approveAction === 'APPROVE') {
        return '同意';  // 蓝色背景
    } else {
        // 默认返回审批状态
        switch (getItemStatus(item)) {
            case 'completed':
                return '已完成';  // 蓝色背景
            case 'pending':
                return '待审批';  // 绿色背景
            case 'not-started':
                return '未开始';  // 黄色背景
            default:
                return '未知';  // 黄色背景
        }
    }
}

function getStatusClass(item) {
    // 获取当前节点状态对应的背景颜色类
    var approveAction = item.transVariables ? item.transVariables.approveAction : null;

    if (approveAction === 'REJECT') {
        return 'status-rejected';  // 红色背景
    } else if (approveAction === 'APPROVE') {
        return 'status-approved';  // 蓝色背景
    } else {
        switch (getItemStatus(item)) {
            case 'completed':
                return 'status-approved';  // 蓝色背景
            case 'pending':
                return 'status-pending';  // 绿色背景
            case 'not-started':
                return 'status-not-started';  // 黄色背景
            default:
                return 'status-unknown';  // 黄色背景
        }
    }
}

function formatDateTime(dateTimeStr) {
    if (!dateTimeStr) {
        return '-';
    }

    try {
        var date = new Date(dateTimeStr);
        var year = date.getFullYear();
        var month = String(date.getMonth() + 1).padStart(2, '0');
        var day = String(date.getDate()).padStart(2, '0');
        var hours = String(date.getHours()).padStart(2, '0');
        var minutes = String(date.getMinutes()).padStart(2, '0');
        var seconds = String(date.getSeconds()).padStart(2, '0');

        return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
    } catch (e) {
        return dateTimeStr;
    }
}

function formatMultiline(text) {
    if (!text) return '';
    return String(text).replace(/\r?\n/g, '<br/>');
}

function getUrlParameter(name) {
    name = name.replace(/[\[]/, '\\[').replace(/[\]]/, '\\]');
    var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
    var results = regex.exec(location.search);
    return results === null ? '' : decodeURIComponent(results[1].replace(/\+/g, ' '));
}
