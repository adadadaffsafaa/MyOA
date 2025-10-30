using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Sys
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IExternalBindingService _bindingService;

        public AccountController(IUserService userService, IExternalBindingService bindingService)
        {
            _userService = userService;
            _bindingService = bindingService;
        }

        [AllowAnonymous]
        public IActionResult Bind(string returnUrl = "/")
        {
            var provider = HttpContext.Session.GetString("ext.provider");
            var sub = HttpContext.Session.GetString("ext.sub");
            if (string.IsNullOrEmpty(provider) || string.IsNullOrEmpty(sub))
            {
                return Redirect("~/");
            }
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.ExtUsername = HttpContext.Session.GetString("ext.username");
            ViewBag.ExtEmail = HttpContext.Session.GetString("ext.email");
            return View();
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Bind(string loginName, string password, string returnUrl = "/")
        {
            LoginDto model = new LoginDto();
            model.LoginName = loginName;
            model.Password= password;
            if (!ModelState.IsValid) return View(model);
            var provider = HttpContext.Session.GetString("ext.provider");
            var sub = HttpContext.Session.GetString("ext.sub");
            var extUsername = HttpContext.Session.GetString("ext.username");
            var extEmail = HttpContext.Session.GetString("ext.email");

            if (string.IsNullOrEmpty(provider) || string.IsNullOrEmpty(sub))
                return Redirect("~/");
            var connection = Request.HttpContext.Features.Get<IHttpConnectionFeature>();
            var remoteIpAddress = connection.RemoteIpAddress;  //远程IP地址
            LoginDto logins = new LoginDto { LoginName = loginName, Password = password };
            logins.LoginIP = remoteIpAddress.ToString();

            // 使用你现有的老登录校验（保持原样）
            var loginDto = await _userService.LoginAsync(logins);
            if (!loginDto.LoginSuccess)
            {
                ModelState.AddModelError("", "账号或密码不正确");
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.ExtUsername = extUsername;
                ViewBag.ExtEmail = extEmail;
                ModelState.AddModelError(loginDto.Result == LoginResult.AccountNotExists ? "LoginName" : "Password",
                loginDto.Message);
                return View(model);
            }
            else { 
                // 建立绑定（若并发重复提交，可加唯一索引冲突判断）
                await _bindingService.CreateAsync(provider, sub, loginDto.User.Id, extUsername, extEmail);

                // 用你 OA 期望的Claims 签入本地 Cookie（与你的 IdentityExtention / RightFilter 对齐）
                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, loginDto.User.LoginName));
                identity.AddClaim(new Claim("LoginUserId", loginDto.User.Id.ToString()));
                identity.AddClaim(new Claim("UserName", loginDto.User.LoginName ?? ""));
                identity.AddClaim(new Claim("OrgId", loginDto.User.DepartmentName?.ToString() ?? ""));
                identity.AddClaim(new Claim("OrgName", loginDto.User.DepartmentName ?? ""));

                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // 清理临时外部信息
                HttpContext.Session.Remove("ext.provider");
                HttpContext.Session.Remove("ext.sub");
                HttpContext.Session.Remove("ext.username");
                HttpContext.Session.Remove("ext.email");

                //登录成功后，你就可以在任意 Controller / 中间件里取到
                var at = await HttpContext.GetTokenAsync("access_token");
                var rt = await HttpContext.GetTokenAsync("refresh_token");
                var exp = await HttpContext.GetTokenAsync("expires_at"); // UTC ISO8601 字符串
            }

            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl);
        }

        // 触发 Keycloak 登录（给你的登录页按钮使用）
        [AllowAnonymous]
        public IActionResult ExternalLogin(string returnUrl = "/")
        {
            var props = new AuthenticationProperties { RedirectUri = returnUrl };
            return Challenge(props, OpenIdConnectDefaults.AuthenticationScheme);
        }

        // 统一登出：本地 Cookie + Keycloak
        public IActionResult Logout()
        {
            return SignOut(
                new AuthenticationProperties { RedirectUri = "/" },
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme);
        }
    }
}
