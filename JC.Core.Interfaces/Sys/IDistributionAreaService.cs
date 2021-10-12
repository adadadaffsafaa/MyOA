using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 区域分配
    /// </summary>
    public interface IDistributionAreaService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
  //      Task<string> Add(DistributionAreaDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
  //      Task<bool> Update(DistributionAreaDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<DistributionAreaDto> FindAsync(string id);

        /// <summary>
        /// 根据行政区域查询模型
        /// </summary>
        /// <param name="areaName">行政区域</param>
        /// <returns></returns>
        Task<DistributionAreaDto> FindByAreaAsync(string areaName);


        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        //     Task<bool> Delete(IList<string> ids);

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="id">区域id，可以为空</param>
        /// <param name="name">区域名称</param>
        /// <returns></returns>
        //     Task<bool> IsExists(string id, string name);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        //     Task<PagedResult<DistributionAreaDto>> Search(BaseFilter filters);

        Task<string> AddAsync(DistributionAreaAddDto dto);

        Task<bool> UpdateAsync(DistributionAreaDto dto);

        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<DistributionAreaDto>> SearchAsync(DistributionAreaFilters filters);

        /// <summary>
        /// 获取所有区域
        /// </summary>
        /// <returns></returns>
        Task<List<DistributionAreaEntity>> GetAllAre();


        /// <summary>
        /// 校验行政区域
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task<bool> ExistsAreaNameAsync(string areaName);
    }
}
