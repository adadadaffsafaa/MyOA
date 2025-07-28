using JC.Core.Infrastructure.Extentions;
using JC.Core.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.SMS
{

	public class SMSDataAddDto
	{
				/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public Guid Id {get;set;}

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
        /// 发送状态
        /// </summary>
        [Display(Name = "发送状态")]
        public SMSStatus Status { get; set; }

        /// <summary>
        /// 状态名称
        /// </summary>
        public string StatusName
        {
            get
            {
                return Status.GetDescriptionForEnum();
            }
        }

        /// <summary>
		/// 发送场景
		/// </summary>
		[Display(Name = "发送场景")]
        public Int32 Scene { get; set; }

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
        /// 发送异常信息
        /// </summary>
        [Display(Name = "发送异常信息")]
        public String ErrorMsg { get; set; }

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
        /// 模板参数
        /// </summary>
        [Display(Name = "模板参数")]
        public string TemplateParam { get; set; }


        /// <summary>
        /// 模板Josn参数
        /// </summary>
        [Display(Name = "模板Josn参数")]
        public string TemplateParamJson { get; set; }

        /// <summary>
        /// 短信签名
        /// </summary>
        [Display(Name = "短信签名")]
        public string Sign { get; set; }

        /// <summary>
        /// 模板代码
        /// </summary>
        [Display(Name = "模板代码")]
        public string TemplateCode { get; set; }


        /// <summary>
        /// 车牌号
        /// </summary>
        [Display(Name = "车牌号")]
        public string carnum { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Display(Name = "联系电话")]
        public string hotline { get; set; }


        /// <summary>
        /// 超速报警条数
        /// </summary>
        [Display(Name = "超速报警条数")]
        public string csnum { get; set; }


        /// <summary>
        /// 疲劳报警条数
        /// </summary>
        [Display(Name = "疲劳报警条数")]
        public string plnum { get; set; }

        /// <summary>
        /// 发送回执 ID
        /// </summary>
        [Display(Name = "发送回执ID")]
        public string BizId { get; set; }

        /// <summary>
        /// 个人货车客服电话
        /// </summary>

        public string personPhone {  get; set; }

        /// <summary>
        /// 发送来源数据Id
        /// </summary>
        public string DataId { get; set; }

    }
}