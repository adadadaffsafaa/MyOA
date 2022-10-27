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
        /// DingH5-获取当前入账业务员未回的所有款
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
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
        /// DingH5-获取选定月份前三月的安装费未回款总额
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetInstallPaymentThis([FromBody] DDApiFilters ddApiFilters)
        {
            var count = await _costService.GetInstallAccountThisMonths(ddApiFilters.TimeStr, ddApiFilters.BelongingBusinessIdArray);

            return Json(count);
        }
    }
}
