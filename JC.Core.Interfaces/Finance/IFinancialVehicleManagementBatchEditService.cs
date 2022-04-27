using JC.Core.Models.Finance.FinancialVehicleManagement;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance
{
    /// <summary>
    /// 财务车辆档案管理接口
    /// </summary>
    public interface IFinancialVehicleManagementBatchEditService
    {
        /// <summary>
        /// 批量编辑
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchEditAsync(FinancialVehicleManagementBatchEditDto dto);
    }
}
