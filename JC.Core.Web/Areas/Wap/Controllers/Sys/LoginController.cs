using JC.CoreInterfaces;
using JC.Core.Web.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using log4net;
using JC.Core.Infrastructure.Utilities;
using Microsoft.AspNetCore.Hosting;
using System.Threading.Tasks;
using JC.Core.Models;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Enum;

namespace JC.Core.Web.Areas.Wap.Controllers.Sys
{
    [Area("Wap")]
    [IgnoreRightFilter]
    public class LoginController : Controller
    {
        private readonly IUserService _userService;
        private readonly IHostingEnvironment _hostEnvironment;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public LoginController(IUserService userSvr, IHostingEnvironment hostEnvironment)
        {
            _userService = userSvr;
            _hostEnvironment = hostEnvironment;
        }

        public  IActionResult Login()
        {
            log.Info("进入登陆界面");
            var model = new LoginDto
            {
                ReturnUrl = Request.Query["ReturnUrl"],
                LoginName = "admin",
                Password = "qwaszx"
            };
            if (model.ReturnUrl.IsBlank())
            {
                model.ReturnUrl = "/Wap/Main/Main";
            }
            return View(model);
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto model)
        {

            if (!ModelState.IsValid) return View(model);

            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();

            //var localIpAddress = connection.LocalIpAddress;    //本地IP地址
            //var localPort = connection.LocalPort;              //本地IP端口
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            //var remotePort = connection.RemotePort;            //本地IP端口

            model.LoginIP = remoteIpAddress.ToString();
            var loginDto = await _userService.LoginAsync(model);
            if (loginDto.LoginSuccess)
            {
                var authenType = CookieAuthenticationDefaults.AuthenticationScheme;
                var identity = new ClaimsIdentity(authenType);
                identity.AddClaim(new Claim(ClaimTypes.Name, loginDto.User.LoginName));
                identity.AddClaim(new Claim("LoginUserId", loginDto.User.Id.ToString()));
                var properties = new AuthenticationProperties() { IsPersistent = true };
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(authenType, principal, properties);
                model.ReturnUrl = model.ReturnUrl.IsNotBlank() ? model.ReturnUrl : "/";
                return Redirect(model.ReturnUrl);
            }
            ModelState.AddModelError(loginDto.Result == LoginResult.AccountNotExists ? "LoginName" : "Password",
                loginDto.Message);
            return View(model);
        }

        /// <summary>
        /// 错误页面
        /// </summary>
        /// <returns></returns>
        [IgnoreRightFilter]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }
    }
}
