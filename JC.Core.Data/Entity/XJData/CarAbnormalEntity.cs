using JC.Core.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 账号下车队的异常车辆
    /// </summary>
    [Description("正常异常车辆信息")]
    public class CarAbnormalEntity : BaseEntity
    {
        /// <summary>
        /// 终端ID
        /// </summary>
        [Description("终端ID")]
        public string TerminalID { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string SimID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }


        /// <summary>
        /// 是否安排维护
        /// </summary>
        [Description("是否安排维护")]
        public string IsMaintain { get; set; }

        /// <summary>
        /// 所属车队
        /// </summary>
        public MotorCadeInfoEntity MotorCadeInfo { get; set; }

        /// <summary>
        /// 所属车队ID
        /// </summary>
        public string MotorCadeInfoId { get; set; }

        /// <summary>
        /// 车百路平台车辆ID
        /// </summary>
        public string CBLId { get; set; }

        /// <summary>
        /// 司机联系电话
        /// </summary>
        [Description("司机联系电话")]
        public string DriverTel { get; set; }



        /// <summary>
        /// 是否异常
        /// </summary>
        [Description("是否异常")]
        public string YNAbnormal { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Description("异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Description("异常时间")]
        public DateTime? AbnormalDate { get; set; }

        /// <summary>
        /// 沟通时间
        /// </summary>
        [Description("沟通时间")]
        public DateTime? Gttime { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Description("异常时长")]
        public int AbnormalDuration { get; set; }

        /// <summary>
        /// 异常时长单位
        /// </summary>
        [Description("异常时长单位")]
        public string TimeUnit { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        [Description("本次跟进情况")]
        public string FollowUp { get; set; }

        /// <summary>
        /// 前三次维护情况
        /// </summary>
        [Description("前三次维护情况")]
        public string QThreemaintain { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Description("故障描述")]
        public string FaultDescription  { get; set; }

        /// <summary>
        /// 本次联系人
        /// </summary>
        [Description("本次联系人")]
        public string ThisContact { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string thisDriverTel { get; set; }

        /// <summary>
        /// 沟通情况
        /// </summary>
        [Description("沟通情况")]
        public string CommunicationSituation { get; set; }

        /// <summary>
        /// 巡检停止天数
        /// </summary>
        [Description("巡检停止天数")]
        public string XJStopDays { get; set; }

        /// <summary>
        /// 是否需要维护
        /// </summary>
        [Description("是否需要维护")]
        public string IsFollow { get; set; }

        /// <summary>
        /// 维护区域
        /// </summary>
        [Description("维护区域")]
        public string Area { get; set; }

        /// <summary>
        /// 维护级别
        /// </summary>
        [Description("维护级别")]
        public string Maintainlevel{ get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Description("维护注意事项")]
        public string MaintainCarefulMatter { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Description("责任人")]
        public string PersonLiable  { get; set; }

        /// <summary>
        /// 技服1
        /// </summary>
        [Description("技服1")]
        public string JFOne { get; set; }

        /// <summary>
        /// 技服2
        /// </summary>
        [Description("技服2")]
        public string JFTwo { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Description("维护日期")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 月疲劳驾驶次数
        /// </summary>
        [Description("月疲劳驾驶次数")]
        public int plNum {  get; set; }

        /// <summary>
        /// 月超速驾驶次数
        /// </summary>
        [Description("月超速驾驶次数")]
        public int csNum { get; set; }


        //____________关联主表的字段___________________________

        /// <summary>
        /// 巡检数据ID
        /// </summary>
        public string XJDataID { get; set; }

        //_____________关联的表________________________
        /// <summary>
        /// 巡检数据表关联：主
        /// </summary>
        [Description("巡检数据")]
        public virtual XJDataEntity XJData { get; set; }

    }
}
