using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class TGroupAddDto
	{
		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public Guid Id { get; set; }

		/// <summary>
		/// 组名称
		/// </summary>
		[Display(Name = "组名称"),Required(ErrorMessage = "组名称不能为空")]
		[Remote("VerifyGroupName", "TGroup", ErrorMessage = "组名称已经存在")]
		public String GroupName {get;set;}

		/// <summary>
		/// 父组Id
		/// </summary>
		[Display(Name = "父组Id")]
		public String ParentGroupId {get;set;}

		/// <summary>
		/// 父组名称
		/// </summary>
		[Display(Name = "父组名称")]
		public String ParentGroupName { get; set; }

		/// <summary>
		/// 部门名称
		/// </summary>
		[Display(Name = "部门名称")]
		public String DepartmentName { get; set; }

		/// <summary>
		/// 部门名称扩展
		/// </summary>
		[Display(Name = "部门名称扩展")]
		public String DepartmentNameExt { get; set; }

		/// <summary>
		/// 组描述
		/// </summary>
		[Display(Name = "组描述")]
		public String Description {get;set;}

		/// <summary>
		/// 组长
		/// </summary>
		[Display(Name = "组长")]
		public String TeamLeader { get; set; }

		/// <summary>
		/// 组长扩展
		/// </summary>
		[Display(Name = "组长扩展")]
		public String TeamLeaderExt { get; set; }

		/// <summary>
		/// 组长id
		/// </summary>
		[Display(Name = "组长id")]
		public String TeamLeaderId { get; set; }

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