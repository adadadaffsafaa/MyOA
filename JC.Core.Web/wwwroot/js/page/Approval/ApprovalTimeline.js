$(document).ready(function () {
    var processInstanceId = getUrlParameter('processInstanceId');

    if (!processInstanceId) {
        $('#timelineContainer').html('<div class="alert alert-danger">流程实例ID不能为空</div>');
        return;
    }

    loadTimeline(processInstanceId);
});

$(document).on('click', '.approval-section-header', function () {
    var $header = $(this);
    var $body = $header.next('.approval-section-body');
    var expanded = $body.is(':visible');

    $body.slideToggle(150);
    $header.find('.toggle-icon').text(expanded ? '▶' : '▼');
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
        var statusText = getStatusText(item);

        html += '<div class="timeline-item ' + status + '">';
        html += '<div class="timeline-icon"></div>';
        html += '<div class="timeline-content">';

        var taskId = item.taskId || item.TaskId || '';
        var stepCode = item.stepCode || item.StepCode || '';
        var taskName = item.taskName || item.TaskName || '未知节点';
        var assigneeName = item.assigneeName || item.AssigneeName;
        var startTime = item.startTime || item.StartTime;
        var endTime = item.endTime || item.EndTime;

        var isInitiator =
            taskId === 'START' ||
            stepCode === 'START' ||
            taskName === '发起申请' ||
            taskName.indexOf('发起申请') !== -1;

        var roleLabel = isInitiator ? '申请人' : '审批人';

        if (!isInitiator) {
            html += '<div class="timeline-title">' +
                taskName +
                ' <span class="timeline-status ' + getStatusClass(item) + '">' +
                statusText +
                '</span></div>';
        } else {
            html += '<div class="timeline-title">' + taskName + '</div>';
        }

        html += '<div class="timeline-info"><i class="fa fa-user"></i> ' +
            roleLabel + '：' + (assigneeName || '未分配') + '</div>';

        if (isInitiator) {
            if (startTime) {
                html += '<div class="timeline-time"><i class="fa fa-clock-o"></i> 发起时间：' +
                    formatDateTime(startTime) + '</div>';
            }
        } else {
            html += '<div class="timeline-time"><i class="fa fa-clock-o"></i> 开始时间：' +
                (startTime ? formatDateTime(startTime) : '流程还未流转到此节点') + '</div>';

            html += '<div class="timeline-time"><i class="fa fa-check-circle"></i> 审批时间：' +
                (endTime ? formatDateTime(endTime) : (startTime ? '待审批' : '-')) + '</div>';
        }

        // ===== 发起节点：摘要 + 原因 + 结构化明细 =====
        if (isInitiator && item.transVariables) {

            if (item.transVariables.summary) {
                html += '<div class="timeline-approve-comment">' +
                    '<i class="fa fa-file-text-o"></i> ' +
                    formatMultiline('内容：\r\n' + item.transVariables.summary) +
                    '</div>';
            }

            if (item.transVariables.reason) {
                html += '<div class="timeline-approve-comment">' +
                    '<i class="fa fa-info-circle"></i> 原因：' +
                    formatMultiline(item.transVariables.reason) +
                    '</div>';
            }

            // ⭐ 核心：结构化 Sections
            if (item.transVariables.sections) {
                html += '<div class="timeline-approve-comment">';
                html += renderApprovalSections(item.transVariables.sections);
                html += '</div>';
            }
        }

        // ===== 审批评论 =====
        if (!isInitiator && item.transVariables && item.transVariables.approveComment) {
            html += '<div class="timeline-approve-comment">' +
                '<i class="fa fa-comment"></i> 评论：' +
                item.transVariables.approveComment +
                '</div>';
        }

        html += '</div></div>';
    }

    $('#timelineContainer').html(html);
}

/* =======================
 * 状态相关
 * ======================= */

function getItemStatus(item) {
    var endTime = item.endTime || item.EndTime;
    var startTime = item.startTime || item.StartTime;

    if (endTime) return 'completed';
    if (startTime) return 'pending';
    return 'not-started';
}

function getStatusText(item) {
    var action = item.transVariables ? item.transVariables.approveAction : null;
    if (action === 'REJECT') return '拒绝';
    if (action === 'APPROVE') return '同意';

    switch (getItemStatus(item)) {
        case 'completed': return '已完成';
        case 'pending': return '待审批';
        case 'not-started': return '未开始';
        default: return '未知';
    }
}

function getStatusClass(item) {
    var action = item.transVariables ? item.transVariables.approveAction : null;
    if (action === 'REJECT') return 'status-rejected';
    if (action === 'APPROVE') return 'status-approved';

    switch (getItemStatus(item)) {
        case 'completed': return 'status-approved';
        case 'pending': return 'status-pending';
        case 'not-started': return 'status-not-started';
        default: return 'status-unknown';
    }
}

