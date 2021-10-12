using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.parts
{
	/// <summary>
	/// 新装表Entity
	/// </summary>
	[Description("新装信息表Update")]
	public class partsUpdateDto
	{
				/// <summary>
		/// 配件名称
		/// </summary>
		[Display(Name = "配件名称")]
		public String PartsName {get;set;}

		/// <summary>
		/// 配件数量
		/// </summary>
		[Display(Name = "配件数量")]
		public String PartsNum {get;set;}

		/// <summary>
		/// 配件类型
		/// </summary>
		[Display(Name = "配件类型")]
		public String PartsType {get;set;}

		/// <summary>
		/// 新装表关联ID
		/// </summary>
		[Display(Name = "新装表关联ID")]
		public String InstallID {get;set;}

		/// <summary>
		/// 仓库Sim卡车辆关联ID
		/// </summary>
		[Display(Name = "仓库Sim卡车辆关联ID")]
		public string CKSimInfoID { get; set; }

		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id {get;set;}

		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public DateTime CreateDateTime {get;set;}

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator {get;set;}

		/// <summary>
		/// 更新人
		/// </summary>
		[Display(Name = "更新人")]
		public String Updater {get;set;}

		/// <summary>
		/// 更新时间
		/// </summary>
		[Display(Name = "更新时间")]
		public DateTime? UpdateTime {get;set;}

		/// <summary>
		/// 是否删除
		/// </summary>
		[Display(Name = "是否删除")]
		public Boolean IsDeleted {get;set;}



	}
}
