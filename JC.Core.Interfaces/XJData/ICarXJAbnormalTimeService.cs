using JC.Core.Models.Filters.XJData;
using JC.Core.Models.XJData;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.XJData
{
    /// <summary>
    /// 车辆巡检设置异常时间
    /// </summary>
    public interface ICarXJAbnormalTimeService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarXJAbnormalTimeDto>> SearchAsync(CarXJAbnormalTimeFilters filters);


        /// <summary>
        /// 添加车辆巡检设置异常时间
        /// </summary>
        /// <param name="dto">添加车辆巡检设置异常时间模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CarXJAbnormalTimeAddDto dto);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="sel">主键</param>
        /// <returns></returns>
        Task<CarXJAbnormalTimeDto> FindAsync(string id);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CarXJAbnormalTimeUpdateDto dto);

    }
}
