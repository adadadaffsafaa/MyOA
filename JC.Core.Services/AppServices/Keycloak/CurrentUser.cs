using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _hca;

        public CurrentUser(IHttpContextAccessor hca)
        {
            _hca = hca;
        }

        private ClaimsPrincipal? Principal => _hca.HttpContext?.User;

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

        private string Claim(string type) =>
            Principal?.Claims?.FirstOrDefault(x => x.Type == type)?.Value ?? string.Empty;

        public string Sub => Claim("sub"); // Keycloak user id（最关键）
        public string PreferredUserName => Claim("preferred_username");
        public string Email => Claim("email");

        public string LoginUserId => Claim("LoginUserId");
        public string OrgId => Claim("OrgId");
        public string OrgName => Claim("OrgName");

        public Task<string?> GetAccessTokenAsync(CancellationToken ct = default)
        {
            var ctx = _hca.HttpContext;
            if (ctx == null) return Task.FromResult<string?>(null);

            // 你已在 OIDC OnTokenValidated StoreTokens 了
            return ctx.GetTokenAsync("access_token");
        }
    }
}
