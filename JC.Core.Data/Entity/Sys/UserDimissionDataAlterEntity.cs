using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.Sys
{
    [Description("用户离职资料变更实体")]
    /// <summary>
    /// 用户离职资料变更实体
    /// </summary>
    public class UserDimissionDataAlterEntity : BaseEntity
    {
        /// <summary>
        /// 用户id
        /// </summary>
        [Description("用户id")]
        public string UserId { get; set; }

        /// <summary>
        /// 类型（0-客户档案、1-基础资料、2-新装挂账）
        /// </summary>
        [Description("类型（0-客户档案、1-基础资料、2-新装挂账）")]
        public int Type { get; set; }

        /// <summary>
        /// 关联表id
        /// </summary>
        [Description("关联表id")]
        public string RelevancyTableId { get; set; }

        /// <summary>
        /// 变更前用户名称
        /// </summary>
        [Description("变更前用户名称")]
        public string AlterBeforeUserName { get; set; }

        /// <summary>
        /// 变更前用户id
        /// </summary>
        [Description("变更前用户id")]
        public string AlterBeforeUserId { get; set; }

        /// <summary>
        ///  变更后用户名称
        /// </summary>
        [Description("变更后用户名称")]
        public string AlterAfterUserName { get; set; }

        /// <summary>
        ///  变更后用户id
        /// </summary>
        [Description("变更后用户id")]
        public string AlterAfterUserId { get; set; }
    }
}
