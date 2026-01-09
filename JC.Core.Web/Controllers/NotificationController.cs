using JC.Core.Interfaces.Notifications;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers
{
    /// <summary>
    /// 通知控制器 - 用于测试和演示通知功能
    /// </summary>
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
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
    }
}
