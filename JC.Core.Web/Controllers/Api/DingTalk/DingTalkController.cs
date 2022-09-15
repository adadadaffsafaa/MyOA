using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Utilities;
using log4net;

namespace JC.Core.Web.Controllers.Api.DingTalk
{
    [IgnoreRightFilter]
    public class DingTalkController : Controller
    {
        private readonly IUserService _userService;
        private readonly IDingTalkService _dingTalkService;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);


        public DingTalkController(IUserService userSvc, IDingTalkService dingTalkService)
        {
            _userService = userSvc;
            _dingTalkService = dingTalkService;
        }

        /// <summary>
        /// 根据免登授权码读取用户表的Id
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetUserInfo(string code)
        {
            var userId = "";

            var accessToken = _dingTalkService.GetDingTalkAccessToken();

            var dUserId = _dingTalkService.GetDingTalkUserId(code, accessToken);

            var user = await _userService.FindByDUserIdAsync(dUserId);
            if (null != user)
                userId = user.Id;

            log.Info("userId:" + userId);

            return Json(userId);
        }
    }
}
