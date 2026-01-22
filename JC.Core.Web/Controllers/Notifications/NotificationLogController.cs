using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Interfaces.Notifications;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure;
using JC.Core.Data.Entity.logging;

namespace JC.Core.Web.Controllers.Notifications
{
    /// <summary>
    /// 通知记录控制器
    /// </summary>
    [Authorize]
    [Description("通知记录控制器")]
    public class NotificationLogController : Controller
    {
        private readonly INotificationLogService _notificationLogService;

        public NotificationLogController(INotificationLogService notificationLogService)
        {
            _notificationLogService = notificationLogService;
        }

        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 通知列表
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        public IActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 分页查询我的通知记录
        /// </summary>
        [IgnoreRightFilter]
        public async Task<IActionResult> Search( NotificationLogFilters filters)
        {
            if (filters == null)
            {
                filters = new NotificationLogFilters { page = 1, rows = 20 };
            }

            // 只查询当前用户的通知
            var userId = User.Identity.GetLoginUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new PagedResult<NotificationLogEntity>(filters.page, 0));
            }

            filters.UserId = userId;

            var result = await _notificationLogService.SearchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 分页查询全部通知记录
        /// </summary>
        [IgnoreRightFilter]
        public async Task<IActionResult> SearchAllList(NotificationLogFilters filters)
        {
            if (filters == null)
            {
                filters = new NotificationLogFilters { page = 1, rows = 20 };
            }

            var result = await _notificationLogService.SearchAllListAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取通知汇总
        /// </summary>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetSummary()
        {
            var userId = User.Identity.GetLoginUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new NotificationSummaryDto());
            }

            var result = await _notificationLogService.GetSummaryAsync(userId);
            return Json(result);
        }

        /// <summary>
        /// 标记所有未读通知为已读
        /// </summary>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.Identity.GetLoginUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new StatusDto { Success = false, Message = "用户未登录" });
            }

            var result = await _notificationLogService.MarkAllAsReadAsync(userId);
            return Json(new StatusDto { Success = result, Message = result ? "操作成功" : "操作失败" });
        }

        /// <summary>
        /// 标记单条通知为已读
        /// </summary>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> MarkAsRead(string logId)
        {
            var userId = User.Identity.GetLoginUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new StatusDto { Success = false, Message = "用户未登录" });
            }

            if (string.IsNullOrWhiteSpace(logId))
            {
                return Json(new StatusDto { Success = false, Message = "通知ID不能为空" });
            }

            var result = await _notificationLogService.MarkAsReadAsync(logId, userId);
            return Json(new StatusDto { Success = result, Message = result ? "操作成功" : "操作失败" });
        }

        /// <summary>
        /// 批量标记通知为已读
        /// </summary>
        [HttpPost]
        [IgnoreRightFilter]
        public async Task<IActionResult> MarkBatchAsRead([FromBody] List<string> logIds)
        {
            var userId = User.Identity.GetLoginUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new StatusDto { Success = false, Message = "用户未登录" });
            }

            if (logIds == null || logIds.Count == 0)
            {
                return Json(new StatusDto { Success = false, Message = "请至少选择一条通知" });
            }

            var result = await _notificationLogService.MarkBatchAsReadAsync(logIds, userId);
            return Json(new StatusDto { Success = result, Message = result ? "操作成功" : "操作失败" });
        }
    }
}

