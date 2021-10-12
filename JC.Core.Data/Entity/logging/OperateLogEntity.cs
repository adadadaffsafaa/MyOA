using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace JC.Core.Data.Entity.logging
{
    [Description("操作日志信息")]
    /// <summary>
    /// 操作日志实体
    /// </summary>
    public class OperateLogEntity:BaseEntity
    {
        /// <summary>
        /// 操作数据ID
        /// </summary>
        public string DataId { get; set; }
        /// <summary>
        /// 获取或设置 执行的功能名称
        /// </summary>
        public string FunctionName { get; set; }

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
        /// 操作类型
        /// </summary>
        public int OperatorType { get; set; }

        /// <summary>
        /// 获取或设置 数据日志集合
        /// </summary>
        public virtual IList<DataLogEntity> DataLogs { get; set; }
    }
}
