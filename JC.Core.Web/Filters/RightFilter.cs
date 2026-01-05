using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authorization;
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
            "/approval/workflow/renewalProveUpdateMoney"
        };

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var http = filterContext.HttpContext;
            var req = http.Request;
            var path = (req.Path.Value ?? string.Empty).ToLowerInvariant();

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
                else
                {
                    filterContext.Result = new RedirectResult("/Home/Login?ReturnUrl=" + Uri.EscapeDataString(returnUrl));
                }
                return;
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
