using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆
    /// </summary>
    public class CarAbnormalDto
    {

        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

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
        /// 所属客户车百路ID
        /// </summary>
        [Display(Name = "所属客户车百路ID")]
        public string CUSTOMER_ID { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CUSTOMER_NAME { get; set; }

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
        public string AbnormalDateString { get; set; }

        /// <summary>
        /// 沟通时间
        /// </summary>
        [Display(Name = "沟通时间")]
        public DateTime? Gttime { get; set; }
        public string GttimeString { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public int AbnormalDuration { get; set; }

        public string AbnormalDurationString { get; set; }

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

        //前三次维护情况显示优化
        public string QThreemaintainText { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string FaultDescription { get; set; }

        /// <summary>
        /// 本次联系人
        /// </summary>
        [Display(Name = "本次联系人")]
        public string ThisContact { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Display(Name = "联系人电话")]
        public string thisDriverTel { get; set; }

        /// <summary>
        /// 沟通情况
        /// </summary>
        [Display(Name = "沟通情况")]
        public string CommunicationSituation { get; set; }

        /// <summary>
        /// 巡检停止天数
        /// </summary>
        [Display(Name = "巡检停止天数")]
        public string XJStopDays { get; set; }

        /// <summary>
        /// 是否需要维护
        /// </summary>
        [Display(Name = "是否需要维护")]
        public string IsFollow { get; set; }

        /// <summary>
        /// 维护区域
        /// </summary>
        [Display(Name = "维护区域")]
        public string Area { get; set; }

        /// <summary>
        /// 维护级别
        /// </summary>
        [Display(Name = "维护级别")]
        public string Maintainlevel { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Display(Name = "维护注意事项")]
        public string MaintainCarefulMatter { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Display(Name = "责任人")]
        public string PersonLiable { get; set; }

        /// <summary>
        /// 技服1
        /// </summary>
        [Display(Name = "技服1")]
        public string JFOne { get; set; }

        /// <summary>
        /// 技服2
        /// </summary>
        [Display(Name = "技服2")]
        public string JFTwo { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public DateTime? MaintainDate { get; set; }

        public string MaintainDateString { get; set; }

        //____________MotorCadeInfo车队字段________________________
        /// <summary>
        /// 业务负责人
        /// </summary>
        [Display(Name = "业务负责人")]
        public string Business { get; set; }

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

        //____________关联主表的字段___________________________

        /// <summary>
        /// 巡检数据ID
        /// </summary>
        public string XJDataID { get; set; }


        /// <summary>
        /// 车辆异常表中是否存在
        /// </summary>
        public int IscarAbnormal { get; set; }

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

    }
}
