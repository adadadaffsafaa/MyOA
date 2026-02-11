using JC.Core.Interfaces.OtherTasks;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using JC.Core.Web.Filters;
using JC.Core.Data;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Net;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.OtherTasks
{
    /// <summary>
    /// 任务汇总控制器
    /// </summary>
    [Authorize]
    [Description("任务汇总控制器")]
    public class TaskSummaryController : Controller
    {
        private readonly ITaskSummaryService _taskSummaryService;
        private readonly IUserService _userService;
        private readonly MySQLContext _context;

        public TaskSummaryController(ITaskSummaryService taskSummaryService, IUserService userService, MySQLContext context)
        {
            _taskSummaryService = taskSummaryService;
            _userService = userService;
            _context = context;
        }

        /// <summary>
        /// 获取任务汇总数据（按角色分组）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetTaskSummaryByRole()
        {
            var userId = User.Identity.GetLoginUserId();
            var result = await _taskSummaryService.GetTaskSummaryByRoleAsync(userId);
            return Json(result);
        }

        /// <summary>
        /// 常规任务详情列表页面
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> RoutineTaskDetailList(string roleId, string taskType)
        {
            // 解码 HTML 实体编码
            if (!string.IsNullOrWhiteSpace(taskType))
            {
                taskType = WebUtility.HtmlDecode(taskType);
            }
            
            var userid = User.Identity.GetLoginUserId();
            
            // 处理按钮权限
            var processUrl = string.Format("/{0}/{1}", "RoutineTask", "Process");
            var processRight = await _userService.HasRightAsync(userid, processUrl);
            ViewBag.Process = processRight;

            // 查看按钮权限
            var selectUrl = string.Format("/{0}/{1}", "RoutineTask", "Select");
            var selectRight = await _userService.HasRightAsync(userid, selectUrl);
            ViewBag.SelectRight = selectRight;

            // 编辑按钮权限
            var editUrl = string.Format("/{0}/{1}", "RoutineTask", "Edit");
            var editRight = await _userService.HasRightAsync(userid, editUrl);
            ViewBag.EditRight = editRight;

            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Id == userid);
            var departmentsentity = await _context.Departments.FirstOrDefaultAsync(u => u.Id == entity.DepartmentId);
            if (departmentsentity != null)
            {
                ViewBag.Department = departmentsentity.FullName;
            }
            
            ViewBag.RoleId = roleId;
            ViewBag.TaskType = taskType;
            return View();
        }

        /// <summary>
        /// 变更任务详情列表页面
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> ChangeTaskDetailList(string roleId, string taskType)
        {
            // 解码 HTML 实体编码
            if (!string.IsNullOrWhiteSpace(taskType))
            {
                taskType = WebUtility.HtmlDecode(taskType);
            }
            
            var userid = User.Identity.GetLoginUserId();
            
            // 处理按钮权限
            var handleRight = await _userService.HasRightAsync(userid, "/ExitWebTask/Handle");
            ViewBag.HandleRight = handleRight;
            
            ViewBag.RoleId = roleId;
            ViewBag.TaskType = taskType;
            return View();
        }

        /// <summary>
        /// 获取常规任务详情列表
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetRoutineTaskDetailList(TaskSummaryFilters filters)
        {
            if (filters == null)
            {
                filters = new TaskSummaryFilters { page = 1, rows = 15 };
            }

            // 解码 HTML 实体编码的 taskType
            if (!string.IsNullOrWhiteSpace(filters.TaskType))
            {
                filters.TaskType = WebUtility.HtmlDecode(filters.TaskType);
            }

            // 设置当前用户ID
            filters.UserId = User.Identity.GetLoginUserId();
            
            var result = await _taskSummaryService.GetRoutineTaskDetailListAsync(filters);
            
            return Json(result);
        }

        /// <summary>
        /// 获取变更任务详情列表
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [HttpGet]
        [IgnoreRightFilter]
        public async Task<IActionResult> GetChangeTaskDetailList(TaskSummaryFilters filters)
        {
            if (filters == null)
            {
                filters = new TaskSummaryFilters { page = 1, rows = 15 };
            }

            // 解码 HTML 实体编码的 taskType
            if (!string.IsNullOrWhiteSpace(filters.TaskType))
            {
                filters.TaskType = WebUtility.HtmlDecode(filters.TaskType);
            }

            // 设置当前用户ID
            filters.UserId = User.Identity.GetLoginUserId();
            
            var result = await _taskSummaryService.GetChangeTaskDetailListAsync(filters);
            
            return Json(result);
        }
    }
}

