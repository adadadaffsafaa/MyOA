using System;
using System.ComponentModel;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 省市区实体
    /// </summary>
    [Description("省市区实体")]
    public class AreaEntity : BaseEntity
    {
        /// <summary>
        /// 父级Id
        /// </summary>
        [Description("父级ID")]
        public string ParentId { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称")]
        public string Name { get; set; }

        /// <summary>
        /// 全拼
        /// </summary>
        [Description("全拼")]
        public string FullSpelling { get; set; }

        /// <summary>
        /// 简拼
        /// </summary>
        [Description("简拼")]
        public string SimpleSpelling { get; set; }

        /// <summary>
        /// 路劲码
        /// </summary>
        [Description("路径码")]
        public string PathCode { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Description("是否启用")]
        public bool Enabled { get; set; }

        /// <summary>
        /// 层级
        /// </summary>
        [Description("层级")]
        public int Level { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        [Description("显示顺序")]
        public int DisplaySequence { get; set; }
    }
}
