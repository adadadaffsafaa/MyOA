using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Sys
{
    public interface ITokenRefreshService
    {
        Task<string> GetValidAccessTokenAsync(HttpContext http);

        Task EnsureValidTokenAsync(HttpContext httpContext, CancellationToken ct);
    }

    public class TokenRefreshService : ITokenRefreshService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _cfg;
        private readonly IWebHostEnvironment _env;

        public TokenRefreshService(IHttpClientFactory httpClientFactory, 
            IConfiguration cfg,
            IWebHostEnvironment env)
        {
            _httpClientFactory = httpClientFactory;
            _cfg = cfg;
            _env = env;
        }

        public async Task<string> GetValidAccessTokenAsync(HttpContext http)
        {
            var accessToken = await http.GetTokenAsync("access_token");
            var refreshToken = await http.GetTokenAsync("refresh_token");
            var expiresAtStr = await http.GetTokenAsync("expires_at");

            if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(expiresAtStr))
                return null;

            var expiresAt = DateTime.Parse(expiresAtStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
            // 提前 60 秒刷新
            if (expiresAt > DateTime.UtcNow.AddSeconds(60))
                return accessToken;

            if (string.IsNullOrEmpty(refreshToken))
                return accessToken; // 没有 refresh_token 就只能继续用，直到 401 再走登录

            // 调 Keycloak 刷新
            var tokenEndpoint = (_cfg.GetValue<bool>("IsDev") ?
                "http://localhost:8080" : "https://sso.jcts.xyz")
                + "/realms/traffic/protocol/openid-connect/token";

            var form = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "oa-web",
                ["client_secret"] = _cfg["Keycloak:ClientSecret"], // 与上面一致
                ["refresh_token"] = refreshToken
            };

            var httpClient = _httpClientFactory.CreateClient();
            var resp = await httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(form));
            if (!resp.IsSuccessStatusCode) return accessToken;

            using var s = await resp.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(s);
            var newAt = doc.RootElement.GetProperty("access_token").GetString();
            var newRt = doc.RootElement.TryGetProperty("refresh_token", out var rtEl) ? rtEl.GetString() : refreshToken;
            var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();

            // 更新认证属性里的 tokens
            var authResult = await http.AuthenticateAsync();
            var props = authResult.Properties;
            props.UpdateTokenValue("access_token", newAt);
            props.UpdateTokenValue("refresh_token", newRt);
            props.UpdateTokenValue("expires_at", DateTime.UtcNow.AddSeconds(expiresIn).ToString("o"));

            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, authResult.Principal, props);

            return newAt;
        }

        public async Task EnsureValidTokenAsync(HttpContext httpContext, CancellationToken ct)
        {
            var expiresAtStr = await httpContext.GetTokenAsync("expires_at");
            if (string.IsNullOrEmpty(expiresAtStr)) return;

            if (!DateTimeOffset.TryParse(expiresAtStr, out var expiresAt)) return;

            // 提前 60 秒刷新
            if (expiresAt > DateTimeOffset.UtcNow.AddSeconds(60))
                return;

            var refreshToken = await httpContext.GetTokenAsync("refresh_token");
            if (string.IsNullOrEmpty(refreshToken)) return;

            // token endpoint（按你的 realm）
            var authority = _env.IsDevelopment()
                ? "http://localhost:8080/realms/traffic"
                : "https://sso.jcts.xyz/realms/traffic";
            var tokenEndpoint = $"{authority}/protocol/openid-connect/token";

            // client 配置（oa-web）
            var clientId = "oa-web";
            var clientSecret = _env.IsDevelopment()
                ? "VC02TJ1rqjn7xRI9d2u1nCkCEzWohVox"
                : "66b8ow04dabGpDI86cLIvTFE32xeigGe";

            var http = _httpClientFactory.CreateClient();
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["refresh_token"] = refreshToken
            });

            var resp = await http.PostAsync(tokenEndpoint, form, ct);
            if (!resp.IsSuccessStatusCode) return;

            var payload = await resp.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: ct);
            if (payload?.access_token == null) return;

            var newExpiresAt = DateTimeOffset.UtcNow.AddSeconds(payload.expires_in);

            // 取当前 cookie 的 auth ticket，回写 tokens
            var auth = await httpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!auth.Succeeded) return;

            auth.Properties.UpdateTokenValue("access_token", payload.access_token);
            if (!string.IsNullOrEmpty(payload.refresh_token))
                auth.Properties.UpdateTokenValue("refresh_token", payload.refresh_token);

            auth.Properties.UpdateTokenValue("expires_at", newExpiresAt.ToString("o"));

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                auth.Principal!,
                auth.Properties);
        }

        private sealed class TokenResponse
        {
            public string? access_token { get; set; }
            public string? refresh_token { get; set; }
            public int expires_in { get; set; }
            public string? token_type { get; set; }
        }
    }
}
