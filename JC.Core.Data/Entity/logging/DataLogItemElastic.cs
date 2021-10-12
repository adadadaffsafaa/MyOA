using System.ComponentModel;

namespace JC.Core.Data.Entity.logging
{
    [Description("系统-数据日志明细信息Elastic")]
    public class DataLogItemElastic
    {
        [Description("字段")]
        /// <summary>
        /// 获取或设置 字段
        /// </summary>
        public string Field { get; set; }

        [Description("字段名称")]
        /// <summary>
        /// 获取或设置 字段名称
        /// </summary>
        public string FieldName { get; set; }

        [Description("旧值")]
        /// <summary>
        /// 获取或设置 旧值
        /// </summary>
        public string OriginalValue { get; set; }

        [Description("新值")]
        /// <summary>
        /// 获取或设置 新值
        /// </summary>
        public string NewValue { get; set; }

        [Description("数据类型")]
        /// <summary>
        /// 获取或设置 数据类型
        /// </summary>
        public string DataType { get; set; }
    }
}
