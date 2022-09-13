using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace JC.Core.Web.Controllers.Api
{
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
        /// 个人中心
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetUserInfo(string code)
        {
            var accessToken = _dingTalkService.GetDingTalkAccessToken();

            var userId = _dingTalkService.GetDingTalkUserId(code, accessToken);

            return Json(userId + "|" + code);
        }
    }
}
