using JC.Core.Interfaces.Api.CustomerArchives;
using JC.Core.Models.Filters.Api;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.CustomerArchives
{
    /// <summary>
    /// 钉钉客户档案
    /// </summary>
    [IgnoreRightFilter]
    public class DingCustomerArchivesController : Controller
    {
        private readonly IDingCustomerArchivesService _dingCustomerArchivesService;

        public DingCustomerArchivesController(IDingCustomerArchivesService dingCustomerArchivesService)
        {
            _dingCustomerArchivesService = dingCustomerArchivesService;
        }


        /// <summary>
        /// 根据id获取行业客户档案信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesDataById([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesDataByIdAsync(apiFilters.CustomerArchivesId);

            return Json(count);
        }

        /// <summary>
        /// 获取行业客户档案信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesMessage([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesMessageAsync(apiFilters.BelongingBusinessIdArray, apiFilters.CustomerArchivesId);

            return Json(count);
        }

        /// <summary>
        /// 获取客户所有车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesAllCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesAllCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 导出客户所有车辆付款申请
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportCustomerArchivesAllCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.ExportCustomerArchivesAllCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.UserId,  apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取客户新装欠款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesInstallExpirationCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesInstallExpirationCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.CarType, apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 导出客户新装欠款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportCustomerArchivesInstallExpirationCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.ExportCustomerArchivesInstallExpirationCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.CarType, apiFilters.UserId, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }

        /// <summary>
        /// 获取客户服务欠款车辆信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesServiceExpirationCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesServiceExpirationCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.CarType, apiFilters.BelongingBusinessIdArray, apiFilters.page, apiFilters.rows);

            return Json(count);
        }

        /// <summary>
        /// 导出客户服务欠款车辆付款申请单
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ExportCustomerArchivesServiceExpirationCarMessageList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.ExportCustomerArchivesServiceExpirationCarMessageListAsync(apiFilters.CustomerUnit, apiFilters.CarType, apiFilters.UserId, apiFilters.BelongingBusinessIdArray);

            return Json(count);
        }


        /// <summary>
        /// 获取客户回款信息
        /// </summary>
        /// <param name="apiFilters">API参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetCustomerArchivesPaymentList([FromBody] ApiFilters apiFilters)
        {
            var count = await _dingCustomerArchivesService.GetCustomerArchivesPaymentListAsync(apiFilters.CustomerUnit, apiFilters.page, apiFilters.rows);

            return Json(count);
        }
    }
}
