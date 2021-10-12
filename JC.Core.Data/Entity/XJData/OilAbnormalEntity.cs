using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 油检异常表
    /// </summary>
    [Description("油检异常表")]
    public class OilAbnormalEntity : BaseEntity
    {
        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Description("异常时长")]
        public string AbnormalDate { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string Business { get; set; }

        /// <summary>
        /// 车队表ID
        /// </summary>
        [Description("车队表ID")]
        public string MtorCadeInfo_ID { get; set; }

        /// <summary>
        /// 终端ID
        /// </summary>
        [Description("终端ID")]
        public string SimId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string OwnNo { get; set; }

        /// <summary>
        /// 异常油量
        /// </summary>
        [Description("异常油量")]
        public decimal OilUnusual { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        [Description("车队名")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        public string Region { get; set; }

        /// <summary>
        /// 回复
        /// </summary>
        [Description("回复")]
        public string Reply { get; set; }

        /// <summary>
        /// 处理状态
        /// 0、未处理  1、正在维护  2、已处理
        /// </summary>
        [Description("处理状态")]
        public int HandleType { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Description("时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        [Description("登录名")]
        public string UserLogin { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Description("处理人")]
        public string Disposer { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Description("联系电话")]
        public string Bossphone { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [Description("经度")]
        public decimal Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Description("纬度")]
        public decimal Latitude { get; set; }


        /// <summary>
        /// 上次时间
        /// </summary>
        [Description("上次时间")]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Description("处理时间")]
        public DateTime DisposeData { get; set; }

        /// <summary>
        /// 是否处理
        /// </summary>
        [Description("是否处理")]
        public bool IsHandle { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 异常类型
        /// 1、0Ω  2、车跑直线  3、油量下降  4、油量上升  5、曲线凌乱
        /// </summary>
        [Description("异常类型")]
        public string Type { get; set; }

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
        /// 是否需要维护
        /// </summary>
        [Description("是否需要维护")]
        public string IsFollow { get; set; }

        /// <summary>
        /// 是否安排维护
        /// </summary>
        [Description("是否安排维护")]
        public string IsMaintain { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Description("维护日期")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 维护区域
        /// </summary>
        [Description("维护区域")]
        public string Area { get; set; }

        /// <summary>
        /// 维护级别
        /// </summary>
        [Description("维护级别")]
        public string Maintainlevel { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Description("维护注意事项")]
        public string MaintainCarefulMatter { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Description("责任人")]
        public string PersonLiable { get; set; }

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
        /// 沟通时间
        /// </summary>
        [Description("沟通时间")]
        public DateTime? Gttime { get; set; }

        /// <summary>
        /// 是否继续使用
        /// 当油检任务下个周期执行时
        /// 这条油检异常数据是否应该继续被使用
        /// 只要数据是属于异常的，这里为true，反之则false
        /// false 为不继续使用  true为继续使用
        /// </summary>
        [Description("是否继续使用")]
        public bool IsContinueUse { get; set; }
    }
}
