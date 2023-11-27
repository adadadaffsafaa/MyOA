using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Install
{
	public class InstallAbnormalRecordDto
    {
		/// <summary>
		/// CKSimInfo表id
		/// </summary>
		[Display(Name = "CKSimInfo表id")]
		public string CKSimInfoID { get; set; }

		/// <summary>
		/// 车牌号
		/// </summary>
		[Display(Name = "车牌号")]
		public String CarNum { get; set; }

		/// <summary>
		/// 客户单位
		/// </summary>
		[Display(Name = "客户单位")]
		public String Costomerunit { get; set; }

		/// <summary>
		/// 下单业务员
		/// </summary>
		[Display(Name = "下单业务员")]
		public String Bussiness { get; set; }

		/// <summary>
		/// 异常类型
		/// </summary>
		[Display(Name = "异常类型")]
		public String AbnormalType { get; set; }

		/// <summary>
		/// 异常情况
		/// </summary>
		[Display(Name = "异常情况")]
		public String AbnormalSituation { get; set; }

		/// <summary>
		/// 下次预约时间
		/// </summary>
		[Display(Name = "下次预约时间")]
		public DateTime? NexTimeOfAppointment { get; set; }

		/// <summary>
		/// 技术建议
		/// </summary>
		[Display(Name = "技术建议")]
		public String TechnicalProposal { get; set; }

		/// <summary>
		/// 定位地址
		/// </summary>
		[Display(Name = "定位地址")]
		public String GPSAddress { get; set; }

		/// <summary>
		/// 图片路径
		/// </summary>
		[Display(Name = "图片路径")]
		public string ImgUrl { get; set; }

		/// <summary>
		/// 主键
		/// </summary>
		[Display(Name = "主键")]
		public String Id { get; set; }

		/// <summary>
		/// 创建日期
		/// </summary>
		[Display(Name = "创建日期")]
		public DateTime CreateDateTime { get; set; }

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator { get; set; }

		/// <summary>
		/// 更新人
		/// </summary>
		[Display(Name = "更新人")]
		public String Updater { get; set; }

		/// <summary>
		/// 更新时间
		/// </summary>
		[Display(Name = "更新时间")]
		public DateTime? UpdateTime { get; set; }

		/// <summary>
		/// 是否删除
		/// </summary>
		[Display(Name = "是否删除")]
		public Boolean IsDeleted { get; set; }
	}
}
