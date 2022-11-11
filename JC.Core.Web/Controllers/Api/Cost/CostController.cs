using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Models.Filters.Api;
using JC.Core.Interfaces.Api.Cost;

namespace JC.Core.Web.Controllers.Api.Cost
{
    [IgnoreRightFilter]
    public class CostController : Controller
    {
        private readonly ICostService _costService;


        public CostController(ICostService costService)
        {
            _costService = costService;
        }

        /// <summary>
        /// 获取选定月份近三月的安装费未回款总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsInstallUnCollected([FromBody] ApiFilters apiFilters)
        {
            var installFee = await _costService.GetLastThreeMonthsInstallUnCollectedAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(installFee);
        }

        /// <summary>
        /// 获取选定月份近三月的安装费未回款车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumberWithinThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetCarNumberWithinThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份超三月的安装费未回款总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsInstallUnCollected([FromBody] ApiFilters apiFilters)
        {
            var installFee = await _costService.GetMoreThanThreeMonthsInstallUnCollectedAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(installFee);
        }

        /// <summary>
        /// 获取选定月份超三月的安装费未回款车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarNumberThreeMonthsAgo([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetCarNumberThreeMonthsAgoAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份服务费到期总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFreeCurrentMoths([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFreeCurrentMothsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取选定月份到期服务费客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerNumberThisMonth([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetCustomerNumberThisMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份近三月内到期服务费总额
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFeeAfterThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFeeAfterThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取选定月份近三月内服务费到期客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerNumberAfterThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetCustomerNumberAfterThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份服务费已到期的总金额
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalServiceFeeExpire([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetTotalServiceFeeExpireAsync(apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取选定月份服务费已到期的客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCustomerNumber([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetExpireCustomerNumberAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPaymentCollected([FromBody] ApiFilters apiFilters)
        {
            var paymentCollectedThisMonths = await _costService.GetPaymentCollectedAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(paymentCollectedThisMonths);
        }

        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期与安装费未回款数量
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalExpireCurrentMonth([FromBody] ApiFilters apiFilters)
        {
            var totalExpireCurrentMonth = await _costService.GetTotalExpireQuantityCurrentMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(totalExpireCurrentMonth);
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetCarInformationWithinThisMonth([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = _costService.GetCarInformationInThisMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostType, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 根据传入ID和费用类型获取车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformation([FromBody] ApiFilters apiFilters)
        {
            var carInformation = await _costService.GetCarInformationAsync(apiFilters.CostType, apiFilters.Id);

            return Json(carInformation);
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationWithinThisMonthByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonthByCustomerUnit = await _costService.GetCarInformationWithinThisMonthByCustomerUnitAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostType, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonthByCustomerUnit);
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationWithinThisCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisCustomerUnit = await _costService.GetCarInformationWithinThisCustomerUnitAsync(apiFilters.CostType, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisCustomerUnit);
        }

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarInformationWithinThisCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var expireCarInformationWithinThisCustomer = await _costService.GetExpireCarInformationWithinThisCustomerAsync(apiFilters.DateStr, apiFilters.CostType, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireCarInformationWithinThisCustomer);
        }

        /// <summary>
        /// 获取近三月安装未回款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationWithinThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThreeMonths = await _costService.GetCarInformationWithinThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThreeMonths);
        }

        /// <summary>
        /// 获取超三月安装未回款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationMoreThanThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var carInformationMoreThanThreeMonths = await _costService.GetCarInformationMoreThanThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(carInformationMoreThanThreeMonths);
        }

        /// <summary>
        /// 获取本月服务费超期的车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarInformationThisMonth([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarInformationThisMonth = await _costService.GetExpireServiceFeeCarInformationThisMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarInformationThisMonth);
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarInformationThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarInformationThreeMonths = await _costService.GetExpireServiceFeeCarInformationThreeMonthsAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarInformationThreeMonths);
        }

        /// <summary>
        /// 获取服务费已超期的车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarInformation([FromBody] ApiFilters apiFilters)
        {
            var expireCarInformation = await _costService.GetExpireCarInformationAsync(apiFilters.BelongingBusinessIdArray, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(expireCarInformation);
        }

        /// <summary>
        /// 获取选定日期安装未回款近三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationWithinThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThreeMonthsByCustomer = await _costService.GetCarInformationWithinThreeMonthsByCustomerAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThreeMonthsByCustomer);
        }

        /// <summary>
        /// 获取选定日期安装未回款超三个月的车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationMoreThanThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var carInformationMoreThanThreeMonthsByCustomer = await _costService.GetCarInformationMoreThanThreeMonthsByCustomerAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(carInformationMoreThanThreeMonthsByCustomer);
        }

        /// <summary>
        /// 获取选定日期该月服务费到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarInformationThisMonthByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarInformationThisMonthByCustomer = await _costService.GetExpireServiceFeeCarInformationThisMonthByCustomerAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarInformationThisMonthByCustomer);
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarInformationThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarInformationThreeMonthsByCustomer = await _costService.GetExpireServiceFeeCarInformationThreeMonthsByCustomerAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarInformationThreeMonthsByCustomer);
        }

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarInformationByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireCarInformationByCustomer = await _costService.GetExpireCarInformationByCustomerAsync(apiFilters.BelongingBusinessIdArray, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireCarInformationByCustomer);
        }

        /// <summary>
        /// 根据传入ID获取该安装未回款的车辆明细--近三月安装未回款车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDetailWithinThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var expireInstallFeeCarDetail = await _costService.GetExpireInstallFeeCarDetailAsync(apiFilters.Id);

            return Json(expireInstallFeeCarDetail);
        }

        /// <summary>
        /// 根据传入ID获取该安装未回款的车辆明细--超三月安装未回款车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDetailThreeMonthsAgo([FromBody] ApiFilters apiFilters)
        {
            var expireInstallFeeCarDetail = await _costService.GetExpireInstallFeeCarDetailAsync(apiFilters.Id);

            return Json(expireInstallFeeCarDetail);
        }

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细--选定日期该月服务费超期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarDetailThisMonth([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetail = await _costService.GetExpireServiceFeeCarDetailAsync(apiFilters.Id);

            return Json(expireServiceFeeCarDetail);
        }

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细--选定日期近三月服务费超期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarDetailThreeMonths([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetail = await _costService.GetExpireServiceFeeCarDetailAsync(apiFilters.Id);

            return Json(expireServiceFeeCarDetail);
        }

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细--当前时间服务费超期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarDetail([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetail = await _costService.GetExpireServiceFeeCarDetailAsync(apiFilters.Id);

            return Json(expireServiceFeeCarDetail);
        }

        /// <summary>
        /// 获取该客户名下新装入账所有车辆明细--近三月安装未回款车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDetailWithinThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireInstallFeeCarDetailWithinThisCustomer = await _costService.GetExpireInstallFeeCarDetailWithinThisCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireInstallFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取该客户名下新装入账所有车辆明细--超三月安装未回款车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarDetailThreeMonthsAgoByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireInstallFeeCarDetailWithinThisCustomer = await _costService.GetExpireInstallFeeCarDetailWithinThisCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireInstallFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细--选定日期该月服务费到期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarDetailThisMonthByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireServiceFeeCarDetailWithinThisCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细--选定日期近三月服务费超期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeCarDetailThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireServiceFeeCarDetailWithinThisCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细--当前日期服务费超期车辆
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarDetailByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireServiceFeeCarDetailWithinThisCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取客户名下近三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarNumberWithinThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireCarNumberWithinThreeMonthsByCustomerAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取客户名下超三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarNumberThreeMonthsAgoByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireCarNumberThreeMonthsAgoByCustomerAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取客户名下该月服务费到期的车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireTotalServiceFreeCurrentMothsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireTotalServiceFreeCurrentMothsByCustomerAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取客户名下近三月服务费到期的车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCustomerNumberAfterThreeMonthsByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireCustomerNumberAfterThreeMonthsByCustomerAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }

        /// <summary>
        /// 获取客户名下截止当前时间，服务费到期的车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCustomerNumberByCustomer([FromBody] ApiFilters apiFilters)
        {
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireCustomerNumberByCustomerAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }
    }
}
