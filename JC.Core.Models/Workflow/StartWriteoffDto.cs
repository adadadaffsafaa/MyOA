using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Workflow
{
    public class StartWriteoffDto
    {
        /// <summary>
        /// 自动生成单号：OAXZ-yyyymmddHHmm（例如 OAXZ-202512161703）
        /// 前端可不传，由后端生成；若传入则用于幂等（同 bizNo 不重复发起）。
        /// </summary>
        [MaxLength(32)]
        public string? BizNo { get; set; }

        /// <summary>所选数据的详细信息（按客户合并 + 每辆车明细）</summary>
        [Required]
        [MaxLength(8000)]
        public string Summary { get; set; } = default!;

        /// <summary>用户填写的销账原因</summary>
        [Required]
        [MaxLength(2000)]
        public string Reason { get; set; } = default!;

        /// <summary>所选数据的关联 id（List 集合）</summary>
        [Required]
        [MinLength(1)]
        public List<string> CorrelationIdList { get; set; } = new();
    }
}
