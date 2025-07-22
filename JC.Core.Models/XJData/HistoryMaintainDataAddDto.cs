using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.XJData
{
    /// <summary>
    /// 历史维护数据AddDto
    /// </summary>
    public class HistoryMaintainDataAddDto
    {
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public Guid Id { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Display(Name = "客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Display(Name = "客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Display(Name = "区域")]
        public string Area { get; set; }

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
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public string CarNumber { get; set; }

        /// <summary>
        /// 司机电话
        /// </summary>
        [Display(Name = "司机电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Display(Name = "异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Display(Name = "异常时间")]
        public DateTime? AbnormalTime { get; set; }

        public string AbnormalTimeString { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Display(Name = "维护日期")]
        public DateTime? MaintainDate { get; set; }

        public string MaintainDateString { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Display(Name = "维护注意事项")]
        public string MaintainMatter { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Display(Name = "故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 维护跟进情况
        /// </summary>
        [Display(Name = "维护跟进情况")]
        public string maintainMess { get; set; }

        /// <summary>
        /// 处理情况
        /// </summary>
        [Display(Name = "处理情况")]
        public string ProcessMess { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Display(Name = "责任人")]
        public string DutyMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public string WorkMan1 { get; set; }

        /// <summary>
        /// 是否签名
        /// </summary>
        [Display(Name = "是否签名")]
        public string IsSign { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Display(Name = "备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// MaintainDataID
        /// </summary>
        [Display(Name = "MaintainDataID")]
        public string MaintainData_ID { get; set; }

        //------------------2020-10-29-----------------------
        /// <summary>
        /// 技术建议
        /// </summary>
        [Display(Name = "技术建议")]
        public string TechnicalProposal { get; set; }

        /// <summary>
        /// 是否更换配件
        /// </summary>
        [Display(Name = "是否更换配件")]
        public string YNReplacementParts { get; set; }

        /// <summary>
        /// 配件信息
        /// </summary>
        [Display(Name = "配件信息")]
        public string PartsInfo { get; set; }

        /// <summary>
        /// 设备种类
        /// </summary>
        [Display(Name = "设备种类")]
        public string SBType { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Display(Name = "设备型号")]
        public string SBTmodel { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Display(Name = "设备类型")]
        public string SBLX { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Display(Name = "Sim卡号")]
        public string SimNumber { get; set; }

        /// <summary>
        /// 录单人
        /// </summary>
        [Display(Name = "录单人")]
        public string Recorder { get; set; }

        /// <summary>
        /// 录单时间
        /// </summary>
        [Display(Name = "录单时间")]
        public string RecorderTime { get; set; }

        /// <summary>
        /// 维护心得
        /// </summary>
        [Display(Name = "维护心得")]
        public string ShareMess { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Display(Name = "数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 第三方监控id
        /// </summary>
        [Display(Name = "第三方监控id")]
        public string ThirdPartyMonitorId { get; set; }

        /// <summary>
        /// 是否计算提成
        /// </summary>
        [Display(Name = "是否计算提成")]
        public int IsComputeCommission { get; set; }

        /// <summary>
        /// 不计算提成原因
        /// </summary>
        [Display(Name = "不计算提成原因")]
        public string NotComputeCommissionReason { get; set; }

        /// <summary>
        /// 技服短信通知电话
        /// </summary>
        [Display(Name = "技服短信通知电话")]
        public string TechnicalServiceSmsNoticeTelephone { get; set; }

        /// <summary>
        /// 协调是否短信通知
        /// </summary>
        [Display(Name = "协调是否短信通知")]
        public int CoordinateIsSmsNotice { get; set; }

        /// <summary>
        /// 协调短信通知电话
        /// </summary>
        [Display(Name = "协调短信通知电话")]
        public string CoordinateSmsNoticeTelephone { get; set; }

    }
}
