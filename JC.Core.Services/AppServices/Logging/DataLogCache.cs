using JC.Core.Data.Entity.logging;
using JC.CoreInterfaces.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.CoreServices.AppServices.Logging
{
    public class DataLogCache: IDataLogCache
    {
        private readonly IList<DataLogEntity> _dataLogs;

        /// <summary>
        /// 初始化一个<see cref="DataLogCache"/>类型的新实例
        /// </summary>
        public DataLogCache()
        {
            _dataLogs = new List<DataLogEntity>();
        }

        /// <summary>
        /// 获取 数据日志集合
        /// </summary>
        public IEnumerable<DataLogEntity> DataLogs
        {
            get { return _dataLogs; }
        }

        /// <summary>
        /// 向缓存中添加数据日志信息
        /// </summary>
        /// <param name="dataLog">数据日志信息</param>
        public void AddDataLog(DataLogEntity dataLog)
        {
            _dataLogs.Add(dataLog);
        }
    }
}
