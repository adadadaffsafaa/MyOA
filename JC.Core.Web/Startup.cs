using Hangfire;
using Hangfire.MySql;
using JC.Core.Code.Code;
using JC.Core.Data;
using JC.Core.Infrastructure.Reflection;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Api.ChangeTask;
using JC.Core.Interfaces.Api.Cost;
using JC.Core.Interfaces.Api.CustomerArchives;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Interfaces.Api.DingTalkDataAnalyse;
using JC.Core.Interfaces.Api.FollowUp;
using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Interfaces.Api.Harmonize;
using JC.Core.Interfaces.Api.InstallManage;
using JC.Core.Interfaces.Api.Rrcorded;
using JC.Core.Interfaces.Api.SelectCarNumMessage;
using JC.Core.Interfaces.Approval;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Interfaces.CKSIMInfo;
using JC.Core.Interfaces.Customer;
using JC.Core.Interfaces.DailySummary;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Interfaces.ExceptionHandling;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Interfaces.Finance;
using JC.Core.Interfaces.Finance.FinancialVehicleManagement;
using JC.Core.Interfaces.FinanceExportRecord;
using JC.Core.Interfaces.FinanceOtherTask;
using JC.Core.Interfaces.install;
using JC.Core.Interfaces.Install;
using JC.Core.Interfaces.InSurance;
using JC.Core.Interfaces.Logging;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.OneStop;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Interfaces.PrivateTruckDataAnalysis;
using JC.Core.Interfaces.Prove;
using JC.Core.Interfaces.RoutineTask;
using JC.Core.Interfaces.SMS;
using JC.Core.Interfaces.Sys;
using JC.Core.Interfaces.TechnicalServiceCommission;
using JC.Core.Interfaces.TimingStorageTask;
using JC.Core.Interfaces.XJData;
using JC.Core.Interfaces.YjCar;
using JC.Core.Interfaces.YJData;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.BasicData;
using JC.Core.Models.Sso;
using JC.Core.Models.Workflow;
using JC.Core.Services.AppServices;
using JC.Core.Services.AppServices.Api.ChangeTask;
using JC.Core.Services.AppServices.Api.Cost;
using JC.Core.Services.AppServices.Api.CustomerArchives;
using JC.Core.Services.AppServices.Api.DingTalk;
using JC.Core.Services.AppServices.Api.DingTalkDataAnalyse;
using JC.Core.Services.AppServices.Api.GpsRenewalProve;
using JC.Core.Services.AppServices.Api.Harmonize;
using JC.Core.Services.AppServices.Api.InstallManage;
using JC.Core.Services.AppServices.Api.Rrcorded;
using JC.Core.Services.AppServices.Api.SelectCarNumMessage;
using JC.Core.Services.AppServices.Approval;
using JC.Core.Services.AppServices.CarDataLibrary;
using JC.Core.Services.AppServices.CKSIMInfo;
using JC.Core.Services.AppServices.Customer;
using JC.Core.Services.AppServices.DailySummary;
using JC.Core.Services.AppServices.DingTalkConfiguration;
using JC.Core.Services.AppServices.ExitWebTask;
using JC.Core.Services.AppServices.Finance;
using JC.Core.Services.AppServices.Finance.FinancialVehicleManagement;
using JC.Core.Services.AppServices.FinanceExportRecord;
using JC.Core.Services.AppServices.install;
using JC.Core.Services.AppServices.Install;
using JC.Core.Services.AppServices.InSurance;
using JC.Core.Services.AppServices.Keycloak;
using JC.Core.Services.AppServices.Logging;
using JC.Core.Services.AppServices.Notifications;
using JC.Core.Services.AppServices.OneStop;
using JC.Core.Services.AppServices.OtherTasks;
using JC.Core.Services.AppServices.PrivateTruckDataAnalysis;
using JC.Core.Services.AppServices.Prove;
using JC.Core.Services.AppServices.RoutineTask;
using JC.Core.Services.AppServices.SMS;
using JC.Core.Services.AppServices.Sys;
using JC.Core.Services.AppServices.TechnicalServiceCommission;
using JC.Core.Services.AppServices.TimingStorageTask.DataAnalyse;
using JC.Core.Services.AppServices.Workflow;
using JC.Core.Services.AppServices.XJData;
using JC.Core.Services.AppServices.YjCar;
using JC.Core.Services.AppServices.YJData;
using JC.Core.Services.AppServices.AbnormalDaily;
using JC.Core.Services.ExceptionHandling;
using JC.Core.Web.Filters;
using JC.CoreInterfaces;
using JC.CoreInterfaces.Logging;
using JC.CoreServices;
using JC.CoreServices.AppServices;
using JC.CoreServices.AppServices.Logging;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading.Tasks;

namespace JC.Core.Web
{
    public class Startup
    {
        private readonly IWebHostEnvironment _env;   // ← 新增
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            _env = env;

            var repository = LogManager.CreateRepository(Constants.Log4net.RepositoryName);

            var configPath = Path.Combine(env.ContentRootPath, "log4net.config");
            XmlConfigurator.Configure(repository, new FileInfo(configPath));
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //后台任务管理 -mysql数据库
            //var mySqlStorage = new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { });
            services.AddHangfire(x => x.UseStorage(new MySqlStorage(Configuration.GetConnectionString("Connection_MySql_Hangfire"), new MySqlStorageOptions { })));
            services.AddMemoryCache();
            //services.AddDataProtection()
            //.PersistKeysToFileSystem(new System.IO.DirectoryInfo(@"./"))
            //.ProtectKeysWithCertificate(GetCertificate());
            services.AddSession();//使用Session
            services.AddSignalR();//使用 SignalR
            services.Configure<GatewayOptions>(Configuration.GetSection("Gateway"));
            services.Configure<SsoOptions>(Configuration.GetSection("Sso"));
            Console.WriteLine($"[CFG] json Sso:GatewayBaseUrl = '{Configuration["Sso:GatewayBaseUrl"] ?? "<null>"}'");
            Console.WriteLine($"[ENV] Sso__GatewayBaseUrl = '{Environment.GetEnvironmentVariable("Sso__GatewayBaseUrl") ?? "<null>"}'");

