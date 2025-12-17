using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure.Utilities
{
    public static class OaBizNo
    {
        public static string NewWriteoffBizNo(string type, DateTimeOffset? now = null)
        {
            var t = (now ?? DateTimeOffset.Now).ToString("yyyyMMddHHmm");
            return $"{type}-{t}";
        }
    }
}
