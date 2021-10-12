using System;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Models
{
    public class UsersGroupRelationUpdateDto
	{
		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id { get; set; }

		/// <summary>
		/// 用户Id
		/// </summary>
		[Display(Name = "用户Id")]
		public String UsersId {get;set;}

		/// <summary>
		/// 用户名称
		/// </summary>
		[Display(Name = "用户名称")]
		public String UsersName { get; set; }

		/// <summary>
		/// 组Id
		/// </summary>
		[Display(Name = "组Id")]
		public String GroupId {get;set;}

		/// <summary>
		/// 组名称
		/// </summary>
		[Display(Name = "组名称")]
		public String GroupName { get; set; }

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
