using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Models.Filters.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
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

        public DingTalkController(IUserService userSvc, IDingTalkService dingTalkService)
        {
            _userService = userSvc;
            _dingTalkService = dingTalkService;
        }

        /// <summary>
        /// 根据免登授权码读取用户表的Id
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetUserInfo([FromBody] DDApiFilters ddApiFilters)
        {
            var userId = "";

            var accessToken = _dingTalkService.GetDingTalkAccessToken();

            var dUserId = _dingTalkService.GetDingTalkUserId(ddApiFilters.Code, accessToken);

            var user = await _userService.FindByDUserIdAsync(dUserId);
            if (null != user)
                userId = user.Id;

            return Json(userId);
        }
    }
}
