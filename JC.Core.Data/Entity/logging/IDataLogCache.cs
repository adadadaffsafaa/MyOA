using JC.Core.Data.Entity.logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.CoreInterfaces.Logging
{
    public interface IDataLogCache
    {
        /// <summary>
        /// 获取 数据日志集合
        /// </summary>
        IEnumerable<DataLogEntity> DataLogs { get; }

        /// <summary>
        /// 向缓存中添加数据日志信息
        /// </summary>
        /// <param name="dataLog">数据日志信息</param>
        void AddDataLog(DataLogEntity dataLog);
    }
}
