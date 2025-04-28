using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.SMS
{

	public class SmsTemplateDto
	{
				/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id {get;set;}

		/// <summary>
		/// 短信签名
		/// </summary>
		[Display(Name = "短信签名")]
		public String Sign {get;set;}

		/// <summary>
		/// 模板内容
		/// </summary>
		[Display(Name = "模板内容")]
		public String Content {get;set;}

		/// <summary>
		/// 发送场景
		/// </summary>
		[Display(Name = "发送场景")]
		public SMSScene Scene {get;set;}

		/// <summary>
		/// 场景名称
		/// </summary>
		public string SceneName
		{
			get
			{
				return Scene.GetDescriptionForEnum();
			}
		}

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
        /// 模板代码
        /// </summary>
        [Display(Name = "模板代码")]
        public string TemplateCode { get; set; }

        /// <summary>
        /// 模板参数
        /// </summary>
        [Display(Name = "模板参数")]
        public string TemplateParam { get; set; }


    }
}