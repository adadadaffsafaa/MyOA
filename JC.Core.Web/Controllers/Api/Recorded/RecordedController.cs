using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.Rrcorded
{
    /// <summary>
    /// 钉钉入账管理
    /// </summary>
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
        /// 获取客户车牌跟车载号列表(不需要修改下次缴费时间)
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitCarNumAndTerminalIDList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetCustomerUnitCarNumAndTerminalIDListAsync(apiFilters.FeeType);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取客户车牌号列表(需要修改下次缴费时间)
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTrueCarNumList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetTrueCarNumListAsync(apiFilters);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取车辆的服务起始跟截止时间
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetServiceBeginTimeAndserviceEndTime([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetServiceBeginTimeAndserviceEndTimeAsync(apiFilters.Id);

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
        /// 取消入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CancelRecorded([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.CancelRecorded(apiFilters.UserId, apiFilters.CostomerUnit, apiFilters.IndustryCustomerAccountId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 更新入账
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> EditEntry([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.EditEntry(apiFilters);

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
            var proFessionalTitlesList = await _recordedService.GetRecordedDetailsListAsync(apiFilters.BelongingBusinessIdArray, apiFilters.SearchValue, apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回个人入账明细列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPersonalRecordedDetailsList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetPersonalRecordedDetailsListAsync(apiFilters.UserId, apiFilters.SearchValue,apiFilters.StartDateStr,apiFilters.EndDateStr, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回之前入账的车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetOldCarMessage([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetOldCarMessage(apiFilters.CustomerUnit,apiFilters.IndustryCustomerAccountId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回之前客户入账的信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetOldCustomerUnitRecordedMessage([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetOldCustomerUnitRecordedMessageAsync(apiFilters.CustomerUnit, apiFilters.IndustryCustomerAccountId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回车辆入账信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarRecordedMessage([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetCarRecordedMessageAsync(apiFilters.CarNum);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 返回业务员入账异常单量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAbnormalEntryCount([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _recordedService.GetAbnormalEntryCountAsync(apiFilters.UserId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取退回的入账单集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAbnormalEntryList([FromBody] ApiFilters apiFilters)
        {
            var result = await _recordedService.GetAbnormalEntryListAsync(apiFilters);

            return Json(result);
        }

    }
}
