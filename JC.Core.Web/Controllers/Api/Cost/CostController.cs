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
        /// 获取选定月份近三月的安装未回款车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsInstallUnCollectedCarCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetLastThreeMonthsInstallUnCollectedCarCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsInstallUnCollectedAmount([FromBody] ApiFilters apiFilters)
        {
            var amount = await _costService.GetLastThreeMonthsInstallUnCollectedAmountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(amount);
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsInstallUnCollectedCarCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetMoreThanThreeMonthsInstallUnCollectedCarCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsInstallUnCollectedAmount([FromBody] ApiFilters apiFilters)
        {
            var amount = await _costService.GetMoreThanThreeMonthsInstallUnCollectedAmountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(amount);
        }

        /// <summary>
        /// 获取安装未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsNoFollowInstallUnCollectedCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetMoreThanThreeMonthsNoFollowInstallUnCollectedCountAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取安装未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsNoFollowInstallUnPrivateCarCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetMoreThanThreeMonthsNoFollowInstallUnPrivateCarCountAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取服务未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsNoFollowServiceUnCollectedCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetMoreThanThreeMonthsNoFollowServiceUnCollectedCountAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取服务未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetMoreThanThreeMonthsNoFollowServiceUnPrivateCarCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetMoreThanThreeMonthsNoFollowServiceUnPrivateCarCountAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份服务费到期客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetThisMonthCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetThisMonthCustomerCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份服务费到期车辆数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetThisMonthCaNumCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetThisMonthCaNumCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份服务费到期总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetThisMonthServiceFee([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetThisMonthServiceFeeAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取选定月份近三月内服务费到期客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetLastThreeMonthsCustomerCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份近三月内服务费到期车辆数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsCarNumCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetLastThreeMonthsCarNumCountAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取选定月份近三月内到期服务费总额
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetLastThreeMonthsServiceFee([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetLastThreeMonthsServiceFeeAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取当前服务费已到期的客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCustomerCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetExpireCustomerCountAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取当前服务费已到期的客户数
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarNumCount([FromBody] ApiFilters apiFilters)
        {
            var count = await _costService.GetExpireCarNumCountssAsync(apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取当前服务费已到期的总金额
        /// </summary>
        /// <param name="ddApiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFee([FromBody] ApiFilters apiFilters)
        {
            var serviceFee = await _costService.GetExpireServiceFeeAsync(apiFilters.BelongingBusinessIdArray);

            return Json(serviceFee);
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的入账总金额
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRecordedAmount([FromBody] ApiFilters apiFilters)
        {
            var amount = await _costService.GetRecordedAmountAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessIdArray);

            return Json(amount);
        }

        /// <summary>
        /// 获取登录用户所属小组名下各业务员该月的入账金额列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetbelongingBusinessIdRecordedAmountList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetbelongingBusinessIdRecordedAmountListAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessIdArray);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取业务员该月的入账客户列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetbelongingBusinessIdRecordedCustomerList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetbelongingBusinessIdRecordedCustomerListAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessId,apiFilters.SearchValue,apiFilters.page,apiFilters.rows);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取业务员该月的个人货车入账客户列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetbelongingBusinessIdPersonalRecordedCustomerList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetbelongingBusinessIdPersonalRecordedCustomerListAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessId,apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取业务员该月的一站式入账车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessIdOneStopCarList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetBelongingBusinessIdOneStopCarListAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessId, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取业务员该月的保险入账车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessIdInSuranceCarList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetBelongingBusinessIdInSuranceCarListAsync(apiFilters.StartDateStr, apiFilters.EndDateStr, apiFilters.BelongingBusinessId, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(belongingBusinessRecordEntryList);
        }

        /// <summary>
        /// 获取客户该批次的车辆明细列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetRecordedCustomerDetailedList([FromBody] ApiFilters apiFilters)
        {
            var belongingBusinessRecordEntryList = await _costService.GetRecordedCustomerDetailedListAsync(apiFilters.EntryAuditState, apiFilters.IndustryCustomerAccountId, apiFilters.CostomerUnit,apiFilters.CostType, apiFilters.page, apiFilters.rows);

            return Json(belongingBusinessRecordEntryList);
        }


        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期客户数和安装未回款车辆数
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetTotalExpireCurrentMonth([FromBody] ApiFilters apiFilters)
        {
            var totalExpireCurrentMonth = await _costService.GetTotalExpireQuantityCurrentMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray);

            return Json(totalExpireCurrentMonth);
        }

        /// <summary>
        /// 获取该业务员所有的服务费超期数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireServiceFeeDataByBelongingBusinessId([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = await _costService.GetExpireServiceFeeDataByBelongingBusinessIdAsync(apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 获取该业务员所有的安装费超期数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireInstallFeeDataByBelongingBusinessId([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = await _costService.GetExpireInstallFeeDataByBelongingBusinessIdAsync(apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 获取该业务员所属小组成员的车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationList([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = await _costService.GetCarInformationListAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostType, apiFilters.DateType, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 获取该业务员所属小组成员的个人车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPrivateCarInformationList([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = await _costService.GetPrivateCarInformationListAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.BelongingBusinessId, apiFilters.CostType, apiFilters.DateType, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// 这个方法应该用不到，如果不用则需要删掉
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationWithinThisMonth([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonth = await _costService.GetCarInformationInThisMonthAsync(apiFilters.DateStr, apiFilters.BelongingBusinessIdArray, apiFilters.CostType, apiFilters.CarNum, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonth);
        }

        /// <summary>
        /// 根据Id获取基础资料数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBasicInformationById([FromBody] ApiFilters apiFilters)
        {
            var carInformation = await _costService.GetBasicInformationByIdAsync(apiFilters.Id);

            return Json(carInformation);
        }

        /// <summary>
        /// 根据Id获取新装挂账数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallAccountById([FromBody] ApiFilters apiFilters)
        {
            var carInformation = await _costService.GetInstallAccountByIdAsync(apiFilters.Id);

            return Json(carInformation);
        }

        /// <summary>
        /// 获取该业务员小组的服务费车辆信息，按客户分类显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetServiceFeeBasicInformationByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonthByCustomerUnit = await _costService.GetServiceFeeBasicInformationByCustomerUnitAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.BelongingBusinessIdArray, apiFilters.DateType, apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonthByCustomerUnit);
        }

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarInformationByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var expireCarInformationWithinThisCustomer = await _costService.GetExpireCarInformationByCustomerUnitAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.BelongingBusinessIdArray, apiFilters.BelongingBusinessId, apiFilters.DateType, apiFilters.page, apiFilters.rows);

            return Json(expireCarInformationWithinThisCustomer);
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCarInformationByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisCustomerUnit = await _costService.GetCarInformationByCustomerUnitAsync(apiFilters.CostomerUnit, apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisCustomerUnit);
        }

        /// <summary>
        /// 获取该业务员小组的安装费车辆挂账信息，按客户分类显示
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallFeeInstallAccountByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonthByCustomerUnit = await _costService.GetInstallFeeInstallAccountByCustomerUnitAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.BelongingBusinessIdArray, apiFilters.DateType, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(carInformationWithinThisMonthByCustomerUnit);
        }

        /// <summary>
        /// 获取安装费车辆挂账信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallAccountFeeData([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonthByCustomerUnit = await _costService.GetInstallAccountFeeDataAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.BelongingBusinessIdArray, apiFilters.DateType);

            return Json(carInformationWithinThisMonthByCustomerUnit);
        }

        /// <summary>
        /// 获取服务费车辆挂账信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetServiceFeeExpirationData([FromBody] ApiFilters apiFilters)
        {
            var carInformationWithinThisMonthByCustomerUnit = await _costService.GetServiceFeeExpirationDataAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.BelongingBusinessIdArray, apiFilters.DateType);

            return Json(carInformationWithinThisMonthByCustomerUnit);
        }

        /// <summary>
        /// 获取该业务员费用已跟进的客户列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetFeeFollowListByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _costService.GetFeeFollowListByCustomerUnitAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 获取该业务员已跟进个人车辆列表
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetPrivateCarFollowList([FromBody] ApiFilters apiFilters)
        {
            var feeFollowListByCustomerUnit = await _costService.GetPrivateCarFollowListAsync(apiFilters.DateStr, apiFilters.BelongingBusinessId, apiFilters.page, apiFilters.rows);

            return Json(feeFollowListByCustomerUnit);
        }

        /// <summary>
        /// 获取该客户名下未回款挂账明细
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetExpireCarInstallAccountByCustomerUnit([FromBody] ApiFilters apiFilters)
        {
            var expireCarInformationWithinThisCustomer = await _costService.GetExpireCarInstallAccountByCustomerUnitAsync(apiFilters.DateStr, apiFilters.CostomerUnit, apiFilters.BelongingBusinessIdArray, apiFilters.BelongingBusinessId, apiFilters.DateType, apiFilters.page, apiFilters.rows);

            return Json(expireCarInformationWithinThisCustomer);
        }

        /// <summary>
        /// 获取车辆数据
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetVehicleList([FromBody] ApiFilters apiFilters)
        {
            var vehicleList = await _costService.GetVehicleListAsync(apiFilters.SearchValue, apiFilters.page, apiFilters.rows);

            return Json(vehicleList);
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
            var expireServiceFeeCarDetailWithinThisCustomer = await _costService.GetExpireCustomerNumberByCustomerAsync(apiFilters.CostomerUnit, apiFilters.page, apiFilters.rows);

            return Json(expireServiceFeeCarDetailWithinThisCustomer);
        }
    }
}
