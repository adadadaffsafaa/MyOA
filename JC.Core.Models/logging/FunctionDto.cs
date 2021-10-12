using JC.Core.Infrastructure.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JC.Core.Models.logging
{
    public class FunctionDto
    {
        /// <summary>
        /// Id
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 获取 功能名称
        /// </summary>
        [Required, StringLength(100)]
        [Display(Name = "功能名称")]
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置 区域名称
        /// </summary>
        [StringLength(100)]
        [Display(Name = "区域名称")]
        public string Area { get; set; }

        /// <summary>
        /// 获取或设置 控制器名称
        /// </summary>
        [StringLength(100)]
        [Display(Name = "控制名称")]
        public string Controller { get; set; }

        /// <summary>
        /// 获取或设置 功能名称
        /// </summary>
        [StringLength(100)]
        [Display(Name = "功能名称")]
        public string Action { get; set; }

        /// <summary>
        /// 获取 功能类型
        /// </summary>
        [Display(Name = "功能类型")]
        public FunctionType FunctionType { get; set; }

        /// <summary>
        /// 获取或设置 功能类型是否更改过，如为true，刷新功能时将忽略功能类型
        /// </summary>
        [Display(Name = "功能类型是否更改")]
        public string IsTypeChanged { get; set; }

        /// <summary>
        /// 获取 是否启用操作日志
        /// </summary>
        [Display(Name = "是否启用操作日志")]
        public string OperateLogEnabled { get; set; }

        /// <summary>
        /// 获取 是否启用数据日志
        /// </summary>
        [Display(Name = "是否启用数据日志")]
        public string DataLogEnabled { get; set; }

        /// <summary>
        /// 获取或设置 数据缓存时间（秒）
        /// </summary>
        [Display(Name = "数据缓存时间（秒）")]
        public int CacheExpirationSeconds { get; set; }

        /// <summary>
        /// 获取或设置 是否相对过期时间，否则为绝对过期
        /// </summary>
        public bool IsCacheSliding { get; set; }

        /// <summary>
        /// 获取或设置 功能提供者，如Mvc，WebApi，SignalR等，用于功能的技术分组
        /// </summary>
        public PlatformToken PlatformToken { get; set; }

        /// <summary>
        /// 获取或设置 功能地址
        /// </summary>
        [Display(Name = "功能地址")]
        public string Url { get; set; }

        /// <summary>
        /// 获取或设置 是否控制器，如果为false，则此记录为action的记录
        /// </summary>
        public bool IsController { get; set; }

        /// <summary>
        /// 获取或设置 是否Ajax记录
        /// </summary>
        public bool IsAjax { get; set; }

        /// <summary>
        /// 获取或设置 是否子功能
        /// </summary>
        public bool IsChild { get; set; }

        /// <summary>
        /// 获取或设置 是否锁定
        /// </summary>
        public bool IsLocked { get; set; }

        /// <summary>
        /// 获取或设置 是否自定义功能
        /// </summary>
        public bool IsCustom { get; set; }

        /// <summary>
        /// 获取或设置 是否已逻辑删除
        /// </summary>
        public bool IsDeleted { get; set; }
    }
}
