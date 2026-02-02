using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;

namespace JC.Core.Interfaces.AbnormalDaily
{
    /// <summary>
    /// 预警规则服务接口
    /// </summary>
    public interface IWarningRuleService
    {
        /// <summary>
        /// 获取预警规则列表（分页）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<WarningRuleDto>> GetListAsync(WarningRuleFilters filters);

        /// <summary>
        /// 根据ID获取预警规则
        /// </summary>
        /// <param name="id">规则ID</param>
        /// <returns></returns>
        Task<WarningRuleDto> GetByIdAsync(string id);

        /// <summary>
        /// 添加预警规则
        /// </summary>
        /// <param name="dto">规则信息</param>
        /// <returns></returns>
        Task<StatusDto> AddAsync(WarningRuleAddDto dto);

        /// <summary>
        /// 更新预警规则
        /// </summary>
        /// <param name="dto">规则信息</param>
        /// <returns></returns>
        Task<StatusDto> UpdateAsync(WarningRuleUpdateDto dto);

        /// <summary>
        /// 删除预警规则
        /// </summary>
        /// <param name="id">规则ID</param>
        /// <returns></returns>
        Task<StatusDto> DeleteAsync(string id);

        /// <summary>
        /// 批量删除预警规则
        /// </summary>
        /// <param name="ids">规则ID数组</param>
        /// <returns></returns>
        Task<StatusDto> BatchDeleteAsync(string[] ids);
    }
}


