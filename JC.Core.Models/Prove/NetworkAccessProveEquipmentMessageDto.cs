using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Prove
{
    /// <summary>
    /// 入网证明设备信息Dto
    /// </summary>
    [Description("入网证明设备信息Dto")]
    public class NetworkAccessProveEquipmentMessageDto
    {
		/// <summary>
		/// 主键id
		/// </summary>
		[Display(Name = "主键id")]
        public String Id { get; set; }

		/// <summary>
		/// 设备型号拼接批次
		/// </summary>
		[Display(Name = "设备型号拼接批次")]
		public String EquipmentModelAndBatch { get; set; }

		/// <summary>
		/// 设备名称
		/// </summary>
		[Display(Name = "设备名称")]
		public String EquipmentName { get; set; }

		/// <summary>
		/// 设备型号
		/// </summary>
		[Display(Name = "设备型号")]
        public String EquipmentModel { get; set; }

		/// <summary>
		/// 生产厂家
		/// </summary>
		[Display(Name = "生产厂家")]
        public String Manufacturer { get; set; }

		/// <summary>
		/// 批次
		/// </summary>
		[Display(Name = "批次")]
        public String Batch { get; set; }

		/// <summary>
		/// 卫星定位模块型号
		/// </summary>
		[Display(Name = "卫星定位模块型号")]
		public String GpsDeviceType { get; set; }

		/// <summary>
		/// 卫星定位装置模式
		/// </summary>
		[Display(Name = "卫星定位装置模式")]
		public String GpsDeviceMode { get; set; }

		/// <summary>
		/// 创建者
		/// </summary>
		[Display(Name = "创建者")]
		public String Creator { get; set; }

		/// <summary>
		/// 创建时间
		/// </summary>
		[Display(Name = "创建时间")]
		public DateTime CreateDateTime { get; set; }

		/// <summary>
		/// 更新人
		/// </summary>
		[Display(Name = "更新人")]
		public String Updater { get; set; }
	}
}
