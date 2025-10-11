using JC.Core.Interfaces.Api.FollowUp;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.FollowUp
{
     /// <summary>
     /// 钉钉客户跟进
     /// </summary>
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
            var count = await _followUpService.GetIndustryCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetIntentionCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetMoreThanTrimesterWaitFollowUpIndustryCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetMoreThanTrimesterWaitFollowUpIndustryVipCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetReservationExpireIndustryCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetReservationWillExpireIndustryCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetReservationExpireIntentionCustomerCount(apiFilters.BelongingBusinessIdArray);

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
            var count = await _followUpService.GetReservationWillExpireIntentionCustomerCount(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取业务员跟进客户的数量集合
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessFollowUpCustomerCountList([FromBody] ApiFilters apiFilters)
        {
            var count = await _followUpService.GetBelongingBusinessFollowUpCustomerCountList(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 获取小组业务员下指定类型的客户数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerDataList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetCustomerDataList(apiFilters.BelongingBusinessIdArray,apiFilters.CustomerType,apiFilters.FollowUpTimeScope,apiFilters.SearchValue ,apiFilters.page, apiFilters.rows);

            return Json(customerDataList);
        }

        /// <summary>
        /// 导出小组业务员下指定类型的客户数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportCustomerDataList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.ExportCustomerDataListAsync(apiFilters.BelongingBusinessIdArray, apiFilters.CustomerType, apiFilters.FollowUpTimeScope, apiFilters.SearchValue);

            return Json(customerDataList);
        }

        /// <summary>
        /// 获取单个业务员下指定类型待跟进跟预约已到期的客户数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAllAwaitCustomerDataList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetAllAwaitCustomerDataList(apiFilters.BelongingBusinessId, apiFilters.DateStr,apiFilters.SearchValue,apiFilters.CustomerType, apiFilters.page, apiFilters.rows);

            return Json(customerDataList);
        }

        /// <summary>
        /// 获取单个业务员下指定类型已跟进的客户数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAllAlreadyCustomerDataList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetAllAlreadyCustomerDataList(apiFilters.BelongingBusinessId, apiFilters.DateStr, apiFilters.SearchValue,apiFilters.CustomerType, apiFilters.page, apiFilters.rows);

            return Json(customerDataList);
        }

        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerUnitList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _followUpService.GetCustomerUnitList(apiFilters.BelongingBusinessIdArray, apiFilters.SearchValue, apiFilters.IsIntentionStr, apiFilters.page, apiFilters.rows);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取客户名下职称列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetProFessionalTitlesList([FromBody] ApiFilters apiFilters)
        {
            var proFessionalTitlesList = await _followUpService.GetProFessionalTitlesList(apiFilters.CustomerArchivesId);

            return Json(proFessionalTitlesList);
        }

        /// <summary>
        /// 获取客户联系信息列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerContactList([FromBody] ApiFilters apiFilters)
        {
            var customerDataList = await _followUpService.GetCustomerContactList(apiFilters.CustomerArchivesId,apiFilters.ProFessionalTitles);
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
        /// 获取用户列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> GetUsersList()
        {
            var result = await _followUpService.GetUsersListAsync();

            return Json(result);
        }

        /// <summary>
        /// 获取自动生成id
        /// </summary>
        /// <returns></returns>
        public ActionResult GetGuid()
        {
            return Json(Guid.NewGuid().ToString("N"));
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


        /// <summary>
        /// 添加个人车辆跟进记录
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddPrivateFollowUpRecord([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.AddPrivateFollowUpRecord(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 根据客户档案id获取跟进记录列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFollowupList([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.GetFollowupList(apiFilters.CustomerArchivesId, apiFilters.BelongingBusinessId, apiFilters.FollowUpMode, apiFilters.page, apiFilters.rows);

            return Json(result);
        }

        /// <summary>
        /// 根据客户档案id获取客户档案数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchives([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.GetCustomerArchives(apiFilters.CustomerArchivesId);

            return Json(result);
        }

        /// <summary>
        /// 根据客户名称获取车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarMessage([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.GetCarMessage(apiFilters.CustomerUnit, apiFilters.page, apiFilters.rows);

            return Json(result);
        }

        /// <summary>
        /// 获取回款记录列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCollectMoneyRecordingList([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.GetCollectMoneyRecordingList(apiFilters.CustomerUnit, apiFilters.page, apiFilters.rows);

            return Json(result);
        }

        /// <summary>
        /// 添加客户
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddCustomerArchives([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.AddCustomerArchives(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 查询该客户名称是否已经存在客户档案里面
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIsAlreadyAlreadyCustomerUnit([FromBody] ApiFilters apiFilters)
        {

            var result = await _followUpService.GetIsAlreadyAlreadyCustomerUnit(apiFilters.CustomerUnit);

            return Json(result);
        }

        /// <summary>
        /// 根据id返回基础资料数据
        /// </summary>
        /// <param name="idsArrayStr">id数组字符串</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBasicInformationDataById([FromBody] ApiFilters apiFilters)
        {
            var result = await _followUpService.GetBasicInformationDataByIdAsync(apiFilters.Id).ConfigureAwait(false);
            return Json(result);
        }

    }
}
