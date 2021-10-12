
using System.ComponentModel.DataAnnotations;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Extentions;
using System;

namespace JC.Core.Models
{
    /// <summary>
    /// 巡检车辆数据模型
    /// </summary>
    public class XJCarDataDto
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
        /// 车百路账号
        /// </summary>
        [Display(Name = "车百路账号")]
        public string LoginName { get; set; }

       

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
        /// 车队联系人
        /// </summary>
        [Display(Name = "车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Bussiness { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        [Display(Name = "司机电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 是否异常
        /// </summary>
        [Display(Name = "是否异常")]
        public string NormalFlg { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public string AbnormalTime { get; set; }


        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public string AbnormalDate { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Display(Name = "本次跟进情况")]
        public string FollowUp { get; set; }

        /// <summary>
        /// 前三次维护情况
        /// </summary>
        [Display(Name = "前三次维护情况")]
        public string Q3maintain { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

    }
}
