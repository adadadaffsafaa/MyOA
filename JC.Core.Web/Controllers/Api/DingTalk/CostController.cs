using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Interfaces;
using JC.Core.Models.Filters.DingTalk;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    [IgnoreRightFilter]
    public class CostController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICostService _costService;


        public CostController(IUserService userSvc, ICostService costService)
        {
            _userService = userSvc;
            _costService = costService;
        }

        /// <summary>
        /// DingVue-获取当前入账业务员未回的所有款
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetEntryBusinessArrears([FromBody] DDApiFilters ddApiFilters)
        {
            //var groupEntryBusinessIdArray = await GetGroupEntryBusinessIdArray(ddApiFilters.EntryBusinessId);

            //string str = await _costService.GetEntryBusinessArrears(ddApiFilters.EntryBusinessId, groupEntryBusinessIdArray).ConfigureAwait(false);

            //return Json(str);
            return Json(ddApiFilters.BelongingBusinessIdArray);
        }

        /// <summary>
        /// DingVue-获取选定月份近三月的安装费未回款总金额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsInstallUnCollected([FromBody] DDApiFilters ddApiFilters)
        {
            var installFee = await _costService.GetLastThreeMonthsInstallUnCollectedAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(installFee);
        }

        /// <summary>
        /// DingVue-获取选定月份近三月的安装费未回款车辆数
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumberWithinThreeMonths([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetCarNumberWithinThreeMonthsAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// DingVue-获取选定月份超三月的安装费未回款总金额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsInstallUnCollected([FromBody] DDApiFilters ddApiFilters)
        {
            var installFee = await _costService.GetMoreThanThreeMonthsInstallUnCollectedAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(installFee);
        }

        /// <summary>
        /// DingVue-获取选定月份超三月的安装费未回款车辆数
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumberThreeMonthsAgo([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetCarNumberThreeMonthsAgoAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// DingVue-获取选定月份服务费到期总金额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFreeCurrentMoths([FromBody] DDApiFilters ddApiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFreeCurrentMothsAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// DingVue-获取选定月份到期服务费客户数
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerNumberThisMonth([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetCustomerNumberThisMonthAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// DingVue-获取选定月份近三月内到期服务费总额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFeeAfterThreeMonths([FromBody] DDApiFilters ddApiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFeeAfterThreeMonthsAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// DingVue-获取选定月份近三月内服务费到期客户数
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerNumberAfterThreeMonths([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetCustomerNumberAfterThreeMonthsAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// DingVue-获取选定月份服务费已到期的总金额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFeeExpire([FromBody] DDApiFilters ddApiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFeeExpireAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// DingVue-获取选定月份服务费已到期的客户数
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCustomerNumber([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetExpireCustomerNumberAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// DingVue-获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="ddApiFilters">钉钉Vue页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPaymentCollected([FromBody] DDApiFilters ddApiFilters)
        {
            var paymentCollectedThisMonths = await _costService.GetPaymentCollectedAsync(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(paymentCollectedThisMonths);
        }
    }
}
