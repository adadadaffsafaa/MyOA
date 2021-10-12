using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.logging
{
    [Description("权限-功能信息")]
    public class FunctionEntity:BaseEntity
    {
        [Description("功能名称")]
        /// <summary>
        /// 获取 功能名称
        /// </summary>
        public string Name { get; set; }

        [Description("区域名称")]
        /// <summary>
        /// 获取或设置 区域名称
        /// </summary>
        public string Area { get; set; }

        [Description("控制器名称")]
        /// <summary>
        /// 获取或设置 控制器名称
        /// </summary>
        public string Controller { get; set; }

        [Description("功能名称")]
        /// <summary>
        /// 获取或设置 功能名称
        /// </summary>
        public string Action { get; set; }

        [Description("功能类型")]
        /// <summary>
        /// 获取 功能类型
        /// </summary>
        public int FunctionType { get; set; }

        [Description("功能类型是否更改过")]
        /// <summary>
        /// 获取或设置 功能类型是否更改过，如为true，刷新功能时将忽略功能类型
        /// </summary>
        public bool IsTypeChanged { get; set; }

        [Description("是否启用操作日志")]
        /// <summary>
        /// 获取 是否启用操作日志
        /// </summary>
        public bool OperateLogEnabled { get; set; }

        [Description("是否启用数据日志")]
        /// <summary>
        /// 获取 是否启用数据日志
        /// </summary>
        public bool DataLogEnabled { get; set; }

        [Description("数据缓存时间")]
        /// <summary>
        /// 获取或设置 数据缓存时间（秒）
        /// </summary>
        public int CacheExpirationSeconds { get; set; }

        [Description("是否相对过期时间")]
        /// <summary>
        /// 获取或设置 是否相对过期时间，否则为绝对过期
        /// </summary>
        public bool IsCacheSliding { get; set; }

        [Description("功能提供者")]
        /// <summary>
        /// 获取或设置 功能提供者，如Mvc，WebApi，SignalR等，用于功能的技术分组
        /// </summary>
        public int PlatformToken { get; set; }

        [Description("功能地址")]
        /// <summary>
        /// 获取或设置 功能地址
        /// </summary>
        public string Url { get; set; }

        [Description("是否控制器")]
        /// <summary>
        /// 获取或设置 是否控制器，如果为false，则此记录为action的记录
        /// </summary>
        public bool IsController { get; set; }

        [Description("是否Ajax记录")]
        /// <summary>
        /// 获取或设置 是否Ajax记录
        /// </summary>
        public bool IsAjax { get; set; }

        [Description("是否子功能")]
        /// <summary>
        /// 获取或设置 是否子功能
        /// </summary>
        public bool IsChild { get; set; }

        [Description("是否锁定")]
        /// <summary>
        /// 获取或设置 是否锁定
        /// </summary>
        public bool IsLocked { get; set; }

        [Description("是否自定义功能")]
        /// <summary>
        /// 获取或设置 是否自定义功能
        /// </summary>
        public bool IsCustom { get; set; }

       // [Description("是否已逻辑删除")]
        /// <summary>
        /// 获取或设置 是否已逻辑删除
        /// </summary>
       // public bool IsDeleted { get; set; }
    }
}
