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
        public async Task<IActionResult> GetNotFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetNotFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过一个月未完成安装任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassOneMonthNotFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetSurpassOneMonthNotFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取已完成安装任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFinishInstallTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetFinishInstallTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取车辆数合计
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallCarSumTotal([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetInstallCarSumTotal(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取未完成维护任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetNotFinishMaintenanceTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetNotFinishMaintenanceTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过半个月未完成维护任务数量
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetSurpassHalfMonthNotFinishMaintenanceTaskCount([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetSurpassHalfMonthNotFinishMaintenanceTaskCount(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr, apiInstallFormFilters.page, apiInstallFormFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取小组各业务员的安装车辆数列表
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessInstallCarSumList([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.GetBelongingBusinessInstallCarSumList(apiInstallFormFilters.BelongingBusinessIdArray, apiInstallFormFilters.StartDateStr, apiInstallFormFilters.EndDateStr);

            return Json(count);
        }

        /// <summary>
        /// 获取所有用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBusinessNameList()
        {
            var count = await _installManageService.GetBusinessNameList();

            return Json(count);
        }

        /// <summary>
        /// 获取所有客户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitList()
        {
            var count = await _installManageService.GetCustomerUnitList();

            return Json(count);
        }

        /// <summary>
        /// 添加安装单
        /// </summary>
        /// <param name="apiInstallFormFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddInstallForm([FromBody] ApiInstallFormFilters apiInstallFormFilters)
        {
            var count = await _installManageService.AddInstallForm(apiInstallFormFilters);

            return Json(count);
        }
    }
}
