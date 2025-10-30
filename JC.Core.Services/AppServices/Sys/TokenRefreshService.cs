using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Sys
{
    public interface ITokenRefreshService
    {
        Task<string> GetValidAccessTokenAsync(HttpContext http);
    }

    public class TokenRefreshService : ITokenRefreshService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _cfg;

        public TokenRefreshService(IHttpClientFactory httpClientFactory, IConfiguration cfg)
        {
            _httpClientFactory = httpClientFactory;
            _cfg = cfg;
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
    }
}
