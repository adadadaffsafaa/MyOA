using JC.Core.Models.YjCar;
using JC.Core.Models.Filters.YjCar;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using JC.Core.Models.Enum;

namespace JC.Core.Interfaces.YJData
{
    public interface IOilAbnormalService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(YjCarAddDto dto);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddHistory(OilAbnormalDto dto,string userid);

        /// <summary>
        /// 添加油针坏车辆信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="userid">用户ID</param>
        /// <returns></returns>
        Task<string> AddOilNeedleBrokenCar(OilAbnormalDto dto, string userid);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> HandleAsync(OilAbnormalDto dto,string userid);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> NeedleHandleAsync(OilAbnormalDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<OilAbnormalDto> FindAsync(string id);

        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<YjCarDto> Getcarinfo(string id);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<OilAbnormalDto> FindHistoryAsync(string id);

        /// <summary>
        /// 根据id查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<OilAbnormalDto> FindAsyncAll(string id);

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
        Task<PagedResult<OilAbnormalDto>> SearchAsync(YjCarFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OilAbnormalDto>> SearchHistoryAsync(YjCarFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OilAbnormalDto>> SearchAddOilAsync(YjCarFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OilAbnormalDto>> SearchAsyncneedle(YjCarFilters filters);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> ExportAsync(YjCarFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OilAbnormalDto>> SearchHistoryAsyncneedle(YjCarFilters filters);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OilAbnormalDto>> SearchBrokenAsyncneedle(YjCarFilters filters);

        Task<string> GetOilcarnum();

        Task<string> FindAddoilsjsj();

        /// <summary>
        /// 查询油量表
        Task<DataTable> Findoilvel(string q);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> oilImportExcel(YjCarFilters filter);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> oilAbnoemalImportExcel(YjCarFilters filter);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<bool> oilneedleImportExcel(YjCarFilters filter);
    }
}