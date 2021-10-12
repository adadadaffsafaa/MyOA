using System;
using System.ComponentModel;
using System.Security.Principal;

namespace JC.Core.Data.Entity
{
    /// <summary>
    /// 基础实体
    /// </summary>
    [Description("基础实体")]
    public class BaseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [Description("主键")]
        public string Id { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime CreateDateTime { get; set; }

        [Description("创建者")]
        public string Creator { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        [Description("更新人")]
        public string Updater { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Description("更新时间")]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("是否删除")]
        public bool IsDeleted { get; set; }
    }

    /// <summary>
    /// 基础实体扩展
    /// </summary>
    [Description("基础实体扩展")]
    public static class BaseEntityExtention
    {
        /// <summary>
        /// 默认值初始化
        /// </summary>
        /// <param name="entity"></param>
        [Description("默认值初始化")]
        public static void Init(this BaseEntity entity)
        {
            entity.Id = Guid.NewGuid().ToString("N");
            entity.CreateDateTime = DateTime.Now;
            entity.IsDeleted = false;
        }
    }
}
