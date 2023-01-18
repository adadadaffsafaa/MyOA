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
    /// 客户跟进记录表实体
    /// </summary>
    [Description("客户跟进记录表实体")]
    public class CustomerFollowRecordEntity : BaseEntity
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
        /// 客户档案Id
        /// </summary>
        [Description("客户档案Id")]
        public string CustomerArchivesId { get; set; }

        /// <summary>
        ///  上次跟进时间
        /// </summary>
        [Description(" 上次跟进时间")]
        public DateTime? LastFollowUpDate { get; set; }

        /// <summary>
        ///  下次跟进时间
        /// </summary>
        [Description("下次跟进时间")]
        public DateTime? NextFollowUpDate { get; set; }

        /// <summary>
        ///  客户名称
        /// </summary>
        [Description("客户名称")]
        public string CustomerName { get; set; }

        /// <summary>
        ///  客户联系表id
        /// </summary>
        [Description("客户联系表id")]
        public string CustomerContactId { get; set; }

        /// <summary>
        ///  跟进类型
        /// </summary>
        [Description("跟进类型")]
        public string FollowUpType { get; set; }

        /// <summary>
        ///  跟进描述
        /// </summary>
        [Description("跟进描述")]
        public string FollowUpDescription { get; set; }

        /// <summary>
        ///  地址
        /// </summary>
        [Description("地址")]
        public string Address { get; set; }

        /// <summary>
        ///  跟进人
        /// </summary>
        [Description("跟进人")]
        public string FollowUpPerson { get; set; }
    }
}
