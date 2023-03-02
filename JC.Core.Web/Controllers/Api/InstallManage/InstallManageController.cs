using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.InstallManage
{
    [IgnoreRightFilter]
    public class InstallManageController : Controller
    {
        private readonly IInstallManageService _installManageService;

        public InstallManageController(IInstallManageService installManageService)
        {
            _installManageService = installManageService;

        }

        /// <summary>
        /// 获取未完成的安装任务数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotFinishInstallTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetNotFinishInstallTaskCount(apiFilters.BelongingBusinessIdArray,apiFilters.StartDateStr,apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过一个月未完成安装任务数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassOneMonthNotFinishInstallTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetSurpassOneMonthNotFinishInstallTaskCount(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFinishInstallTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetFinishInstallTaskCount(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallCarSumTotal([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetInstallCarSumTotal(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotFinishMaintenanceTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetNotFinishMaintenanceTaskCount(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassHalfMonthNotFinishMaintenanceTaskCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetSurpassHalfMonthNotFinishMaintenanceTaskCount(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取小组各业务员的安装车辆数列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessInstallCarSumList([FromBody] ApiFilters apiFilters)
        {
            var count = await _installManageService.GetBelongingBusinessInstallCarSumList(apiFilters.BelongingBusinessIdArray, apiFilters.StartDateStr, apiFilters.EndDateStr);

            return Json(count);
        }
    }
}
