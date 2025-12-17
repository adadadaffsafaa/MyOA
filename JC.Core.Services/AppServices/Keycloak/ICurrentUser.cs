using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Keycloak
{
    public interface ICurrentUser
    {
        bool IsAuthenticated { get; }

        // Keycloak 标准
        string Sub { get; }
        string PreferredUserName { get; }
        string Email { get; }

        // OA 本地（你 OnTokenValidated 里塞的）
        string LoginUserId { get; }
        string OrgId { get; }
        string OrgName { get; }

        // 访问下游（网关）所需
        Task<string?> GetAccessTokenAsync(CancellationToken ct = default);
    }
}
