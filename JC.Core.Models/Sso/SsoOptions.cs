using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Sso
{
    public sealed class SsoOptions
    {
        public string GatewayBaseUrl { get; set; } = "";
        public int QrExpireSeconds { get; set; } = 180;
    }
}
