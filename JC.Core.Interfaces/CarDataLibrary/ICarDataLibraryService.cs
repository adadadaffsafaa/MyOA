using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Filters.CarDataLibrary;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库接口
    /// </summary>
    public interface ICarDataLibraryService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarDataLibraryDto>> SearchAsync(CarDataLibraryFilters filters);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CarDataLibraryAddDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CarDataLibraryDto> FindAsync(string id);

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CarDataLibraryUpdateDto dto);
    }
}
