using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Filters.CarDataLibrary;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库接口
    /// </summary>
    public interface ICarDataLibraryService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<CarDataLibraryDto>> SearchAsync(CarDataLibraryFilters filters);

        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<List<CarDataLibraryDto>> GetCarNumListAsync(string searchValue, int pageIndex, int pageSize);


        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(CarDataLibraryAddDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<CarDataLibraryDto> FindAsync(string id);

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(CarDataLibraryUpdateDto dto);

        /// <summary>
        /// 验证车牌号是否存在
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<bool> ExistsByCarNumAsync(string carNum, string id);

        /// <summary>
        /// 获取基础资料车牌
        /// </summary>
        /// <returns></returns>
        Task<PagedResult<BasicInformationDto>> GetBasicInformationCarNumAsync(CarDataLibraryFilters filters);

        /// <summary>
        /// 根据id上传车辆资料
        /// </summary>
        /// <param name="file">文件</param>
        /// <param name="id">id</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        Task<StatusDto> UploadFileAsync(IFormFile file, string id, string userId);

        /// <summary>
        /// 新增车辆资料
        /// </summary>
        /// <param name="files">文件</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="remarks">备注</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        Task<StatusDto> AddCarDataLibrarAsync(
            List<IFormFile> files,
            string carNum,
            string carType,
            string customerUnit,
            string contactNumber,
            string remarks,
            string userId
            );

        /// <summary>
        /// 根据id删除车辆资料
        /// </summary>
        /// <param name="filePath">文件名</param>
        /// <param name="id">id</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteFileAsync(string filePath, string id, string userId);

        /// <summary>
        /// 处理文件上传并保存新增
        /// </summary>
        /// <param name="dto">新增模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户档案附件JSON</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        Task<StatusDto> SaveAddWithFilesAsync(CarDataLibraryAddDto dto, IFormFileCollection files, string existingCustomerArchiveAttachmentsJson, string creator);

        /// <summary>
        /// 处理文件上传并保存编辑
        /// </summary>
        /// <param name="dto">编辑模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户档案附件JSON</param>
        /// <param name="updater">更新者</param>
        /// <returns></returns>
        Task<StatusDto> SaveEditWithFilesAsync(CarDataLibraryUpdateDto dto, IFormFileCollection files, string existingAttachmentsJson, string existingCustomerArchiveAttachmentsJson, string updater);

        /// <summary>
        /// 下载所有文件（压缩包）
        /// </summary>
        /// <param name="id">车辆资料ID</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id);

        /// <summary>
        /// 批量下载多个车辆的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">车辆资料ID列表</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> BatchDownloadFilesAsync(List<string> ids);

        /// <summary>
        /// 批量下载多个车辆的文件（流式返回，适用于大文件）
        /// </summary>
        /// <param name="ids">车辆资料ID列表</param>
        /// <returns>返回临时文件路径和文件名，调用者负责清理临时文件</returns>
        Task<(string tempFilePath, string fileName)> BatchDownloadFilesAsStreamAsync(List<string> ids);

        /// <summary>
        /// 批量保存新增（根据二级文件夹名称作为车牌号）
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <param name="creator">创建者</param>
        /// <param name="carNumMapping">车牌号映射信息</param>
        /// <returns></returns>
        Task<StatusDto> BatchSaveAddWithFilesAsync(
            IFormFileCollection files,
            string creator,
            Dictionary<string, string> carNumMapping = null,
            Dictionary<string, string> contactNumberMapping = null,
            string carType = "个人车",
            string customerUnit = "",
            string customerArchivesId = "",
            List<IFormFile> customerArchiveFiles = null,
            List<AttachmentDto> existingCustomerArchiveAttachments = null);
    }
}
