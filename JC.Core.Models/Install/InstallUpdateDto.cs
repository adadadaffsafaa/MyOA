using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Install
{
    public class InstallUpdateDto
    {
        /// <summary>
        /// UserID
        /// </summary>
        [Display(Name = "当前登录用户id")]
        public String UserID { get; set; }

        /// <summary>
        /// 下单业务员
        /// </summary>
        [Display(Name = "下单业务员")]
        public String Bussiness { get; set; }

        /// <summary>
        /// 客户姓名
        /// </summary>
        [Display(Name = "客户姓名")]
        public String CostomerName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public String ContactTel { get; set; }

        /// <summary>
        /// 车主电话
        /// </summary>
        [Display(Name = "车主电话")]
        public String VehicleOwnerTel { get; set; }

        /// <summary>
        /// 客户单位名称Id
        /// </summary>
        [Display(Name = "客户单位名称Id")]
        public String CostomerunitId { get; set; }

        /// <summary>
        /// 客户单位名称
        /// </summary>
        [Display(Name = "客户单位名称")]
        public String Costomerunit { get; set; }

        /// <summary>
        /// 安装区域
        /// </summary>
        [Display(Name = "安装区域")]
        public String InstallArea { get; set; }

        /// <summary>
        /// 安装地址
        /// </summary>
        [Display(Name = "安装地址")]
        public String InstallAddress { get; set; }

        /// <summary>
        /// 客户类型
        /// </summary>
        [Display(Name = "客户类型")]
        public String CostomerType { get; set; }

        /// <summary>
        /// 设备名称ID
        /// </summary>
        [Display(Name = "设备名称ID")]
        public string EquipmentID { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Display(Name = "设备名称")]
        public String Equipment { get; set; }

        /// <summary>
        /// 设备数量
        /// </summary>
        [Display(Name = "设备数量")]
        public int EquipmentCount { get; set; }

        /// <summary>
        /// 常规配件ID
        /// </summary>
        [Display(Name = "常规配件ID")]
        public string RegularAccessoriesID { get; set; }

        /// <summary>
        /// 常规配件
        /// </summary>
        [Display(Name = "常规配件")]
        public String RegularAccessories { get; set; }

        /// <summary>
        /// 摄像头配件ID
        /// </summary>
        [Display(Name = "摄像头配件ID")]
        public string CameraAccessoriesID { get; set; }

        /// <summary>
        /// 摄像头配件
        /// </summary>
        [Display(Name = "摄像头配件")]
        public String CameraAccessories { get; set; }

        /// <summary>
        /// 存储配件ID
        /// </summary>
        [Display(Name = "存储配件ID")]
        public string StorageAccessoriesID { get; set; }

        /// <summary>
        /// 存储配件
        /// </summary>
        [Display(Name = "存储配件")]
        public String StorageAccessories { get; set; }

        /// <summary>
        /// 安装模式
        /// </summary>
        [Display(Name = "安装模式")]
        public String InstallationMode { get; set; }

        /// <summary>
        /// 安装标准
        /// </summary>
        [Display(Name = "安装标准")]
        public String InstallationStandard { get; set; }

        /// <summary>
        /// 现场要求
        /// </summary>
        [Display(Name = "现场要求")]
        public String SiteRequirements { get; set; }

        /// <summary>
        /// 客户付款情况
        /// </summary>
        [Display(Name = "客户付款情况")]
        public String CustomerPayment { get; set; }

        /// <summary>
        /// 代收金额
        /// </summary>
        [Display(Name = "代收金额")]
        public decimal? CollectingAmount { get; set; }

        /// <summary>
        /// 是否带证明
        /// </summary>
        [Display(Name = "是否带证明")]
        public bool IsTakeProve { get; set; }

        /// <summary>
        /// 是否带合同
        /// </summary>
        [Display(Name = "是否带合同")]
        public bool IsTakeContract { get; set; }

        /// <summary>
        /// 是否需要转网
        /// </summary>
        [Display(Name = "是否需要转网")]
        public bool IsNeedTurnTheNet { get; set; }

        /// <summary>
        /// 是否搜集货运资料
        /// </summary>
        [Display(Name = "是否搜集货运资料")]
        public bool IsCollectFreightInfo { get; set; }

        /// <summary>
        /// 计划安装时间
        /// </summary>
        [Display(Name = "计划安装时间")]
        public DateTime? PlannedInstallationTime { get; set; }
        public string PlannedInstallationTimeString { get; set; }

        /// <summary>
        /// 安装数量
        /// </summary>
        [Display(Name = "安装数量")]
        public Int32 InstalledQuantity { get; set; }

        /// <summary>
        /// 注意事项
        /// </summary>
        [Display(Name = "注意事项")]
        public String Attention { get; set; }

        /// <summary>
        /// 新装备注
        /// </summary>
        [Display(Name = "新装备注")]
        public String XZRemarks { get; set; }

        /// <summary>
        /// 新装是否退回
        /// </summary>
        [Display(Name = "新装是否退回")]
        public String XZISTH { get; set; }

        /// <summary>
        /// 安装级别
        /// </summary>
        [Display(Name = "安装级别")]
        public String installLevel { get; set; }

        /// <summary>
        /// 设备名称备货数量
        /// </summary>
        [Display(Name = "设备名称备货数量")]
        public String EquipmentNumber { get; set; }

        /// <summary>
        /// 常规配件备货数量
        /// </summary>
        [Display(Name = "常规配件备货数量")]
        public String RegularAccessoriesNumber { get; set; }

        /// <summary>
        /// 摄像头配件备货数量
        /// </summary>
        [Display(Name = "摄像头配件备货数量")]
        public String CameraAccessoriesNumber { get; set; }

        /// <summary>
        /// 存储配件备货数量
        /// </summary>
        [Display(Name = "存储配件备货数量")]
        public String StorageAccessoriesNumber { get; set; }

        /// <summary>
        /// 计划完成备货时间
        /// </summary>
        [Display(Name = "计划完成备货时间")]
        public DateTime? PlannedCSTime { get; set; }

        /// <summary>
        /// 备货是否完整
        /// </summary>
        [Display(Name = "备货是否完整")]
        public Boolean CompleteStock { get; set; }

        /// <summary>
        /// 预计到货时间
        /// </summary>
        [Display(Name = "预计到货时间")]
        public DateTime? ExpectedArrivalTime { get; set; }

        /// <summary>
        /// 仓库备注
        /// </summary>
        [Display(Name = "仓库备注")]
        public String CKRemarks { get; set; }

        /// <summary>
        /// 仓库是否退回
        /// </summary>
        [Display(Name = "仓库是否退回")]
        public String CKISTH { get; set; }

        //----------------------平台--------------------
        /// <summary>
        /// 平台名称
        /// </summary>
        [Display(Name = "平台名称")]
        public String PlatformName { get; set; }

        /// <summary>
        /// 巡检区域
        /// </summary>
        [Display(Name = "巡检区域")]
        public string xJAreaName { get; set; }

        /// <summary>
        /// 新老客户
        /// </summary>
        [Display(Name = "新老客户")]
        public String NewAndOldCostomer { get; set; }

        /// <summary>
        /// 新建账号
        /// </summary>
        [Display(Name = "新建账号")]
        public String NewAccount { get; set; }

        /// <summary>
        /// 加入账号
        /// </summary>
        [Display(Name = "加入账号")]
        public String JoinAccount { get; set; }

        /// <summary>
        /// 车辆联系启动电话
        /// </summary>
        [Display(Name = "车辆联系启动电话")]
        public String VehicleContact { get; set; }

        /// <summary>
        /// 加入平台
        /// </summary>
        [Display(Name = "加入平台")]
        public String JoinPlatform { get; set; }

        /// <summary>
        /// 平台要求
        /// </summary>
        [Display(Name = "平台要求")]
        public String PlatformRequirement { get; set; }

        /// <summary>
        /// 隶属车队
        /// </summary>
        [Display(Name = "隶属车队")]
        public String SubjectionMotorcade { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Display(Name = "车架号")]
        public String FrameNumber { get; set; }

        /// <summary>
        /// 计划安装数量
        /// </summary>
        [Display(Name = "计划安装数量")]
        public int PlanInstalledQuantity { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        [Display(Name = "开始安装时间")]
        public DateTime? StartInstallationTime { get; set; }

        /// <summary>
        /// 开始安装时间
        /// </summary>
        [Display(Name = "开始安装时间")]
        public String StartInstallationTimestring { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        [Display(Name = "下单人")]
        public string OaOperator { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Display(Name = "下单时间")]
        public DateTime? Ordertime { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        [Display(Name = "下单时间")]
        public String Ordertimestring { get; set; }

        /// <summary>
        /// 跟进情况
        /// </summary>
        [Display(Name = "跟进情况")]
        public String followup { get; set; }

        /// <summary>
        /// 派单说明
        /// </summary>
        [Display(Name = "派单说明")]
        public String DispatchInstructions { get; set; }

        /// <summary>
        /// 历史跟进情况
        /// </summary>
        [Display(Name = "历史跟进情况")]
        public String Historicalfollowup { get; set; }

        /// <summary>
        /// 是否结单
        /// </summary>
        [Display(Name = "是否结单")]

        public string Iscomplete { get; set; }

        /// <summary>
        /// 是否已备货
        /// </summary>
        [Display(Name = "是否已备货")]
        public String IsStock { get; set; }

        /// <summary>
        /// 是否已派单
        /// </summary>
        [Display(Name = "是否已派单")]
        public String IsdistributeLeaflets { get; set; }

        /// <summary>
        /// 是否上平台
        /// </summary>
        [Display(Name = "是否上平台")]
        public String OnThePlatform { get; set; }

        /// <summary>
        /// 平台备注
        /// </summary>
        [Display(Name = "平台备注")]
        public String PTRemarks { get; set; }

        /// <summary>
        /// 平台处理情况
        /// </summary>
        [Display(Name = "平台处理情况")]
        public string PtTreatment { get; set; }

        /// <summary>
        /// 开始审核日期
        /// </summary>
        [Display(Name = "开始审核日期")]
        public DateTime? ShStartTime { get; set; }
        public string ShStartTimestring { get; set; }

        /// <summary>
        /// 平台开始日期
        /// </summary>
        [Display(Name = "平台开始日期")]
        public DateTime? PtStartTime { get; set; }
        public string PtStartTimestring { get; set; }

        /// <summary>
        /// 平台是否退回
        /// </summary>
        [Display(Name = "平台是否退回")]
        public String PTISTH { get; set; }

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

        //2020-12-25
        /// <summary>
        /// 数量是否异常
        /// </summary>
        [Display(Name = "数量是否异常")]
        public string NumberYNAbnormal { get; set; }

        //2020-12-30
        /// <summary>
        /// 是否查阅
        /// </summary>
        [Display(Name = "是否查阅")]
        public string YNConsult { get; set; }

        /// <summary>
        /// 是否解锁编辑
        /// </summary>
        [Display(Name = "是否解锁编辑")]
        public string YNUnlocking { get; set; }

        //2021-1-4
        /// <summary>
        /// 是否上货运
        /// </summary>
        [Display(Name = "是否上货运")]
        public string YNPlatformNameHY { get; set; }

        //2021-1-7
        /// <summary>
        /// 货运资料是否备齐
        /// </summary>
        [Display(Name = "货运资料是否备齐")]
        public bool HYZLSFBQ { get; set; }

        /// <summary>
        /// 上传附件
        /// </summary>
        [Display(Name = "附件")]
        public string Enclosure { get; set; }

        //2021-1-13
        /// <summary>
        /// 是否需要技术到现场
        /// </summary>
        [Display(Name = "是否需要技术到现场")]
        public bool YNTechnologyScene { get; set; }

        /// <summary>
        /// 是否需要仓库备货
        /// </summary>
        [Display(Name = "是否需要仓库备货")]
        public bool YNCKStockUp { get; set; }

        /// <summary>
        /// 车类型【行业车或是个人车辆】
        /// </summary>
        [Display(Name = "车类型")]
        public string CarType { get; set; }

        //-------------财务管理基础资料字段-----------
        /// <summary>
        /// 服务费
        /// </summary>
        [Display(Name = "服务费")]
        public decimal? ServiceFee { get; set; }

        /// <summary>
        /// 服务费单位（月/年） （下拉选择方式）
        /// </summary>
        [Display(Name = "服务费单位")]
        public string ServiceFeeUnit { get; set; }

        /// <summary>
        /// 缴费方式（月付/季度付/半年付/年付/2年付/3年付/4年付/5年付）（下拉选择方式）（字典里维护）
        /// </summary>
        [Display(Name = "缴费方式")]
        public string PaymentMode { get; set; }

        /// <summary>
        /// 安装费
        /// </summary>
        [Display(Name = "安装费")]
        public decimal? InstallFee { get; set; }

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

        /// <summary>
        /// 首次服务时间
        /// </summary>
        [Display(Name = "首次服务时间")]
        public DateTime? FirstServiceTime { get; set; }

        /// <summary>
        /// 金额备注
        /// </summary>
        [Display(Name = "金额备注")]
        public string AmountRemarks { get; set; }
    }
}
