using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.ExitWebTask;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.ExitWebTask
{
    /// <summary>
    /// 退网任务更新金额处理接口
    /// </summary>
    public interface IExitWebTaskUpdateMoneyHandleService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> SearchAsync(ExitWebTaskFiters filters);

        /// <summary>
        /// 返回基础资料数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<BasicInformationUpdateDto> GetBasicInformationDataAsync(string id);

        /// <summary>
        /// 编辑退网任务
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<bool> UpdateExitWebTaskAsync(string id);

        /// <summary>
        /// 编辑基础资料数据
        /// </summary>
        /// <param name="dto">编辑的数据</param>
        /// <returns></returns>
        Task<bool> UpdateBasicInformationDataAsync(BasicInformationUpdateDto dto);

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetBasicInformationDataListAsync(ExitWebTaskFiters filters);
    }
}
