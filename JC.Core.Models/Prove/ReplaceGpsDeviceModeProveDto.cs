using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models.Prove
{
	/// <summary>
	/// 更换卫星定位装置模式证明Dto
	/// </summary>
	[Display(Name = "更换卫星定位装置模式证明Dto")]
	public class ReplaceGpsDeviceModeProveDto
	{
		[Display(Name = "主键id")]
		public string Id { get; set; }

		[Display(Name = "操作人")]
		public string UserName { get; set; }

		[Display(Name = "操作人Id")]
		public string UserId { get; set; }

		[Display(Name = "创建人")]
		public string Creator { get; set; }

		[Display(Name = "创建时间")]
		public DateTime CreateDateTime { get; set; }

		[Display(Name = "更新人")]
		public string Updater { get; set; }

		[Display(Name = "更新时间")]
		public DateTime? UpdateTime { get; set; }

		[Display(Name = "电子章使用")]
		public string ElectronicSealUse { get; set; }

		[Display(Name = "是否作废")]
		public bool IsInvalidated { get; set; }

		[Display(Name = "是否作废")]
		public string IsInvalidatedStr { get; set; }

		[Display(Name = "作废时间")]
		public DateTime? InvalidatedTime { get; set; }

		[Display(Name = "作废人")]
		public string InvalidatedName { get; set; }

		[Display(Name = "打印时间")]
		public DateTime? PrintedTime { get; set; }

		[Display(Name = "打印人")]
		public string Printed { get; set; }

		[Display(Name = "打印处理状态")]
		public string PrintedHandleState { get; set; }

		[Display(Name = "审核时间")]
		public DateTime? AuditTime { get; set; }

		[Display(Name = "审核人")]
		public string AuditName { get; set; }

		[Display(Name = "审核状态")]
		public string AuditState { get; set; }

		[Display(Name = "证明编号")]
		public string ProveNumber { get; set; }

		[Display(Name = "业主/车主")]
		public string CarOwner { get; set; }

		[Display(Name = "联系人")]
		public string ContactName { get; set; }

		[Display(Name = "联系电话")]
		public string ContactTel { get; set; }

		[Display(Name = "车牌号")]
		public string CarNum { get; set; }

		[Display(Name = "车牌颜色")]
		public string LicensePlateColor { get; set; }

		[Display(Name = "更换时间")]
		public DateTime? ReplaceDate { get; set; }

		[Display(Name = "原终端型号")]
		public string OldVehicleTerminalType { get; set; }

		[Display(Name = "新终端型号")]
		public string NewVehicleTerminalType { get; set; }

		[Display(Name = "卫星定位模块型号")]
		public string GpsDeviceType { get; set; }

		[Display(Name = "生产厂家")]
		public string ProduceFactory { get; set; }

		[Display(Name = "卫星定位装置模式")]
		public string GpsDeviceModel { get; set; }

		[Display(Name = "填表人")]
		public string FillingName { get; set; }

		[Display(Name = "证明备注")]
		public string ProveRemarks { get; set; }

		[Display(Name = "备注")]
		public string Remarks { get; set; }

		[Display(Name = "作废备注")]
		public string InvalidatedRemarks { get; set; }

		[Display(Name = "审核备注")]
		public string AuditRemarks { get; set; }

		[Display(Name = "车主联证明电子档地址")]
		public string CarOwnerAllyProveUrlAddress { get; set; }

		[Display(Name = "车主联图片地址")]
		public string CarOwnerAllyImageUrlAddress { get; set; }

		[Display(Name = "运营商联证明电子档地址")]
		public string CarrierAllyProveUrlAddress { get; set; }

		[Display(Name = "运营商联图片地址")]
		public string CarrierAllyImageUrlAddress { get; set; }

		[Display(Name = "主管部门联证明电子档地址")]
		public string RegulatoryAuthorityAllyProveUrlAddress { get; set; }

		[Display(Name = "主管部门联图片地址")]
		public string RegulatoryAuthorityAllyImageUrlAddress { get; set; }
	}
}


