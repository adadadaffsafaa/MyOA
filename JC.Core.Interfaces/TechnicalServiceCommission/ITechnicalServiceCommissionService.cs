using JC.Core.Infrastructure;
using JC.Core.Models.Filters.TechnicalServiceCommission;
using JC.Core.Models.TechnicalServiceCommission;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.TechnicalServiceCommission
{
    /// <summary>
    /// 技服提成接口
    /// </summary>
    public interface ITechnicalServiceCommissionService
    {
        /// <summary>
        /// 技服提成分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<TechnicalServiceCommissionDto>> SearchAsync(TechnicalServiceCommissionFilters filters);

        /// <summary>
        /// 恢复提成
        /// </summary>
        /// <param name="filters">查询过滤</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> RenewalCommissionDataAsync(TechnicalServiceCommissionFilters filters, string userName);

        /// <summary>
        /// 查看数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<List<TechnicalServiceCommissionDto>> SelectDateAsync(string id);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> ExportExcel(TechnicalServiceCommissionFilters filters);

        /// <summary>
        /// 设备提成分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<TechnicalServiceCommissionDto>> GetEquipmentCommissionDateAsync(TechnicalServiceCommissionFilters filters);

        /// <summary>
        /// 设备提成删除
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string id,string userName);

        /// <summary>
        /// 设备提成编辑页面数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<TechnicalServiceCommissionDto> EditEquipmentCommission(string id);

        /// <summary>
        /// 设备提成编辑操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> EditEquipmentCommissionDate(TechnicalServiceCommissionFilters filters);

        /// <summary>
        /// 判断设备名称是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <returns></returns>
        Task<bool> IsExistEquipmentName(string equipmentName);

        /// <summary>
        /// 设备提成添加操作
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddEquipmentCommissionDate(TechnicalServiceCommissionFilters filters);
    }
}
