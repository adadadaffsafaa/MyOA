using JC.Core.Interfaces.Api.FollowUp;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.FollowUp
{
    [IgnoreRightFilter]
    public class FollowUpController : Controller
    {
        private readonly IFollowUpService _followUpService;
        private readonly ITypeGroupService _typeGroupService;

        public FollowUpController(IFollowUpService followUpService, ITypeGroupService typeGroupService)
        {
            _followUpService = followUpService;
            _typeGroupService = typeGroupService;
        }

        /// <summary>
        /// 获取行业客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIndustryCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetIndustryCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取意向客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIntentionCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetIntentionCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取超过三个月待跟进的行业VIP客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取预约到期的行业客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetReservationExpireIndustryCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetReservationExpireIndustryCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取预约即将到期的行业客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetReservationWillExpireIndustryCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetReservationWillExpireIndustryCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取预约到期的意向客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetReservationExpireIntentionCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetReservationExpireIntentionCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取预约即将到期的意向客户数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetReservationWillExpireIntentionCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetReservationWillExpireIntentionCustomerCount(apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取客户数据列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerDataList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetCustomerDataList(apiFilters.BelongingBusinessIdArray,apiFilters.CustomerType,apiFilters.FollowUpTimeScope, apiFilters.page, apiFilters.rows);

            return Json(customerDataList);
        }

        /// <summary>
        /// 获取客户联系信息列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerContactList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetCustomerContactList(apiFilters.CustomerArchivesId);

            return Json(customerDataList);
        }

        /// <summary>
        /// 获取树
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetTypes([FromBody] ApiFilters apiFilters)
        {
            var filter = new BaseFilter
            {
                page = 1,
                rows = 1000,
            };
            var result = await _typeGroupService.Search(filter, apiFilters.Typegroupname);

            var depts = new
            {
                results = result.rows.Select(x => new { id = x.Id, text = x.TypeName })
            };
            return Json(result);
        }

        /// <summary>
        /// 添加客户跟进记录
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddFollowUpRecord([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.AddFollowUpRecord(apiFilters);

            return Json(result);
        }

    }
}
