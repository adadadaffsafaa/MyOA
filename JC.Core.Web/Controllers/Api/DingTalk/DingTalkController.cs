using JC.Core.Interfaces;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    /// <summary>
    /// 钉钉接口管理
    /// </summary>
    [IgnoreRightFilter]
    public class DingTalkController : Controller
    {
        private readonly IUserService _userService;
        private readonly IDingTalkService _dingTalkService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;

        public DingTalkController(IUserService userSvc, IDingTalkService dingTalkService, IUsersGroupRelationService usersGroupRelationService)
        {
            _userService = userSvc;
            _dingTalkService = dingTalkService;
            _usersGroupRelationService = usersGroupRelationService;
        }

        /// <summary>
        /// 根据免登授权码读取当前用户小组业务员Id集
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessIds([FromBody] DDApiFilters ddApiFilters)
        {
            List<string> belongingBusinessIdList = new();
            var accessToken = _dingTalkService.GetDingTalkAccessToken();
            var dUserId = _dingTalkService.GetDingTalkUserId(ddApiFilters.Code, accessToken);
            var user = await _userService.FindByDUserIdAsync(dUserId);
            if (null != user)
                belongingBusinessIdList = await GetBelongingBusinessIdList(user.Id);
            return Json(belongingBusinessIdList);
        }

        /// <summary>
        /// 获取小组所属业务员Id集
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <returns></returns>
        private async Task<List<string>> GetBelongingBusinessIdList(string belongingBusinessId)
        {
            List<string> belongingBusinessIdList = null;

            string[] groupId = await _usersGroupRelationService.FindGroupIdByUserId(belongingBusinessId).ConfigureAwait(false);

            BelongingBusinessIdArrayFilters belongingbusinessIdArrayFilters = await FiltersClassAssignment.SetBelongingBusinessIdArray(_userService, belongingBusinessId, false, groupId).ConfigureAwait(false);

            if (null != belongingbusinessIdArrayFilters.BelongingBusinessIdArray)
                belongingBusinessIdList = belongingbusinessIdArrayFilters.BelongingBusinessIdArray.ToList();

            return belongingBusinessIdList;
        }
    }
}
