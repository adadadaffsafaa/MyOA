
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 巡检用户模型
    /// </summary>
    public class XJUserDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string UserType { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号")]
        public string CBLAccount { get; set; }


        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 老板电话变更原因
        /// </summary>
        [Display(Name = "老板电话更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别"), Required(ErrorMessage = "客户级别不能为空")]
        public string CostomerTypeName { get; set; }

        /// <summary>
        /// 客户级别ID
        /// </summary>
        [Display(Name = "客户级别"), Required(ErrorMessage = "客户级别不能为空")]
        public string CostomerTypeId { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
        [Display(Name = "服务标准"), Required(ErrorMessage = "服务标准不能为空")]
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        [Display(Name = "截止时间")]
        public DateTime? EndDate { get; set; }
        public string EndDatestring { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 车辆总数
        /// </summary>
        public int CarSum { get; set; }

        /// <summary>
        /// 车队所在区域
        /// </summary>
        public string MotorCadeArea { get; set; }

        /// <summary>
        /// 车百路Id
        /// </summary>
        public string CBLId { get; set; }

     
        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 用户类型（油检用户==1,巡检用户==0）
        /// </summary>
        [Display(Name = "用户类型")]
        public int Typenum { get; set; }


        /// <summary>
        /// 沟通天数
        /// </summary>
        [Display(Name = "沟通天数")]
        public int CommunicateDays { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        [Display(Name = "维护天数")]
        public int MaintainDays { get; set; }

        /// <summary>
        /// 巡检模式
        /// </summary>
        [Display(Name = "巡检模式")]
        public string XJModel { get; set; }

    }
}
