using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    /// <summary>
    /// 客户档案接口
    /// </summary>
    public interface ICustomerArchivesService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CustomerArchivesAddDto dto);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CustomerArchivesDto>> SearchAsync(CustomerArchivesFilters filters);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<string> ExportAsync(CustomerArchivesFilters filters);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids, string updater);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="userId">登录用户id</param>
        /// <returns></returns>
        Task<CustomerArchivesDto> FindAsync(string id,string userId);

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CustomerArchivesUpdateDto dto);

        /// <summary>
        /// 部分字段编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> PartFieldEditAsync(CustomerArchivesUpdateDto dto);

        /// <summary>
        /// 批量编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> BatchEditDataAsync(CustomerArchivesUpdateDto dto);

        /// <summary>
        /// 客户单位查重
        /// </summary>
        /// <param name="CustomerUnit">客户单位</param>
        /// <returns></returns>
        Task<bool> VerifyCustomerUnitAsync(string CustomerUnit);

        /// <summary>
        /// 查询基础资料列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> SelectBasicInformationList(BasicInformationFilters filters);

        /// <summary>
        /// 导出基础资料excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> ImportBasicInformationExcel(BasicInformationFilters filter);

        /// <summary>
        /// 查询新装未回款列表
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<InstallAccountDto>> SelectInstallExpirationCarDetailList(InstallAccountFilters filters);

        /// <summary>
        /// 导出新装未回款车辆明细excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        /// <returns></returns>
        Task<string> ImportExcelInstallExpirationCarDetail(InstallAccountFilters filter);

        /// <summary>
        /// 添加客户档案（带附件）
        /// </summary>
        /// <param name="dto">模型</param>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        Task<string> AddWithFilesAsync(CustomerArchivesAddDto dto, IFormFileCollection files);

        /// <summary>
        /// 保存附件
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <param name="files">新上传的文件</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <returns></returns>
        Task<bool> SaveAttachmentsAsync(string id, IFormFileCollection files, string existingAttachmentsJson);

        /// <summary>
        /// 下载所有附件（压缩包）
        /// </summary>
        /// <param name="id">客户档案ID</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id);
    }
}