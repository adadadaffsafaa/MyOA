using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace JC.Core.Data.Entity.logging
{
    [Description("数据日志Elastic")]
    /// <summary>
    /// 数据日志Elastic
    /// </summary>
    public class DataLogElastic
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
        public string OperatorLoginName { get; set; }

        /// <summary>
        /// 操作人真实姓名
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 操作IP
        /// </summary>
        public string OperatorIp { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [Description("创建日期")]
        public DateTime Timestamp { get; set; }= DateTime.Now;

        /// <summary>
        /// 获取或设置 操作明细
        /// </summary>
        public virtual IList<DataLogItemElastic> LogItems { get; set; }
    }
}
