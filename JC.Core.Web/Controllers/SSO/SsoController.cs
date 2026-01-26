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
using System.Text.Json;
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
            var safeReturn = NormalizeLocalReturnUrl(returnUrl) ?? "/";
            ViewData["ReturnUrl"] = safeReturn;
            return View("Qr");
        }

        // 2) init：OA 代理网关 /auth/wechat/qr/init
        [HttpGet("/sso/qr/init")]
        public async Task<IActionResult> QrInit([FromQuery] string? returnUrl, CancellationToken ct)
        {
            var safeReturn = NormalizeLocalReturnUrl(returnUrl) ?? "/";

            var clientKey = RequireClientKey(_opt.ClientKey);

            // 对网关传 origin（你网关 NormalizeReturnUrl 只接受 origin）
            var oaOrigin = $"{Request.Scheme}://{Request.Host}";

            var http = _httpFactory.CreateClient("SsoGateway");

            // 网关：GET /auth/wechat/qr/init?clientKey=oa&returnUrl={origin}
            var url = $"auth/wechat/qr/init?clientKey={Uri.EscapeDataString(clientKey)}&returnUrl={Uri.EscapeDataString(oaOrigin)}";

            var wrap = await GetWrapAsync<QrInitResponse>(http, url, ct);

            if (!wrap.Success)
                return StatusCode(502, $"初始化二维码失败：{wrap.Message}");

            if (wrap.Result == null || string.IsNullOrWhiteSpace(wrap.Result.QrId) || string.IsNullOrWhiteSpace(wrap.Result.Text))
                return StatusCode(502, "初始化二维码失败：网关返回数据无效");

            return Json(new
            {
                qrId = wrap.Result.QrId,
                text = wrap.Result.Text,
                expiresIn = wrap.Result.ExpiresIn,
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

            var wrap = await GetWrapAsync<QrPollResponse>(http, url, ct);

            if (!wrap.Success)
            {
                // 保持前端结构不变
                return StatusCode(502, new { status = "error", message = wrap.Message });
            }

            if (wrap.Result == null)
                return StatusCode(502, new { status = "error", message = "轮询失败（result=null）" });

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

            ApiWrap<LoginResponse> wrap;
            try
            {
                // 网关是 POST /auth/exchange
                using var resp = await http.PostAsync(url, content: null, ct);

                // 网关可能返回 200 但 Success=false，所以一定要读 body
                wrap = await ReadWrapAsync<LoginResponse>(resp, ct);
            }
            catch (Exception ex)
            {
                return StatusCode(502, $"网关请求失败：{ex.Message}");
            }

            if (!wrap.Success)
                return Unauthorized(wrap.Message ?? "登录已过期，请刷新二维码重试");

            var login = wrap.Result;
            if (login == null || string.IsNullOrWhiteSpace(login.AccessToken))
                return StatusCode(502, "token 解析失败（result 为空或缺少 access_token）");

            ClaimsPrincipal principal;
            try
            {
                principal = await BuildOaPrincipalFromGatewayTokenAsync(login.AccessToken, ct);
            }
            catch (UnauthorizedAccessException)
            {
                // 未绑定：跳绑定页
                var bindUrl = $"{_opt.BindPath}?returnUrl={Uri.EscapeDataString(safeReturn)}";
                return Redirect(bindUrl);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(Math.Max(1, _opt.CookieExpireHours))
                });

            return Redirect(safeReturn);
        }

        [HttpPost("/sso/logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }

        /// <summary>
        /// 用网关发回的 Keycloak access_token 构建 OA 本地 Cookie ClaimsPrincipal
        /// - 未绑定：抛 UnauthorizedAccessException，让上层跳绑定页
        /// </summary>
        private async Task<ClaimsPrincipal> BuildOaPrincipalFromGatewayTokenAsync(string accessToken, CancellationToken ct)
        {
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(accessToken);

            // Keycloak 用户唯一ID
            var sub =
                jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value
                ?? jwt.Subject;

            if (string.IsNullOrWhiteSpace(sub))
                throw new InvalidOperationException("access_token missing sub.");

            var bindingService = HttpContext.RequestServices.GetRequiredService<IExternalBindingService>();
            var userService = HttpContext.RequestServices.GetRequiredService<IUserService>();

            var binding = await bindingService.FindByProviderSubjectAsync("keycloak", sub);
            if (binding == null)
            {
                // 写入 Session，供绑定页复用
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

                throw new UnauthorizedAccessException("Not bound");
            }

            var localUser = await userService.FindAsync(binding.LocalUserId);
            if (localUser == null)
                throw new InvalidOperationException($"Local user not found: {binding.LocalUserId}");

            var identity = new ClaimsIdentity(
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            // OA 基础 claims（按你 RightFilter 依赖）
            identity.AddClaim(new Claim(ClaimTypes.Name, localUser.LoginName ?? localUser.Id));
            identity.AddClaim(new Claim("sub", sub)); // 保留 keycloak_user_id

            identity.AddClaim(new Claim("LoginUserId", localUser.Id));               // ★ RightFilter 必需
            identity.AddClaim(new Claim("UserName", localUser.RealName ?? ""));      // ★ OA 常用

            if (!string.IsNullOrWhiteSpace(localUser.DepartmentId))
                identity.AddClaim(new Claim("OrgId", localUser.DepartmentId));
            if (!string.IsNullOrWhiteSpace(localUser.DepartmentName))
                identity.AddClaim(new Claim("OrgName", localUser.DepartmentName));

            if (!string.IsNullOrWhiteSpace(localUser.LoginName))
                identity.AddClaim(new Claim("preferred_username", localUser.LoginName));
            if (!string.IsNullOrWhiteSpace(localUser.Email))
                identity.AddClaim(new Claim("email", localUser.Email));

            // 角色读取（更完整：兼容 Keycloak realm_access/resource_access）
            foreach (var r in ExtractKeycloakRoles(jwt, _opt.ClientKey))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, r));
            }

            await bindingService.TouchLoginAsync(binding.Id);

            return new ClaimsPrincipal(identity);
        }

        /// <summary>
        /// Keycloak 常见角色来源：
        /// - realm_access.roles
        /// - resource_access.{clientId}.roles
        /// 这里从 JWT payload JSON 中取，避免依赖 claim 平铺形式
        /// </summary>
        private static IEnumerable<string> ExtractKeycloakRoles(System.IdentityModel.Tokens.Jwt.JwtSecurityToken jwt, string? clientKeyForResourceAccess)
        {
            var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                // JwtSecurityToken.Payload 会把对象展开成 Dictionary
                var payloadJson = JsonSerializer.Serialize(jwt.Payload);
                using var doc = JsonDocument.Parse(payloadJson);
                var root = doc.RootElement;

                // realm_access.roles
                if (root.TryGetProperty("realm_access", out var realmAccess) &&
                    realmAccess.ValueKind == JsonValueKind.Object &&
                    realmAccess.TryGetProperty("roles", out var realmRoles) &&
                    realmRoles.ValueKind == JsonValueKind.Array)
                {
                    foreach (var rr in realmRoles.EnumerateArray())
                    {
                        if (rr.ValueKind == JsonValueKind.String)
                            roles.Add(rr.GetString()!);
                    }
                }

                // resource_access.{clientId}.roles
                if (!string.IsNullOrWhiteSpace(clientKeyForResourceAccess) &&
                    root.TryGetProperty("resource_access", out var resAccess) &&
                    resAccess.ValueKind == JsonValueKind.Object)
                {
                    // 注意：这里的 key 是 Keycloak “clientId”，不是 clientKey。
                    // 你如果想取 oa-web 的资源角色，应把 oa-web 传进来。
                    // 当前先尝试用 clientKey（若你把它设置成 clientId 也可以），否则你也可在 SsoOptions 增加 OaClientId 字段。
                    if (resAccess.TryGetProperty(clientKeyForResourceAccess, out var clientNode) &&
                        clientNode.ValueKind == JsonValueKind.Object &&
                        clientNode.TryGetProperty("roles", out var clientRoles) &&
                        clientRoles.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var cr in clientRoles.EnumerateArray())
                        {
                            if (cr.ValueKind == JsonValueKind.String)
                                roles.Add(cr.GetString()!);
                        }
                    }
                }
            }
            catch
            {
                // 解析失败不影响登录
            }

            return roles;
        }

        private string RequireClientKey(string clientKey)
        {
            clientKey = (clientKey ?? "").Trim();
            if (string.IsNullOrWhiteSpace(clientKey))
                throw new InvalidOperationException("SsoOptions.ClientKey 未配置");

            var allowed = _opt.AllowedClientKeys ?? Array.Empty<string>();
            if (allowed.Length > 0 && !allowed.Contains(clientKey, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException($"非法 clientKey: {clientKey}");

            return clientKey;
        }

        private static string? NormalizeLocalReturnUrl(string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(returnUrl)) return null;

            // 只允许站内相对路径，禁止 http(s) 外跳
            if (returnUrl.StartsWith("/", StringComparison.Ordinal) && !returnUrl.StartsWith("//", StringComparison.Ordinal))
                return returnUrl;

            return null;
        }

        // -------------------------
        // 网关 ApiResp 处理（稳健）
        // -------------------------

        private sealed class ApiWrap<T>
        {
            public bool Success { get; set; }
            public string Message { get; set; } = "unknown";
            public int Code { get; set; }
            public T? Result { get; set; }
            public long Timestamp { get; set; }
        }

        private async Task<ApiWrap<T>> GetWrapAsync<T>(HttpClient http, string relativeUrl, CancellationToken ct)
        {
            try
            {
                var wrap = await http.GetFromJsonAsync<ApiWrap<T>>(relativeUrl, ct);
                if (wrap == null)
                    return new ApiWrap<T> { Success = false, Message = "网关无响应（body=null）", Code = 502 };

                if (!wrap.Success || wrap.Code < 200 || wrap.Code >= 300)
                    return new ApiWrap<T> { Success = false, Message = wrap.Message ?? "网关返回失败", Code = wrap.Code };

                // 防御：success=true 但 result=null
                if (wrap.Result == null)
                    return new ApiWrap<T> { Success = false, Message = "网关返回 result=null", Code = 502 };

                return wrap;
            }
            catch (Exception ex)
            {
                return new ApiWrap<T> { Success = false, Message = $"网关请求异常：{ex.Message}", Code = 502 };
            }
        }

        private static async Task<ApiWrap<T>> ReadWrapAsync<T>(HttpResponseMessage resp, CancellationToken ct)
        {
            ApiWrap<T>? wrap = null;

            try
            {
                wrap = await resp.Content.ReadFromJsonAsync<ApiWrap<T>>(cancellationToken: ct);
            }
            catch
            {
                var raw = await resp.Content.ReadAsStringAsync(ct);
                return new ApiWrap<T>
                {
                    Success = false,
                    Code = (int)resp.StatusCode,
                    Message = $"网关响应无法解析：{raw}"
                };
            }

            if (wrap == null)
                return new ApiWrap<T> { Success = false, Code = 502, Message = "网关响应为空" };

            if (!resp.IsSuccessStatusCode || !wrap.Success || wrap.Code < 200 || wrap.Code >= 300)
            {
                return new ApiWrap<T>
                {
                    Success = false,
                    Code = wrap.Code != 0 ? wrap.Code : (int)resp.StatusCode,
                    Message = wrap.Message ?? "网关返回失败"
                };
            }

            if (wrap.Result == null)
                return new ApiWrap<T> { Success = false, Code = 502, Message = "网关返回 result=null" };

            return wrap;
        }

        // -------------------------
        // DTO（对齐网关）
        // -------------------------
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
    }
}
