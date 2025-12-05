using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.CKSIMInfo
{

    public class CKSIMInfoUpdateDto
    {
        /// <summary>
        /// 新装表关联id
        /// </summary>
        [Display(Name = "新装表关联id")]
        public String InstallID { get; set; }

        /// <summary>
        /// <summary>
        /// 车牌
        /// </summary>
        [Display(Name = "车牌")]
        public String CarNum { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [Display(Name = "设备ID")]
        public String EquipmentID { get; set; }

        /// <summary>
        /// sim卡号
        /// </summary>
        [Display(Name = "sim卡号")]
        public String SimNumber { get; set; }

        /// <summary>
        /// 合同号
        /// </summary>
        [Display(Name = "合同号")]
        public String ContractNo { get; set; }

        /// <summary>
        /// 证明编号
        /// </summary>
        [Display(Name = "证明编号")]
        public String CertificateNo { get; set; }

        /// <summary>
        /// 第二车牌
        /// </summary>
        [Display(Name = "第二车牌")]
        public String SecondCarNum { get; set; }

        /// <summary>
        /// 自编号
        /// </summary>
        [Display(Name = "自编号")]
        public String SelfNumbering { get; set; }

        /// <summary>
        /// 油针（长宽高）
        /// </summary>
        [Display(Name = "油针（长宽高）")]

        public String OilNeedle { get; set; }
        //长
        public String OilNeedle_C { get; set; }
        //宽
        public String OilNeedle_K { get; set; }
        //高
        public String OilNeedle_G { get; set; }

        /// <summary>
        /// 技服备注
        /// </summary>
        [Display(Name = "技服备注")]
        public String JFRemarks { get; set; }

        /// <summary>
        /// 协调是否派单
        /// </summary>
        [Display(Name = "协调是否派单")]
        public String XTYNDistributeLeaflets { get; set; }

        /// <summary>
        /// 技术是否完成
        /// </summary>
        [Display(Name = "技术是否完成")]
        public String JSYNComplete { get; set; }

        /// <summary>
        /// 协调是否审核
        /// </summary>
        [Display(Name = "协调是否审核")]
        public String XTYNExamine { get; set; }

        /// <summary>
        /// 项目负责人
        /// </summary>
        [Display(Name = "项目负责人")]
        public String XMPerson { get; set; }

        /// <summary>
		/// 技服ID
		/// </summary>
		[Display(Name = "技服ID")]
        public string TechnicalServiceID { get; set; }

        /// <summary>
        /// 技服
        /// </summary>
        [Display(Name = "技服")]
        public String TechnicalService { get; set; }

        /// <summary>
        /// 协调派单时间
        /// </summary>
        [Display(Name = "协调派单时间")]
        public DateTime? XTDistributeLeafletsTime { get; set; }
        public string XTDistributeLeafletsTimestring { get; set; }

        /// <summary>
        /// 技服完成日期
        /// </summary>
        [Display(Name = "技服完成日期")]
        public DateTime? JFCompleteTime { get; set; }
        public string JFCompleteTimestring { get; set; }

        //2020-11-26
        /// <summary>
        /// 派单-安装区域
        /// </summary>
        [Display(Name = "安装区域")]
        public string installLevelRegion { get; set; }

        /// <summary>
        /// 批量派单-安装地址
        /// </summary>
        [Display(Name = "安装地址")]
        public string InstallAddress { get; set; }

        /// <summary>
        /// 派单-安装级别
        /// </summary>
        [Display(Name = "安装级别")]
        public string installLevel { get; set; }

        /// <summary>
        /// 派单-安装时间
        /// </summary>
        [Display(Name = "安装时间")]
        public DateTime? installTime { get; set; }
        public string installTimestring { get; set; }

        //---------------------平台--------------------------
        /// <summary>
        /// 是否上平台
        /// </summary>
        [Display(Name = "是否上平台")]
        public String YNPlatform { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public String FrameNumber { get; set; }

        /// <summary>
        /// 协调核审时间
        /// </summary>
        [Display(Name = "协调核审时间")]
        public DateTime? XTReviewTime { get; set; }
        public String XTReviewTimestring { get; set; }

        /// <summary>
        /// 协调审核时间
        /// </summary>
        public String ShCompleteTimestring { get; set; }

        /// <summary>
        /// 上平台时间
        /// </summary>
        [Display(Name = "上平台时间")]
        public DateTime? UpperPlatform { get; set; }
        public String UpperPlatformstring { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [Display(Name = "主键")]
        public String Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Display(Name = "创建日期")]
        public DateTime CreateDateTime { get; set; }

        /// <summary>
        /// 创建者
        /// </summary>
        [Display(Name = "创建者")]
        public String Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Display(Name = "更新人")]
        public String Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Display(Name = "更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Display(Name = "是否删除")]
        public Boolean IsDeleted { get; set; }

        //2020-12-1------------------------------
        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public string CKSimEquipment { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Display(Name = "设备数量")]
        public string CKSimEquipmentNumber { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Display(Name = "设备型号")]
        public string EquipmentModel { get; set; }

        /// <summary>
        /// 常规配件-配件表ID
        /// </summary>
        [Display(Name = "配件表ID")]
        public string CGPJID { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        [Display(Name = "常规配件")]
        public string RegularAccessories { get; set; }

        /// <summary>
        /// 常规配件数量
        /// </summary>
        [Display(Name = "常规配件数量")]
        public string RegularAccessoriesNumber { get; set; }

        /// <summary>
        /// 摄像头配件-配件表ID
        /// </summary>
        [Display(Name = "配件表ID")]
        public string SXTPJID { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        [Display(Name = "摄像头配件")]
        public string CameraAccessories { get; set; }

        /// <summary>
        /// 摄像头配件数量
        /// </summary>
        [Display(Name = "摄像头配件数量")]
        public string CameraAccessoriesNumber { get; set; }

        /// <summary>
        /// 存储配件-配件表ID
        /// </summary>
        [Display(Name = "配件表ID")]
        public string CCPJID { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        [Display(Name = "存储配件")]
        public string StorageAccessories { get; set; }

        /// <summary>
        /// 存储配件数量
        /// </summary>
        [Display(Name = "存储配件数量")]
        public string StorageAccessoriesNumber { get; set; }

        //-----------------2020-12-4------------------------
        /// <summary>
		/// 车队
		/// </summary>
		[Display(Name = "车队")]
        public string CarFleet { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Display(Name = "联系人")]
        public string Contacts { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Display(Name = "联系人电话")]
        public string ContactsTelephone { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        [Display(Name = "现场要求")]
        public string SiteRequirements { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        [Display(Name = "注意事项")]
        public string MattersNeedingAttention { get; set; }

        /// <summary>
        /// 维护心得
        /// </summary>
        [Display(Name = "维护心得")]
        public string MaintenanceExperience { get; set; }

        /// <summary>
        /// 沟通心得
        /// </summary>
        [Display(Name = "沟通心得")]
        public string CommunicationExperience { get; set; }

        /// <summary>
		/// 安装人
		/// </summary>
		[Display(Name = "安装人")]
        public string InstallersPeople { get; set; }

        /// <summary>
        /// 当前登录人ID
        /// </summary>
        [Display(Name = "当前登录人ID")]
        public string userId { get; set; }

        /// <summary>
        /// 派单人
        /// </summary>
        [Display(Name = "派单人")]

        public string PdCoordinate { get; set; }

        /// <summary>
        /// 仓库处理人
        /// </summary>
        [Display(Name = "仓库处理人")]

        public string CkOperator { get; set; }

        /// <summary>
        /// 平台处理人
        /// </summary>
        [Display(Name = "平台处理人")]

        public string PtOperator { get; set; }



        /// <summary>
        /// 仓库完成日期
        /// </summary>

        [Description("仓库完成日期")]
        [Display(Name = "仓库完成日期")]
        public DateTime? CkCompleteTime { get; set; }
        public string CkCompleteTimestring { get; set; }

        /// <summary>
		/// 技服是否安装(技服的完成状态)
		/// </summary>
		[Display(Name = "技服是否完成安装")]
        public string JFSFWCAZ { get; set; }

        /// <summary>
		/// 异常登记备注
		/// </summary>
		[Display(Name = "异常登记")]
        public string AbnormalRegister { get; set; }

        //2020-12-25
        /// <summary>
        /// 常规配件ID
        /// </summary>
        [Display(Name = "常规配件ID")]
        public string RegularAccessoriesID { get; set; }

        /// <summary>
        /// 摄像头配件ID
        /// </summary>
        [Display(Name = "摄像头配件ID")]
        public string CameraAccessoriesID { get; set; }

        /// <summary>
        /// 存储配件ID
        /// </summary>
        [Display(Name = "存储配件ID")]
        public string StorageAccessoriesID { get; set; }

        //2020-12-25
        /// <summary>
        /// 是否收款
        /// </summary>
        [Display(Name = "是否收款")]
        public string CollectionOrNot { get; set; }

        /// <summary>
        /// 收款金额
        /// </summary>
        [Display(Name = "收款金额")]
        public decimal? AmountCollected { get; set; }

        /// <summary>
        /// 未收款原因
        /// </summary>
        [Display(Name = "未收款原因")]
        public string UncollectedReason { get; set; }

        //2021-1-12
        /// <summary>
        /// 资料是否备齐
        /// </summary>
        [Display(Name = "资料是否备齐")]
        public bool ZLSFBQ { get; set; }

        /// <summary>
		/// 上传附件
		/// </summary>
		[Display(Name = "附件")]
        public string Enclosure { get; set; }

        //2021-1-14
        /// <summary>
        /// 车辆资料是否齐全
        /// </summary>
        [Display(Name = "车辆资料是否齐全")]
        public bool CarInfoISComplete { get; set; }

        /// <summary>
		/// 是否上货运
		/// </summary>
		[Display(Name = "是否上货运")]
        public bool YNPlatformNameHY { get; set; }

        //2021-1-18
        /// <summary>
        /// 旧车牌
        /// </summary>
        [Display(Name = "旧车牌")]
        public string UsedCar { get; set; }

        /// <summary>
        /// 车主实名认证电话
        /// </summary>
        [Display(Name = "车主实名认证电话")]
        public string OwnerPhone { get; set; }

        /// <summary>
        /// 批量派单-车辆使用人电话
        /// </summary>
        [Description("车辆使用人电话")]
        public string VehicleUserPhone { get; set; }

        //2021-1-20
        /// <summary>
		/// 平台名称
		/// </summary>
		[Display(Name = "平台名称")]
        public String PlatformName { get; set; }

        /// <summary>
        /// 是否需要技术到现场
        /// </summary>
        [Display(Name = "是否需要技术到现场")]
        public bool YNTechnologyScene { get; set; }

        /// <summary>
        /// 平台备注
        /// </summary>
        [Display(Name = "车辆平台备注")]
        public string CKPTRemarks { get; set; }

        /// <summary>
        /// 技服短信通知电话
        /// </summary>
        [Display(Name = "技服短信通知电话")]
        public string TechnicalServiceSmsNoticeTelephone { get; set; }

        /// <summary>
        /// 卫星定位装置模式
        /// </summary>
        [Display(Name = "卫星定位装置模式")]
        public string GpsDeviceMode { get; set; }

    }
}
