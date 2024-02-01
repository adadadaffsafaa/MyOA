using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.GpsRenewalProve
{
    /// <summary>
    /// 钉钉续费证明管理
    /// </summary>
    [IgnoreRightFilter]
    public class DingTalkGpsRenewalProveController : Controller
    {
        private readonly IDingTalkGpsRenewalProveService _dingTalkGpsRenewalProveService;
        private readonly IRoleService _roleService;

        public DingTalkGpsRenewalProveController(IDingTalkGpsRenewalProveService dingTalkGpsRenewalProveService, IRoleService roleService)
        {
            _dingTalkGpsRenewalProveService = dingTalkGpsRenewalProveService;
            _roleService = roleService;
        }

        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskCount([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskCountAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskList([FromBody] ApiFilters apiFilters)
        {
            apiFilters.IsSuperAdminFlag = await _roleService.IsPossessRoleNameAsync(apiFilters.UserId, "超级管理员").ConfigureAwait(false);
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInvalidatedTaskDetailed([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.GetInvalidatedTaskDetailedAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AgreeInvalidatedProve([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.AgreeInvalidatedProveAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> RefuseInvalidatedProve([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkGpsRenewalProveService.RefuseInvalidatedProveAsync(apiFilters);

            return Json(result);
        }
    }
}
