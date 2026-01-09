using JC.Core.Interfaces.Notifications;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 通知控制器 - 用于测试和演示通知功能
    /// </summary>
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly JC.Core.Interfaces.Notifications.INotificationConnectionManager _connectionManager;
        private readonly JC.CoreInterfaces.IUserService _userService;

        public NotificationController(
            INotificationService notificationService,
            JC.Core.Interfaces.Notifications.INotificationConnectionManager connectionManager,
            JC.CoreInterfaces.IUserService userService)
        {
            _notificationService = notificationService;
            _connectionManager = connectionManager;
            _userService = userService;
        }

        /// <summary>
        /// 测试：向所有用户发送通知
        /// </summary>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> SendToAll(string title, string message, string type = "info")
        {
            var result = await _notificationService.SendNotificationToAllAsync(title, message, type);
            if (result.Success)
            {
                return Json(new { success = true, message = "通知已发送" });
            }
            else
            {
                return Json(new { success = false, message = result.ErrorMessage, exception = result.Exception?.ToString() });
            }
        }

        /// <summary>
        /// 测试：向指定用户发送通知
        /// </summary>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> SendToUser(string userId, string title, string message, string type = "info")
        {
            var result = await _notificationService.SendNotificationToUserAsync(userId, title, message, type);
            if (result.Success)
            {
                return Json(new { 
                    success = true, 
                    message = "通知已发送",
                    userConnected = result.UserConnected 
                });
            }
            else
            {
                return Json(new { 
                    success = false, 
                    message = result.ErrorMessage, 
                    exception = result.Exception?.ToString(),
                    userConnected = result.UserConnected
                });
            }
        }

        /// <summary>
        /// 测试页面
        /// </summary>
        [IgnoreRightFilter]
        public IActionResult Test()
        {
            return View();
        }

        /// <summary>
        /// 简单的连接状态与在线用户统计（用于监控）
        /// </summary>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> Status()
        {
            var count = _connectionManager.GetOnlineUsersCount();
            var users = _connectionManager.GetOnlineUsers();

            // 从用户表中获取真实姓名
            var list = new System.Collections.Generic.List<object>();
            List<string> userIds = users.ToList();
            var userList = await _userService.GetUserByUserIds(userIds);
            
            foreach (var user in userList)
            {
                list.Add(new
                {
                    userId = user.Id,
                    realName = user?.RealName ?? string.Empty
                });
            }

            return Json(new
            {
                success = true,
                onlineUserCount = count,
                onlineUsers = list
            });
        }
    }
}
