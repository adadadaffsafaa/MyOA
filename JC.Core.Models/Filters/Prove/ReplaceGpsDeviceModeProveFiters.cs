using System;

namespace JC.Core.Models.Filters.Prove
{
	/// <summary>
	/// 更换卫星定位装置模式证明查询过滤类
	/// </summary>
	public class ReplaceGpsDeviceModeProveFiters : BaseFilter
	{
		public string Id { get; set; }
		public string UserId { get; set; }
		public string CarOwner { get; set; }
		public string PrintedHandleState { get; set; }
		public string IsInvalidatedStr { get; set; }
		public string AuditState { get; set; }
		public string CreatorId { get; set; }
		public DateTime? StartCreateDateTime { get; set; }
		public DateTime? EndCreateDateTime { get; set; }
		public string CarNum { get; set; }
		public string ProveNumber { get; set; }
		public string Remarks { get; set; }
		public string ProveRemarks { get; set; }
	}
}


