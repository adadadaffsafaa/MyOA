using JC.Core.Interfaces.Api.SelectCarNumMessage;
using JC.Core.Interfaces.Sys;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.SelectCarNumMessage
{
    [IgnoreRightFilter]
    public class SelectCarNumMessageController : Controller
    {
        private readonly ISysService _sysService;
        private readonly ISelectCarNumMessageService _selectCarNumMessageService;

        public SelectCarNumMessageController(ISysService sysService, ISelectCarNumMessageService selectCarNumMessage)
        {
            _sysService = sysService;
            _selectCarNumMessageService = selectCarNumMessage;
        }

        /// <summary>
        /// 查询车辆数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumMessageList([FromBody] ApiFilters apiFilters)
        {
            CXCarFilter filters = new();
            filters.page = apiFilters.page;
            filters.rows = apiFilters.rows;
            if (apiFilters.SearchValue != "" &&  apiFilters.SearchValue != null)
            {
                if (apiFilters.SelectType == "车牌号")
                {
                    filters.CarNum = apiFilters.SearchValue;
                }
                else if (apiFilters.SelectType == "车载号")
                {
                    filters.TerminalId = apiFilters.SearchValue;
                }
            }
            var result = await _sysService.GetCarInfo(filters);

            return Json(result);
        }

        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _selectCarNumMessageService.GetCarNumListAsync(apiFilters.CarType, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumMessage([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _selectCarNumMessageService.GetCarNumMessageAsync(apiFilters.BasicinformationId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取车辆跟进记录列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFollowupList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _selectCarNumMessageService.GetFollowupListAsync(apiFilters.BasicinformationId, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取车辆回款记录列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumPaymentList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _selectCarNumMessageService.GetCarNumPaymentListAsync(apiFilters.BasicinformationId, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }
    }
}
