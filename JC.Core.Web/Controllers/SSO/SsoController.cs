using JC.Core.Interfaces.Sys;
using JC.Core.Models.Sso;
using JC.CoreInterfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.SSO
{
    public class SsoController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly SsoOptions _opt;

        public SsoController(IHttpClientFactory httpFactory, IOptions<SsoOptions> opt)
        {
            _httpFactory = httpFactory;
            _opt = opt.Value;
        }

        // 1) 扫码展示页（兼容手机/PC）
        [HttpGet("/sso/qr")]
        public IActionResult Qr([FromQuery] string? returnUrl)
        {
            // 只允许站内回跳，避免开放重定向
            var safeReturn = NormalizeLocalReturnUrl(returnUrl) ?? "/";
            ViewData["ReturnUrl"] = safeReturn;
            return View("Qr"); // Views/Sso/Qr.cshtml
        }

        // 2) init：OA 代理网关 /auth/wechat/qr/init
        [HttpGet("/sso/qr/init")]
        public async Task<IActionResult> QrInit([FromQuery] string? returnUrl, CancellationToken ct)
        {
            var safeReturn = NormalizeLocalReturnUrl(returnUrl) ?? "/";

            // 这里把 returnUrl 转成“OA 的 origin”，让网关 state 里回跳使用（你网关 NormalizeReturnUrl 只收 origin）
            var oaOrigin = $"{Request.Scheme}://{Request.Host}";

            
            var http = _httpFactory.CreateClient("SsoGateway");
            var url = $"auth/wechat/qr/init?returnUrl={Uri.EscapeDataString(oaOrigin)}";

            var wrap = await http.GetFromJsonAsync<ApiResp<QrInitResponse>>(url, ct);
            var resp = wrap?.Result;

            if (wrap == null)
                return StatusCode(502, "初始化二维码失败：网关无响应");

            if (!wrap.Success || resp == null)
                return StatusCode(502, $"初始化二维码失败：{wrap.Message ?? "unknown"}");

            if (string.IsNullOrWhiteSpace(resp.QrId) || string.IsNullOrWhiteSpace(resp.Text))
                return StatusCode(502, "初始化二维码失败：网关返回数据无效");

            return Json(new
            {
                qrId = resp.QrId,
                text = resp.Text,
                expiresIn = resp.ExpiresIn,
                returnUrl = safeReturn
            });
        }

        // 3) poll：OA 代理网关 /auth/wechat/qr/poll
        [HttpGet("/sso/qr/poll")]
        public async Task<IActionResult> QrPoll([FromQuery] string qrId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(qrId))
                return BadRequest(new { status = "invalid" });

            var http = _httpFactory.CreateClient("SsoGateway");
            var url = $"auth/wechat/qr/poll?qrId={Uri.EscapeDataString(qrId)}";

            // 网关返回是 ApiResponse<QrPollResponse>
            var wrap = await http.GetFromJsonAsync<ApiResp<QrPollResponse>>(url, ct);
            if (wrap == null)
                return StatusCode(502, "轮询失败（网关无响应）");

            if (!wrap.Success || wrap.Code < 200 || wrap.Code >= 300)
            {
                // 网关层面失败，尽量把 message 带回
                return StatusCode(502, new
                {
                    status = "error",
                    message = wrap.Message ?? "轮询失败"
                });
            }

            // 注意：wrap.Success=true 但 Result 也可能为 null（你贴过这种情况）
            if (wrap.Result == null)
                return StatusCode(502, new { status = "error", message = "轮询失败（result=null）" });

            // OA 自己对外仍然返回原始结构（status/otc），避免前端改动
            return Json(new
            {
                status = wrap.Result.Status,
                otc = wrap.Result.Otc
            });
        }

        // 4) exchange：OA 后端用 otc 换 token，然后写 OA Cookie 登录态
        [HttpGet("/sso/exchange")]
        public async Task<IActionResult> Exchange(
            [FromQuery] string otc,
            [FromQuery] string? returnUrl,
            CancellationToken ct)
        {
            var safeReturn = NormalizeLocalReturnUrl(returnUrl) ?? "/";

            if (string.IsNullOrWhiteSpace(otc))
                return BadRequest("缺少 otc");

            var http = _httpFactory.CreateClient("SsoGateway");
            var url = $"auth/exchange?otc={Uri.EscapeDataString(otc)}";

            using var resp = await http.PostAsync(url, content: null, ct);

            // 这里不要只看 IsSuccessStatusCode，因为网关会把错误也包装成 200/4xx（看你 filter 的策略）
            // 最稳：统一按 ApiResponse<LoginResponse> 读
            ApiResp<LoginResponse>? wrap = null;

            try
            {
                wrap = await resp.Content.ReadFromJsonAsync<ApiResp<LoginResponse>>(cancellationToken: ct);
            }
            catch
            {
                // 兜底：如果网关返回不是 JSON，读文本便于排障
                var raw = await resp.Content.ReadAsStringAsync(ct);
                return StatusCode(502, $"网关响应无法解析：{raw}");
            }

            if (wrap == null)
                return StatusCode(502, "网关响应为空");

            // 网关层失败（包括 otc 失效）
            if (!resp.IsSuccessStatusCode || !wrap.Success || wrap.Code < 200 || wrap.Code >= 300)
            {
                // 你也可以把 wrap.Code 映射一下
                var msg = wrap.Message ?? "登录已过期，请刷新二维码重试";
                return Unauthorized(msg);
            }

            // 注意：你贴过 success=true 但 result=null 的情况，这里要显式防御
            var login = wrap.Result;
            if (login == null || string.IsNullOrWhiteSpace(login.AccessToken))
                return StatusCode(502, "token 解析失败（result 为空或缺少 access_token）");

            // A) 用 access_token 解析出 sub/name/roles → 写 OA Cookie（你原方案）
            ClaimsPrincipal principal;
            try
            {
                principal = await BuildOaPrincipalFromGatewayTokenAsync(login.AccessToken, ct);
            }
            catch (UnauthorizedAccessException)
            {
                // 未绑定：跳绑定页（沿用你现有 Account/Bind）
                // 绑定成功后回到 safeReturn
                var bindUrl = $"/Account/Bind?returnUrl={Uri.EscapeDataString(safeReturn)}";
                return Redirect(bindUrl);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            return Redirect(safeReturn);
        }

        [HttpPost("/sso/logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }

        private async Task<ClaimsPrincipal> BuildOaPrincipalFromGatewayTokenAsync(string accessToken, CancellationToken ct)
        {
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(accessToken);

            // Keycloak 用户唯一ID（你在 OA 的绑定表里就是用它）
            var sub =
                jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value
                ?? jwt.Subject;

            if (string.IsNullOrWhiteSpace(sub))
                throw new InvalidOperationException("access_token missing sub.");

            // 通过 DI 拿 OA 自己的绑定/用户服务
            var bindingService = HttpContext.RequestServices.GetRequiredService<IExternalBindingService>();
            var userService = HttpContext.RequestServices.GetRequiredService<IUserService>();

            var binding = await bindingService.FindByProviderSubjectAsync("keycloak", sub);
            if (binding == null)
            {
                // 没绑定：跳到绑定页（和你 OIDC OnTokenValidated 一致）
                // 你可以把 sub/username/email 放 Session 里复用现有绑定页
                HttpContext.Session.SetString("ext.provider", "keycloak");
                HttpContext.Session.SetString("ext.sub", sub);

                var username =
                    jwt.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value
                    ?? jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value;

                var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

                if (!string.IsNullOrWhiteSpace(username))
                    HttpContext.Session.SetString("ext.username", username);
                if (!string.IsNullOrWhiteSpace(email))
                    HttpContext.Session.SetString("ext.email", email);

                // 这里抛出让上层决定 redirect（也可返回一个标记对象）
                throw new UnauthorizedAccessException("Not bound");
            }

            var localUser = await userService.FindAsync(binding.LocalUserId);
            if (localUser == null)
                throw new InvalidOperationException($"Local user not found: {binding.LocalUserId}");

            // 关键：按你 OA 现有协议构造 claims（RightFilter 依赖 LoginUserId）
            var identity = new ClaimsIdentity(
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            identity.AddClaim(new Claim(ClaimTypes.Name, localUser.LoginName));
            identity.AddClaim(new Claim("sub", sub)); // 保留 keycloak_user_id

            identity.AddClaim(new Claim("LoginUserId", localUser.Id));               // ★ RightFilter 必需
            identity.AddClaim(new Claim("UserName", localUser.RealName ?? ""));      // ★ OA 常用
            identity.AddClaim(new Claim("OrgId", localUser.DepartmentId ?? ""));     // 视你系统字段而定
            identity.AddClaim(new Claim("OrgName", localUser.DepartmentName ?? "")); // 视你系统字段而定

            // 如果你 OA 内部也会用 username/email（可选）
            if (!string.IsNullOrWhiteSpace(localUser.LoginName))
                identity.AddClaim(new Claim("preferred_username", localUser.LoginName));
            if (!string.IsNullOrWhiteSpace(localUser.Email))
                identity.AddClaim(new Claim("email", localUser.Email));

            // 角色：如果 OA 有自己的角色体系，建议以本地为准；
            // 若仅临时用 Keycloak 角色，可从 JWT 里读取 roles
            foreach (var r in jwt.Claims.Where(c => c.Type == "role" || c.Type == "roles"))
                identity.AddClaim(new Claim(ClaimTypes.Role, r.Value));

            // 记录最后登录等（可选，和 OIDC 一致）
            await bindingService.TouchLoginAsync(binding.Id);

            return new ClaimsPrincipal(identity);
        }

        private static string? NormalizeLocalReturnUrl(string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl)) return null;
            // 只允许站内相对路径，禁止 http(s) 外跳
            if (returnUrl.StartsWith("/", StringComparison.Ordinal) && !returnUrl.StartsWith("//", StringComparison.Ordinal))
                return returnUrl;
            return null;
        }

        private sealed class QrInitResponse
        {
            public string QrId { get; set; } = "";
            public string Text { get; set; } = "";
            public int ExpiresIn { get; set; }
        }

        private sealed class QrPollResponse
        {
            public string Status { get; set; } = "pending";
            public string? Otc { get; set; }
        }

        private sealed class LoginResponse
        {
            public string AccessToken { get; set; } = "";
            public int ExpiresIn { get; set; }
        }

        private sealed class ApiResp<T>
        {
            public bool Success { get; set; }
            public string? Message { get; set; }
            public int Code { get; set; }
            public T? Result { get; set; }
            public long Timestamp { get; set; }
        }

    }
}
