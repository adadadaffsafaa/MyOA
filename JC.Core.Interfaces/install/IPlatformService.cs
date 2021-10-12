using JC.Core.Models.Install;
using JC.Core.Models.Filters.Install;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Models;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Models.CKSIMInfo;

namespace JC.Core.Interfaces.Install
{
    public interface IPlatformService
    {


        /// <summary>
        /// 更新车辆形式
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsynccar(InstallCKSIMInfoDto dto);

        /// <summary>
        /// 根据主键查询模型车辆形式
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallCKSIMInfoDto> FindAsynccar(string id);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(InstallUpdateDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> CKUpdateAsync(CKSIMInfoUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<InstallDto> FindAsync(string id);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CKSIMInfoUpdateDto> CKFindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallDto>> SearchAsync(InstallFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallCKSIMInfoDto>> SearchAsync_car(CKSIMInfoFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallCKSIMInfoDto>> SearchAsyncKB(CKSIMInfoFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CKSIMInfoDto>> ProcessSearchAsync(CKSIMInfoFilters filters, string id);
    }
}