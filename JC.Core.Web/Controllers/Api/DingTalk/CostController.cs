using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.DingTalk;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    [IgnoreRightFilter]
    public class CostController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICostService _costService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;


        public CostController(IUserService userSvc, ICostService costService, IUsersGroupRelationService usersGroupRelationService)
        {
            _userService = userSvc;
            _costService = costService;
            _usersGroupRelationService = usersGroupRelationService;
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
            return Json(ddApiFilters.EntryBusinessId);
        }

        /// <summary>
        /// 获取小组业务员Id集
        /// </summary>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <returns></returns>
        private async Task<string[]> GetGroupEntryBusinessIdArray(string entryBusinessId)
        {
            string[] entryBusinessIdArray = null;

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(entryBusinessId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, entryBusinessId, false, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters)
                entryBusinessIdArray = belongingbusinessIdArrayFilters.BelongingBusinessIdArray;

            return entryBusinessIdArray;
        }
    }
}
