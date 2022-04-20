using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.BasicData
{
    public class MotorCadeInfoAddDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public Guid Id { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号"), Required(ErrorMessage = "车百路账号不能为空")]
        public string CBLAccount { get; set; }

        /// <summary>
        /// /车百路平台车队ID
        /// </summary>
        public string CBLId { get; set; }
        /// <summary>
        /// 车队名称
        /// </summary>
        [Display(Name = "车队名称"), Required(ErrorMessage = "车队名称不能为空")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Display(Name = "车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 车队联系人电话变更原因
        /// </summary>
        [Display(Name = "车队联系人电话变更原因")]
        public string ReasonChange { get; set; }

        /// <summary>
        /// 车队区域
        /// </summary>
        [Display(Name = "车队区域"), Required(ErrorMessage = "车队区域不能为空")]
        public string MotorCadeArea { get; set; }

        /// <summary>
        /// 车队区域ID
        /// </summary>
        public string MotorCadeAreaId { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }


        /// <summary>
        /// 巡检用户ID
        /// </summary>
        public string XJUserId { get; set; }

        /// <summary>
        /// 是否巡检
        /// </summary>
        public string IsXJ { get; set; }


        /// <summary>
        /// 车数量
        /// </summary>
        public int CarNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称"), Required(ErrorMessage = "客户名称不能为空")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型"), Required(ErrorMessage = "客户类型不能为空")]
        public string UserType { get; set; }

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

        /// <summary>
        /// 车百路账号ID
        /// </summary>
        public string CBLAccountId { get; set; }

        /// <summary>
        /// 油针
        /// </summary>
        public string isneedle { get; set; }

        /// <summary>
        /// 油检车辆
        /// </summary>
        public string yjcar { get; set; }

        /// <summary>
        /// 选择的油检车辆
        /// </summary>
        public string CheckedyjCar { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name ="更新人")]
        public string Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name ="更新时间")]
        public DateTime? UpdateTime { get; set; }
    }
}
