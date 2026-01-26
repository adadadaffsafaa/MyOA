using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Sso
{
    public sealed class SsoOptions
    {
        /// <summary>网关 WebAPI 根地址，例如 https://api.jcts.xyz/（无所谓有没有尾斜杠，代码会 Trim）</summary>
        public string GatewayBaseUrl { get; set; } = "";

        /// <summary>OA 子系统在网关 OidcClients 中的 key，例如 "oa"</summary>
        public string ClientKey { get; set; } = "oa-web";

        /// <summary>绑定页路径（站内相对路径）</summary>
        public string BindPath { get; set; } = "/Account/Bind";

        /// <summary>Cookie 登录会话有效期（小时）</summary>
        public int CookieExpireHours { get; set; } = 8;

        /// <summary>允许的 clientKey 白名单（OA 侧再防一道），默认只允许 oa</summary>
        public string[] AllowedClientKeys { get; set; } = new[] { "oa" };
    }
}
