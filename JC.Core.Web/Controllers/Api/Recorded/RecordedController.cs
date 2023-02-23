using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.Rrcorded
{
    [IgnoreRightFilter]
    public class RecordedController : Controller
    {
        private readonly IRecordedService _recordedService;

        public RecordedController(IRecordedService recordedService)
        {
            _recordedService = recordedService;
        }

        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitList()
        {
            var proFessionalTitlesList = await _recordedService.GetCustomerUnitListAsync();

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取客户车牌跟车载号列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitCarNumAndTerminalIDList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetCustomerUnitCarNumAndTerminalIDListAsync(apiFilters.CustomerUnit);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取入账业务员列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetEntryBusinessList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetEntryBusinessListAsync(apiFilters.BelongingBusinessIdArray);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 新增入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddEntry([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.AddEntry(apiFilters);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回入账明细列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRecordedDetailsList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetRecordedDetailsListAsync(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }
    }
}
