using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AbnormalDaily
{
    /// <summary>
    /// 异常统计DTO
    /// </summary>
    [Display(Name = "异常统计DTO")]
    public class AbnormalStatisticsDto
    {
        /// <summary>
        /// 总异常数
        /// </summary>
        [Display(Name = "总异常数")]
        public int TotalCount { get; set; }

        /// <summary>
        /// 总安装异常数
        /// </summary>
        [Display(Name = "总安装异常数")]
        public int TotalInstallAbnormal { get; set; }

        /// <summary>
        /// 总维护异常数
        /// </summary>
        [Display(Name = "总维护异常数")]
        public int TotalMaintainAbnormal { get; set; }

        /// <summary>
        /// 总已派单未完成异常数
        /// </summary>
        [Display(Name = "总已派单未完成异常数")]
        public int TotalDispatched { get; set; }

        /// <summary>
        /// 总未派单异常数
        /// </summary>
        [Display(Name = "总未派单异常数")]
        public int TotalNotDispatched { get; set; }

        /// <summary>
        /// 预警级别1数量
        /// </summary>
        [Display(Name = "预警级别1数量")]
        public int Level1Count { get; set; }

        /// <summary>
        /// 预警级别1安装异常数
        /// </summary>
        [Display(Name = "预警级别1安装异常数")]
        public int Level1InstallAbnormal { get; set; }

        /// <summary>
        /// 预警级别1维护异常数
        /// </summary>
        [Display(Name = "预警级别1维护异常数")]
        public int Level1MaintainAbnormal { get; set; }

        /// <summary>
        /// 预警级别1已派单未完成异常数
        /// </summary>
        [Display(Name = " 预警级别1已派单未完成异常数")]
        public int Level1Dispatched { get; set; }

        /// <summary>
        /// 预警级别1未派单异常数
        /// </summary>
        [Display(Name = " 预警级别1未派单异常数")]
        public int Level1NotDispatched { get; set; }

        /// <summary>
        /// 预警级别2数量
        /// </summary>
        [Display(Name = "预警级别2数量")]
        public int Level2Count { get; set; }

        /// <summary>
        /// 预警级别2安装异常数
        /// </summary>
        [Display(Name = "预警级别2安装异常数")]
        public int Level2InstallAbnormal { get; set; }

        /// <summary>
        /// 预警级别2维护异常数
        /// </summary>
        [Display(Name = "预警级别2维护异常数")]
        public int Level2MaintainAbnormal { get; set; }

        /// <summary>
        /// 预警级别2已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别2已派单未完成异常数")]
        public int Level2Dispatched { get; set; }

        /// <summary>
        /// 预警级别2未派单异常数
        /// </summary>
        [Display(Name = "预警级别2未派单异常数")]
        public int Level2NotDispatched { get; set; }

        /// <summary>
        /// 预警级别3数量
        /// </summary>
        [Display(Name = "预警级别3数量")]
        public int Level3Count { get; set; }

        /// <summary>
        /// 预警级别3安装异常数
        /// </summary>
        [Display(Name = "预警级别3安装异常数")]
        public int Level3InstallAbnormal { get; set; }

        /// <summary>
        /// 预警级别3维护异常数
        /// </summary>
        [Display(Name = "预警级别3维护异常数")]
        public int Level3MaintainAbnormal { get; set; }

        /// <summary>
        /// 预警级别3已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别3已派单未完成异常数")]
        public int Level3Dispatched { get; set; }

        /// <summary>
        /// 预警级别3未派单异常数
        /// </summary>
        [Display(Name = "预警级别3未派单异常数")]
        public int Level3NotDispatched { get; set; }
    }
}


