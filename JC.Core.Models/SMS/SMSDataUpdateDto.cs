using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.SMS
{

	public class SMSDataUpdateDto
	{
				/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id {get;set;}

		/// <summary>
		/// 短信内容
		/// </summary>
		[Display(Name = "短信内容")]
		public String Content {get;set;}

		/// <summary>
		/// 手机号码
		/// </summary>
		[Display(Name = "手机号码")]
		public String Phone {get;set;}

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

        /// <summary>
        /// 发送回执 ID
        /// </summary>
        [Display(Name = "发送回执ID")]
        public string BizId { get; set; }



    }
}
