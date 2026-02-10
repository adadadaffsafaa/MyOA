using System;
using System.ComponentModel;
using System.Security.Claims;
using System.Threading.Tasks;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Filters.AbnormalDaily;
using JC.Core.Web.Filters;
using JC.Core.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JC.CoreInterfaces;
using JC.Core.Interfaces;
using JC.Core.Models.Filters;

namespace JC.Core.Web.Controllers.AbnormalDaily
{
    /// <summary>
    /// 异常池控制器
    /// </summary>
    [IgnoreRightFilter]
    public class AbnormalPoolController : Controller
    {
        private readonly IAbnormalPoolService _abnormalPoolService;
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public AbnormalPoolController(IAbnormalPoolService abnormalPoolService, IUserService userSvc, IUsersGroupRelationService usersGroupRelationService, IRoleService roleService)
        {
            _abnormalPoolService = abnormalPoolService;
            _userService = userSvc;
            _roleService = roleService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 获取当前用户ID
        /// </summary>
        private string GetCurrentUserId()
        {
            return User?.Identity?.GetLoginUserId() ?? "";
        }

        /// <summary>
        /// 获取当前用户姓名
        /// </summary>
        private string GetCurrentUserName()
        {
            return User?.Identity?.GetLoginUserName() ?? "";
        }

        /// <summary>
        /// 异常工作台页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Description("异常工作台")]
        public IActionResult Index()
        {
            var userid = User.Identity.GetLoginUserId();

            //安装派单按钮
            var installDistributeLeaflets = _userService.HasRightAsync(userid, "/Install/DistributeLeafletsdistributeLeaflets").Result;
            @ViewBag.InstallDistributeLeaflets = installDistributeLeaflets;

            //维护派单按钮
            var maintainDistributeLeaflets = _userService.HasRightAsync(userid, "/MaintainData/Process").Result;
            @ViewBag.MaintainDistributeLeaflets = maintainDistributeLeaflets;

            //协调说明按钮
            var managerRemark = _userService.HasRightAsync(userid, "/AbnormalPool/ManagerRemark").Result;
            @ViewBag.ManagerRemark = managerRemark;

            //业务说明按钮
            var businessRemark = _userService.HasRightAsync(userid, "/AbnormalPool/BusinessRemark").Result;
            @ViewBag.BusinessRemark = businessRemark;

            return View();
        }

        /// <summary>
        /// 安装单异常工作台页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Description("安装单异常工作台")]
        public IActionResult InstallIndex()
        {
            var userid = User.Identity.GetLoginUserId();

            //安装派单按钮
            var installDistributeLeaflets = _userService.HasRightAsync(userid, "/Install/DistributeLeafletsdistributeLeaflets").Result;
            @ViewBag.InstallDistributeLeaflets = installDistributeLeaflets;

            //协调说明按钮
            var managerRemark = _userService.HasRightAsync(userid, "/AbnormalPool/ManagerRemark").Result;
            @ViewBag.ManagerRemark = managerRemark;

            //业务说明按钮
            var businessRemark = _userService.HasRightAsync(userid, "/AbnormalPool/BusinessRemark").Result;
            @ViewBag.BusinessRemark = businessRemark;

            var delRight = _userService.HasRightAsync(userid, "/Install/Delete").Result;
            @ViewBag.DelRight = delRight;

            return View();
        }

        /// <summary>
        /// 维护单异常工作台页面
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Description("维护单异常工作台")]
        public IActionResult MaintainIndex()
        {
            var userid = User.Identity.GetLoginUserId();

            //维护派单按钮
            var maintainDistributeLeaflets = _userService.HasRightAsync(userid, "/MaintainData/Process").Result;
            @ViewBag.MaintainDistributeLeaflets = maintainDistributeLeaflets;

            //维护批量派单
            var batchSendOrders = _userService.HasRightAsync(userid, "/MaintainData/btnBatchSendOrders").Result;
            @ViewBag.BatchSendOrders = batchSendOrders;

            //维护批量结单
            var batchStatement = _userService.HasRightAsync(userid, "/MaintainData/btnBatchStatement").Result;
            @ViewBag.BatchStatement = batchStatement;

            //维护删除
            var del = _userService.HasRightAsync(userid, "/MaintainData/btnDel").Result;
            @ViewBag.DelRight = del;

            //协调说明按钮
            var managerRemark = _userService.HasRightAsync(userid, "/AbnormalPool/ManagerRemark").Result;
            @ViewBag.ManagerRemark = managerRemark;

            //业务说明按钮
            var businessRemark = _userService.HasRightAsync(userid, "/AbnormalPool/BusinessRemark").Result;
            @ViewBag.BusinessRemark = businessRemark;

            return View();
        }

