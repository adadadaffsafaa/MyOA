using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// 退网证明接口
    /// </summary>
    public interface IExitWebProveService
    {
        /// <summary>
        /// 退网证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<ExitWebProveDto>> SearchAsync(ExitWebProveFiters filters);

        /// <summary>
        /// 下单操作
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> AddDateAsync(ExitWebProveDto dto);

        /// <summary>
        /// 根据id查询退网证明数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<ExitWebProveDto> GetDataByIdAsync(string id);

        /// <summary>
        /// 编辑操作
        /// </summary>
        /// <param name="dto">查询参数</param>
        /// <returns></returns>
        Task<StatusDto> EditDateAsync(ExitWebProveDto dto);

        /// <summary>
        /// 删除操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> DeleteAsync(string id, string userName);

        /// <summary>
        /// 保存打印信息
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> SavePrintFilesAsync(string id, string userName);

        /// <summary>
        /// 作废操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="invalidatedRemarks">作废备注</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> InvalidatedAsync(string id, string invalidatedRemarks, string userName);

        /// <summary>
        /// 审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> AuditAsync(string id, string userName);

        /// <summary>
        /// 取消审核操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> CancelAuditAsync(string id, string userName);

        /// <summary>
        /// 退回操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="auditRemarks">审核备注</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<StatusDto> ReturnProveAsync(string id, string auditRemarks, string userName);

        /// <summary>
        /// 获取退网车辆
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<ExitWebTaskDto>> GetExitWebCarNumAsync(ExitWebProveFiters filters);

        /// <summary>
        /// 获取退网车辆数据
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<ExitWebProveDto> GetExitWebCarNumDateAsync(string id);

        /// <summary>
        /// 下载选中的文件
        /// </summary>
        /// <param name="id">证明ID</param>
        /// <param name="fileFields">选中的文件字段，逗号分隔</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> DownloadSelectedFilesAsync(string id, string fileFields);
    }
}
