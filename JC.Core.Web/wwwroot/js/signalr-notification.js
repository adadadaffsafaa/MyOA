/**
 * SignalR 实时通知服务
 * 功能：连接 SignalR Hub、接收通知、播放提示音、显示桌面通知
 */

(function () {
    'use strict';

    // SignalR 连接对象
    let connection = null;
    let currentUserId = null;
    let notificationPermission = 'default'; // 'default', 'granted', 'denied'

    // 通知汇总轮询定时器（SignalR 兜底轮询）
    let summaryPollingTimer = null;

    /**
     * 统一刷新通知汇总（首页、顶部铃铛、通知页 三端）
     * 说明：
     *  - 主框架页：  `loadTopNotificationSummary`
     *  - 首页页签：  `loadNotificationSummary`
     *  - 通知列表页：`loadSummary`
     *  所有函数如果存在则被调用，不存在则忽略，保证兼容性
     */
    function refreshNotificationSummary() {
        // 工具方法：在指定窗口中尝试刷新三种汇总方法
        function tryRefreshInWindow(w, desc) {
            if (!w) return;
            try {
                if (typeof w.loadTopNotificationSummary === 'function') {
                    w.loadTopNotificationSummary();
                }
            } catch (e) {
                console.warn('[SignalR] 刷新顶部铃铛汇总失败（' + desc + '）:', e);
            }

            try {
                if (typeof w.loadNotificationSummary === 'function') {
                    w.loadNotificationSummary();
                }
            } catch (e) {
                console.warn('[SignalR] 刷新首页通知汇总失败（' + desc + '）:', e);
            }

            try {
                if (typeof w.loadSummary === 'function') {
                    w.loadSummary();
                }
            } catch (e) {
                console.warn('[SignalR] 刷新通知列表汇总失败（' + desc + '）:', e);
            }
        }

        // 当前窗口内刷新（通常是主框架页 Main）
        tryRefreshInWindow(window, '当前窗口');

        // 主窗体 / 父窗体中刷新（兼容在子 iframe 中调用的情况）
        if (window.parent && window.parent !== window) {
            tryRefreshInWindow(window.parent, '父窗口');
        }

        // 子 iframe 中刷新（首页 Home、通知页 NotificationLog 通常运行在这里）
        try {
            if (window.frames && window.frames.length > 0) {
                for (let i = 0; i < window.frames.length; i++) {
                    tryRefreshInWindow(window.frames[i], '子窗口[' + i + ']');
                }
            }
        } catch (e) {
            console.warn('[SignalR] 在子窗口中刷新通知汇总失败:', e);
        }
    }

    /**
     * 启用通知汇总轮询（作为 SignalR 的兜底方案）
     * @param {number} intervalMs - 轮询间隔（毫秒），默认 60000
     */
    function startSummaryPolling(intervalMs) {
        if (summaryPollingTimer) {
            // 已经启动过兜底轮询
            return;
        }

        const interval = intervalMs || 60000;
        console.log('[SignalR] 启动通知汇总兜底轮询，间隔(ms):', interval);

        summaryPollingTimer = window.setInterval(function () {
            try {
                refreshNotificationSummary();
            } catch (e) {
                console.warn('[SignalR] 轮询刷新通知汇总异常:', e);
            }
        }, interval);
    }

    /**
     * 初始化 SignalR 连接
     * @param {string} userId - 当前用户ID（可选）
     */
    function initSignalR(userId) {
        console.log('[SignalR] 开始初始化，用户ID:', userId || '(未提供)');
        currentUserId = userId;

        // 检查浏览器是否支持 SignalR
        if (typeof signalR === 'undefined') {
            console.error('✗ SignalR 客户端库未加载，请确保已引入 signalr.js');
            console.error('请检查 SignalR CDN 链接是否正确加载');
            return;
        }
        
        console.log('[SignalR] SignalR 库已加载，版本:', signalR.version || '未知');

        // 创建连接
        connection = new signalR.HubConnectionBuilder()
            .withUrl("/notificationHub", {
                transport: signalR.HttpTransportType.LongPolling
            })
            .withAutomaticReconnect()
            .build();


        // 连接成功事件
        connection.onreconnecting(function (error) {
            console.log('SignalR 正在重新连接...', error);
        });

        connection.onreconnected(function (connectionId) {
            console.log('SignalR 重新连接成功，连接ID:', connectionId);
            // 重新加入用户组
            if (currentUserId) {
                joinUserGroup(currentUserId);
            }
        });

        // 接收通知事件
        connection.on("ReceiveNotification", function (notification) {
            console.log('收到通知:', notification);
            handleNotification(notification);
        });

        // 开始连接
        console.log('正在连接 SignalR Hub: /notificationHub');
        connection.start()
            .then(function () {
                console.log('✓ SignalR 连接成功，连接ID: ' + connection.connectionId);
                // 如果提供了用户ID，加入用户组
                if (currentUserId) {
                    console.log('准备加入用户组，用户ID: ' + currentUserId);
                    joinUserGroup(currentUserId);
                } else {
                    console.warn('未提供用户ID，无法加入用户组');
                }
            })
            .catch(function (err) {
                console.error('✗ SignalR 连接失败:', err);
                console.error('错误详情:', err.message || err);
            });

        // 请求桌面通知权限
        requestNotificationPermission();
    }

    /**
     * 加入用户组
     * @param {string} userId - 用户ID
     */
    function joinUserGroup(userId) {
        if (!connection) {
            console.error('SignalR 连接未初始化，无法加入用户组');
            return;
        }

        if (connection.state === signalR.HubConnectionState.Connected) {
            console.log('正在加入用户组: user_' + userId);
            connection.invoke("JoinUserGroup", userId)
                .then(function () {
                    console.log('✓ 已成功加入用户组: user_' + userId);
                })
                .catch(function (err) {
                    console.error('✗ 加入用户组失败:', err);
                });
        } else {
            console.warn('SignalR 连接未就绪，当前状态: ' + connection.state + '，无法加入用户组: user_' + userId);
        }
    }

    /**
     * 离开用户组
     * @param {string} userId - 用户ID
     */
    function leaveUserGroup(userId) {
        if (connection && connection.state === signalR.HubConnectionState.Connected) {
            connection.invoke("LeaveUserGroup", userId)
                .then(function () {
                    console.log('已离开用户组: user_' + userId);
                })
                .catch(function (err) {
                    console.error('离开用户组失败:', err);
                });
        }
    }

    /**
     * 处理接收到的通知
     * @param {object} notification - 通知对象
     */
    function handleNotification(notification) {
        console.log('收到通知:', notification);

        // 播放提示音
        if (notification.playSound !== false) {
            playNotificationSound();
        }

        // 显示桌面通知
        if (notification.showNotification !== false) {
            showDesktopNotification(notification);
        }

        // 显示页面内通知（使用 layer）
        showPageNotification(notification);

        // 收到通知后，同步刷新三端通知汇总（首页、顶部铃铛、通知页）
        try {
            refreshNotificationSummary();
        } catch (e) {
            console.warn('[SignalR] 收到通知后刷新汇总失败:', e);
        }
    }

    /**
     * 播放提示音
     */
    function playNotificationSound() {
        try {
            const audio = new Audio('/sounds/notification.mp3');
            audio.volume = 0.5; // 设置音量（0-1）
            audio.play().catch(function (err) {
                // 如果文件不存在或播放失败，尝试使用系统默认提示音
                console.warn('播放提示音失败，尝试使用系统默认提示音:', err);
                // 可以使用系统默认提示音（需要用户交互后才能播放）
                // 或者静默失败，不影响其他功能
            });
        } catch (err) {
            console.warn('创建音频对象失败:', err);
        }
    }

    /**
     * 显示桌面通知
     * @param {object} notification - 通知对象
     */
    function showDesktopNotification(notification) {
        if (!("Notification" in window)) {
            console.log("此浏览器不支持桌面通知");
            return;
        }

        // 如果权限已授予，直接显示通知
        if (notificationPermission === "granted") {
            createDesktopNotification(notification);
        } else if (notificationPermission === "default") {
            // 如果权限未设置，再次请求
            requestNotificationPermission().then(function (permission) {
                if (permission === "granted") {
                    createDesktopNotification(notification);
                }
            });
        }
    }

    /**
     * 创建桌面通知
     * @param {object} notification - 通知对象
     */
    function createDesktopNotification(notification) {
        const options = {
            body: notification.message || '',
            icon: '/favicon.ico', // 可以替换为自定义图标
            badge: '/favicon.ico',
            tag: 'notification-' + notification.timestamp, // 防止重复通知
            requireInteraction: false, // 是否要求用户交互才关闭
            silent: false
        };

        const desktopNotification = new Notification(notification.title || '系统通知', options);

        // 点击通知时跳转（如果有URL）
        if (notification.url) {
            desktopNotification.onclick = function () {
                window.focus();
                window.location.href = notification.url;
                desktopNotification.close();
            };
        }

        // 自动关闭通知（5秒后）
        setTimeout(function () {
            desktopNotification.close();
        }, 5000);
    }

    /**
     * 请求桌面通知权限
     * @returns {Promise<string>} 权限状态
     */
    function requestNotificationPermission() {
        if (!("Notification" in window)) {
            return Promise.resolve("unsupported");
        }

        if (Notification.permission === "granted") {
            notificationPermission = "granted";
            return Promise.resolve("granted");
        }

        if (Notification.permission === "denied") {
            notificationPermission = "denied";
            return Promise.resolve("denied");
        }

        return Notification.requestPermission().then(function (permission) {
            notificationPermission = permission;
            return permission;
        });
    }

    /**
     * 显示页面内通知（使用 layer）
     * @param {object} notification - 通知对象
     */
    function showPageNotification(notification) {
        if (typeof layer === 'undefined') {
            console.warn('layer 未加载，无法显示页面通知');
            return;
        }

        // 根据通知类型设置图标和颜色
        let icon = 0; // 默认信息图标
        let color = '#1E9FFF'; // 默认蓝色

        switch (notification.type) {
            case 'success':
                icon = 1;
                color = '#5FB878';
                break;
            case 'warning':
                icon = 0;
                color = '#FFB800';
                break;
            case 'error':
                icon = 2;
                color = '#FF5722';
                break;
            default:
                icon = 0;
                color = '#1E9FFF';
        }

        layer.msg(notification.message || notification.title, {
            icon: icon,
            time: 3000, // 3秒后自动关闭
            offset: 'rb', // 右下角
            anim: 2 // 动画类型
        });
    }

    /**
     * 断开连接
     */
    function disconnect() {
        if (connection) {
            if (currentUserId) {
                leaveUserGroup(currentUserId);
            }
            connection.stop();
            connection = null;
        }
    }

    // 页面卸载时断开连接
    window.addEventListener('beforeunload', function () {
        disconnect();
    });

    // 默认启动一次兜底轮询（即便 SignalR 不可用，也能定时刷新汇总）
    try {
        startSummaryPolling(60000); // 与原来 60 秒轮询保持一致
    } catch (e) {
        console.warn('[SignalR] 启动通知汇总兜底轮询失败:', e);
    }

    // 导出全局对象
    window.SignalRNotification = {
        init: initSignalR,
        joinUserGroup: joinUserGroup,
        leaveUserGroup: leaveUserGroup,
        disconnect: disconnect,
        requestNotificationPermission: requestNotificationPermission,
        playSound: playNotificationSound,
        // 手工触发：刷新三端通知汇总
        refreshSummary: refreshNotificationSummary,
        // 手工触发：启动兜底轮询
        startSummaryPolling: startSummaryPolling,
        // 用于调试：获取连接对象
        getConnection: function() {
            return connection;
        },
        // 用于调试：获取当前用户ID
        getCurrentUserId: function() {
            return currentUserId;
        }
    };

})();
