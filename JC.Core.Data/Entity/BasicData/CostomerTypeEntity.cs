using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    [Description("客户级别信息")]
    /// <summary>
    /// 客户级别实体
    /// </summary>
    public class CostomerTypeEntity : BaseEntity
    {

        /// <summary>
        /// 客户级别
        /// </summary>
        [Description("客户级别")]
        public string CostomerType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        public string Remarks { get; set; }

        /// <summary>
        /// 沟通天数
        /// </summary>
        public int XJDay { get; set; }

        /// <summary>
        /// 维护天数
        /// </summary>
        public int MaintainDay { get; set; }

        /// <summary>
        /// 服务标准
        /// </summary>
        public string ServiceStandard { get; set; }

        /// <summary>
        /// 用户列表
        /// </summary>
        public virtual IList<XJUserEntity> XJUsers { get; set; }
    }
}