/* =======================
 * 工具方法
 * ======================= */

function formatDateTime(dateTimeStr) {
    if (!dateTimeStr) return '-';
    var date = new Date(dateTimeStr);
    if (isNaN(date.getTime())) return dateTimeStr;

    return date.getFullYear() + '-' +
        String(date.getMonth() + 1).padStart(2, '0') + '-' +
        String(date.getDate()).padStart(2, '0') + ' ' +
        String(date.getHours()).padStart(2, '0') + ':' +
        String(date.getMinutes()).padStart(2, '0') + ':' +
        String(date.getSeconds()).padStart(2, '0');
}

function formatMultiline(text) {
    return String(text || '').replace(/\r?\n/g, '<br/>');
}

function getUrlParameter(name) {
    var regex = new RegExp('[\\?&]' + name + '=([^&#]*)');
    var results = regex.exec(location.search);
    return results ? decodeURIComponent(results[1].replace(/\+/g, ' ')) : '';
}

/* ======================================================
 * 结构化审批明细（核心增强部分）
 * ====================================================== */

var APPROVAL_SECTION_META = {
    OAInstallWriteOff: {
        columns: [
            { field: 'Customer', title: '客户名称' },
            { field: 'CarNum', title: '车牌号' },
            { field: 'CarType', title: '车类型' },
            { field: 'InstallDate', title: '安装日期' },
            { field: 'ReceivableAmount', title: '应收金额', type: 'money' },
            { field: 'NotReceivedAmount', title: '未收金额', type: 'money' },
            { field: 'ReceivedAmount', title: '已收金额', type: 'money' }
        ]
    },
    OAGpsRenewalProveWriteOff: {
        columns: [
            { field: 'CarNum', title: '车牌号' },
            { field: 'ProveNumber', title: '凭证编号' },
            { field: 'Money', title: '金额', type: 'money' },
            { field: 'ServeValidDate', title: '服务周期' }
        ]
    },
    OAGpsRenewalProveUpdateMoney: {
        columns: [
            { field: 'CarNum', title: '车牌号' },
            { field: 'ProveNumber', title: '凭证编号' },
            { field: 'ServeValidDate', title: '服务周期' },
            { field: 'Money', title: '原金额' },
            { field: 'NewMoney', title: '修改后金额' },
        ]
    }
};

function renderApprovalSections(sectionsJson) {
    if (!sectionsJson) return '';

    var sections;
    try {
        sections = typeof sectionsJson === 'string'
            ? JSON.parse(sectionsJson)
            : sectionsJson;
    } catch (e) {
        console.error('sections 解析失败', e);
        return '';
    }

    var html = '';

    var sectionType = sections.SectionType || sections.sectionType;
    var title = sections.Title || sections.title || '';
    var rows = sections.Rows || sections.rows || [];

    var meta = APPROVAL_SECTION_META[sectionType];
    if (!meta || rows.length === 0) return;

    html += '<div class="approval-section" style="margin-top:12px;">';

    // ===== Header =====
    html += '<div class="approval-section-header" ' +
        'style="cursor:pointer;font-weight:600;background:#f5f7fa;padding:8px 10px;border:1px solid #ddd;">' +
        '<span class="toggle-icon">▶</span> ' +
        title + '（' + rows.length + '条）' +
        '</div>';

    // ===== Body（默认折叠） =====
    html += '<div class="approval-section-body" ' +
        'style="display:none;border:1px solid #ddd;border-top:none;padding:10px;">';

    html += '<table class="table table-bordered table-condensed">';
    html += '<thead><tr>';

    meta.columns.forEach(function (c) {
        html += '<th>' + c.title + '</th>';
    });

    html += '</tr></thead><tbody>';

    rows.forEach(function (row) {
        html += '<tr>';
        meta.columns.forEach(function (c) {
            var val = getRowValue(row, c);
            var align = c.type === 'money' ? ' style="text-align:right;"' : '';
            html += '<td' + align + '>' + val + '</td>';
        });
        html += '</tr>';
    });

    html += '</tbody></table>';
    html += '</div>'; // body
    html += '</div>';

    return html;
}

function getRowValue(row, column) {
    var field = column.field;
    var camel = field.charAt(0).toLowerCase() + field.slice(1);

    var val = row[field];
    if (val === undefined) val = row[camel];
    if (val === undefined || val === null) return '';

    if (column.type === 'money') {
        var num = Number(val);
        return isNaN(num)
            ? val
            : num.toLocaleString('zh-CN', { maximumFractionDigits: 2 });
    }

    return val;
}
