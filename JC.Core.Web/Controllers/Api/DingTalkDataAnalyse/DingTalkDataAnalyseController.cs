using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Interfaces.Api.DingTalkDataAnalyse;
using JC.Core.Models.Filters.Api;

namespace JC.Core.Web.Controllers.Api.DingTalkDataAnalyse
{
    [IgnoreRightFilter]
    public class DingTalkDataAnalyseController : Controller
    {
        private readonly IDingTalkDataAnalyseService _dingTalkDataAnalyseService;

        public DingTalkDataAnalyseController(IDingTalkDataAnalyseService dingTalkDataAnalyseService)
        {
            _dingTalkDataAnalyseService = dingTalkDataAnalyseService;
        }

        /// <summary>
        /// 获取指定年份每个月回款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearPaymentAmountArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearPaymentAmountArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月服务费欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearServiceDefaultersAmountArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearServiceDefaultersAmountArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月安装费欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearInstallDefaultersAmountArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearInstallDefaultersAmountArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取历史服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyHistoryServiceFeeDefaulters([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyHistoryServiceFeeDefaultersAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取历史安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyHistoryInstallFeeDefaulters([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyHistoryInstallFeeDefaultersAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份历史服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearServiceFeeDefaulters([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearServiceFeeDefaultersAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份历史安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearInstallFeeDefaulters([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearInstallFeeDefaultersAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份回款金额
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearPaymentAmount([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearPaymentAmountAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月新增已合作客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearIndustryCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearIndustryCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月新增意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearIntentionCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearIntentionCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月新增渠道客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearChannelCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearChannelCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月新增代办客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearAgentCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearAgentCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月行业转意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearShiftIntentionCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearShiftIntentionCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月意向转行业客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearShiftIndustryCustomerArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearShiftIndustryCustomerArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月新装车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearInstallCarSumArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearInstallCarSumArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月退网车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearExitWebCarSumArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearExitWebCarSumArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月回款同比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearPaymentSameRatioArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearPaymentSameRatioArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定年份每个月回款环比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyDateYearPaymentAnnulusArray([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyDateYearPaymentAnnulusArrayAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间新装车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeInstallCarSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeInstallCarSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间退网车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeExitWebCarSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeExitWebCarSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIndustryCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetIndustryCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetIntentionCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetIntentionCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetChannelCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetChannelCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetAgentCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetAgentCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间新增已合作客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeAddIndustryCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeAddIndustryCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间新增意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeAddIntentionCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeAddIntentionCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间新增渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeAddChannelCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeAddChannelCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间新增代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeAddAgentCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeAddAgentCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间行业转意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeShiftIndustryCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeShiftIndustryCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间意向转行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeShiftIntentionCustomerSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeShiftIntentionCustomerSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间已合作客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeIndustryCustomerFollowUpSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeIndustryCustomerFollowUpSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间意向客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeIntentionCustomerFollowUpSum([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeIntentionCustomerFollowUpSumAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户费用欠款集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessFeeDefaultersList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessFeeDefaultersListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户入账费用集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessPaymentAmountList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessPaymentAmountListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户车辆统计集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessCarSumStatsList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessCarSumStatsListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取用户客户总量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessCustomerSumList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessCustomerSumListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户客户增量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessCustomerIncrementList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessCustomerIncrementListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户客户转移集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessCustomerShiftList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessCustomerShiftListAsync(apiFilters);

            return Json(result);
        }

        /// <summary>
        /// 获取指定时间用户客户跟进集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetDateTimeBussinessCustomerFollowUpList([FromBody] ApiFilters apiFilters)
        {
            var result = await _dingTalkDataAnalyseService.GetDateTimeBussinessCustomerFollowUpListAsync(apiFilters);

            return Json(result);
        }
    }
}
