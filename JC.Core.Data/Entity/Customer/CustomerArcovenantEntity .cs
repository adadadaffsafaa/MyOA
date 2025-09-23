using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Customer
{
    /// <summary>
    /// 客户合同（customerarcovenant）实体
    /// </summary>
    [Description("客户合同表实体")]
    public class CustomerArcovenantEntity : BaseEntity
    {
        /// <summary>
        /// 客户档案id
        /// </summary>
        [MaxLength(36)]
        [Description("客户档案id")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        /// 客户名称
        /// </summary>
        [MaxLength(60)]
        [Description("客户名称")]
        public string CustomerUnit { get; set; }

        /// <summary>
        /// 合同名称
        /// </summary>
        [MaxLength(255)]
        [Description("合同名称")]
        public string CovenantName { get; set; }

        /// <summary>
        /// 合同开始时间
        /// </summary>
        [Description("合同开始时间")]
        public DateTime? CovenantStartDate { get; set; }

        /// <summary>
        /// 合同截至时间
        /// </summary>
        [Description("合同截至时间")]
        public DateTime? CovenantExpireDate { get; set; }

        /// <summary>
        /// 附件（文本或序列化的附件信息）
        /// </summary>
        [Description("附件")]
        public string Enclosure { get; set; }
    }
}
