using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    /// <summary>
    /// OA 发起：新装未回款销账（new_install_unpaid_writeoff）
    /// 这份 DTO 的字段要和你们“启动流程时写入流程变量”的约定一致
    /// </summary>
    public class StartWriteoffDto
    {
        /// <summary>业务单号（建议 OA 自己生成，唯一）</summary>
        public string BizNo { get; set; } = default!;

        /// <summary>摘要（审批列表展示用）</summary>
        public string Summary { get; set; } = default!;

        /// <summary>销账原因/说明</summary>
        public string Reason { get; set; } = default!;

        /// <summary>
        /// 回调地址（相对路径，推荐）
        /// 例如：open/workflow/callback/writeoff
        /// </summary>
        public string BackApi { get; set; } = "open/workflow/callback/writeoff";

        /// <summary>
        /// 关联ID列表（你们后续可用于幂等/串联业务）
        /// </summary>
        public List<string> CorrelationIdList { get; set; } = new();

        /// <summary>
        /// 业务扩展字段（可选）：你要额外放入流程变量的内容
        /// </summary>
        public Dictionary<string, object?> ExtraVariables { get; set; } = new();
    }
}
