using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 客户联系表实体
    /// </summary>
    [Description("客户跟进记录表实体")]
    public class CustomerContactEntity : BaseEntity
    {
        /// <summary>
        /// 创建者Id
        /// </summary>
        [Description("创建者Id")]
        public string CreatorId { get; set; }

        /// <summary>
        /// 更新人Id
        /// </summary>
        [Description("更新人Id")]
        public string UpdaterId { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [Description("联系人电话")]
        public string ContactNumber { get; set; }

        /// <summary>
        ///  联系人
        /// </summary>
        [Description("联系人")]
        public string ContactPerson { get; set; }
    }
}
