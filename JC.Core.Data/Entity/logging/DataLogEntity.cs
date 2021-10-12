using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.logging
{
    [Description("系统-数据日志信息")]
    /// <summary>
    /// 数据日志信息类
    /// </summary>
    public class DataLogEntity:BaseEntity
    {
        [Description("类型名称")]
        /// <summary>
        /// 获取或设置 类型名称
        /// </summary>
        public string EntityName { get; set; }

        [Description("实体名称")]
        /// <summary>
        /// 获取或设置 实体名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置 数据编号
        /// </summary>
        public string EntityKey { get; set; }

        /// <summary>
        /// 获取或设置 操作类型
        /// </summary>
        public int OperateType { get; set; }

        /// <summary>
        /// 获取或设置 操作日志信息
        /// </summary>
        public virtual UserEntity UserEntity { get; set; }

        /// <summary>
        /// 操作日志ID
        /// </summary>
        public string OperateId { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public string OperatorId { get; set; }

        /// <summary>
        /// 操作人登陆名
        /// </summary>
        public String OperatorLoginName { get; set; }

        /// <summary>
        /// 操作人真实姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        public string OperatorIp { get; set; }

        /// <summary>
        /// 获取或设置 操作日志信息
        /// </summary>
        public virtual OperateLogEntity OperateLog { get; set; }

        /// <summary>
        /// 获取或设置 操作明细
        /// </summary>
        public virtual IList<DataLogItemEntity> LogItems { get; set; }
    }
}