            services.AddHttpClient("SsoGateway", (sp, http) =>
            {
                var opt = sp.GetRequiredService<IOptions<SsoOptions>>().Value;

                var baseUrl = (opt.GatewayBaseUrl ?? "").Trim();
                if (string.IsNullOrWhiteSpace(baseUrl))
                    throw new InvalidOperationException("配置缺失：Sso:GatewayBaseUrl 不能为空（必须是 http(s)://...）");

                if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    throw new InvalidOperationException($"配置错误：Sso:GatewayBaseUrl='{baseUrl}' 不是合法绝对地址（必须以 http:// 或 https:// 开头）");

                http.BaseAddress = new Uri(uri.ToString().TrimEnd('/') + "/");
                http.Timeout = TimeSpan.FromSeconds(10);
            });
            services.AddAuthentication(options =>
            {
                // 本地会话仍用 Cookie
                //options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                // 需要登录时，引导到 OIDC（Keycloak）
                //options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
                options.DefaultScheme = "Smart";
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme; // 浏览器未登录时仍跳 OIDC
            })
            .AddPolicyScheme("Smart", "Cookie or Bearer", options =>
            {
                options.ForwardDefaultSelector = ctx =>
                {
                    if (ctx.Request.Headers.TryGetValue("Authorization", out var authHeader))
                    {
                        var auth = authHeader.ToString();
                        if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                            return JwtBearerDefaults.AuthenticationScheme;
                    }

                    return CookieAuthenticationDefaults.AuthenticationScheme;
                };
            })
            .AddCookie(o =>
            {
                var isDev = _env.IsDevelopment();

                o.Cookie.SecurePolicy = isDev
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;

                o.Cookie.SameSite = SameSiteMode.Lax;

                o.Cookie.Name = ".JC.CoreIdentity";
                o.Cookie.HttpOnly = true;
                o.Cookie.Path = "/";
                o.ExpireTimeSpan = TimeSpan.FromHours(8);
                o.SlidingExpiration = false;
                o.LoginPath = "/sso/qr";
                o.LogoutPath = "/Home/Logout";

                o.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = ctx =>
                    {
                        if (IsApiRequest(ctx.Request))
                        {
                            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        }

                        var returnUrl = ctx.Request.PathBase + ctx.Request.Path + ctx.Request.QueryString;
                        var url = "/sso/qr?returnUrl=" + Uri.EscapeDataString(returnUrl);
                        ctx.Response.Redirect(url);
                        return Task.CompletedTask;
                    },

                    OnRedirectToAccessDenied = ctx =>
                    {
                        if (IsApiRequest(ctx.Request))
                        {
                            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                            return Task.CompletedTask;
                        }

                        // 你也可以跳到 OA 自己的无权限页
                        ctx.Response.Redirect("/Home/NoPermission");
                        return Task.CompletedTask;
                    }
                };
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                var isDev = _env.IsDevelopment();
                options.RequireHttpsMetadata = !isDev;
                options.Authority = isDev
                    ? "http://192.168.3.201:8080/realms/traffic"
                    : "https://sso.jcts.xyz/realms/traffic";

                // 关键：校验 token 的 audience（按你 Keycloak client 配置调整）
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    NameClaimType = "preferred_username",
                    ValidateAudience = false,
                    RoleClaimType = "roles"
                    // 常见还需要：ValidateAudience=true + ValidAudience="oa-web" 或你的资源端 audience
                };



                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        // 1) 这里能看到到底有没有拿到 Authorization: Bearer ...
                        var auth = ctx.Request.Headers["Authorization"].ToString();
                        // 用你现有日志体系记录一下（log4net/ILogger均可）
                        Console.WriteLine($"[JwtBearer] OnMessageReceived path={ctx.Request.Path} auth={(string.IsNullOrWhiteSpace(auth) ? "<empty>" : auth.Substring(0, Math.Min(30, auth.Length)))}");
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = ctx =>
                    {
                        Console.WriteLine($"[JwtBearer] OnAuthenticationFailed ex={ctx.Exception}");
                        return Task.CompletedTask;
                    },
                    OnChallenge = ctx =>
                    {
                        // 2) 这里能看到触发 challenge 的原因（error / error_description）
                        Console.WriteLine($"[JwtBearer] OnChallenge error={ctx.Error} desc={ctx.ErrorDescription}");
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = ctx =>
                    {
                        var identity = (ClaimsIdentity)ctx.Principal!.Identity!;

                        // 1) 将 realm_access.roles 摊平成 roles claim
                        var realmAccess = identity.FindFirst("realm_access")?.Value;
                        if (!string.IsNullOrWhiteSpace(realmAccess))
                        {
                            using var doc = System.Text.Json.JsonDocument.Parse(realmAccess);
                            if (doc.RootElement.TryGetProperty("roles", out var rolesEl) &&
                                rolesEl.ValueKind == System.Text.Json.JsonValueKind.Array)
                            {
                                foreach (var r in rolesEl.EnumerateArray())
                                {
                                    var role = r.GetString();
                                    if (!string.IsNullOrWhiteSpace(role))
                                    {
                                        identity.AddClaim(new Claim("roles", role));
                                        identity.AddClaim(new Claim(ClaimTypes.Role, role));
                                    }
                                }
                            }
                        }

                        // 2) 可选加固：只允许 gateway-callback 这个 client 的 token
                        var azp = identity.FindFirst("azp")?.Value;
                        if (!string.Equals(azp, "gateway-callback", StringComparison.Ordinal))
                            ctx.Fail("Invalid azp.");

                        return Task.CompletedTask;
                    }
                };
            })
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                var isDev = _env.IsDevelopment();
                if (false)
                {
                    // 本地跑 Keycloak（http）
                    options.RequireHttpsMetadata = false; // ← 允许 http 元数据
                    options.Authority = "http://192.168.3.201:8080/realms/traffic";
                    options.MetadataAddress = "http://192.168.3.201:8080/realms/traffic/.well-known/openid-configuration";
                    options.ClientSecret = "VC02TJ1rqjn7xRI9d2u1nCkCEzWohVox";    // 机密客户端时需要
                }
                else
                {
                    // 线上必须 https
                    options.RequireHttpsMetadata = true;
                    options.Authority = "https://sso.jcts.xyz/realms/traffic";
                    options.MetadataAddress = "https://sso.jcts.xyz/realms/traffic/.well-known/openid-configuration";
                    options.ClientSecret = "66b8ow04dabGpDI86cLIvTFE32xeigGe";    // 机密客户端时需要
                }

                // ==== Keycloak 基本信息（按你的实际域和 realm 改）====

                options.ClientId = "oa-web";                 // 你在 Keycloak 配的 client
                options.ResponseType = "code";

                // ★ 关键：把回调改 GET（query），配合 SameSite=Lax
                options.ResponseMode = "query";

                // ★ 关键：把关联/nonce Cookie 的 SameSite 与上面一致
                options.CorrelationCookie.SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.Lax;
                options.NonceCookie.SameSite = isDev ? SameSiteMode.Lax : SameSiteMode.Lax;

                if (!isDev)
                {
                    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
                }
                options.SaveTokens = true;

                options.CallbackPath = "/signin-oidc";        // 登录回调
                                                              // 登出后回调（Keycloak 前端登出完成后回跳）
                options.SignedOutCallbackPath = "/Home/SignoutCallbackOidc";

                options.GetClaimsFromUserInfoEndpoint = true;

                // 关键：保存 tokens 到认证属性（会被加密放进你的 Cookie 里）
                options.SaveTokens = true;

                // ==== Scope ====
                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");
                options.Scope.Add("email");

                // 如需长期无感刷新，向 Keycloak 要 refresh_token
                // 需要在 Keycloak 客户端允许 "Direct Access Grants" 或默认即可
                options.Scope.Add("offline_access");

                // 不把JWT claim名转换成微软默认名，便于直接拿到 sub / preferred_username 等
                JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
                options.MapInboundClaims = false;

                // === 角色映射（可选，若你需要 Keycloak 角色）===
                // Keycloak 常见位置：realm_access.roles 或 resource_access[client].roles
                // 简化方式：把 "roles" 当作 RoleClaimType（你也可做自定义映射）
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "preferred_username",       // 或 "email" / "name"
                    RoleClaimType = "roles"
                };

                // ==== 登录成功后的钩子：这里决定“已绑定/去绑定” ====
                options.Events = new OpenIdConnectEvents
                {
                    OnTokenValidated = async ctx =>
                    {
                        // === 1) ID Token（唯一可从 SecurityToken 兜底）===
                        var idToken =
                            ctx.ProtocolMessage.IdToken
                            ?? (ctx.SecurityToken as System.IdentityModel.Tokens.Jwt.JwtSecurityToken)?.RawData;

                        // === 2) 优先从 TokenEndpointResponse 取其它 token ===
                        // 说明：这是 OIDC handler 兑换完 code 后的正式响应；Keycloak 会把 access/refresh 都放在这里
                        var accessToken = ctx.TokenEndpointResponse?.AccessToken ?? ctx.ProtocolMessage.AccessToken;
                        var refreshToken = ctx.TokenEndpointResponse?.RefreshToken ?? ctx.ProtocolMessage.RefreshToken;
                        var tokenType = ctx.TokenEndpointResponse?.TokenType ?? ctx.ProtocolMessage.TokenType;

                        // 过期时间（秒），优先取 TokenEndpointResponse
                        var expiresInStr = ctx.TokenEndpointResponse?.ExpiresIn ?? ctx.ProtocolMessage.ExpiresIn;
                        DateTimeOffset? expiresAt = null;
                        if (!string.IsNullOrEmpty(expiresInStr) && int.TryParse(expiresInStr, out var seconds))
                        {
                            expiresAt = DateTimeOffset.UtcNow.AddSeconds(seconds);
                        }

                        // === 3) 统一存入 AuthenticationProperties（写进 Cookie）===
                        var tokens = new List<AuthenticationToken>();
                        if (!string.IsNullOrEmpty(idToken))
                            tokens.Add(new AuthenticationToken { Name = "id_token", Value = idToken });
                        if (!string.IsNullOrEmpty(accessToken))
                            tokens.Add(new AuthenticationToken { Name = "access_token", Value = accessToken });
                        if (!string.IsNullOrEmpty(refreshToken))
                            tokens.Add(new AuthenticationToken { Name = "refresh_token", Value = refreshToken });
                        if (!string.IsNullOrEmpty(tokenType))
                            tokens.Add(new AuthenticationToken { Name = "token_type", Value = tokenType });
                        if (expiresAt.HasValue)
                            tokens.Add(new AuthenticationToken { Name = "expires_at", Value = expiresAt.Value.ToString("o") });

                        ctx.Properties.StoreTokens(tokens);

                        // 额外兜底：把 id_token 放 Session，登出再取也有
                        if (!string.IsNullOrEmpty(idToken))
                            ctx.HttpContext.Session.SetString("oidc.id_token", idToken);


                        var claims = ctx.Principal.Claims.ToDictionary(c => c.Type, c => c.Value);
                        var sub = claims.TryGetValue("sub", out var s) ? s : null;                    // Keycloak唯一ID
                        var username = claims.TryGetValue("preferred_username", out var u) ? u : null;
                        var email = claims.TryGetValue("email", out var e) ? e : null;

                        if (string.IsNullOrEmpty(sub))
                        {
                            // 没有sub 视为异常
                            ctx.Fail("OIDC token missing 'sub'.");
                            return;
                        }

                        // 通过 DI 取你自己的绑定服务 / 用户服务
                        var bindingService = ctx.HttpContext.RequestServices.GetRequiredService<IExternalBindingService>();
                        var userService = ctx.HttpContext.RequestServices.GetRequiredService<IUserService>(); // 你已有的

                        var binding = await bindingService.FindByProviderSubjectAsync("keycloak", sub);
                        if (binding == null)
                        {
                            // 把外部登录信息放进 Session，供绑定页显示与提交
                            ctx.HttpContext.Session.SetString("ext.provider", "keycloak");
                            ctx.HttpContext.Session.SetString("ext.sub", sub);
                            if (!string.IsNullOrEmpty(username))
                                ctx.HttpContext.Session.SetString("ext.username", username);
                            if (!string.IsNullOrEmpty(email))
                                ctx.HttpContext.Session.SetString("ext.email", email);

                            // 绑定成功后要回到的地址（OIDC 中间件里带的原始跳转地址）
                            var returnUrl = ctx.Properties?.RedirectUri ?? "/";

                            // 跳转到绑定页（就是你新增的 AccountController.Bind）
                            var bindUrl = $"/Account/Bind?returnUrl={Uri.EscapeDataString(returnUrl)}";
                            ctx.Response.Redirect(bindUrl);

                            // 告诉中间件这里我们已经处理了响应，别再走默认流程
                            ctx.HandleResponse();
                            return;
                        }

                        // 用 string 主键获取本地用户
                        var localUser = await userService.FindAsync(binding.LocalUserId);

                        // 签入 Cookie
                        var identity = new ClaimsIdentity(
                                                            CookieAuthenticationDefaults.AuthenticationScheme,
                                                            ClaimTypes.Name, ClaimTypes.Role);
                        identity.AddClaim(new Claim(ClaimTypes.Name, localUser.RealName));
                        identity.AddClaim(new Claim("sub", sub)); // 关键：保留 keycloak_user_id
                        identity.AddClaim(new Claim("LoginUserId", localUser.Id));            // ← string
                        identity.AddClaim(new Claim("UserName", localUser.RealName ?? ""));
                        identity.AddClaim(new Claim("OrgId", localUser.DepartmentId ?? ""));
                        identity.AddClaim(new Claim("OrgName", localUser.DepartmentName ?? ""));
                        if (!string.IsNullOrEmpty(username))
                            identity.AddClaim(new Claim("preferred_username", username));
                        if (!string.IsNullOrEmpty(email))
                            identity.AddClaim(new Claim("email", email));
                        // 用我们构造的身份替换当前主体
                        ctx.Principal = new ClaimsPrincipal(identity);

                        // 可选：持久化
                        ctx.Properties.IsPersistent = true;
                        ctx.Properties.ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8);

                        // 记录最后登录等
                        await bindingService.TouchLoginAsync(binding.Id);


                        // 明确告诉管道“校验成功”
                        ctx.Success();
                        //await ctx.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity));

                        // 然后让管道继续走（不要 Redirect），此时 HttpContext.User 已是你 OA 的本地用户
                    },

                    // 单点登出（可选，示例）
                    OnRedirectToIdentityProviderForSignOut = context =>
                    {
                        // 传 id_token_hint（依赖 SaveTokens=true）
                        var idToken = context.Properties.GetTokenValue("id_token");
                        if (!string.IsNullOrEmpty(idToken))
                            context.ProtocolMessage.IdTokenHint = idToken;

                        // —— 关键：构造“绝对”回跳地址 —— 
                        var redirect = context.Properties.RedirectUri;
                        if (string.IsNullOrWhiteSpace(redirect))
                        {
                            redirect = $"{context.Request.Scheme}://{context.Request.Host}/";
                        }
                        else if (Uri.TryCreate(redirect, UriKind.Relative, out _))
                        {
                            // 如果上游给的是相对路径（比如 "/"），拼成绝对
                            redirect = new Uri(new Uri($"{context.Request.Scheme}://{context.Request.Host}"), redirect).ToString();
                        }
                        context.ProtocolMessage.PostLogoutRedirectUri = redirect;
                        Console.WriteLine($"[SchemeCheck] scheme={context.Request.Scheme}, xfp={context.Request.Headers["X-Forwarded-Proto"]}, host={context.Request.Host}");
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    // 1) OIDC 验证阶段失败（例如令牌校验失败）
                    OnAuthenticationFailed = async ctx =>
                    {
                        // 告诉中间件“我自己处理响应了”，避免再抛异常页面
                        ctx.HandleResponse();

                        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        ctx.Response.ContentType = "text/plain; charset=utf-8";

                        await ctx.Response.WriteAsync("OIDC AuthenticationFailed:\n\n");
                        await ctx.Response.WriteAsync(ctx.Exception?.ToString() ?? "(no exception)");
                    },

                    // 2) 远端失败（例如 correlation failed、回调不带 cookie 等）
                    OnRemoteFailure = async ctx =>
                    {
                        ctx.HandleResponse();

                        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        ctx.Response.ContentType = "text/plain; charset=utf-8";

                        await ctx.Response.WriteAsync("OIDC RemoteFailure:\n\n");
                        await ctx.Response.WriteAsync(ctx.Failure?.ToString() ?? "(no failure)");
                    }
                };
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("GatewayCallback", policy =>
                {
                    policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
                    policy.RequireAuthenticatedUser();

                    // 先用最简单的：要求 token 里有 roles=oa_callback
                    // 前提：你在 Keycloak 给 service account 映射出了扁平 roles claim
                    policy.RequireClaim("roles", "oa_callback");
                });
            });

            services.AddSingleton(new Appsettings(AppContext.BaseDirectory));

            //在ConfigureServices 中配置跨域
            services.AddCors(options =>
            {
                options.AddPolicy("any", builder =>
                {
                    builder.AllowAnyOrigin() //允许任何来源的主机访问
                    //builder.WithOrigins(Appsettings.app(new string[] { "Startup", "Cors", "IPs" }).Split(',')) //允许http://localhost:8080的主机访问
                    //.AllowAnyMethod()
                    .AllowAnyHeader(); //允许任何来源的header访问
                    //.AllowCredentials();//指定处理cookie
                });
            });

            //配置CodeGenerateOption
            //代码生成器专用
            //services.Configure<CodeGenerateOption>(options =>
            //{
            //    options.DataNamespace = "JC.Core.Data";
            //    options.ModelsNamespace = "JC.Core.Models";
            //    options.IServicesNamespace = "JC.Core.Interfaces";
            //    options.ServicesNamespace = "JC.Core.Services";
            //    options.ControllersNamespace = "JC.Core.Web";
            //    options.OutputPath = "F:\\开发\\OA\\新\\代码\\20210126";
            //    options.ModelsName = "RoutineTask";
            //});
            //使用Sql Server数据库
            //services.AddDbContext<MssqlContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer")));
            //支持sql2008的row_number分页函数
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlServer(Configuration.GetConnectionString("Connection_SqlServer"), x => x.UseRowNumberForPaging()));

            ////使用Sqlite数据库
            //services.AddDbContext<JuCheapContext>(options => options.UseSqlite(Configuration.GetConnectionString("Connection_Sqlite")));
            // 钉钉配置绑定（支持 DingTalkSetting__Xxx 环境变量）
            services.Configure<DingTalkSetting>(Configuration.GetSection("DingTalkSetting"));

            //使用MySql数据库
            services.AddDbContext<MySQLContext>(options => options
            .UseMySql(
                Configuration.GetConnectionString("Connection_MySql"),
                new MySqlServerVersion(new Version(5, 7, 0))
                )
            //.EnableSensitiveDataLogging()
            .EnableDetailedErrors());

            //权限验证filter
            //services.AddMvc(cfg =>
            //{
            //    cfg.Filters.Add(new RightFilter());
            //    cfg.Filters.Add(new OperateLogFilterAttribute());
            //    cfg.Filters.Add<HttpGlobalExceptionFilter>(); //加入全局异常类
            //});

            services.AddControllersWithViews(option =>
            {
                option.Filters.Add(new RightFilter());
                option.EnableEndpointRouting = false;
            }).SetCompatibilityVersion(CompatibilityVersion.Latest).AddControllersAsServices().AddNewtonsoftJson
            (
               json =>
               {
                   //统一设置JsonResult
                   json.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
               }
            );


            // Add application services.
            // 1.automapper
            services.AddScoped<AutoMapper.IConfigurationProvider>(_ => AutoMapperConfig.GetMapperConfiguration());
            services.AddScoped(_ => AutoMapperConfig.GetMapperConfiguration().CreateMapper());

            // 2.service
            services.AddScoped<IDatabaseInitService, DatabaseInitService>();
            services.AddScoped<ILogService, LogService>();
            services.AddScoped<IPathCodeService, PathCodeService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IAreaService, AreaService>();
            services.AddScoped<IDistributionAreaService, DistributionAreaService>();

            services.AddScoped<ITypeService, TypeService>();
            services.AddScoped<ITypeGroupService, TypeGroupService>();
            services.AddScoped<IEntityInfoService, EntityInfoService>();
            services.AddScoped<IFunctionService, FunctionService>();
            services.AddScoped<IOperateLogService, OperateLogService>();
            services.AddScoped<IDataLogService, DataLogService>();
            services.AddScoped<IDataLogItemService, DataLogItemService>();
            services.AddScoped<IDataLogCache, DataLogCache>();
            services.AddScoped<IDataCacheService, DataCacheService>();
            services.AddScoped<IXJUserService, XJUserService>();
            services.AddScoped<IXJDataService, XJDataService>();
            services.AddTransient<IXJTaskService, XJTaskService>();
            services.AddScoped<IXJDataSelectService, XJDataSelectService>();
            services.AddScoped<IHistoryXJNormalService, HistoryXJNormalService>();
            services.AddScoped<IMaintainDataService, MaintainDataService>();
            services.AddScoped<IMaintainSelectService, MaintainSelectService>();
            services.AddScoped<ICarInfoService, CarInfoService>();
            services.AddScoped<IMotorCadeInfoService, MotorCadeInfoService>();
            services.AddScoped<IShareMessService, ShareMessService>();
            services.AddScoped<ICostomerTypeService, CostomerTypeService>();
            services.AddScoped<ISMSDataService, SMSDataService>();
            //车辆巡检设置异常时间
            services.AddScoped<ICarXJAbnormalTimeService, CarXJAbnormalTimeService>();

            //账号下车队的异常车辆
            services.AddScoped<ICarAbnormalService, CarAbnormalService>();

            //车辆审核
            services.AddScoped<IadmCarService, admCarService>();

            //车队，老板，司机-历史联系人
            services.AddScoped<IHistoryContactsService, HistoryContactsService>();

            //维护数据
            services.AddScoped<IMaintainDataService, MaintainDataService>();

            //历史巡检数据
            services.AddScoped<IXJDataSelectService, XJDataSelectService>();

            //历史维护数据
            services.AddScoped<IHistoryMaintainDataService, HistoryMaintainDataService>();

            //维护单异常记录
            services.AddScoped<IAbnormalRecordService, AbnormalRecordService>();

            //车辆故障描述
            services.AddScoped<IFaultDescriptionService, FaultDescriptionService>();

            services.AddSingleton<IAllAssemblyFinder, DirectoryAssemblyFinder>();
            //查询车辆
            services.AddScoped<ICXCarService, CXCarService>();

            //油检车辆
            services.AddScoped<IYjCarService, YjCarService>();

            //油检用户
            services.AddScoped<IYJUserService, YJUserService>();

            //油量异常
            services.AddScoped<IOilAbnormalService, OilAbnormalService>();

            // 操作记录
            services.AddScoped<IOperateDataLogService, OperateDataLogService>();

            //新装单
            services.AddScoped<IInstallService, InstallService>();

            //app新装单
            services.AddScoped<IAppInstallService, AppInstallService>();

            //app维护单
            services.AddScoped<IAppMaintainDataService, AppMaintainDataService>();

            //app基础资料
            services.AddScoped<IBasicInformationApiService, BasicInformationApiService>();

            //新装单常规配件
            services.AddScoped<IpartsService, partsService>();

            //仓库展示
            services.AddScoped<IStoreHouseService, StoreHouseService>();

            //仓库Sim卡车辆
            services.AddScoped<ICKSIMInfoService, CKSIMInfoService>();

            //安装平台
            services.AddScoped<IPlatformService, PlatformService>();

            //异常车辆安装记录
            services.AddScoped<IInstallAbnormalRecordService, InstallAbnormalRecordService>();

            //安装历史
            services.AddScoped<IInstallCarService, InstallCarService>();

            //组表 
            services.AddScoped<ITGroupService, TGroupService>();

            //用户组关联表
            services.AddScoped<IUsersGroupRelationService, UsersGroupRelationService>();

            //基础资料表
            services.AddScoped<IBasicInformationService, BasicInformationService>();

            //新装挂账表
            services.AddScoped<IInstallAccountService, InstallAccountService>();

            //新装回款表
            services.AddScoped<IInstallPaymentService, InstallPaymentService>();

            //服务费收款记录表
            services.AddScoped<IServiceFeeRecordsService, ServiceFeeRecordsService>();

            //回款表
            services.AddScoped<ICollectionService, CollectionService>();

            //提成表
            services.AddScoped<ICommissionService, CommissionService>();

            //新装批量挂账记录表
            services.AddScoped<IInstallBatchAccountService, InstallBatchAccountService>();

            //新装批量回款记录表
            services.AddScoped<IInstallBatchPaymentService, InstallBatchPaymentService>();

            //服务费批量收款记录表
            services.AddScoped<IServiceFeeBatchPaymentService, ServiceFeeBatchPaymentService>();

            //实体字段表
            services.AddScoped<IClassFieldService, ClassFieldService>();

            //用户实体字段表
            services.AddScoped<IUserClassFieldService, UserClassFieldService>();

            //财务其他任务表
            services.AddScoped<IFinanceOtherTaskService, FinanceOtherTaskService>();

            //财务提成模式表
            services.AddScoped<ICommissionModelService, CommissionModelService>();

            //财务批量录入市场费表
            services.AddScoped<IBatchMarketFeeService, BatchMarketFeeService>();

            //入账查询
            services.AddScoped<ISelectEntryService, SelectEntryService>();

            //财务导出记录
            services.AddScoped<IFinanceExportRecordService, FinanceExportRecordService>();

            //其他任务-常规任务
            services.AddScoped<IRoutineTaskService, RoutineTaskService>();

            //app新装入账
            services.AddScoped<IInstallAccountApiService, InstallAccountApiService>();

            //财务车辆档案管理
            services.AddScoped<IFinancialVehicleManagementService, FinancialVehicleManagementService>();

            //客户档案
            services.AddScoped<ICustomerArchivesService, CustomerArchivesService>();

            //客户合同
            services.AddScoped<ICustomerArcovenantService, CustomerArcovenantService>();

            //个人货车
            services.AddScoped<IPrivateTruckService, PrivateTruckService>();

            //行业客户信息
            services.AddScoped<IIndustryCustomerService, IndustryCustomerService>();

            //行业客户入账
            services.AddScoped<IIndustryCustomerAccountService, IndustryCustomerAccountService>();

            //入账记录查询
            services.AddScoped<IRecordEntryService, RecordEntryService>();

            //行业客户信息
            services.AddScoped<IIndustryCustomerMessageService, IndustryCustomerMessageService>();

            //行业客户入账
            services.AddScoped<IIndustryCustomerRecordedService, IndustryCustomerRecordedService>();

            //行业客户入账审核
            services.AddScoped<IIndustryCustomerRecordedAuditService, IndustryCustomerRecordedAuditService>();

            //一站式服务
            services.AddScoped<IOneStopService, OneStopService>();
            // 异常处理服务
            services.AddScoped<IExceptionHandlerService, DatabaseExceptionHandlerService>();

            //保险服务
            services.AddScoped<IInSuranceService, InSuranceService>();

            //个人货车数据分析
            services.AddScoped<IPrivateTruckDataAnalysisService, PrivateTruckDataAnalysisService>();

            //技服提成
            services.AddScoped<ITechnicalServiceCommissionService, TechnicalServiceCommissionService>();

            //钉钉菜单
            services.AddScoped<IDingTalkMenusService, DingTalkMenusService>();

            //钉钉角色
            services.AddScoped<IDingTalkRoleService, DingTalkRolesService>();

            //钉钉角色授权
            services.AddScoped<IDingTalkRolesMenusService, DingTalkRolesMenusService>();

            //每日汇总服务
            services.AddScoped<IDailySummaryService, DailySummaryService>();

            //退网任务
            services.AddScoped<IExitWebTaskService, ExitWebTaskService>();

            //退网任务更新金额
            services.AddScoped<IExitWebTaskUpdateMoneyHandleService, ExitWebTaskUpdateMoneyHandleService>();

            //任务类型角色配置
            services.AddScoped<ITaskTypeRoleConfigService, TaskTypeRoleConfigService>();

            //任务汇总
            services.AddScoped<ITaskSummaryService, TaskSummaryService>();

            //入网证明设备信息
            services.AddScoped<INetworkAccessProveEquipmentMessageService, NetworkAccessProveEquipmentMessageService>();

            //设备信息绑定
            services.AddScoped<IEquipmentMessageBindService, EquipmentMessageBindService>();

            //入网证明
            services.AddScoped<INetworkAccessProveService, NetworkAccessProveService>();

            //入网证明处理
            services.AddScoped<INetworkAccessProveHandleService, NetworkAccessProveHandleServiece>();

            //查询入网证明
            services.AddScoped<ISelectNetworkAccessProveService, SelectNetworkAccessProveService>();

            //定时存储数据分析数据
            services.AddScoped<IDataAnalyseService, DataAnalyseService>();

            //用户变更记录
            services.AddScoped<IUserChangeContentService, UserChangeContentService>();

            //GPS续费证明
            services.AddScoped<IGpsRenewalProveService, GpsRenewalProveService>();

            //短信模板
            services.AddScoped<ISmsTemplateService, SmsTemplateService>();

            //短信模板
            services.AddScoped<ICustomerarCarNumTelephoneService, CustomerarCarNumTelephoneService>();

            //逆地理转换
            services.AddScoped<IReverseGeocodingService, ReverseGeocodingService>();

            //坐标转换
            services.AddScoped<ICoordinateConvertService, CoordinateConvertService>();

            //车辆资料库
            services.AddScoped<ICarDataLibraryService, CarDataLibraryService>();

            //退网证明
            services.AddScoped<IExitWebProveService, ExitWebProveService>();

            //维修证明
            services.AddScoped<IMaintainProveService, MaintainProveService>();

            //更换卫星定位装置模式证明
            services.AddScoped<IReplaceGpsDeviceModeProveService, ReplaceGpsDeviceModeProveService>();

            //转网任务证明
            services.AddScoped<ITransferNetworkTaskService, TransferNetworkTaskService>();

            //审批
            services.AddScoped<IWriteOffApprovalService, WriteOffApprovalService>();

            //ElasticSearch
            services.Configure<EsConfig>(options =>
            {
                options.Urls = Configuration.GetSection("EsConfig:ConnectionStrings").GetChildren().ToList().Select(p => p.Value).ToList();

            });


            services.AddSingleton<IEsClientProvider, EsClientProvider>();
            var types = Assembly.Load("JC.Core.Services").GetTypes().Where(p => !p.IsAbstract && (p.GetInterfaces().Any(i => i == typeof(IBaseEsContext)))).ToList();
            types.ForEach(p =>
                    services.AddTransient(p)
                );

            //系统服务类
            services.AddScoped<ISysService, SysService>();

            //钉钉服务类
            services.AddScoped<IDingTalkService, DingTalkService>();

            services.AddScoped<ICostService, CostService>();

            services.AddScoped<IFollowUpService, FollowUpService>();

            services.AddScoped<IRecordedService, RecordedService>();

            services.AddScoped<IInstallManageService, InstallManageService>();

            services.AddScoped<IHarmonizeService, HarmonizeService>();

            services.AddScoped<IDingTalkDataAnalyseService, DingTalkDataAnalyseService>();

            services.AddScoped<IChangeTaskService, ChangeTaskService>();

            services.AddScoped<IDingTalkGpsRenewalProveService, DingTalkGpsRenewalProveService>();

            services.AddScoped<IDingCustomerArchivesService, DingCustomerArchivesService>();

            services.AddScoped<ISelectCarNumMessageService, SelectCarNumMessageService>();

            services.AddScoped<IExternalBindingService, ExternalBindingService>();
            services.AddHttpClient();
            services.AddScoped<ITokenRefreshService, TokenRefreshService>();

            // 通知服务
            services.AddScoped<INotificationService, NotificationService>();
            // 微信小程序订阅消息通知（OA -> 网关）
            services.AddScoped<IWeappSubscribeNotifyClient, WeappSubscribeNotifyClient>();
            // SignalR 通知连接管理器（在线状态 & 未送达补偿）—— 纯内存状态，可单例
            services.AddSingleton<INotificationConnectionManager, NotificationConnectionManager>();
            // 通知日志服务使用 MySQLContext（Scoped），因此自身也应为 Scoped，避免 Scoped 被 Singleton 依赖
            services.AddScoped<INotificationLogService, NotificationLogService>();
            // 通知配置服务
            services.AddScoped<INotificationConfigService, NotificationConfigService>();

            //代码生成器
            services.AddScoped<ICodeGenertor, CodeGenerator>();

            //异常池服务
            services.AddScoped<IAbnormalPoolService, AbnormalPoolService>();
            services.AddScoped<IWarningRuleService, WarningRuleService>();
            services.AddApplicationInsightsTelemetry();

            //单点登录加审批
            services.AddScoped<IOaWorkflowAppService, OaWorkflowAppService>();
            services.AddHttpClient<GatewayApiClient>((sp, http) =>
            {
                var opt = sp.GetRequiredService<IOptions<GatewayOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(opt.BaseUrl))
                    http.BaseAddress = new Uri(opt.BaseUrl.TrimEnd('/') + "/");

                http.Timeout = TimeSpan.FromSeconds(20);
            });
            services.AddScoped<WorkflowGatewayClient>();
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();


        }

        static bool IsApiRequest(HttpRequest req)
        {
            var path = req.Path.Value ?? "";
            if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase)) return true;

            // SignalR / 你的一些回调也不适合 302
            if (path.StartsWith("/notificationHub", StringComparison.OrdinalIgnoreCase)) return true;

            var accept = req.Headers["Accept"].ToString();
            if (!string.IsNullOrWhiteSpace(accept) &&
                accept.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                return true;

            var xrw = req.Headers["X-Requested-With"].ToString();
            if (string.Equals(xrw, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
                return true;

            return false;
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // ★ 在启动阶段把配置注入到静态工具类
            var dingTalkSetting = app.ApplicationServices
                                     .GetRequiredService<IOptions<DingTalkSetting>>()
                                     .Value;

            var logger = LogManager.GetLogger(Constants.Log4net.RepositoryName, "Startup");
            logger.Info($"[Startup] DingTalk AppKey={dingTalkSetting.AppKey}");
            logger.Info($"[Startup] DingTalk AppSecretEmpty={string.IsNullOrWhiteSpace(dingTalkSetting.AppSecret)}");
            DingTalkHelper.Init(dingTalkSetting);
            //logger.LogInformation($"ThreadPool.ThreadCount: {ThreadPool.ThreadCount}");
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedProto
                     | ForwardedHeaders.XForwardedFor
                     | ForwardedHeaders.XForwardedHost,

                // 关键：只信任 Traefik（web 网络 IP）
                KnownProxies = { IPAddress.Parse("172.23.0.2") },

                // 只经过 1 层代理即可
                ForwardLimit = 1,
                RequireHeaderSymmetry = false
            });
            app.UseSession();
            // 全局 Cookie Policy 必须在 UseAuthentication 之前
            app.UseCookiePolicy(new CookiePolicyOptions
            {
                MinimumSameSitePolicy = SameSiteMode.Unspecified,
                Secure = env.IsDevelopment()
                        ? CookieSecurePolicy.SameAsRequest
                        : CookieSecurePolicy.Always
            });
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings.Add(".hbs", "text/xml");
            app.UseStaticFiles(new StaticFileOptions()
            {
                ContentTypeProvider = provider
            });
            //app.UseCookiePolicy(new CookiePolicyOptions
            //{
            //    MinimumSameSitePolicy = SameSiteMode.Lax,
            //    Secure = env.IsDevelopment()
            //    ? CookieSecurePolicy.SameAsRequest   // 本地 http 也传 Cookie
            //    : CookieSecurePolicy.Always          // 生产强制 https
            //});
            app.UseAuthentication();
            app.UseAuthorization();

            //在Configure中使用或者是在Controller中配置，这两种方法都可以
            app.UseCors("any");




            //启用任务管理服务，使用任务仪表板
            app.UseHangfireServer();
            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
                Authorization = new[] { new MyAuthorizationFilter() }
            });
            //添加周期任务
            //RecurringJob.AddOrUpdate<IMessageService>(a => a.SendMessage("Hello"), Cron.Minutely);
            //RecurringJob.AddOrUpdate<IReceiptService>(a => a.CheckReceipt(), "0 5/1 * * * ? ");
            //RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), Cron.Hourly);//, "0 0 1 * * ?", TimeZoneInfo.Local
            RecurringJob.AddOrUpdate<IXJDataService>(a => a.UpdateAsync_XJData(), "0 0 0 * * ?", TimeZoneInfo.Local);//每天的0点执行更新所有巡检数据及车队，车辆
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryIndustryData(), "0 0 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //每天的1、10、11、13、16、17、20点都执行一次
            RecurringJob.AddOrUpdate<IRecordEntryService>(a => a.InitRecordEntryFoundationData(), "0 10 1,10,11,13,16,17,20 * * ?", TimeZoneInfo.Local); //每天的1、10、11、13、16、17、20点零10分都执行一次
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageQuantifyDataAnalyseAsync(), "0 50 1 * * ?", TimeZoneInfo.Local); //每天的1点50都执行一次(定时存储量化数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageCustomerDataAnalyseAsync(), "0 10 2 * * ?", TimeZoneInfo.Local); //每天的2点10都执行一次(定时存储客户管理数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStorageDefaultersDataAnalyseAsync(), "0 30 2 * * ?", TimeZoneInfo.Local); //每天的2点30都执行一次(定时存储欠款数据)
            RecurringJob.AddOrUpdate<IDataAnalyseService>(a => a.TimingStoragePaymentDataAnalyseAsync(), "0 50 2 * * ?", TimeZoneInfo.Local); //每天的2点50都执行一次(定时存储回款数据)
            //RecurringJob.AddOrUpdate<ISysService>(a => a.GetTerminalsAlarmTypeCountAsync(), "0 0 1 1 * ?", TimeZoneInfo.Local); //每月1日1点执行定时获取超速,疲劳驾驶
            RecurringJob.AddOrUpdate<IDailySummaryService>(a => a.SendYesterdaySummaryAsync(), "0 45 7 * * ? ", TimeZoneInfo.Local); //每天7点45分执行发送昨天的汇总消息
            RecurringJob.AddOrUpdate<IAbnormalPoolService>(a => a.ScanAbnormalAsync(), "*/30 *   *   *   *", TimeZoneInfo.Local); //每30分钟执行异常扫描
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJData(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatab(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatac(), "0 */30 * * * ?");
            //RecurringJob.AddOrUpdate<IXJTaskService>(a => a.OilUpdateAsync_XJDatad(), "0 */30 * * * ?");

            // Add external authentication middleware below. To configure them please see http://go.microsoft.com/fwlink/?LinkID=532715

            //app.UseMiddleware<VisitMiddleware>();

            // 配置 SignalR Hub 路由（需要在 UseMvc 之前，使用端点路由）
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<JC.Core.Services.AppServices.Notifications.NotificationHub>("/notificationHub");
            });

            app.UseMvc(routes =>
            {   
                routes.MapRoute(
                    name: "areaRoute",
                    template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=main}/{id?}");
            });

            //init database

            Task.Run(async () =>
            {
                using (var scope = app.ApplicationServices.CreateScope())
                {
                    var dbService = scope.ServiceProvider.GetService<IDatabaseInitService>();
                    bool x = await dbService.InitAsync().ConfigureAwait(false);
                    bool y = await dbService.InitMemoryCache().ConfigureAwait(false);
                }
            });
        }


    }


    /// <summary>
    /// IIdentity扩展
    /// </summary>
    public static class IdentityExtention
    {
        /// <summary>
        /// 获取登录的用户ID
        /// </summary>
        /// <param name="identity">IIdentity</param>
        /// <returns></returns>
        public static string GetLoginUserId(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("LoginUserId");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户姓名
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserName(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("UserName");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户公司ID
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserOrgId(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("OrgId");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取登陆用户公司名称
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public static string GetLoginUserOrgName(this IIdentity identity)
        {
            var claim = (identity as ClaimsIdentity)?.FindFirst("OrgName");
            if (claim != null)
            {
                return claim.Value;
            }
            return string.Empty;
        }
    }


}
