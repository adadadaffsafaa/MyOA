using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Entity.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色实体
    /// </summary>
    [Description("钉钉角色实体")]
    public class DingTalkRolesEntity : BaseEntity
    {
        /// <summary>
        /// 钉钉角色名称
        /// </summary>
        [Description("钉钉角色名称")]
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Description("描述")]
        public string Description { get; set; }
    }
}
