using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Models.logging
{
    /// <summary>
    /// 实体操作日志明细
    /// </summary>
    [Description("系统-数据日志明细信息")]
    public class DataLogItemDto
    {
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 初始化一个<see cref="DataLogItem"/>类型的新实例
        /// </summary>
        public DataLogItemDto()
            : this(null, null)
        { }

        /// <summary>
        ///初始化一个<see cref="DataLogItem"/>类型的新实例
        /// </summary>
        /// <param name="originalValue">旧值</param>
        /// <param name="newValue">新值</param>
        public DataLogItemDto(string originalValue, string newValue)
        {
            OriginalValue = originalValue;
            NewValue = newValue;
        }

        /// <summary>
        /// 获取或设置 字段
        /// </summary>
        public string Field { get; set; }

        /// <summary>
        /// 获取或设置 字段名称
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 获取或设置 旧值
        /// </summary>
        public string OriginalValue { get; set; }

        /// <summary>
        /// 获取或设置 新值
        /// </summary>
        public string NewValue { get; set; }

        /// <summary>
        /// 获取或设置 数据类型
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// 获取或设置 所属数据日志
        /// </summary>
        public virtual DataLogDto DataLog { get; set; }
    }
}
