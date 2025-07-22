using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 历史巡检数据-实体
    /// </summary>
    [Description("历史巡检信息")]
    public class HistoryMaintainDataEntity : BaseEntity
    {
        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CostomerName { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Description("客户类型")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string CostomerLevel { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [Description("区域")]
        public string Area { get; set; }

        /// <summary>
        /// 车队名称
        /// </summary>
        [Description("车队名称")]
        public string MotorCadeName { get; set; }

        /// <summary>
        /// 车队联系人
        /// </summary>
        [Description("车队联系人")]
        public string MotorCadeTel { get; set; }

        /// <summary>
        /// 老板电话
        /// </summary>
        [Description("老板电话")]
        public string BossTel { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        [Description("业务负责人")]
        public string Bussiness { get; set; }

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
        /// 司机电话
        /// </summary>
        [Description("司机电话")]
        public string DriverTel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        [Description("异常类型")]
        public string AbnormalType { get; set; }

        /// <summary>
        /// 异常时间
        /// </summary>
        [Description("异常时间")]
        public DateTime? AbnormalTime { get; set; }

        /// <summary>
        /// 维护日期
        /// </summary>
        [Description("维护日期")]
        public DateTime? MaintainDate { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        [Description("维护注意事项")]
        public string MaintainMatter { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        [Description("故障描述")]
        public string troubleMess { get; set; }

        /// <summary>
        /// 维护跟进情况
        /// </summary>
        [Description("维护跟进情况")]
        public string maintainMess { get; set; }

        /// <summary>
        /// 处理情况
        /// </summary>
        [Description("处理情况")]
        public string ProcessMess { get; set; }

        /// <summary>
        /// 责任人
        /// </summary>
        [Description("责任人")]
        public string DutyMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Description("技服")]
        public string WorkMan { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Description("技服")]
        public string WorkMan1 { get; set; }

        /// <summary>
        /// 是否签名
        /// </summary>
        [Description("是否签名")]
        public string IsSign { get; set; }


        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// MaintainDataID
        /// </summary>
        [Description("MaintainDataID")]
        public string MaintainData_ID { get; set; }


        //------------------2020-10-29-----------------------
        /// <summary>
        /// 技术建议
        /// </summary>
        [Description("技术建议")]
        public string TechnicalProposal { get; set; }

        /// <summary>
        /// 是否更换配件
        /// </summary>
        [Description("是否更换配件")]
        public string YNReplacementParts { get; set; }

        /// <summary>
        /// 配件信息
        /// </summary>
        [Description("配件信息")]
        public string PartsInfo { get; set; }

        /// <summary>
        /// 设备种类
        /// </summary>
        [Description("设备种类")]
        public string SBType { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Description("设备型号")]
        public string SBTmodel { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Description("设备类型")]
        public string SBLX { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string SimNumber { get; set; }

        /// <summary>
        /// 录单人
        /// </summary>
        [Description("录单人")]
        public string Recorder { get; set; }

        /// <summary>
        /// 录单时间
        /// </summary>
        [Description("录单时间")]
        public string RecorderTime { get; set; }

        /// <summary>
        /// 维护心得
        /// </summary>
        [Description("维护心得")]
        public string ShareMess { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

        /// <summary>
        /// 第三方监控id
        /// </summary>
        [Description("第三方监控id")]
        public string ThirdPartyMonitorId { get; set; }

        /// <summary>
        /// 是否计算提成
        /// </summary>
        [Description("是否计算提成")]
        public int IsComputeCommission { get; set; }

        /// <summary>
        /// 不计算提成原因
        /// </summary>
        [Description("不计算提成原因")]
        public string NotComputeCommissionReason { get; set; }

        /// <summary>
        /// 恢复提成人
        /// </summary>
        [Description("恢复提成人")]
        public string RecoverCommissionPerson { get; set; }

        /// <summary>
        /// 恢复提成时间
        /// </summary>
        [Description("恢复提成时间")]
        public DateTime? RecoverCommissionTime { get; set; }

        /// <summary>
        /// 技服短信通知电话
        /// </summary>
        [Description("技服短信通知电话")]
        public string TechnicalServiceSmsNoticeTelephone { get; set; }

        /// <summary>
        /// 协调是否短信通知
        /// </summary>
        [Description("协调是否短信通知")]
        public int CoordinateIsSmsNotice { get; set; }

        /// <summary>
        /// 协调短信通知电话
        /// </summary>
        [Description("协调短信通知电话")]
        public string CoordinateSmsNoticeTelephone { get; set; }
    }
}
