using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.Harmonize
{
    /// <summary>
    /// 钉钉协调管理
    /// </summary>
    [IgnoreRightFilter]
    public class HarmonizeController : Controller
    {
        private readonly IHarmonizeService _iHarmonizeService;

        public HarmonizeController(IHarmonizeService iHarmonizeService)
        {
            _iHarmonizeService = iHarmonizeService;
        }

        /// <summary>
        /// 获取当天维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayMainTainNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayMaintenanceNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取历史维护单未派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryMainTainNoDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryMaintenanceNoDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取当天维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTheDayMainTainFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetTheDayMaintenanceFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取历史维护单已完成派单的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetHistoryMainTainFinishDispatchCount()
        {
            var count = await _iHarmonizeService.GetHistoryMaintenanceFinishDispatchCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取维护单异常的数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainAbnormalCount()
        {
            var count = await _iHarmonizeService.GetMaintenanceAbnormalCountAsync();

            return Json(count);
        }

        /// <summary>
        /// 获取维护单的集合
        /// </summary>
        /// <param name="api">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMaintenanceList([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMaintenanceListAsync(api.SearchValue, api.TimeScope, api.DispatchScope, api.page, api.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取岗位为技服的用户列表
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetWorkManList()
        {
            var result = await _iHarmonizeService.GetWorkManListAsync();

            return Json(result);
        }

        /// <summary>
        /// 返回维护单详情
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainFromDetails([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMaintenanceFromDetailsAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 返回异常单详情
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMainTainAbnormalDetails([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.GetMainTainAbnormalDetailsAsync(api.Id);

            return Json(count);
        }

        /// <summary>
        /// 维护单派单
        /// </summary>
        /// <param name="api">APi参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> MainTainDispatch([FromBody] ApiInstallFormFilters api)
        {
            var count = await _iHarmonizeService.MainTainFormDispatchAsync(api);

            return Json(count);
        }
    }
}
