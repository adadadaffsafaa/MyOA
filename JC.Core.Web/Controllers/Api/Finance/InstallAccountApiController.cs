using JC.Core.Interfaces.Finance;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class InstallAccountApiController : Controller
    {
        private readonly IInstallAccountApiService _installAccountApiService;
        public InstallAccountApiController(IInstallAccountApiService installAccountApiService)
        {
            _installAccountApiService = installAccountApiService;
        }

        /// <summary>
        /// 获取小组安装未回款汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-获取服务费小组次月到期和已到期汇总数据")]
        public async Task<IActionResult> GetGroupInstallAccountSummaryDate(string groupMembers)
        {
            string str = await _installAccountApiService.GetGroupInstallAccountSummaryDate(groupMembers).ConfigureAwait(false);
            return Json(str);
        }

        /// <summary>
        /// 获取当前小组安装未回款行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前小组安装未回款行业客户列表")]
        public async Task<IActionResult> PostGroupNoCollectionIndustryCustomersList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _installAccountApiService.PostGroupNoCollectionIndustryCustomersListAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组安装未回款行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取当前小组安装未回款行业客户列表")]
        public async Task<IActionResult> PostGroupNoCollectionIndustryCostList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _installAccountApiService.PostGroupNoCollectionIndustryCostListAsync(groupMembers, "行业车", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组安装未回款货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组安装未回款货车列表")]
        public async Task<IActionResult> PostGroupNoCollectionTrucksCountList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _installAccountApiService.PostGroupNoCollectionTrucksCountListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 获取小组安装未回款货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-获取小组安装未回款货车费用列表")]
        public async Task<IActionResult> PostGroupNoCollectionTrucksCostList(string groupMembers, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            var result = await _installAccountApiService.PostGroupNoCollectionTrucksCostListAsync(groupMembers, "个人车辆", pageIndex, pageSize, key).ConfigureAwait(false);
            return Json(result);
        }

        /// <summary>
        /// 根据id查询判断是否存在新装入账实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Description("App-根据id查询判断是否存在新装入账实体")]
        public async Task<IActionResult> IsExistInstallAccount(string Id)
        {
            return Json(await _installAccountApiService.IsExistInstallAccountAsync(Id).ConfigureAwait(false));
        }

        /// <summary>
        /// 根据id获取新装入账实体数据
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Description("App-根据id获取新装入账实体数据")]
        public async Task<IActionResult> GetInstallAccountEntity(string Id)
        {
            var result = await _installAccountApiService.GetInstallAccountEntityAsync(Id).ConfigureAwait(false);
            return Json(result);
        }
    }
}
