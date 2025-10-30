using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;

namespace JC.Core.Web.Filters
{
    /// <summary>权限验证</summary>
    public class RightFilter : ActionFilterAttribute
    {
        // 放行前缀（小写）
        private static readonly string[] _whitelistPrefixes = new[]
        {
            "/signin-oidc",
            "/home/signoutcallbackoidc",
            "/account/bind",
            "/account/bindpost",
            "/home/login",
            "/home/Logout",
            "/home/error",
            "/css", "/js", "/images", "/lib", "/fonts", "/favicon.ico",
            "/jobs"
        };

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var http = filterContext.HttpContext;
            var req = http.Request;
            var path = (req.Path.Value ?? string.Empty).ToLowerInvariant();

            // 0) 白名单直通
            if (_whitelistPrefixes.Any(p => path.StartsWith(p)))
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // 1) 显式忽略
            var isIgnored = filterContext.ActionDescriptor.FilterDescriptors.Any(f => f.Filter is IgnoreRightFilter);
            if (isIgnored)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // 2) AllowAnonymous 放行
            if (filterContext.ActionDescriptor is ControllerActionDescriptor cad)
            {
                bool allowAnon =
                    cad.MethodInfo.IsDefined(typeof(AllowAnonymousAttribute), true) ||
                    cad.ControllerTypeInfo.IsDefined(typeof(AllowAnonymousAttribute), true);

                if (allowAnon)
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }

            // 3) 登录态判定：不仅要 IsAuthenticated，还要有 LoginUserId
            var user = http.User;
            var authed = user?.Identity?.IsAuthenticated == true;
            var hasLoginUserId = (user?.Identity as ClaimsIdentity)?.FindFirst("LoginUserId") != null;

            if (!(authed && hasLoginUserId))
            {
                // 统一当作未登录：触发到 OIDC 的 Challenge
                var returnUrl = req.Path + req.QueryString;

                filterContext.Result = new ChallengeResult(
                    OpenIdConnectDefaults.AuthenticationScheme,
                    new AuthenticationProperties
                    {
                        // 回跳回当前地址
                        RedirectUri = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl
                    }
                );
                return;
            }

            // 4) 已登录：做 URL 权限
            var userService = http.RequestServices.GetService<IUserService>();
            if (userService == null)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            var route = filterContext.RouteData.Values;
            var controller = route["controller"];
            var action = route["action"];
            var url = $"/{controller}/{action}";

            var userId = (user.Identity as ClaimsIdentity)?.FindFirst("LoginUserId")?.Value ?? string.Empty;

            bool hasRight;
            try
            {
                hasRight = userService.HasRightAsync(userId, url).GetAwaiter().GetResult();
            }
            catch
            {
                hasRight = false;
            }

            if (hasRight)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // 5) 无权限
            var isAjax = string.Equals(
                req.Headers["X-Requested-With"].ToString(),
                "XMLHttpRequest",
                StringComparison.CurrentCultureIgnoreCase);

            if (isAjax)
            {
                filterContext.Result = new JsonResult(new
                {
                    flag = false,
                    code = (int)HttpStatusCode.Unauthorized,
                    msg = "您没有权限！"
                });
            }
            else
            {
                filterContext.Result = new ViewResult
                {
                    ViewName = "~/Views/Shared/NoRight.cshtml"
                };
            }
        }
    }
}
