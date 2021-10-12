using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.logging
{
    [Description("系统-数据日志信息")]
    public class DataLogDto
    {
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateDateTime { get; set; }

        public String CreateDateTimeString { get; set; }

        /// <summary>
        /// 初始化一个<see cref="DataLog"/>类型的新实例
        /// </summary>
        public DataLogDto()
            : this(null, null, OperatingType.Query)
        { }

        /// <summary>
        /// 初始化一个<see cref="DataLog"/>类型的新实例
        /// </summary>
        public DataLogDto(string entityName, string name, OperatingType operatingType)
        {
            EntityName = entityName;
            Name = name;
            OperateType = operatingType;
            LogItems = new List<DataLogItemDto>();
        }

        /// <summary>
        /// 获取或设置 类型名称
        /// </summary>
        [StringLength(500)]
        [Display(Name = "类型名称")]
        public string EntityName { get; set; }

        /// <summary>
        /// 获取或设置 实体名称
        /// </summary>
        [Display(Name = "实体名称")]
        public string Name { get; set; }

        //组合显示
        public string OperatorName { get; set; }

        /// <summary>
        /// 获取或设置 数据编号
        /// </summary>
        [StringLength(150)]
        [DisplayName("主键值")]
        public string EntityKey { get; set; }

        /// <summary>
        /// 获取或设置 操作类型
        /// </summary>
        [Description("操作类型")]
        public OperatingType OperateType { get; set; }

        /// <summary>
        /// 获取或设置 操作日志信息
        /// </summary>
        public virtual OperateLogDto OperateLog { get; set; }

        /// <summary>
        /// 获取或设置 操作明细
        /// </summary>
        public virtual ICollection<DataLogItemDto> LogItems { get; set; }
    }


    /// <summary>
    /// 实体数据日志操作类型
    /// </summary>
    public enum OperatingType
    {
        /// <summary>
        /// 查询
        /// </summary>
        Query = 0,

        /// <summary>
        /// 新建
        /// </summary>
        Insert = 10,

        /// <summary>
        /// 更新
        /// </summary>
        Update = 20,

        /// <summary>
        /// 删除
        /// </summary>
        Delete = 30
    }
}
