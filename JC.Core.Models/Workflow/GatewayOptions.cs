using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    public class GatewayOptions
    {
        /// <summary>网关 API 基地址，例如：https://api.jcts.xyz/</summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>Minio 网关基地址，例如：https://minio-api.jcts.xyz/</summary>
        /// <remarks>如果为空，则回退使用 BaseUrl</remarks>
        public string MinioBaseUrl { get; set; } = string.Empty;

        /// <summary>WorkflowWebAPI 前缀（如果你们是 /api/workflow/... 就保持默认）</summary>
        public string WorkflowPrefix { get; set; } = "api/workflow";
        public string MinioPrefix { get; set; } = "api/minio";
    }
}
