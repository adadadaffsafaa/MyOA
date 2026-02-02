using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 首页异常汇总DTO
    /// </summary>
    [Display(Name = "异常汇总DTO")]
    public class AbnormalSummaryDto
    {
        /// <summary>
        /// 安装异常数
        /// </summary>
        [Display(Name = "安装异常")]
        public int InstallCount { get; set; }

        /// <summary>
        /// 维护异常数
        /// </summary>
        [Display(Name = "维护异常")]
        public int MaintainCount { get; set; }

        /// <summary>
        /// 未派单异常数
        /// </summary>
        [Display(Name = "未派单")]
        public int UnassignedCount { get; set; }

        /// <summary>
        /// 已派单异常数
        /// </summary>
        [Display(Name = "已派单")]
        public int AssignedCount { get; set; }
    }
}



