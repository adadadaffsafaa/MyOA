using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.XJData
{

	public class AbnormalRecordAddDto
	{
				/// <summary>
		/// 维护跟进表id
		/// </summary>
		[Display(Name = "维护跟进表id")]
		public String MaintainDataID {get;set;}

		/// <summary>
		/// 车牌号
		/// </summary>
		[Display(Name = "车牌号")]
		public String CarNum {get;set;}

		/// <summary>
		/// 故障类型
		/// </summary>
		[Display(Name = "故障类型")]
		public String FaultType {get;set;}

		/// <summary>
		/// 异常类型
		/// </summary>
		[Display(Name = "异常类型")]
		public String AbnormalType {get;set;}

		/// <summary>
		/// 异常情况
		/// </summary>
		[Display(Name = "异常情况")]
		public String AbnormalSituation {get;set;}

		/// <summary>
		/// 下次预约时间
		/// </summary>
		[Display(Name = "下次预约时间")]
		public DateTime? NexTimeOfAppointment {get;set;}

		/// <summary>
		/// 技术建议
		/// </summary>
		[Display(Name = "技术建议")]
		public String TechnicalProposal {get;set;}

		/// <summary>
		/// 定位地址
		/// </summary>
		[Display(Name = "定位地址")]
		public String GPSAddress {get;set;}

		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public Guid Id {get;set;}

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
		/// 图片
		/// </summary>
		[Display(Name = "图片")]
		public string Image { get; set; }



	}
}