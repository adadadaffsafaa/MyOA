using JC.Core.Infrastructure;
using JC.Core.Models.Filters.Install;
using JC.Core.Models.Install;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.install
{
    public interface IInstallAbnormalRecordService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAbnormalRecordDto>> SearchAsync(InstallAbnormalRecordFilters filters);
    }
}
