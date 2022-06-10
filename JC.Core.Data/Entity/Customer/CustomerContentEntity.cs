using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 客户档案表
    /// </summary>
    [Description("客户档案编辑记录表实体")]
    public class CustomerContentEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        [Description("创建者")]
        public string Creator { get; set; }

        [Description("客户档案Id")]
        public string CustomerArchivesId { get; set; }

        [Description("变更内容")]
        public string ModifiedContent { get; set; }
    }
}
