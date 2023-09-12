using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Prove
{
    /// <summary>
    /// GPS入网证明实体
    /// </summary>
    public class GpsNetworkAccessProveEntity : BaseEntity
    {
        /// <summary>
        /// 打印人
        /// </summary>
        [Description("打印人")]
        public string Printed { get; set; }

        /// <summary>
        /// 打印时间
        /// </summary>
        [Description("打印时间")]
        public DateTime? PrintedTime { get; set; }

        /// <summary>
        /// 业户/车主
        /// </summary>
        [Description("业户/车主")]
        public string CarOwner { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [Description("联系人")]
        public string Contacts { get; set; }

        /// <summary>
        /// 联系手机
        /// </summary>
        [Description("联系手机")]
        public string ContactPhone { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        public string CarNum { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        [Description("车辆类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 车辆品牌
        /// </summary>
        [Description("车辆品牌")]
        public string CarBrand { get; set; }

        /// <summary>
        /// 车辆型号
        /// </summary>
        [Description("车辆型号")]
        public string CarModel { get; set; }

        /// <summary>
        /// 车架号
        /// </summary>
        [Description("车架号")]
        public string FrameNumber { get; set; }

        /// <summary>
        /// 车载终端型号
        /// </summary>
        [Description("车载终端型号")]
        public string VehicleTerminalModel { get; set; }

        /// <summary>
        /// 生产厂家
        /// </summary>
        [Description("生产厂家")]
        public string ProduceFactory { get; set; }

        /// <summary>
        /// 交通运输部公告批次   
        /// </summary>
        [Description("交通运输部公告批次")]
        public string AnnouncementBatch { get; set; }

        /// <summary>
        /// Sim卡号
        /// </summary>
        [Description("Sim卡号")]
        public string SimCardNumber { get; set; }

        /// <summary>
        /// 入网时间
        /// </summary>
        [Description("入网时间")]
        public DateTime? NetworkAccessDate { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        [Description("经办人")]
        public string HandledBy { get; set; }

        /// <summary>
        /// 经办人手机
        /// </summary>
        [Description("经办人手机")]
        public string HandledByPhone { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>
        [Description("处理状态")]
        public string HandleState { get; set; }
    }
}
