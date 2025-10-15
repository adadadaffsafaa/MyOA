using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Filters.Api
{
    public class ApiInstallFormFilters : BaseFilter
    {

        /// <summary>
        /// 主键
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 车牌类型（单条、批量）
        /// </summary>
        public string IsCarSum { get; set; }

        /// <summary>
        /// 所属业务员Id
        /// </summary>
        public string BelongingBusinessId { get; set; }

        /// <summary>
        /// 所属业务员Ids
        /// </summary>
        public string[] BelongingBusinessIdArray { get; set; }

        /// <summary>
        /// 前端传过来的搜索值
        /// </summary>
        public string SearchValue { get; set; }

        /// <summary>
        /// 开始日期字符串(只含年月)
        /// </summary>
        public string StartDateStr { get; set; }

        /// <summary>
        /// 结束日期字符串(只含年月)
        /// </summary>
        public string EndDateStr { get; set; }

        /// <summary>
        /// 业务负责人名称
        /// </summary>
        public string Business { get; set; }

        /// <summary>
        /// 业务负责人Id
        /// </summary>
        public string BusinessId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 负责人/职务
        /// </summary>
        public string CostomerName { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        public string ContactTel { get; set; }

        /// <summary>
        /// 安装联系电话
        /// </summary>
        public string VehicleOwnerTel { get; set; }

        /// <summary>
        /// 车辆启动联系电话
        /// </summary>
        public string VehicleContact { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        public string CostomerType { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        public string InstallArea { get; set; }

        /// <summary>
        /// 安装地址
        /// </summary>
        public string InstallAddress { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        public string InstallAtionMode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        public string InstallAtionStandard { get; set; }

        /// <summary>
        /// 计划安装时间
        /// </summary>
        public string PlannedInstallAtionTime { get; set; }

        /// <summary>
        /// 首次服务时间
        /// </summary>
        public string FirstServiceTime { get; set; }

        /// <summary>
        /// 金额备注
        /// </summary>
        public string AmountRemarks { get; set; }

        /// <summary>
        /// 计划安装数量
        /// </summary>
        public string PlanInstalledQuantity { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        public string InstallFee { get; set; }

        /// <summary>
        /// 服务费
        /// </summary>
        public string ServiceFee { get; set; }

        /// <summary>
        /// 服务费单位
        /// </summary>
        public string ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式
        /// </summary>
        public string PayMentMode { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        public string CustomerPayment { get; set; }

        /// <summary>
        /// 代收金额
        /// </summary>
        public string CollectingAmount { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        public string IsTakeProve { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        public string IsTakeContract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        public string IsNeedTurnThenet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        public string IsCollectFreightInfo { get; set; }

        /// <summary>
        /// 技术是否到现场
        /// </summary>
        public string YnTechnologyScene { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        public string SiteRequireMents { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        public string Attention { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        public string OnthePlatform { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        public string NewAndOldCostomer { get; set; }

        /// <summary>
        /// 车百路账号
        /// </summary>
        public string NewAccount { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        public string SubjectionMotoRcade { get; set; }

        /// <summary>
        /// 平台名称
        /// </summary>
        public string PlatFormName { get; set; }

        /// <summary>
        /// 平台要求
        /// </summary>
        public string PlatformRequirement { get; set; }

        /// <summary>
        /// 是否仓库备货
        /// </summary>
        public string YnckStockUp { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 设备名称（用于查询上次入账的设备列表）
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// 设备名称字符串
        /// </summary>
        public string EquipmentNameStr { get; set; }

        /// <summary>
        /// 设备数量字符串
        /// </summary>
        public string EquipmentNumStr { get; set; }

        /// <summary>
        /// 常规名称字符串
        /// </summary>
        public string RoutineFittingsNameStr { get; set; }

        /// <summary>
        /// 常规数量字符串
        /// </summary>
        public string RoutineFittingsNumStr { get; set; }

        /// <summary>
        /// 摄像头名称字符串
        /// </summary>
        public string CameraFittingsNameStr { get; set; }

        /// <summary>
        /// 摄像头数量字符串
        /// </summary>
        public string CameraFittingsNumStr { get; set; }

        /// <summary>
        /// 存储名称字符串
        /// </summary>
        public string StorageFittingsNameStr { get; set; }

        /// <summary>
        /// 存储数量字符串
        /// </summary>
        public string StorageFittingsNumStr { get; set; }

        /// <summary>
        /// CKSIMInfo表id字符串
        /// </summary>
        public string CKSIMInfoIdStr { get; set; }

        /// <summary>
        /// 旧车牌号字符串
        /// </summary>
        public string UsedCarStr { get; set; }

        /// <summary>
        /// 车牌号字符串
        /// </summary>
        public string CarNumStr { get; set; }

        /// <summary>
        /// 车主认证号码字符串
        /// </summary>
        public string OwnerPhoneStr { get; set; }

        /// <summary>
        /// 车架号字符串
        /// </summary>
        public string FrameNumBerStr { get; set; }

        /// <summary>
        /// 设备ID字符串
        /// </summary>
        public string EquipmentIdStr { get; set; }

        /// <summary>
        /// 车辆资料是否齐全字符串
        /// </summary>
        public string CarInfoiscompleteStr { get; set; }

        /// <summary>
        /// 货运资料是否备齐字符串
        /// </summary>
        public string ZlsfbqStr { get; set; }

        /// <summary>
        /// 本次联系人
        /// </summary>
        public string ThisContact { get; set; }

        /// <summary>
        /// 本次联系人姓名
        /// </summary>
        public string ThisContactName { get; set; }

        /// <summary>
        /// 本次联系电话
        /// </summary>
        public string ThisDriverTel { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>
        public string AbnormalType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 安装任务状态
        /// </summary>
        public string InstallTimeScope { get; set; }

        /// <summary>
        /// 维护任务状态
        /// </summary>
        public string MaintenanceTimeScope { get; set; }

        /// <summary>
        /// 常规任务状态
        /// </summary>
        public string RoutineTimeScope { get; set; }

        /// <summary>
        /// 任务类型
        /// </summary>
        public string TaskType { get; set; }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string TaskDescribe { get; set; }

        /// <summary>
        /// 维护区域
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        public string TypeGroupName { get; set; }

        /// <summary>
        /// 车辆信息字符串（用于判断车辆信息是否为空）
        /// </summary>
        public string CarMessageShowStr { get; set; }

        /// <summary>
        /// 时间状态
        /// </summary>
        public string TimeScope { get; set; }

        /// <summary>
        /// 派单状态
        /// </summary>
        public string DispatchScope { get; set; }

        /// <summary>
        /// 异常状态
        /// </summary>
        public string AbnormalScope { get; set; }

        /// <summary>
        /// 故障描述
        /// </summary>
        public string TroubleMess { get; set; }

        /// <summary>
        /// 维护注意事项
        /// </summary>
        public string MaintainMatter { get; set; }

        /// <summary>
        /// 维护时间
        /// </summary>
        public string MaintainDate { get; set; }

        /// <summary>
        /// 维护级别
        /// </summary>
        public string Maintainlevel { get; set; }

        /// <summary>
        /// 负责人
        /// </summary>
        public string DutyMan { get; set; }

        /// <summary>
        /// 技服1
        /// </summary>
        public string WorkManOne { get; set; }

        /// <summary>
        /// 技服2
        /// </summary>
        public string WorkManTwo { get; set; }

        /// <summary>
        /// 本次跟进情况
        /// </summary>
        public string ThisMaintainMess { get; set; }

        /// <summary>
        /// SIM卡号
        /// </summary>
        public string SimNumber { get; set; }

        /// <summary>
        /// 合同号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public string CertificateNo { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        public string InstallLevelRegion { get; set; }

        /// <summary>
        /// 安装级别
        /// </summary>
        public string InstallLevel { get; set; }

        /// <summary>
        /// 安装时间
        /// </summary>
        public string InstallTime { get; set; }

        /// <summary>
        /// 安装联系电话
        /// </summary>
        public string VehicleUserPhone { get; set; }

        /// <summary>
        /// 新装表id
        /// </summary>
        public string InstallId { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        public string XmPerson { get; set; }

        /// <summary>
        /// 是否要添加到基础资料
        /// </summary>
        public string IsAddBasicInformationStr { get; set; }

        /// <summary>
        /// 业务负责人
        /// </summary>
        public string Bussiness { get; set; }
    }
}
