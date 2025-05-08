using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆AddDto
    /// </summary>
    public class CarAbnormalAddDto
    {

        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public Guid Id { get; set; }

        /// <summary>
        /// 终端ID
        /// </summary>
        [Display(Name = "终端ID")]
        public string TerminalID { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Display(Name = "Sim卡号")]
        public string SimID { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        [Display(Name = "是否安排维护")]
        public string IsMaintain { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 所属车队
        /// </summary>
        [Display(Name = "所属车队")]
        public MotorCadeInfoEntity MotorCadeInfo { get; set; }

        /// <summary>
        /// 所属车队ID
        /// </summary>
        [Display(Name = "所属车队ID")]
        public string MotorCadeInfoId { get; set; }

        /// <summary>
        /// 车百路平台车辆ID
        /// </summary>
        [Display(Name = "车百路平台车辆ID")]
        public string CBLId { get; set; }

        /// <summary>
        /// 司机联系电话
        /// </summary>
        [Display(Name = "司机联系电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 是否异常
        /// </summary>
        [Display(Name = "是否异常")]
        public string YNAbnormal { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public DateTime? AbnormalDate { get; set; }

        /// <summary>
        /// 沟通时间
        /// </summary>
        [Display(Name = "沟通时间")]
        public DateTime? Gttime { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public int AbnormalDuration { get; set; }

        /// <summary>
        /// 异常时长单位
        /// </summary>
        [Display(Name = "异常时长单位")]
        public string TimeUnit { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Display(Name = "本次跟进情况")]
        public string FollowUp { get; set; }



        /// <summary>
        /// 前三次维护情况
        /// </summary>
        [Display(Name = "前三次维护情况")]
        public string QThreemaintain { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 月疲劳驾驶次数
        /// </summary>
        [Display(Name = "月疲劳驾驶次数")]
        public int plNum { get; set; }

        /// <summary>
        /// 月超速驾驶次数
        /// </summary>
        [Display(Name = "月超速驾驶次数")]
        public int csNum { get; set; }

        /// <summary>
        /// 下次缴费时间
        /// </summary>
        [Display(Name = "下次缴费时间")]
        public DateTime? NextTimePayDate { get; set; }

        //____________关联主表的字段___________________________

        /// <summary>
        /// 巡检数据ID
        /// </summary>
        public string XJDataID { get; set; }

    }
}
