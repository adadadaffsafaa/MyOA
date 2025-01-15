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
    /// 账号下车队的异常车辆-接口
    /// </summary>
    public interface ICarAbnormalService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarAbnormalDto>> SearchAsync(string id,CarAbnormalFilters filters);

        /// <summary>
        /// 分页搜索-查询车队下的异常车辆
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarAbnormalDto>> SearchAsync_CarAbnormal(string id, CarAbnormalFilters filters);

        /// <summary>
        /// 添加账号下车队的异常车辆
        /// </summary>
        /// <param name="dto">添加账号下车队的异常车辆模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CarAbnormalAddDto dto);

        /// <summary>
        /// 批量添加账号下车队的异常车辆
        /// </summary>
        /// <param name="dto">添加账号下车队的异常车辆模型</param>
        /// <returns></returns>
        Task<bool> BatchAddAsync(List<CarAbnormalAddDto> dtoList);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CarAbnormalUpdateDto dto);

        /// <summary>
        /// 批量更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsyncAll(CarAbnormalUpdateDto dto);

        /// <summary>
        /// 登记历史巡检正常车辆
        /// </summary>s
        /// <param name="id">ID</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        Task<bool> AddToHistoryXJNormal(string id,string userid);

        /// <summary>
        /// 账号下登记历史巡检正常车辆
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        Task<bool> AddToHistoryXJNormal_Account(string id, string userid);


        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CarAbnormalDto> FindAsync(string id);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CarAbnormalDto> FindAsyncAll(string id);

    }
}
