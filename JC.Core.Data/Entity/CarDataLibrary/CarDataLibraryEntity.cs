using JC.Core.Data.Entity;
using JC.Core.Infrastructure.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace JC.Core.Data.Entity.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库实体
    /// </summary>
    [Description("车辆资料库实体")]
    public class CarDataLibraryEntity : BaseEntity
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        [MaxLength(36)]
        public string CarNum { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [Description("客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 车类型
        /// </summary>
        [Description("车类型")]
        public string CarType { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [Description("联系电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }
    }
}
