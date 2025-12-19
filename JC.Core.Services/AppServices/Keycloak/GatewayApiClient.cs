using JC.Core.Services.AppServices.Sys;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    public class GatewayApiClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _hca;
        private readonly ITokenRefreshService _refresh;

        public GatewayApiClient(HttpClient http, IHttpContextAccessor hca, ITokenRefreshService refresh)
        {
            _http = http;
            _hca = hca;
            _refresh = refresh;
        }

        private async Task<string?> GetAccessTokenAsync(CancellationToken ct)
        {
            var ctx = _hca.HttpContext;
            if (ctx == null) return null;

            // 1) 先确保 token 可用（过期则刷新并回写 cookie）
            await _refresh.EnsureValidTokenAsync(ctx, ct);

            // 2) 取 OIDC 保存的 access_token
            return await ctx.GetTokenAsync("access_token");
        }

        public async Task<HttpResponseMessage> GetAsync(string path, CancellationToken ct)
        {
            var token = await GetAccessTokenAsync(ct);

            var req = new HttpRequestMessage(HttpMethod.Get, path);
            if (!string.IsNullOrEmpty(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(req, ct);
        }

        public async Task<T?> GetFromJsonAsync<T>(string path, CancellationToken ct)
        {
            using var resp = await GetAsync(path, ct);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
        }

        public async Task<HttpResponseMessage> PostAsync(string path, HttpContent content, CancellationToken ct)
        {
            var token = await GetAccessTokenAsync(ct);
            var req = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };

            if (!string.IsNullOrEmpty(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(req, ct);
        }

        public async Task<HttpResponseMessage> PostAsJsonAsync(string path, object body, CancellationToken ct)
        {
            var token = await GetAccessTokenAsync(ct);

            var req = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = JsonContent.Create(body)
            };

            if (!string.IsNullOrEmpty(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(req, ct);
        }

        public async Task<T?> PostAsJsonAsync<T>(string path, object body, CancellationToken ct)
        {
            using var resp = await PostAsJsonAsync(path, body, ct);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
        }
    }
}
