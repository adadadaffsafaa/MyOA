using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.OtherTasks;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.OtherTasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;

namespace JC.Core.Interfaces.OtherTasks
{
    /// <summary>
    /// 转网任务接口
    /// </summary>
    public interface ITransferNetworkTaskService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TransferNetworkTaskDto>> SearchAsync(TransferNetworkTaskFilters filters);

        /// <summary>
        /// 获取车牌列表（从CarDataLibrary）
        /// </summary>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<List<TransferNetworkTaskDto>> GetCarNumListAsync(string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(TransferNetworkTaskAddDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TransferNetworkTaskDto> FindAsync(string id);

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(TransferNetworkTaskUpdateDto dto);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updater">编辑人</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(string id, string updater);

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="processName">处理人</param>
        /// <returns></returns>
        Task<bool> ProcessAsync(string id, string processName);

        /// <summary>
        /// 退回任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="processName">处理人</param>
        /// <param name="backType">退回类型</param>
        /// <param name="backRemarks">退回原因</param>
        /// <returns></returns>
        Task<bool> BackAsync(string id, string processName, string backType, string backRemarks);

        /// <summary>
        /// 根据车牌号获取CarDataLibrary的附件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        Task<List<AttachmentDto>> GetCarDataLibraryAttachmentsAsync(string carNum);

        /// <summary>
        /// 处理文件上传并保存新增
        /// </summary>
        /// <param name="dto">新增模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="creator">创建者</param>
        /// <param name="carDataLibraryAttachmentsJson">保留的CarDataLibrary附件JSON</param>
        /// <returns></returns>
        Task<StatusDto> SaveAddWithFilesAsync(TransferNetworkTaskAddDto dto, IEnumerable<IFormFile> files, string creator, string carDataLibraryAttachmentsJson = null, string carType = null, string customerUnit = null, string customerArchivesId = null, List<IFormFile> customerArchiveFiles = null, string existingCustomerArchiveAttachmentsJson = null);

        /// <summary>
        /// 处理文件上传并保存编辑
        /// </summary>
        /// <param name="dto">编辑模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <param name="updater">更新者</param>
        /// <returns></returns>
        Task<StatusDto> SaveEditWithFilesAsync(TransferNetworkTaskUpdateDto dto, IEnumerable<IFormFile> files, string existingAttachmentsJson, string updater, string carType = null, string customerUnit = null, string customerArchivesId = null, List<IFormFile> customerArchiveFiles = null, string existingCustomerArchiveAttachmentsJson = null);

        /// <summary>
        /// 处理文件上传的公共方法
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        Task<List<AttachmentDto>> ProcessFileUploadAsync(IEnumerable<IFormFile> files);

        /// <summary>
        /// 下载所有文件（压缩包）
        /// </summary>
        /// <param name="id">转网任务ID</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id);

        /// <summary>
        /// 批量下载多个任务的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">转网任务ID列表</param>
        /// <returns></returns>
        Task<(byte[] fileBytes, string fileName)> BatchDownloadFilesAsync(List<string> ids);

        /// <summary>
        /// 批量下载多个任务的文件（流式返回，适用于大文件）
        /// </summary>
        /// <param name="ids">转网任务ID列表</param>
        /// <returns>返回临时文件路径和文件名，调用者负责清理临时文件</returns>
        Task<(string tempFilePath, string fileName)> BatchDownloadFilesAsStreamAsync(List<string> ids);

        /// <summary>
        /// 更新或创建CarDataLibrary的附件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="attachments">附件列表</param>
        /// <param name="userId">操作人</param>
        /// <param name="replaceAll">是否完全替换（true：完全替换，false：合并）</param>
        /// <returns></returns>
        Task<bool> UpdateOrCreateCarDataLibraryAsync(string carNum, List<AttachmentDto> attachments, string userId, bool replaceAll = false);

        /// <summary>
        /// 获取处理页面DTO
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TransferNetworkTaskProcessDto> GetProcessDtoAsync(string id);

        /// <summary>
        /// 保存处理结果
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="submitStatus">提交状态</param>
        /// <param name="dataIntegrity">资料完整性</param>
        /// <param name="resultStatus">结果状态</param>
        /// <param name="processRemarks">处理备注</param>
        /// <param name="processor">处理人</param>
        /// <returns></returns>
        Task<bool> SaveProcessAsync(string id, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks, string processor);

        /// <summary>
        /// 获取任务数
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        Task<TransferNetworkTaskStatDto> GetTaskCountAsync(string userId);

        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="apiFilters">入参</param>
        /// <returns></returns>
        Task<PagedResult<TransferNetworkTaskDto>> GetTaskListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 根据车类型和客户名称获取车辆列表（用于批量下单）
        /// </summary>
        /// <param name="search">搜索关键字</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        Task<(List<object> Items, int TotalCount)> GetCarNumsByFilterAsync(string search, string carType, string customerUnit, int pageIndex, int pageSize);

        /// <summary>
        /// 批量保存新增
        /// </summary>
        /// <param name="carNums">车牌号列表</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="contactNumber">联系方式</param>
        /// <param name="remarks">备注</param>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <param name="customerArchiveFiles">客户公共附件文件</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户公共附件JSON</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        Task<StatusDto> BatchSaveAddAsync(List<string> carNums, string carType, string customerUnit, string contactNumber, string remarks, string customerArchivesId, List<IFormFile> customerArchiveFiles, string existingCustomerArchiveAttachmentsJson, string creator);

        /// <summary>
        /// 验证车牌号是否符合处理条件
        /// </summary>
        /// <param name="idList">id集合</param>
        /// <returns></returns>
        Task<StatusDto> ValidateBatchProcessCarNum(List<string>  idList);

        /// <summary>
        /// 验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        Task<StatusDto> ValidateCarNumAsync(string carNum, string carType, string customerUnit);

        /// <summary>
        /// 批量验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNums">车牌号列表</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns>返回验证结果，包含成功和失败的车牌号列表</returns>
        Task<StatusDto> BatchValidateCarNumsAsync(List<string> carNums, string carType, string customerUnit);

        /// <summary>
        /// 批量保存处理结果
        /// </summary>
        /// <param name="ids">任务ID列表</param>
        /// <param name="submitStatus">提交状态</param>
        /// <param name="dataIntegrity">资料完整性</param>
        /// <param name="resultStatus">结果状态</param>
        /// <param name="processRemarks">处理备注</param>
        /// <param name="processor">处理人</param>
        /// <returns></returns>
        Task<StatusDto> BatchSaveProcessAsync(List<string> ids, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks, string processor);
    }
}

