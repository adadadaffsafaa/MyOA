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
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyHistoryServiceFeeDefaulters()
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyHistoryServiceFeeDefaultersAsync();

            return Json(result);
        }

        /// <summary>
        /// 获取历史安装费总欠款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCompanyHistoryInstallFeeDefaulters()
        {
            var result = await _dingTalkDataAnalyseService.GetCompanyHistoryInstallFeeDefaultersAsync();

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
    }
}
