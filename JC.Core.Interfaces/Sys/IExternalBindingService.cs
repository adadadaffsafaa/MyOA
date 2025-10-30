using JC.Core.Models.Sys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    public interface IExternalBindingService
    {
        Task<ExtUserBindingDto> FindByProviderSubjectAsync(string provider, string subject);
        Task<ExtUserBindingDto> FindByLocalUserIdAsync(string localUserId);
        Task<ExtUserBindingDto> CreateAsync(string provider, string subject, string localUserId, string username, string email);

        // 更新最近登录时间（按主键）
        Task<bool> TouchLoginAsync(string id);

        // 重载：按 provider + subject 更新最近登录时间（可选）
        Task<bool> TouchLoginAsync(string provider, string subject);

        // 可选：解绑
        Task<bool> UnbindAsync(string provider, string subject);
    }
}
