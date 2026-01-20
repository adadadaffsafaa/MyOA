using AutoMapper;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Web.Filters;
using JC.Core.Web.Models;
using JC.CoreInterfaces;
using log4net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
//using Senparc.Weixin.MP.AdvancedAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Api
{
    [IgnoreRightFilter]
    public class AppUserController : Controller
    {
        public readonly string appId = "wxa333747ec171c487";//与微信公众账号后台的AppId设置保持一致，区分大小写。
        private readonly string appSecret = "dc53457bae55b0f211af7be0840db91a";//与微信公众账号后台的AppId设置保持一致，区分大小写。
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, typeof(AppUserController).Name);

        public AppUserController(IUserService userSvc, IRoleService roleSvc, IMapper mapper)
        {
            _userService = userSvc;
            _roleService = roleSvc;
            _mapper = mapper;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model, [FromServices]IHostingEnvironment environment)
        {
            //通过，用code换取access_token
            //var wxresult = OAuthApi.GetAccessToken(appId, appSecret, model.Code);
            log.Info(">>>进入Login <<<");
            var result = new JsonResultModel<UserDto>();
            result.flag = false;
            if (!ModelState.IsValid)
            {
                result.msg = "用户名或密码不正确";
            }

            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();

            //var localIpAddress = connection.LocalIpAddress;    //本地IP地址
            //var localPort = connection.LocalPort;              //本地IP端口
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            //var remotePort = connection.RemotePort;            //本地IP端口

            model.LoginIP = remoteIpAddress.ToString();
            //model.OpenId = wxresult.openid;
            var loginDto = await _userService.LoginAsync(model);
            if (loginDto.LoginSuccess)
            {
                var authenType = CookieAuthenticationDefaults.AuthenticationScheme;
                var identity = new ClaimsIdentity(authenType);
                identity.AddClaim(new Claim(ClaimTypes.Name, loginDto.User.LoginName));
                identity.AddClaim(new Claim("UserName", loginDto.User.RealName));
                identity.AddClaim(new Claim("LoginUserId", loginDto.User.Id));
                if (!string.IsNullOrEmpty(loginDto.User.DepartmentId))
                {
                    identity.AddClaim(new Claim("OrgId", loginDto.User.DepartmentId));
                    identity.AddClaim(new Claim("OrgName", loginDto.User.DepartmentName));
                }

                var properties = new AuthenticationProperties() { IsPersistent = true };
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(authenType, principal, properties);
                model.ReturnUrl = model.ReturnUrl.IsNotBlank() ? model.ReturnUrl : "/";
                result.flag = true;
                result.data = loginDto.User;
            }
            else
            {
                result.msg = loginDto.Message;
            }
            ModelState.AddModelError(loginDto.Result == LoginResult.AccountNotExists ? "LoginName" : "Password",
                loginDto.Message);
            log.Info(">>>result返回 result.msg = <<<" + result.msg + "result.flag="+ result.flag);
            return Json(result);
        }


        /// <summary>
        /// 个人中心
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> PersonalCenter(string id)
        {
            var UserData = await _userService.FindAsync(id);

            return Json(UserData);
        }


    }
}
