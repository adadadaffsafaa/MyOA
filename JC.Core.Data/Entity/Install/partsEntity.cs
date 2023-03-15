using JC.Core.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.Install
{
    /// <summary>
    /// 常规配件存放表Entity
    /// </summary>
    [Description("常规配件存放表")]
    public class partsEntity : BaseEntity
    {
        /// <summary>
        /// 配件名称
        /// </summary>
        [Description("配件名称")]
        public string PartsName { get; set; }

        /// <summary>
        /// 配件数量
        /// </summary>
        [Description("配件数量")]
        public string PartsNum { get; set; }

        /// <summary>
        /// 配件类型
        /// </summary>
        [Description("配件类型")]
        public string PartsType { get; set; }

        /// <summary>
        /// 新装表关联ID
        /// </summary>
        [Description("新装表关联ID")]
        public string InstallID { get; set; }

        /// <summary>
        /// 仓库Sim卡车辆关联ID
        /// </summary>
        [Description("仓库Sim卡车辆关联ID")]
        public string CKSimInfoID { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        [Description("数据来源")]
        public DataSourceType DataSource { get; set; }

    }
}