        /// <summary>
        /// 异常详情页面
        /// </summary>
        /// <param name="id">异常池ID</param>
        /// <returns></returns>
        [HttpGet]
        [Description("异常详情")]
        public IActionResult Detail(string id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// 异常说明填写页面
        /// </summary>
        /// <param name="id">异常池ID</param>
        [HttpGet]
        [Description("异常说明填写")]
        public IActionResult Explain(string id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// 获取异常工作台数据
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("获取异常工作台数据")]
        public async Task<IActionResult> GetListWithPager(AbnormalPoolFilters filters)
        {
            filters.UserId = GetCurrentUserId();
            await InitFilters(filters).ConfigureAwait(false);
            var result = await _abnormalPoolService.GetAbnormalWorkbenchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取维护单异常工作台数据
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("获取维护单异常工作台数据")]
        public async Task<IActionResult> GetMaintainListWithPager(AbnormalPoolFilters filters)
        {
            filters.UserId = GetCurrentUserId();
            await InitFilters(filters).ConfigureAwait(false);
            var result = await _abnormalPoolService.GetMaintainAbnormalWorkbenchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取安装单异常工作台数据
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        [Description("获取安装单异常工作台数据")]
        public async Task<IActionResult> GetInstallListWithPager(AbnormalPoolFilters filters)
        {
            filters.UserId = GetCurrentUserId();
            await InitFilters(filters).ConfigureAwait(false);
            var result = await _abnormalPoolService.GetInstallAbnormalWorkbenchAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取异常统计（预警级别数量）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("获取异常统计")]
        public async Task<IActionResult> GetStatistics()
        {
            AbnormalPoolFilters filters = new();
            filters.UserId = GetCurrentUserId();
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _abnormalPoolService.GetAbnormalStatisticsAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取首页异常汇总（业务类型、派单状态）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("获取异常统计")]
        public async Task<IActionResult> GetSummary()
        {
            AbnormalPoolFilters filters = new();
            filters.UserId = GetCurrentUserId();
            await InitFilters(filters).ConfigureAwait(false);

            var result = await _abnormalPoolService.GetAbnormalSummaryAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 获取待业务说明数量汇总（首页“待我说明”）
        /// 说明：必须拥有“业务说明”权限才返回数据，否则返回 0 且 hasRight=false
        /// </summary>
        [HttpGet]
        [IgnoreRightFilter]
        [Description("获取待业务说明数量")]
        public async Task<IActionResult> GetPendingBusinessExplainCount()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Json(new { hasRight = false, pendingCount = 0, installPendingCount = 0, maintainPendingCount = 0 });
            }

            // 业务说明权限（和异常池页面按钮一致）
            var hasRight = await _userService.HasRightAsync(userId, "/AbnormalPool/BusinessRemark");
            if (!hasRight)
            {
                return Json(new { hasRight = false, pendingCount = 0, installPendingCount = 0, maintainPendingCount = 0 });
            }

            AbnormalPoolFilters baseFilters = new();
            baseFilters.UserId = userId;
            await InitFilters(baseFilters).ConfigureAwait(false);

            // 安装待业务说明
            var installFilters = new AbnormalPoolFilters
            {
                UserId = baseFilters.UserId,
                UserIdIdArray = baseFilters.UserIdIdArray,
                BizType = "Install"
            };
            var installCount = await _abnormalPoolService.GetPendingBusinessExplainCountAsync(installFilters);

            // 维护待业务说明
            var maintainFilters = new AbnormalPoolFilters
            {
                UserId = baseFilters.UserId,
                UserIdIdArray = baseFilters.UserIdIdArray,
                BizType = "Maintain"
            };
            var maintainCount = await _abnormalPoolService.GetPendingBusinessExplainCountAsync(maintainFilters);

            return Json(new
            {
                hasRight = true,
                pendingCount = installCount + maintainCount, // 兼容旧字段
                installPendingCount = installCount,
                maintainPendingCount = maintainCount
            });
        }

        /// <summary>
        /// 获取异常详情
        /// </summary>
        /// <param name="id">异常池ID</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("获取异常详情")]
        public async Task<IActionResult> GetDetail(string id)
        {
            var userId = GetCurrentUserId();
            var result = await _abnormalPoolService.GetAbnormalDetailAsync(id, userId);
            return Json(result);
        }

        /// <summary>
        /// 添加异常说明
        /// </summary>
        /// <param name="dto">说明信息</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("添加异常说明")]
        public async Task<IActionResult> AddRemark([FromBody] AbnormalRemarkAddDto dto)
        {
            var userName = GetCurrentUserName();
            var result = await _abnormalPoolService.AddAbnormalRemarkAsync(dto, userName);
            return Json(result);
        }

        /// <summary>
        /// 批量添加异常说明
        /// </summary>
        /// <param name="dto">说明信息</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("批量添加异常说明")]
        public async Task<IActionResult> BatchAddRemark([FromBody] AbnormalRemarkBatchAddDto dto)
        {
            var userId = GetCurrentUserId();
            var result = await _abnormalPoolService.BatchAddAbnormalRemarkAsync(dto, userId);
            return Json(result);
        }

        /// <summary>
        /// 手动关闭异常
        /// </summary>
        /// <param name="id">异常池ID</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("手动关闭异常")]
        public async Task<IActionResult> CloseAbnormal(string id)
        {
            var userId = GetCurrentUserId();
            var result = await _abnormalPoolService.CloseAbnormalAsync(id, userId);
            return Json(result);
        }

        /// <summary>
        /// 升级预警详情页面
        /// </summary>
        /// <param name="notificationLogId">通知日志ID</param>
        /// <param name="upgradeType">升级类型（3To2：三级升二级，2To1：二级升一级，兼容旧版本）</param>
        /// <returns></returns>
        [HttpGet]
        [Description("升级预警详情")]
        public IActionResult WarningUpgradeDetail(string notificationLogId, string upgradeType)
        {
            ViewBag.NotificationLogId = notificationLogId;
            ViewBag.UpgradeType = upgradeType; // 兼容旧版本
            return View();
        }

        /// <summary>
        /// 获取升级预警详情列表
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("获取升级预警详情列表")]
        public async Task<IActionResult> GetWarningUpgradeList([FromBody] WarningUpgradeFilters filters)
        {
            if (filters == null)
                filters = new WarningUpgradeFilters();

            var result = await _abnormalPoolService.GetWarningUpgradeListAsync(filters);
            return Json(result);
        }

        /// <summary>
        /// 根据通知日志ID获取升级预警详情列表
        /// </summary>
        /// <param name="notificationLogId">通知日志ID</param>
        /// <returns></returns>
        [HttpPost]
        [IgnoreRightFilter]
        [Description("根据通知日志ID获取升级预警详情列表")]
        public async Task<IActionResult> GetWarningUpgradeListByNotificationLogId(string notificationLogId)
        {
            var result = await _abnormalPoolService.GetWarningUpgradeListByNotificationLogIdAsync(notificationLogId);
            return Json(result);
        }

        private async Task InitFilters(AbnormalPoolFilters filters)
        {
            string userId = filters.UserId;
            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(userId).ConfigureAwait(false);
            string[] businessIdArray = System.Array.Empty<string>();
            if (groupId == null)
            {
                string[] userIdArr = new string[1];
                userIdArr[0] = userId;
                businessIdArray = userIdArr;
            }
            else
            {
                businessIdArray = await _userService.FindGroupUsersByUserId(userId).ConfigureAwait(false);
            }

            filters.UserIdIdArray = businessIdArray;
        }
    }
}

