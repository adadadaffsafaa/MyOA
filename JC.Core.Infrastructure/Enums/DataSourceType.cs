using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Infrastructure.Enums
{
    /// <summary>
    /// 数据来源枚举
    /// </summary>
    public enum DataSourceType
    {
        /// <summary>
        /// 客户管理系统
        /// </summary>
        CustomerManage = 0,

        /// <summary>
        /// PC端
        /// </summary>
        PC = 1,

        /// <summary>
        /// 钉钉微应用
        /// </summary>
        DingTalk = 2,

        /// <summary>
        /// 导入
        /// </summary>
        Import = 3,
    }
}
