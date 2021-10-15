
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 巡检数据模型
    /// </summary>
    public class XJDataDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string CBLId { get; set; }

        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string MotorCadeid { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号")]
        public string LoginName { get; set; }

        /// <summary>
        /// 上次协调巡检时间
        /// </summary>
        [Display(Name = "上次协调巡检时间")]
        public string XJDate { get; set; }

        /// <summary>
        /// 沟通时间
        /// </summary>
        [Display(Name = "沟通时间")]
        public DateTime? Gttime { get; set; }

        public string Gttimestring { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Area { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 总车辆数
        /// </summary>
        [Display(Name = "总车辆数")]
        public long SumNum { get; set; }

        /// <summary>
        /// 需要维护车辆数
        /// </summary>
        [Display(Name = "需要维护车辆数")]
        public int CarNum { get; set; }

        /// <summary>
        /// 正常车辆数
        /// </summary>
        [Display(Name = "正常车辆数")]
        public long NormalNum { get; set; }

        /// <summary>
        /// 异常车辆数
        /// </summary>
        [Display(Name = "异常车辆数")]
        public long AbnormalNum { get; set; }

        /// <summary>
        /// 已处理车辆数
        /// </summary>
        [Display(Name = "未处理车辆数")]
        public long ProcessNum { get; set; }

        /// <summary>
        /// 未维护车辆数
        /// </summary>
        [Display(Name = "未维护车辆数")]
        public long NomaintainNum { get; set; }


        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 所属巡检区域
        /// </summary>
        [Display(Name = "所属巡检区域")]
        public string XJAreaName { get; set; }

        /// <summary>
        /// 所属技服区域
        /// </summary>
        [Display(Name = "所属技服区域")]
        public string JFAreaName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 是否超期
        /// </summary>
        [Display(Name = "是否超期")]
        public string OverdueState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateDateTime { get; set; }

    }
}
