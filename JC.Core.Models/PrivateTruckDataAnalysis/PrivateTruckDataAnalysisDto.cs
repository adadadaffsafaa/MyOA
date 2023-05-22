using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.PrivateTruckDataAnalysis
{
    /// <summary>
    /// 个人货车数据分析首页Dto
    /// </summary>
    public class PrivateTruckDataAnalysisDto
    {
        /// <summary>
        /// 月份
        /// </summary>
        [Display(Name = "月份")]
        public int Month { get; set; }

        /// <summary>
        /// 前几年
        /// </summary>
        [Display(Name = "前几年")]
        public int FrontFewYear { get; set; }

        /// <summary>
        /// 是否点击下次跟进时间
        /// </summary>
        [Display(Name = "是否点击下次跟进时间")]
        public bool IsOnNextTimePayDate { get; set; }

        /// <summary>
        /// 年份+待跟进数量
        /// </summary>
        [Display(Name = "年份+待跟进数量")]
        public String YearAwaitFollowUpCount { get; set; }

        /// <summary>
        /// 待跟进数量
        /// </summary>
        [Display(Name = "待跟进数量")]
        public int AwaitFollowUpCount { get; set; }

        /// <summary>
        /// 已跟进数量
        /// </summary>
        [Display(Name = "已跟进数量")]
        public int AlreadyFollowUpCount { get; set; }

        /// <summary>
        /// 退网数量
        /// </summary>
        [Display(Name = "退网数量")]
        public int ExitWebCount { get; set; }

        /// <summary>
        /// 报废数量
        /// </summary>
        [Display(Name = "报废数量")]
        public int ScrapCount { get; set; }

        /// <summary>
        /// 暂停数量
        /// </summary>
        [Display(Name = "暂停数量")]
        public int SuspendedCount { get; set; }

        /// <summary>
        /// 转卖数量
        /// </summary>
        [Display(Name = "转卖数量")]
        public int ResaleCount { get; set; }

        /// <summary>
        /// 续费数量
        /// </summary>
        [Display(Name = "续费数量")]
        public int RenewalCount { get; set; }

        /// <summary>
        /// 保险数量
        /// </summary>
        [Display(Name = "保险数量")]
        public int InSuranceCount { get; set; }

        /// <summary>
        /// 过户数量
        /// </summary>
        [Display(Name = "过户数量")]
        public int TransferCount { get; set; }

        /// <summary>
        /// 年审数量
        /// </summary>
        [Display(Name = "年审数量")]
        public int AnnualAuditCount { get; set; }

        /// <summary>
        /// 年检数量
        /// </summary>
        [Display(Name = "年检数量")]
        public int AnnualDetectionCount { get; set; }

        /// <summary>
        /// 从业资格证数量
        /// </summary>
        [Display(Name = "从业资格证数量")]
        public int QualificationCount { get; set; }

        /// <summary>
        /// 工商营业执照数量
        /// </summary>
        [Display(Name = "工商营业执照数量")]
        public int BusinessLicenseCount { get; set; }
    }
}
