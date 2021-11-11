using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.CKSIMInfo
{
	/// <summary>
	/// 手机安装列表展示形式Dto(子)
	/// </summary>
	public class AppCKSIMInfoDto
	{
		/// <summary>
		/// ID
		/// </summary>
		[Display(Name = "主键"), Required]
		public string Id { get; set; }

		/// <summary>
		/// 车辆名称
		/// </summary>
		[Display(Name = "车辆名称")]
		public string CarNum { get;set;}

		/// <summary>
		/// 安装地址
		/// </summary>
		[Display(Name = "安装地址")]
		public string InstallAddress { get; set; }

		/// <summary>
		/// 协调是否审核
		/// </summary>
		[Display(Name = "协调是否审核")]
		public String XTYNExamine { get; set; }

		/// <summary>
		/// 协调是否审核标识
		/// </summary>
		[Display(Name = "协调是否审核标识")]
		public bool XTYNExamineBiaoshi { get; set; }

		/// <summary>
		/// 安装时间
		/// </summary>
		[Display(Name = "安装时间")]
		public string installTimestring { get; set; }

	}
}