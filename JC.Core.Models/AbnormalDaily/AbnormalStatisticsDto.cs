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
        /// 总安装已派单未完成异常数
        /// </summary>
        [Display(Name = "总安装已派单未完成异常数")]
        public int TotalInstallDispatched { get; set; }

        /// <summary>
        /// 总安装未派单异常数
        /// </summary>
        [Display(Name = "总安装未派单异常数")]
        public int TotalInstallNotDispatched { get; set; }

        /// <summary>
        /// 总安装未响应异常数
        /// </summary>
        [Display(Name = "总安装未响应异常数")]
        public int TotalInstallNoResponse { get; set; }

        /// <summary>
        /// 总维护已派单未完成异常数
        /// </summary>
        [Display(Name = "总维护已派单未完成异常数")]
        public int TotalMaintainDispatched { get; set; }

        /// <summary>
        /// 总维护未派单异常数
        /// </summary>
        [Display(Name = "总维护未派单异常数")]
        public int TotalMaintainNotDispatched { get; set; }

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
        /// 预警级别1安装已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别1安装已派单未完成异常数")]
        public int Level1InstallDispatched { get; set; }

        /// <summary>
        /// 预警级别1安装未派单异常数
        /// </summary>
        [Display(Name = "预警级别1安装未派单异常数")]
        public int Level1InstallNotDispatched { get; set; }

        /// <summary>
        /// 预警级别1安装未响应异常数
        /// </summary>
        [Display(Name = "预警级别1安装未响应异常数")]
        public int Level1InstallNoResponse { get; set; }

        /// <summary>
        /// 预警级别1维护已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别1维护已派单未完成异常数")]
        public int Level1MaintainDispatched { get; set; }

        /// <summary>
        /// 预警级别1维护未派单异常数
        /// </summary>
        [Display(Name = "预警级别1维护未派单异常数")]
        public int Level1MaintainNotDispatched { get; set; }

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
        /// 预警级别2安装已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别2安装已派单未完成异常数")]
        public int Level2InstallDispatched { get; set; }

        /// <summary>
        /// 预警级别2安装未派单异常数
        /// </summary>
        [Display(Name = "预警级别2安装未派单异常数")]
        public int Level2InstallNotDispatched { get; set; }


        /// <summary>
        /// 预警级别2安装未响应异常数
        /// </summary>
        [Display(Name = "预警级别2安装未响应异常数")]
        public int Level2InstallNoResponse { get; set; }

        /// <summary>
        /// 预警级别2维护已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别2维护已派单未完成异常数")]
        public int Level2MaintainDispatched { get; set; }

        /// <summary>
        /// 预警级别2维护未派单异常数
        /// </summary>
        [Display(Name = "预警级别2维护未派单异常数")]
        public int Level2MaintainNotDispatched { get; set; }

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

        /// <summary>
        /// 预警级别3安装已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别3安装已派单未完成异常数")]
        public int Level3InstallDispatched { get; set; }

        /// <summary>
        /// 预警级别3安装未派单异常数
        /// </summary>
        [Display(Name = "预警级别3安装未派单异常数")]
        public int Level3InstallNotDispatched { get; set; }

        /// <summary>
        /// 预警级别3安装未响应异常数
        /// </summary>
        [Display(Name = "预警级别3安装未响应异常数")]
        public int Level3InstallNoResponse { get; set; }

        /// <summary>
        /// 预警级别3维护已派单未完成异常数
        /// </summary>
        [Display(Name = "预警级别3维护已派单未完成异常数")]
        public int Level3MaintainDispatched { get; set; }

        /// <summary>
        /// 预警级别3维护未派单异常数
        /// </summary>
        [Display(Name = "预警级别3维护未派单异常数")]
        public int Level3MaintainNotDispatched { get; set; }
    }
}


