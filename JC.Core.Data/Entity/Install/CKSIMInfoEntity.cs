using JC.Core.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.XJData
{
    /// <summary>
    /// 仓库SIM表Entity
    /// </summary>
    [Description("仓库SIM信息表")]
    public class CKSIMInfoEntity : BaseEntity
    {
        /// <summary>
        /// 新装表关联id
        /// </summary>
        [Description("新装表关联id")]
        public string InstallID { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        [Description("车牌")]
        public string CarNum { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [Description("设备ID")]
        public string EquipmentID { get; set; }

        /// <summary>
        /// sim卡号
        /// </summary>
        [Description("sim卡号")]
        public string SimNumber { get; set; }

        /// <summary>
        /// 合同号
        /// </summary>
        [Description("合同号")]
        public string ContractNo { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Description("证明编号")]
        public string CertificateNo { get; set; }

        /// <summary>
        /// 第二车牌
        /// </summary>
        [Description("第二车牌")]
        public string SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Description("自编号")]
        public string SelfNumbering { get; set; }

        /// <summary>
        /// 油针（长宽高）
        /// </summary>
        [Description("油针（长宽高）")]
        public string OilNeedle { get; set; }

        /// <summary>
        /// 技服备注
        /// </summary>
        [Description("技服备注")]
        public string JFRemarks { get; set; }

        //---------------------派单--------------------------
        /// <summary>
        /// 协调是否派单
        /// </summary>
        [Description("协调是否派单")]
        public string XTYNDistributeLeaflets { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        [Description("技术是否完成")]
        public string JSYNComplete { get; set; }

        /// <summary>
        /// 协调是否审核
        /// </summary>
        [Description("协调是否审核")]
        public string XTYNExamine { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        [Description("项目负责人")]
        public string XMPerson { get; set; }

        /// <summary>
        /// 技服ID
        /// </summary>
        [Description("技服ID")]
        public string TechnicalServiceID { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Description("技服")]
        public string TechnicalService { get; set; }

        /// <summary>
        /// 协调派单时间
        /// </summary>
        [Description("协调派单时间")]
        public DateTime? XTDistributeLeafletsTime { get; set; }

        /// <summary>
        /// 技服完成日期
        /// </summary>
        [Description("技服完成日期")]
        public DateTime? JFCompleteTime { get; set; }

        //2020-11-26
        /// <summary>
        /// 派单-安装区域
        /// </summary>
        [Description("安装区域")]
        public string installLevelRegion { get; set; }

        /// <summary>
        /// 批量派单-安装地址
        /// </summary>
        [Description("安装地址")]
        public string InstallAddress { get; set; }


        /// <summary>
        /// 派单-安装级别
        /// </summary>
        [Description("安装级别")]
        public string installLevel { get; set; }

        /// <summary>
        /// 派单-安装时间
        /// </summary>
        [Description("安装时间")]
        public DateTime? installTime { get; set; }


        /// <summary>
        /// 派单协调
        /// </summary>

        [Description("派单协调")]
        public string PdCoordinate { get; set; }

        /// <summary>
        /// 协调派单时间
        /// </summary>

        [Description("协调派单时间")]

        public string XTDistributeLeafletsTimestring { get; set; }

        /// <summary>
        /// 审核协调
        /// </summary>

        [Description("审核协调")]
        public string ShCoordinate { get; set; }

        /// <summary>
        /// 审核完成日期
        /// </summary>

        [Description("审核完成日期")]
        public DateTime? ShCompleteTime { get; set; }
        public string ShCompleteTimestring { get; set; }


        /// <summary>
        /// 仓库处理人
        /// </summary>

        [Description("仓库处理人")]
        public string CkOperator { get; set; }

        /// <summary>
        /// 仓库完成日期
        /// </summary>

        [Description("仓库完成日期")]
        public DateTime? CkCompleteTime { get; set; }
        public string CkCompleteTimestring { get; set; }

        /// <summary>
        /// 平台处理人
        /// </summary>

        [Description("平台处理人")]
        public string PtOperator { get; set; }

        /// <summary>
        /// 平台完成日期
        /// </summary>

        [Description("平台完成日期")]
        public DateTime? PtCompleteTime { get; set; }
        public string PtCompleteTimestring { get; set; }


        //---------------------平台--------------------------
        /// <summary>
        /// 是否上平台
        /// </summary>
        [Description("是否上平台")]
        public string YNPlatform { get; set; }

        /// <summary>
        /// 平台名称：2020-12-3
        /// </summary>
        [Description("平台名称")]
        public string PlatformName { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Description("车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 协调核审时间
        /// </summary>
        [Description("协调核审时间")]
        public DateTime? XTReviewTime { get; set; }

        /// <summary>
        /// 上平台时间
        /// </summary>
        [Description("上平台时间")]
        public DateTime? UpperPlatform { get; set; }

        //2020-12-1-----------------------------------------
        /// <summary>
        /// 设备名称
        /// </summary>
        [Description("设备名称")]
        public string CKSimEquipment { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Description("设备数量")]
        public string CKSimEquipmentNumber { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Description("设备型号")]
        public string EquipmentModel { get; set; }

        /// <summary>
        /// 常规配件ID
        /// </summary>
        [Description("常规配件ID")]
        public string RegularAccessoriesID { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        [Description("常规配件")]
        public string RegularAccessories { get; set; }

        /// <summary>
        /// 常规配件数量
        /// </summary>
        [Description("常规配件数量")]
        public string RegularAccessoriesNumber { get; set; }

        /// <summary>
        /// 摄像头配件ID
        /// </summary>
        [Description("摄像头配件ID")]
        public string CameraAccessoriesID { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        [Description("摄像头配件")]
        public string CameraAccessories { get; set; }

        /// <summary>
        /// 摄像头配件数量
        /// </summary>
        [Description("摄像头配件数量")]
        public string CameraAccessoriesNumber { get; set; }

        /// <summary>
        /// 存储配件ID
        /// </summary>
        [Description("存储配件ID")]
        public string StorageAccessoriesID { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        [Description("存储配件")]
        public string StorageAccessories { get; set; }

        /// <summary>
        /// 存储配件数量
        /// </summary>
        [Description("存储配件数量")]
        public string StorageAccessoriesNumber { get; set; }

        //-----------------2020-12-4------------------------
        /// <summary>
        /// 车队
        /// </summary>
        [Description("车队")]
        public string CarFleet { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string Contacts { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string ContactsTelephone { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        [Description("现场要求")]
        public string SiteRequirements { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        [Description("注意事项")]
        public string MattersNeedingAttention { get; set; }

        /// <summary>
        /// 维护心得
        /// </summary>
        [Description("维护心得")]
        public string MaintenanceExperience { get; set; }

        /// <summary>
        /// 沟通心得
        /// </summary>
        [Description("沟通心得")]
        public string CommunicationExperience { get; set; }

        /// <summary>
        /// 安装人
        /// </summary>
        [Description("安装人")]
        public string InstallersPeople { get; set; }

        //2020-12-11
        /// <summary>
        /// 技服是否安装(技服的完成状态)
        /// </summary>
        [Description("技服是否完成安装")]
        public string JFSFWCAZ { get; set; }

        //2020-12-14
        /// <summary>
        /// 异常登记备注
        /// </summary>
        [Description("异常登记")]
        public string AbnormalRegister { get; set; }

        //2020-12-25
        /// <summary>
        /// 是否收款
        /// </summary>
        [Description("是否收款")]
        public string CollectionOrNot { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        [Description("收款金额")]
        public decimal? AmountCollected { get; set; }

        /// <summary>
        /// 未收款原因
        /// </summary>
        [Description("未收款原因")]
        public string UncollectedReason { get; set; }

        //2021-1-12
        /// <summary>
        /// 货运资料是否备齐
        /// </summary>
        [Description("货运资料是否备齐")]
        public bool ZLSFBQ { get; set; }

        /// <summary>
        /// 是否上货运
        /// </summary>
        [Description("是否上货运")]
        public bool YNPlatformNameHY { get; set; }

        /// <summary>
        /// 上传附件
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }

        //2021-1-14
        /// <summary>
        /// 车辆资料是否齐全
        /// </summary>
        [Description("车辆资料是否齐全")]
        public bool CarInfoISComplete { get; set; }

        //2021-1-18
        /// <summary>
        /// 旧车牌
        /// </summary>
        [Description("旧车牌")]
        public string UsedCar { get; set; }

        /// <summary>
        /// 车主实名认证电话
        /// </summary>
        [Description("车主实名认证电话")]
        public string OwnerPhone { get; set; }

        /// <summary>
        /// 批量派单-车辆使用人电话
        /// </summary>
        [Description("车辆使用人电话")]
        public string VehicleUserPhone { get; set; }

        /// <summary>
        /// 仓库备注
        /// </summary>
        [Description("仓库备注")]
        public string CKPTRemarks { get; set; }


        /// <summary>
        /// 货运图片
        /// </summary>
        [Description("货运图片")]
        public string Image { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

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
        /// 卫星定位装置模式
        /// </summary>
        [Description("卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

        ////_________________表关联________________
        ///// <summary>
        ///// 安装表关联ID：主
        ///// </summary>
        //[Description("主表")]
        //public virtual InstallEntity install { get; set; }


    }
}
