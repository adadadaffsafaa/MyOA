# SignalR 实时通知功能使用说明

## 功能概述

本功能实现了基于 SignalR 的实时推送通知系统，支持：
- ✅ 实时推送通知到所有用户或指定用户
- ✅ 自动播放提示音
- ✅ 显示桌面通知（需要用户授权）
- ✅ 页面内通知提示（使用 layer）

## 文件结构

```
JC.Core.Web/
├── SignalR/
│   ├── NotificationHub.cs          # SignalR Hub 类
│   └── README.md                   # 本文件
├── Controllers/
│   └── NotificationController.cs  # 通知测试控制器
├── Views/
│   └── Notification/
│       └── Test.cshtml            # 通知测试页面
└── wwwroot/
    ├── js/
    │   └── signalr-notification.js # 前端通知处理脚本
    └── sounds/
        ├── notification.mp3        # 提示音文件（需要自行添加）
        └── README.txt              # 提示音文件说明

JC.Core.Interfaces/
└── Notifications/
    └── INotificationService.cs    # 通知服务接口

JC.Core.Models/
└── Notifications/
    └── NotificationMessage.cs     # 通知消息模型

JC.Core.Services/
└── AppServices/
    └── Notifications/
        └── NotificationService.cs  # 通知服务实现
```

## 使用方法

### 1. 在服务中注入通知服务

```csharp
using JC.Core.Interfaces.Notifications;

public class YourService
{
    private readonly INotificationService _notificationService;

    public YourService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }
}
```

### 2. 发送通知

#### 向所有用户发送通知

```csharp
await _notificationService.SendNotificationToAllAsync(
    title: "系统通知",
    message: "这是一条系统通知消息",
    type: "info",           // info, success, warning, error
    playSound: true,         // 是否播放提示音
    showNotification: true   // 是否显示桌面通知
);
```

#### 向指定用户发送通知

```csharp
await _notificationService.SendNotificationToUserAsync(
    userId: "user123",
    title: "个人通知",
    message: "您有一条新消息",
    type: "success",
    playSound: true,
    showNotification: true
);
```

#### 向多个用户发送通知

```csharp
await _notificationService.SendNotificationToUsersAsync(
    userIds: new[] { "user1", "user2", "user3" },
    title: "批量通知",
    message: "这是一条批量通知",
    type: "warning"
);
```

### 3. 通知类型

- `info` - 信息通知（蓝色）
- `success` - 成功通知（绿色）
- `warning` - 警告通知（黄色）
- `error` - 错误通知（红色）

## 前端使用

### 自动初始化

系统会在页面加载时自动初始化 SignalR 连接，无需手动调用。

### 手动控制（可选）

```javascript
// 初始化连接（如果未自动初始化）
SignalRNotification.init(userId);

// 加入用户组
SignalRNotification.joinUserGroup(userId);

// 离开用户组
SignalRNotification.leaveUserGroup(userId);

// 断开连接
SignalRNotification.disconnect();

// 请求桌面通知权限
SignalRNotification.requestNotificationPermission();

// 手动播放提示音
SignalRNotification.playSound();
```

## 测试功能

访问 `/Notification/Test` 页面可以测试通知功能。

## 配置说明

### SignalR Hub 路由

在 `Startup.cs` 中已配置：
```csharp
app.UseSignalR(routes =>
{
    routes.MapHub<SignalR.NotificationHub>("/notificationHub");
});
```

### 提示音文件

1. 将提示音文件命名为 `notification.mp3`
2. 放置在 `wwwroot/sounds/` 目录下
3. 支持格式：MP3、WAV、OGG

如果没有提示音文件，系统会在控制台输出警告，但不会影响其他功能。

### 桌面通知权限

- 首次使用时，浏览器会请求桌面通知权限
- 用户需要点击"允许"才能显示桌面通知
- 如果用户拒绝，将只显示页面内通知和播放提示音

## 常见问题

### 1. SignalR 连接失败

- 检查浏览器控制台是否有错误信息
- 确认 SignalR 客户端库已正确加载
- 检查服务器端 SignalR Hub 路由配置

### 2. 提示音不播放

- 检查 `wwwroot/sounds/notification.mp3` 文件是否存在
- 检查浏览器是否允许自动播放音频（某些浏览器需要用户交互后才能播放）
- 查看浏览器控制台的错误信息

### 3. 桌面通知不显示

- 检查浏览器是否支持桌面通知（现代浏览器都支持）
- 确认用户已授权桌面通知权限
- 检查浏览器通知设置

### 4. 用户收不到通知

- 确认用户已登录且用户ID正确
- 检查 SignalR 连接是否成功建立
- 确认用户已加入对应的用户组

## 示例场景

### 场景1：审批流程通知

```csharp
// 当审批通过时
await _notificationService.SendNotificationToUserAsync(
    userId: approverId,
    title: "审批通知",
    message: $"您的审批申请已通过",
    type: "success"
);
```

### 场景2：系统维护通知

```csharp
// 系统维护前通知所有用户
await _notificationService.SendNotificationToAllAsync(
    title: "系统维护通知",
    message: "系统将于今晚22:00进行维护，预计持续2小时",
    type: "warning"
);
```

### 场景3：错误提醒

```csharp
// 数据导入失败时通知用户
await _notificationService.SendNotificationToUserAsync(
    userId: userId,
    title: "导入失败",
    message: "您的数据导入失败，请检查文件格式",
    type: "error"
);
```

## 注意事项

1. SignalR 连接会在页面卸载时自动断开
2. 桌面通知需要用户授权，首次使用时会弹出授权请求
3. 提示音文件需要用户交互后才能自动播放（浏览器安全策略）
4. 建议在生产环境中使用 HTTPS，以确保 SignalR 连接安全

## 更新日志

- 2026-01-09: 初始版本，实现基础通知功能
