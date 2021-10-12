using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 字典类型
    /// </summary>
    [Description("字典类型")]
    public class TypeGroupEntity : BaseEntity
    {
        /// <summary>
        /// 类型Code
        /// </summary>
        [Description("类型Code")]
        public string TypeGroupCode { get; set; }

        /// <summary>
        /// 类型名称
        /// </summary>
        [Description("类型名称")]
        public string TypeGroupName { get; set; }


        /// <summary>
        /// 此部字典的字典组
        /// </summary>
        [Description("此类型下的数据字典")]
        public virtual IList<TypeEntity> Types { get; set; }

    }
}
