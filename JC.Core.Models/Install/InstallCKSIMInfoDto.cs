
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace JC.Core.Models
{
    /// <summary>
    /// 安装单模型
    /// </summary>
    public class InstallCKSIMInfoDto
	{
        /// <summary>
        /// ID
        /// </summary>
        [Display(Name = "主键"), Required]
        public string Id { get; set; }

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
		/// 批量派单-车辆使用人电话
		/// </summary>
		[Display(Name = "车辆使用人电话")]
		public string VehicleUserPhone { get; set; }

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
		/// 车辆使用人安装地址
		/// </summary>
		[Display(Name = "车辆使用人安装地址")]
		public String VehicleUserInstallAddress { get; set; }

		/// <summary>
		/// 客户类型
		/// </summary>
		[Display(Name = "客户类型")]
		public String CostomerType { get; set; }

		/// <summary>
		/// 设备名称
		/// </summary>
		[Display(Name = "设备名称")]
		public String Equipment { get; set; }

		/// <summary>
		/// 常规配件
		/// </summary>
		[Display(Name = "常规配件")]
		public String RegularAccessories { get; set; }

		/// <summary>
		/// 摄像头配件
		/// </summary>
		[Display(Name = "摄像头配件")]
		public String CameraAccessories { get; set; }

		/// <summary>
		/// 存储配件
		/// </summary>
		[Display(Name = "存储配件")]
		public String StorageAccessories { get; set; }

		/// <summary>
		/// 设备名称
		/// </summary>
		[Display(Name = "设备名称")]
		public String CKEquipment { get; set; }

		/// <summary>
		/// 设备型号
		/// </summary>
		[Display(Name = "设备型号")]
		public string EquipmentModel { get; set; }

		/// <summary>
		/// 常规配件
		/// </summary>
		[Display(Name = "常规配件")]
		public String CKRegularAccessories { get; set; }

		/// <summary>
		/// 摄像头配件
		/// </summary>
		[Display(Name = "摄像头配件")]
		public String CKCameraAccessories { get; set; }

		/// <summary>
		/// 存储配件
		/// </summary>
		[Display(Name = "存储配件")]
		public String CKStorageAccessories { get; set; }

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
		/// 技服是否收款
		/// </summary>
		[Display(Name = "技服是否收款")]
		public string CollectionOrNot { get; set; }

		/// <summary>
		/// 收款金额
		/// </summary>
		[Display(Name = "收款金额")]
		public decimal? AmountCollected { get; set; }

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
		/// 设备名称备货数量
		/// </summary>
		[Display(Name = "设备名称备货数量")]
		public String CKEquipmentNumber { get; set; }

		/// <summary>
		/// 常规配件备货数量
		/// </summary>
		[Display(Name = "常规配件备货数量")]
		public String CKRegularAccessoriesNumber { get; set; }

		/// <summary>
		/// 摄像头配件备货数量
		/// </summary>
		[Display(Name = "摄像头配件备货数量")]
		public String CKCameraAccessoriesNumber { get; set; }

		/// <summary>
		/// 存储配件备货数量
		/// </summary>
		[Display(Name = "存储配件备货数量")]
		public String CKStorageAccessoriesNumber { get; set; }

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

		/// <summary>
		/// 平台名称
		/// </summary>
		[Display(Name = "平台名称")]
		public String PlatformName { get; set; }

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
		/// 车辆联系启动电话
		/// </summary>
		[Display(Name = "车辆联系启动电话")]
		public String VehicleContact { get; set; }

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
		/// 派单-安装时间
		/// </summary>
		[Display(Name = "安装时间")]
		public DateTime? installTime { get; set; }
		public string installTimestring { get; set; }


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
		/// 新平台备注
		/// </summary>
		[Display(Name = "新平台备注")]
		public String NewPTRemarks { get; set; }

		/// <summary>
		/// 历史平台备注
		/// </summary>
		[Display(Name = "历史平台备注")]
		public String PTRemarks { get; set; }

		/// <summary>
		/// 平台是否退回
		/// </summary>
		[Display(Name = "平台是否退回")]
		public String PTISTH { get; set; }


		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public DateTime CreateDateTime { get; set; }

		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public String CreateDateTimeStr { get; set; }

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


		/// <summary>
		/// 新装表关联id
		/// </summary>
		[Display(Name = "新装表关联id")]
		public String InstallID { get; set; }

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
		/// 是否上平台
		/// </summary>
		[Display(Name = "是否上平台")]
		public String YNPlatform { get; set; }

		/// <summary>
		/// 是否上平台
		/// </summary>
		[Display(Name = "是否上平台")]
		public DateTime? UpperPlatform { get; set; }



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
		/// 技服
		/// </summary>
		[Display(Name = "技服")]
		public String TechnicalService { get; set; }

		/// <summary>
		/// 技服完成日期
		/// </summary>
		[Display(Name = "技服完成日期")]
		public DateTime? JFCompleteTime { get; set; }
		public string JFCompleteTimestring { get; set; }

		/// <summary>
		/// 跟进-结单协调
		/// </summary>
		[Display(Name = "结单协调")]
		public string Coordinate { get; set; }

		/// <summary>
		/// 协调结单时间
		/// </summary>
		[Display(Name = "协调结单时间")]
		public DateTime? JdDistributeLeafletsTime { get; set; }
		public string JdDistributeLeafletsTimestring { get; set; }

		/// <summary>
		/// 派单协调
		/// </summary>
		[Display(Name = "派单协调")]
		public string PdCoordinate { get; set; }

		/// <summary>
		/// 协调派单时间
		/// </summary>
		[Display(Name = "协调派单时间")]
		public DateTime? XTDistributeLeafletsTime { get; set; }
		public string XTDistributeLeafletsTimestring { get; set; }

		/// <summary>
		/// 审核协调
		/// </summary>
		[Display(Name = "审核协调")]
		public string ShCoordinate { get; set; }

		/// <summary>
		/// 审核完成日期
		/// </summary>
		[Display(Name = "审核完成日期")]
		public DateTime? ShCompleteTime { get; set; }
		public string ShCompleteTimestring { get; set; }


		/// <summary>
		/// 仓库处理人
		/// </summary>
		[Display(Name = "仓库处理人")]
		public string CkOperator { get; set; }

		/// <summary>
		/// 仓库完成日期
		/// </summary>
		[Display(Name = "仓库完成日期")]
		public DateTime? CkCompleteTime { get; set; }
		public string CkCompleteTimestring { get; set; }

		/// <summary>
		/// 平台处理人
		/// </summary>
		[Display(Name = "平台处理人")]
		public string PtOperator { get; set; }

		/// <summary>
		/// 平台完成日期
		/// </summary>
		[Display(Name = "平台完成日期")]
		public DateTime? PtCompleteTime { get; set; }
		public string PtCompleteTimestring { get; set; }

		//2020-11-26
		/// <summary>
		/// 派单-安装区域
		/// </summary>
		[Display(Name = "安装区域")]
		public string installLevelRegion { get; set; }


		//2020-12-15
		/// <summary>
		/// 安装人
		/// </summary>
		[Display(Name = "安装人")]
		public string InstallersPeople { get; set; }

		//2020-12-16
		/// <summary>
		/// 异常备注
		/// </summary>
		[Display(Name = "异常备注")]
		public string AbnormalRegister { get; set; }


		//2020-12-16
		/// <summary>
		/// 技术是否完成安装
		/// </summary>
		[Display(Name = "异常备注")]
		public string JFYNWCAZ { get; set; }

		//2021-1-4
		/// <summary>
		/// 是否上货运
		/// </summary>
		[Display(Name = "是否上货运")]
		public bool YNPlatformNameHY { get; set; }

		/// <summary>
		/// 货运资料是否备齐
		/// </summary>
		[Display(Name = "货运资料是否备齐")]
		public bool ZLSFBQ { get; set; }

		/// <summary>
		/// 附件
		/// </summary>
		[Display(Name = "附件")]
		public string Enclosure { get; set; }

		/// <summary>
		/// 车辆资料是否齐全
		/// </summary>
		[Display(Name = "车辆资料是否齐全")]
		public bool CarInfoISComplete { get; set; }

		/// <summary>
		/// 车主实名验证电话
		/// </summary>
		[Display(Name = "车主实名验证电话")]
		public string OwnerPhone { get; set; }
		

		/// <summary>
		/// 技服是否到现场
		/// </summary>
		[Display(Name = "技服是否到现场")]
		public bool YNTechnologyScene { get; set; }

		/// <summary>
		/// 技服是否到现场
		/// </summary>
		[Display(Name = "技服是否到现场")]
		public string YNTechnologyScenevalue { get; set; }

		/// <summary>
		/// 所属业务员
		/// </summary>
		[Display(Name = "所属业务员")]
		public string BelongingBusiness { get; set; }

		/// <summary>
		/// 是否要添加数据到基础资料字符串
		/// </summary>
		[Display(Name = "是否要添加数据到基础资料字符串")]
		public string IsAddBasicInformationStr { get; set; }

		/// <summary>
		/// 第一签约时间
		/// </summary>
		[Display(Name = "第一签约时间")]
		public DateTime? FirstSignTime { get; set; }

		/// <summary>
		/// 第一签约人
		/// </summary>
		[Display(Name = "第一签约人")]
		public string FirstSignatory { get; set; }


		[Display(Name = "授权人")]
		public string Authorizer { get; set; }

		[Display(Name = "是否计算提成")]
		public int IsComputeCommission { get; set; }

		/// <summary>
		/// 不计算提成原因
		/// </summary>
		[Display(Name = "不计算提成原因")]
		public string NotComputeCommissionReason { get; set; }

		public string BasicInformationId { get; set; } = Guid.NewGuid().ToString("N");//基础资料Id

		public string InstallAccountId { get; set; } = Guid.NewGuid().ToString("N");//新装入账Id

	}

	public class InstallCKSIMInfoDtoComparer : IEqualityComparer<InstallCKSIMInfoDto>
	{
		// Products are equal if their names and product numbers are equal.
		public bool Equals(InstallCKSIMInfoDto x, InstallCKSIMInfoDto y)
		{

			//Check whether the compared objects reference the same data.
			if (Object.ReferenceEquals(x, y)) return true;

			//Check whether any of the compared objects is null.
			if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
				return false;

			//Check whether the products' properties are equal.
			return x.Id == y.Id && x.InstallID == y.InstallID;
		}

		// If Equals() returns true for a pair of objects
		// then GetHashCode() must return the same value for these objects.

		public int GetHashCode(InstallCKSIMInfoDto installCKSIMInfoDto)
		{
			//Check whether the object is null
			if (Object.ReferenceEquals(installCKSIMInfoDto, null)) return 0;

			//Get hash code for the Name field if it is not null.
			int hashCKSIMInfoId = installCKSIMInfoDto.Id.GetHashCode();

			//Get hash code for the Code field.
			int hashCKSIMInfoInstallID = installCKSIMInfoDto.InstallID.GetHashCode();

			//Calculate the hash code for the product.
			return hashCKSIMInfoId ^ hashCKSIMInfoInstallID;
		}
	}
}
