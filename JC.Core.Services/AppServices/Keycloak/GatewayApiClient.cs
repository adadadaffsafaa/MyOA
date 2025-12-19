using JC.Core.Services.AppServices.Sys;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    /// <summary>
    /// 网关 API 客户端（OA -> 网关）
    /// 
    /// 设计目标：
    /// 1. 统一封装 Bearer Token 的获取与刷新（Keycloak）
    /// 2. OA 后端以“当前登录用户身份”调用网关 API
    /// 3. 支持 GET / POST / JSON / Query 参数
    /// 4. 线程安全（不污染 HttpClient.DefaultRequestHeaders）
    /// </summary>
    public class GatewayApiClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _hca;
        private readonly ITokenRefreshService _refresh;

        public GatewayApiClient(
            HttpClient http,
            IHttpContextAccessor hca,
            ITokenRefreshService refresh)
        {
            _http = http;
            _hca = hca;
            _refresh = refresh;
        }

        /// <summary>
        /// 获取当前请求上下文中的 access_token
        /// 
        /// 调用顺序：
        /// 1. 如果 token 即将过期，通过 refresh_token 刷新并写回 Cookie
        /// 2. 从认证票据中取 access_token
        /// 
        /// ⚠️ 只用于 OA 后端 → 网关 API
        /// </summary>
        private async Task<string?> GetAccessTokenAsync(CancellationToken ct)
        {
            var ctx = _hca.HttpContext;
            if (ctx == null)
                return null;

            // 确保 token 有效（过期会自动刷新并 SignIn 回写 Cookie）
            await _refresh.EnsureValidTokenAsync(ctx, ct);

            // 从 OIDC 中间件保存的 token 中取 access_token
            return await ctx.GetTokenAsync("access_token");
        }

        #region ===== GET =====

        /// <summary>
        /// GET 请求（无 Query）
        /// </summary>
        public async Task<HttpResponseMessage> GetAsync(string path, CancellationToken ct)
        {
            var token = await GetAccessTokenAsync(ct);

            var req = new HttpRequestMessage(HttpMethod.Get, path);

            // ⚠️ 每个请求单独设置 Authorization，避免并发污染
            if (!string.IsNullOrEmpty(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(req, ct);
        }

        /// <summary>
        /// GET 请求并反序列化 JSON
        /// </summary>
        public async Task<T?> GetFromJsonAsync<T>(string path, CancellationToken ct)
        {
            using var resp = await GetAsync(path, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);

            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException($"Gateway call failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");

            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<T>(body, JsonOpt);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"JSON deserialize failed for type {typeof(T).FullName}. Raw body:\n{body}", ex);
            }
        }
        private static readonly System.Text.Json.JsonSerializerOptions JsonOpt =new() { PropertyNameCaseInsensitive = true };
        /// <summary>
        /// GET 请求（Dictionary Query 参数）
        /// </summary>
        public async Task<HttpResponseMessage> GetAsync(
            string path,
            IDictionary<string, string?> query,
            CancellationToken ct)
        {
            var url = BuildQueryString(path, query);
            return await GetAsync(url, ct);
        }

        /// <summary>
        /// GET 请求 + Query 参数 + JSON 反序列化
        /// </summary>
        public async Task<T?> GetFromJsonAsync<T>(
            string path,
            IDictionary<string, string?> query,
            CancellationToken ct)
        {
            var url = BuildQueryString(path, query);
            return await GetFromJsonAsync<T>(url, ct);
        }

        /// <summary>
        /// GET 请求（匿名对象形式的 Query）
        /// 
        /// 用法示例：
        /// await GetFromJsonAsync&lt;Resp&gt;(
        ///     "api/workflow/tasks/started",
        ///     new { appCode = "jcoa", page = 1, pageSize = 20 },
        ///     ct);
        /// </summary>
        public async Task<T?> GetFromJsonAsync<T>(
            string path,
            object queryObject,
            CancellationToken ct)
        {
            var dict = queryObject
                .GetType()
                .GetProperties()
                .Where(p => p.CanRead)
                .ToDictionary(
                    p => p.Name,
                    p => p.GetValue(queryObject)?.ToString());

            return await GetFromJsonAsync<T>(path, dict, ct);
        }

        #endregion

        #region ===== POST =====

        /// <summary>
        /// POST 请求（自定义 HttpContent）
        /// </summary>
        public async Task<HttpResponseMessage> PostAsync(
            string path,
            HttpContent content,
            CancellationToken ct)
        {
            var token = await GetAccessTokenAsync(ct);

            var req = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = content
            };

            if (!string.IsNullOrEmpty(token))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await _http.SendAsync(req, ct);
        }

        /// <summary>
        /// POST JSON 请求
        /// </summary>
        public async Task<HttpResponseMessage> PostAsJsonAsync(
            string path,
            object body,
            CancellationToken ct)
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

        /// <summary>
        /// POST JSON 请求并反序列化返回值
        /// </summary>
        public async Task<T?> PostAsJsonAsync<T>(
            string path,
            object body,
            CancellationToken ct)
        {
            using var resp = await PostAsJsonAsync(path, body, ct);
            resp.EnsureSuccessStatusCode();

            return await resp.Content.ReadFromJsonAsync<T>(cancellationToken: ct);
        }

        public async Task<string> GetDebugBodyAsync(string path, CancellationToken ct)
        {
            using var resp = await GetAsync(path, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);

            // 这里再确保成功（不成功会抛异常并带 body）
            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException($"Gateway call failed: {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}");

            return body;
        }

        #endregion

        #region ===== QueryString Builder =====

        /// <summary>
        /// 构造 QueryString（自动 URL Encode）
        /// 
        /// 规则：
        /// - 忽略 key 为空或 value 为 null 的项
        /// - 自动判断 ? / &
        /// </summary>
        private static string BuildQueryString(
            string path,
            IEnumerable<KeyValuePair<string, string?>> query)
        {
            if (query == null)
                return path;

            var list = query
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Key) && kv.Value != null)
                .Select(kv =>
                    $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}")
                .ToList();

            if (list.Count == 0)
                return path;

            var separator = path.Contains('?') ? "&" : "?";
            return path + separator + string.Join("&", list);
        }

        #endregion
    }
}
