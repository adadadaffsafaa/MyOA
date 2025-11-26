using JC.Core.Models.CKSIMInfo;
using JC.Core.Models.Filters.CKSIMInfo;
using JC.Core.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace JC.Core.Interfaces.CKSIMInfo
{
    public interface ICKSIMInfoService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CKSIMInfoAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CKSIMInfoUpdateDto dto);

        /// <summary>
        /// 批量更新信息
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> DistributeLeaflets(CKSIMInfoUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CKSIMInfoDto> FindAsync(string id);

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
        Task<PagedResult<CKSIMInfoDto>> SearchAsync(CKSIMInfoFilters filters,string id);

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="files"></param>
        /// <param name="id"></param>
        /// <param name="username"></param>
        /// <param name="importAll">是否导入全部（包含已存在的ID），true=导入全部，false=仅导入未存在的ID</param>
        /// <returns></returns>
        Task<string> UploadFiles(IFormFile files, string id, string username, bool importAll = false);

        /// <summary>
        /// 校验导入的ID是否已存在于basicinformation的TerminalID，以及Excel表格本身是否有重复的ID
        /// </summary>
        /// <param name="files"></param>
        /// <returns>返回校验结果</returns>
        Task<CheckUploadFilesResult> CheckUploadFiles(IFormFile files);

    }
}