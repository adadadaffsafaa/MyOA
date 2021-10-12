using JC.Core.Data.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.XJData
{
    public interface IAppMaintainDataService
    {
        /// <summary>
        /// 获取当前小组维护任务数  董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        Task<IActionResult> GetGroupMaintainCountAsync(string querytime, string groupmembers);

        /// <summary>
        /// 获取当前小组未完成维护任务列表 董晓凤20210301添加
        /// </summary>
        /// <param name="querytime">时间段，用逗号分隔</param>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<IActionResult> PostMaintainTaskListAsync(string querytime, string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取当前小组超半月未完成维护的任务列表  董晓凤20210301添加
        /// </summary>
        /// <param name="groupmembers">当前小组人员的拼接，用逗号分隔</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        Task<IActionResult> PostOverMaintainTaskListAsync(string groupmembers, int pageIndex, int pageSize, string key);

        /// <summary>
        /// 获取字典中的数据
        /// </summary>
        /// <param name="typeGroupCode">参数</param>
        /// <returns></returns>
        Task<List<TypeExt>> GetPartsInfo(string typeGroupCode);
    }
}
