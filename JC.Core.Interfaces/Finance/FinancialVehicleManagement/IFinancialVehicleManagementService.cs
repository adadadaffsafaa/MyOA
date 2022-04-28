using JC.Core.Models.Finance.FinancialVehicleManagement;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance.FinancialVehicleManagement
{
    /// <summary>
    /// 财务车辆档案管理接口
    /// </summary>
    public interface IFinancialVehicleManagementService
    {
        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchEditAsync(FinancialVehicleManagementBatchEditDto dto);

        /// <summary>
        /// 编辑信息显示
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        Task<FinancialVehicleManagementUpdateDto> UpdateInfoShowAsync(string id);

        /// <summary>
        /// 更新基础信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(FinancialVehicleManagementUpdateDto dto);

        /// <summary>
        /// 变更业务员
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> ChangeBusinessAsync(FinancialVehicleManagementChangeBusinessDto dto);
    }
}
