using Aspose.Pdf;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Net;

namespace JC.Core.Web.Filters
{
    /// <summary>
    /// 权限验证（仅走本地登录，不触发 OIDC）
    /// </summary>
    public class RightFilter : ActionFilterAttribute
    {
        // 需要无条件放行的路径前缀（小写）
        private static readonly string[] _whitelistPrefixes = new[]
        {
            "/home/login",
            "/home/logout",
            "/account/bind",
            "/account/bindpost",
            "/css", "/js", "/images", "/lib", "/fonts", "/favicon.ico",
            "/jobs",
            "/approval/workflow/installwrite",
            "/approval/workflow/renewalprovewrite",
            "/approval/workflow/renewalproveupdatemoney",
            "/signin-oidc",
            "/sso"
        };

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {

            var http = filterContext.HttpContext;
            var req = http.Request;
            var path = (req.Path.Value ?? string.Empty).ToLowerInvariant();

            // 环境判断（不用 IsDevelopment 扩展，避免你之前的编译问题）
            var env = http.RequestServices.GetService<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>();
            var envName = env?.EnvironmentName ?? "";
            var isDev = string.Equals(envName, "Development", StringComparison.OrdinalIgnoreCase);

            // 生产环境：访问 /Home/Login 直接走 SSO（不展示 OA 登录页）
            if (!isDev && path.StartsWith("/home/login"))
            {
                var returnUrl = req.QueryString.HasValue
                    ? req.QueryString.Value
                    : "";

                // 兼容 ReturnUrl 参数（/Home/Login?ReturnUrl=xxx）
                var ru = req.Query["ReturnUrl"].ToString();
                if (string.IsNullOrWhiteSpace(ru))
                    ru = "/";

                // Ajax/API 就别跳转
                // Ajax 请求返回 401 JSON，避免把登录页塞进 iframe
                var isAjax = string.Equals(
                    req.Headers["X-Requested-With"].ToString(),
                    "XMLHttpRequest",
                    StringComparison.OrdinalIgnoreCase);

                if (isAjax)
                {
                    filterContext.Result = new JsonResult(new
                    {
                        flag = false,
                        code = (int)HttpStatusCode.Unauthorized,
                        msg = "未登录或登录已失效，请重新登录。"
                    });
                }

                // 强制 OIDC Challenge
                //http.ChallengeAsync(
                //    OpenIdConnectDefaults.AuthenticationScheme,
                //    new AuthenticationProperties { RedirectUri = ru }
                //).GetAwaiter().GetResult();

                filterContext.Result = new RedirectResult("/sso/qr?returnUrl=" + Uri.EscapeDataString(ru));
                //filterContext.Result = new EmptyResult();
                return;
            }

            // 0) 放行白名单
            if (_whitelistPrefixes.Any(p => path.StartsWith(p)))
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // 1) 放行 [IgnoreRightFilter]
            var isIgnored = filterContext.ActionDescriptor.FilterDescriptors.Any(f => f.Filter is IgnoreRightFilter);
            if (isIgnored)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            // 2) 放行 [AllowAnonymous]
            if (filterContext.ActionDescriptor is ControllerActionDescriptor cad)
            {
                bool hasAllowAnonymous =
                    cad.MethodInfo.IsDefined(typeof(AllowAnonymousAttribute), true) ||
                    cad.ControllerTypeInfo.IsDefined(typeof(AllowAnonymousAttribute), true);

                if (hasAllowAnonymous)
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }
            
            // 3) 未登录：直接回到本地登录页（不触发 OIDC）
            var authed = http.User?.Identity?.IsAuthenticated == true;
            var hasLoginUserId = authed && !string.IsNullOrEmpty(http.User.Identity.GetLoginUserId());

            if (!(authed && hasLoginUserId))
            {
                var returnUrl = req.Path + req.QueryString;

                // Ajax 请求返回 401 JSON，避免把登录页塞进 iframe
                var isAjax = string.Equals(
                    req.Headers["X-Requested-With"].ToString(),
                    "XMLHttpRequest",
                    StringComparison.OrdinalIgnoreCase);

                if (isAjax)
                {
                    filterContext.Result = new JsonResult(new
                    {
                        flag = false,
                        code = (int)HttpStatusCode.Unauthorized,
                        msg = "未登录或登录已失效，请重新登录。"
                    });
                }
                if (isDev)
                {
                    // Development：沿用 OA 本地登录页（便于你本地调试）
                    //filterContext.Result = new RedirectResult("/Home/Login?ReturnUrl=" + Uri.EscapeDataString(returnUrl));
                    //return;
                }

                filterContext.Result = new RedirectResult("/sso/qr?returnUrl=" + Uri.EscapeDataString(returnUrl));
                return;

                // 非 Development：统一走 Keycloak（OIDC Challenge）
                //filterContext.Result = new ChallengeResult(
                //    OpenIdConnectDefaults.AuthenticationScheme,
                //    new AuthenticationProperties { RedirectUri = returnUrl }
                //);
                //return;
            }

            // 4) 已登录：做权限校验
            var services = http.RequestServices;
            var userService = services.GetService<IUserService>();
            if (userService == null)
            {
                base.OnActionExecuting(filterContext);
                return;
            }

            var routeData = filterContext.RouteData.Values;
            var controller = routeData["controller"];
            var action = routeData["action"];
            var url = string.Format("/{0}/{1}", controller, action);

            var userId = http.User.Identity.GetLoginUserId();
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

            // 5) 无权限处理
            {
                var isAjax = string.Equals(
                    req.Headers["X-Requested-With"].ToString(),
                    "XMLHttpRequest",
                    StringComparison.OrdinalIgnoreCase);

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
                    filterContext.Result = new ViewResult { ViewName = "~/Views/Shared/NoRight.cshtml" };
                }
            }
        }
    }
}
