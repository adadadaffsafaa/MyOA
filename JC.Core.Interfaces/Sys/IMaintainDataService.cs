using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.XJData;
using JC.Core.Models.logging;
using JC.Core.Models.XJData;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public interface IMaintainDataService
    {

        //     Task<string> AddAsync(DistributionAreaAddDto dto);

        //      Task<bool> UpdateAsync(DistributionAreaDto dto);

        //       Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<StatusDto> ImportExcel(MaintainDataFilters filter);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<MaintainDataDto>> SearchAsync(MaintainDataFilters filters);

        /// <summary>
        /// 添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        Task<string> AddAsync(MaintainDataAddDto dto);

        /// <summary>
        /// 根据车牌查看维护跟进表是否存在此车维护单
        /// </summary>
        /// <param name="carNum">根据车牌查看维护跟进表是否存在此车维护单</param>
        /// <returns></returns>
        Task<StatusDto> BusinessAddGetcarInNoaAsync(string carNum);

        /// <summary>
        /// 业务添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        Task<StatusDto> BusinessAddAsync(MaintainDataAddDto dto);

        /// <summary>
        /// 第三方监控添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        Task<StatusDto> ThirdPartyMonitorAdd(MaintainDataAddDto dto);

        /// <summary>
        /// 第三方监控添加维护数据
        /// </summary>
        /// <param name="dto">添加维护数据模型</param>
        /// <returns></returns>
        Task<StatusDto> ThirdPartySelectMonitorById(MaintainDataFilters filters);

        /// <summary>
        /// 根据id查询模型处理
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<MaintainDataDto> FindAsync(string id);

        /// <summary>
        /// 根据id查询模型查看
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<MaintainDataDto> FindAsyncselect(string id);

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(MaintainDataUpdateDto dto);

        /// <summary>
        /// 根据id删除
        /// </summary>
        /// <param name="ids">主键ID</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string id);

        /// <summary>
        /// 批量删除（逻辑删除，记录删除原因）
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <param name="deleteReason">删除原因</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(List<string> ids, string updater, string deleteReason);

        /// <summary>
        /// 根据id批量删除
        /// </summary>
        /// <param name="ids">主键IDs</param>
        /// <returns></returns>
        Task<bool> DeleteByIdsAsync(string ids);

        /// <summary>
        /// 取车辆数据
        /// </summary>
        /// <param name="Carbrand"></param>
        /// <returns></returns>
        Task<MaintainDataDto> Getcar(string CarNum);

        /// <summary>
        /// 判断是否存在未完成或异常车辆
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<string> IsOverExistsAsync(string ids);

        /// <summary>
        /// 获取车牌号
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<MaintainDataUpdateDto> GetCarNumsByIds(string ids);

        /// <summary>
        /// 批量更新派单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<bool> UpdateOrdersInfoAsync(MaintainDataUpdateDto dto);

        /// <summary>
        /// 批量更新结单信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<bool> UpdateStatementInfoAsync(MaintainDataUpdateDto dto);

        /// <summary>
        /// 车牌
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<CarAbnormalDto>> SearchAsync_GetCar(CarAbnormalFilters filters);

        /// <summary>
        /// 故障描述
        /// </summary>
        /// <returns></returns>
        Task<List<CarAbnormalDto>> SearchtroubleMess();


        /// <summary>
        /// 分页搜索操作记录2020-10-20
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<OperateLogDto>> SearchAsync_Operatelog(string id,DataLogFilters filters);

        Task<PagedResult<DataLogDto>> SearchAsync_DataLog(string id, DataLogFilters filters);

        Task<PagedResult<DataLogItemDto>> SearchAsync_DataLogItem(string id, DataLogFilters filters);

        Task<StatusDto> AbnormalISNYStatementAsync(string id, string userName);


    }
}
