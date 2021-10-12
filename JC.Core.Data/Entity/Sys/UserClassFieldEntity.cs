using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 用户实体字段表
    /// </summary>
    public class UserClassFieldEntity : BaseEntity
    {
        [Description("用户ID")]
        /// <summary>
        /// 用户ID
        /// </summary>
        public string UserId { get; set; }

        [Description("实体类型名称")]
        /// <summary>
        /// 获取或设置 实体类型全名
        /// </summary>
        public string ClassName { get; set; }

        [Description("实体字段")]
        /// <summary>
        /// 获取或设置 实体字段
        /// </summary>
        public string EntityField { get; set; }

        [Description("实体字段描述")]
        /// <summary>
        /// 获取或设置 实体字段描述
        /// </summary>
        public string EntityFieldDescribe { get; set; }
    }
}
