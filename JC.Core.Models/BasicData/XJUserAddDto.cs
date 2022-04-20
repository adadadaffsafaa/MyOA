using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 巡检用户DTO
    /// </summary>
    public class XJUserAddDto
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"),Required(ErrorMessage ="客户名称不能为空")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
 //       [Display(Name ="客户类型"),Required(ErrorMessage = "客户类型不能为空")]
        [Display(Name = "客户类型")]

        public string UserType { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号"), Required(ErrorMessage = "车百路账号不能为空")]
        [Remote("VerifyAccount", "XJUser", ErrorMessage = "用户已经存在")]
        public string CBLAccount { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
//        [Display(Name = "客户级别"), Required(ErrorMessage = "客户级别不能为空")]
        [Display(Name = "客户级别")]
        public string CostomerTypeName { get; set; }

        /// <summary>
        /// 客户级别ID
        /// </summary>
 //       [Display(Name = "客户级别"), Required(ErrorMessage = "客户级别不能为空")]
        [Display(Name = "客户级别")]
        public string CostomerTypeId { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
  //      [Display(Name = "服务标准"), Required(ErrorMessage = "服务标准不能为空")]
        [Display(Name = "服务标准")]

        public string ServiceStandard { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        [Display(Name = "截止时间")]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 车百路Id
        /// </summary>
        public string CBLId { get; set; }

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


        public string AddId { get; set; }

        /// <summary>
        /// 巡检模式
        /// </summary>
        [Display(Name = "巡检模式")]
        public string XJModel { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

    }
}
