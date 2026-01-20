using HanSa.Core.Infrastructure.Utilities;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Models.AppDto;
using JC.Core.Models.BasicData;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.DingTalk;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using log4net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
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
        private readonly DingTalkSetting _cfg;
        private readonly IUserService _userService;
        private readonly IDingTalkService _dingTalkService;
        private readonly IUsersGroupRelationService _usersGroupRelationService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(DingTalkController).Name);

        public DingTalkController(IUserService userSvc, IDingTalkService dingTalkService, IUsersGroupRelationService usersGroupRelationService, IOptionsSnapshot<DingTalkSetting> dingTalkOpt)
        {
            _userService = userSvc;
            _dingTalkService = dingTalkService;
            _usersGroupRelationService = usersGroupRelationService;
            _cfg = dingTalkOpt.Value;
        }

        /// <summary>
        /// 获取给UI使用的JSSDK信息包
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public string GetJSSDKConfig([FromBody] DDApiFilters ddApiFilters)
        {
            log.Info(">>> Enter GetBelongingBusinessIds controller <<<");
            var agentId = _cfg.AgentId;
            var corpId = _cfg.CorpId;
            //string agentId = Appsettings.app(new string[] { "DingTalkSetting", "AgentId" }).ObjToString();
            //string corpId = Appsettings.app(new string[] { "DingTalkSetting", "CorpId" }).ObjToString();
            log.InfoFormat("agentId====================" + agentId);
            log.InfoFormat("CorpId====================" + corpId);
            var ticket = _dingTalkService.GetDingTalkTicket();
            log.InfoFormat("ticket====================" + ticket);
            var jssdkUiPackage = _dingTalkService.GetDingTalkUiPackage(agentId, corpId, ticket, ddApiFilters.Url);
            var rsObj = new { success = true, data = jssdkUiPackage };
            var configData = JsonHelper.ObjToJson(rsObj);
            log.InfoFormat("configData===================={0}", configData);
            return configData;
        }

        /// <summary>
        /// 根据免登授权码读取当前用户Id以及小组业务员Id集
        /// </summary>
        /// <param name="ddApiFilters">钉钉H5页面的参数集</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> GetBelongingBusinessIds([FromBody] DDApiFilters ddApiFilters)
        {
            AppUserDto appUserDto = new AppUserDto();
            var accessToken = _dingTalkService.GetDingTalkAccessToken();
            var dUserId = _dingTalkService.GetDingTalkUserId(ddApiFilters.Code, accessToken);
            var user = await _userService.FindByDUserIdAsync(dUserId);
            if (null != user) {
                appUserDto.UserId = user.Id;
                appUserDto.BelongingBusinessIdList = await GetBelongingBusinessIdList(user.Id);
                appUserDto.DingTalkMenusUrlArray = await GetAuthorityData(user.Id);
            }
            return Json(appUserDto);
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

        /// <summary>
        /// 根据id获取用户的权限
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        public async Task<string[]> GetAuthorityData(string userId)
        {
            var result = await _userService.GetDingTalkAuthorityDataAsync(userId).ConfigureAwait(false);

            return result;
        }
    }
}
