using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Interfaces.Api.DingTalkDataAnalyse;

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
        /// 获取公司指定年份每个月回款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearPaymentAmountArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearPaymentAmountArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月服务费欠款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearServiceDefaultersAmountArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearServiceDefaultersAmountArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月安装费欠款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearInstallDefaultersAmountArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearInstallDefaultersAmountArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司历史服务费总欠款
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyHistoryServiceFeeDefaulters()
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyHistoryServiceFeeDefaultersAsync();

            return Json(result);
        }

        /// <summary>
        /// 获取公司历史安装费总欠款
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyHistoryInstallFeeDefaulters()
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyHistoryInstallFeeDefaultersAsync();

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份历史服务费总欠款
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearServiceFeeDefaulters(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearServiceFeeDefaultersAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份历史安装费总欠款
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearInstallFeeDefaulters(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearInstallFeeDefaultersAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份回款金额
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearPaymentAmount(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearPaymentAmountAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月新增已合作客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearIndustryCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearIndustryCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月新增意向客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearIntentionCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearIntentionCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月新增渠道客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearChannelCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearChannelCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月新增代办客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearAgentCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearAgentCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月行业转意向客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearShiftIntentionCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearShiftIntentionCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月意向转行业客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearShiftIndustryCustomerArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearShiftIndustryCustomerArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月新装车辆数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearInstallCarSumArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearInstallCarSumArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月退网车辆数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearExitWebCarSumArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearExitWebCarSumArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月回款同比比例数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearPaymentSameRatioArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearPaymentSameRatioArrayAsync(dateYear);

            return Json(result);
        }

        /// <summary>
        /// 获取公司指定年份每个月回款环比比例数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCompanyDateYearPaymentAnnulusArray(int dateYear)
        {
            var result = await _dingTalkDataAnalyseService.GetAllCompanyDateYearPaymentAnnulusArrayAsync(dateYear);

            return Json(result);
        }
    }
}
