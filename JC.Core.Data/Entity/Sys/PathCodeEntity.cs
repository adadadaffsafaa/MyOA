using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 路径码实体
    /// </summary>
    [Description("路劲码实体")]
    public class PathCodeEntity : BaseEntity
    {
        /// <summary>
        /// 路径码
        /// </summary>
        [Description("路径码")]
        public string Code { get; set; }

        /// <summary>
        /// 路径码长度
        /// </summary>
        [Description("路径码长度")]
        public int Len { get; set; }
    }
}
