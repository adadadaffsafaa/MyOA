using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.AppDto
{
    //钉钉安装管理Dto
    public class AppInstallManageDto
    {
        // <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"), Required]
        public string Costomerunit { get; set; }

        // <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话"), Required]
        public string ContactTel { get; set; }

        // <summary>
        /// 客户名字
        /// </summary>
        [Display(Name = "客户名字"), Required]
        public string CostomerName { get; set; }

        // <summary>
        /// 计划安装时间字符串
        /// </summary>
        [Display(Name = "计划安装时间字符串"), Required]
        public string PlannedInstallationTimeString { get; set; }

        // <summary>
        /// 显示车的计划安装数、派单数、安装数
        /// </summary>
        [Display(Name = "显示车的计划安装数、派单数、安装数"), Required]
        public string Carsdetailext { get; set; }

        // <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号"), Required]
        public string CarNum { get; set; }

        // <summary>
        /// 协调派单时间字符串
        /// </summary>
        [Display(Name = "协调派单时间字符串"), Required]
        public string XTDistributeLeafletsTimeString { get; set; }

        // <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人"), Required]
        public string Bussiness { get; set; }

        // <summary>
        /// 业务负责人Id
        /// </summary>
        [Display(Name = "业务负责人Id"), Required]
        public string BussinessId { get; set; }

        // <summary>
        /// 安装区域
        /// </summary>
        [Display(Name = "安装区域"), Required]
        public string InstallLevelRegion { get; set; }

        // <summary>
        /// 安装时间字符串
        /// </summary>
        [Display(Name = "安装时间字符串"), Required]
        public string InstallTimeString { get; set; }

        // <summary>
        /// 异常时间字符串
        /// </summary>
        [Display(Name = "异常时间字符串"), Required]
        public string AbnormaltimeString { get; set; }

        // <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话"), Required]
        public string ThisDriverTel { get; set; }

        // <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人"), Required]
        public string ThisContact { get; set; }

        // <summary>
        /// 安装车辆数
        /// </summary>
        [Display(Name = "安装车辆数"), Required]
        public int InstallCarNum { get; set; }

    }
}
