using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.YjCar
{

    public class OilAbnormalDto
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
        /// 
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 终端ID
        /// </summary>
        [Display(Name = "终端ID")]
        public string SimId { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string OwnNo { get; set; }

        /// <summary>
        /// 异常油量
        /// </summary> 
        [Display(Name = "异常油量")]
        public decimal OilUnusual { get; set; }

        /// <summary>
        /// 车队Id
        /// </summary>
        [Display(Name = "车队Id")]
        public string MotorCadeInfoId { get; set; }

        /// <summary>
        /// 车队名
        /// </summary>
        [Display(Name = "车队名")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队电话
        /// </summary>
        [Display(Name = "车队电话")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Display(Name = "车队联系人")]
        public string MotorCadeContacts { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Display(Name = "老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 地点
        /// </summary>
        [Display(Name = "地点")]
        public string Site { get; set; }

        /// <summary>
        /// 异常开始时间
        /// </summary>
        [Display(Name = "异常开始时间")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 异常开始时间
        /// </summary>
        [Display(Name = "异常开始时间")]
        public string StartTimestring { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Display(Name = "时间")]
        public string Time { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        [Display(Name = "登录名")]
        public string UserLogin { get; set; }

        /// <summary>
        /// 沟通情况
        /// </summary>
        [Display(Name = "沟通情况"), Required(ErrorMessage = "沟通情况不能为空")]
        public string Reply { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态")]
        public int HandleType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Display(Name = "处理状态")]
        public string HandleTypestring { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [Display(Name = "经度")]
        public decimal Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [Display(Name = "纬度")]
        public decimal Latitude { get; set; }

        /// <summary>
        /// 经纬度
        /// </summary>
        [Display(Name = "经纬度")]
        public string LonAddLat { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string Type { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string Typestring { get; set; }

        /// <summary>
        /// 上次油量
        /// </summary>
        [Display(Name = "上次油量")]
        public decimal OilLast { get; set; }

        /// <summary>
        /// 异常结束时间
        /// </summary>
        [Display(Name = "异常结束时间")]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 异常结束时间
        /// </summary>
        [Display(Name = "异常结束时间")]
        public string EndTimestring { get; set; }

        /// <summary>
        /// 异常时长
        /// </summary>
        [Display(Name = "异常时长")]
        public string AbnormalDuration { get; set; }

        /// <summary>
        /// 是否处理
        /// </summary>
        [Display(Name = "是否处理")]
        public bool IsHandle { get; set; }

        public string IsHandlestring { get; set; }

        public string Unnum { get; set; }


        [Display(Name = "联系电话")]
        public string Bossphone { get; set; }

        [Display(Name = "处理时间")]
        public DateTime DisposeData { get; set; }

        [Display(Name = "处理人")]
        public string Disposer { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Region { get; set; }

        /// <summary>
        /// 具体位置
        /// </summary>
        [Display(Name = "具体位置")]
        public string Position { get; set; }

        /// <summary>
        /// 是否需要维护
        /// </summary>
        [Display(Name = "是否需要维护")]
        public string IsMaintain { get; set; }

        /// <summary>
        /// 移出油检时间
        /// </summary>
        [Display(Name = "移出油检时间")]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 巡检停止天数
        /// </summary>
        [Display(Name = "巡检停止天数")]
        public int Days { get; set; }

        /// <summary>
        /// 沟通情况
        /// </summary>
        [Display(Name = "沟通情况")]
        public string CommSituation { get; set; }


        /// <summary>
        ///客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string Customername { get; set; }

        /// <summary>
        /// 前三次维护情况
        /// </summary>
        [Display(Name = "前三次维护情况")]
        public string QThreemaintain { get; set; }

        /// <summary>
        /// 近三次油针故障情况
        /// </summary>
        [Display(Name = "近三次油针故障情况")]
        public string FollowUp { get; set; }

        /// <summary>
        /// 本次联系人
        /// </summary>
        [Display(Name = "本次联系人")]
        public string ThisContact { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string thisDriverTel { get; set; }

        /// <summary>
        /// 是否需要维护
        /// </summary>
        [Display(Name = "是否需要维护")]
        public string IsFollow { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public DateTime? MaintainDate { get; set; }

        public string MaintainDatestring { get; set; }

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
        /// 客户ID
        /// </summary>
        [Display(Name = "客户ID")]
        public string CUSTOMER_ID { get; set; }

        /// <summary>
        /// 车辆异常表中是否存在
        /// </summary>
        public int IscarAbnormal { get; set; }

        /// <summary>
        /// TerminalID
        /// </summary>
        public string TerminalID { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        public string DriverTel { get; set; }

        public string UserID { get; set; }

        /// <summary>
        /// 星期
        /// </summary>
        public string Week { get; set; }

        /// <summary>
        /// 处理人
        /// </summary>
        [Description("处理人")]
        public string Updater { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        [Description("处理时间")]
        public string UpdateTimestring { get; set; }

        /// <summary>
        /// 故障类型
        /// </summary>
        [Description("故障类型")]
        public string FaultType { get; set; }

        /// <summary>
        /// 是否继续使用
        /// 当油检任务下个周期执行时
        /// 这条油检异常数据是否应该继续被使用
        /// 只要数据是属于异常的，这里为true，反之则false
        /// false 为不继续使用  true为继续使用
        /// </summary>
        [Description("是否继续使用")]
        public bool IsContinueUse { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Description("创建时间")]
        public DateTime CreateDateTime { get; set; }
    }
}