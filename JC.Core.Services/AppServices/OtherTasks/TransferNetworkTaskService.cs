using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models;
using JC.Core.Models.OtherTasks;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.OtherTasks;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Models.Enum;
using JC.Core.Infrastructure.Enums;
using JC.Core.Models.Filters.Api;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.Api.DingTalk;

namespace JC.Core.Services.AppServices.OtherTasks
{
    /// <summary>
    /// 转网任务服务实现
    /// </summary>
    public class TransferNetworkTaskService : ITransferNetworkTaskService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly INotificationConfigService _notificationConfigService;
        private readonly IDingTalkService _dingTalkService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public TransferNetworkTaskService(MySQLContext context, IMapper mapper, INotificationConfigService notificationConfigService, IDingTalkService dingTalkService)
        {
            _mapper = mapper;
            _context = context;
            _notificationConfigService = notificationConfigService;
            _dingTalkService = dingTalkService;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">条件过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<TransferNetworkTaskDto>> SearchAsync(TransferNetworkTaskFilters filters)
        {
            try
            {
                IQueryable<TransferNetworkTaskEntity> query = QueryTransferNetworkTask(filters);

                var querySelect = query.Select(x => new TransferNetworkTaskDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CarType = x.CarType,
                    CustomerUnit = x.CustomerUnit,
                    ContactNumber = x.ContactNumber,
                    Remarks = x.Remarks,
                    ProcessTime = x.ProcessTime,
                    ProcessName = x.ProcessName,
                    ProcessState = x.ProcessState,
                    BackType = x.BackType,
                    BackRemarks = x.BackRemarks,
                    SubmitStatus = x.SubmitStatus,
                    DataIntegrity = x.DataIntegrity,
                    ResultStatus = x.ResultStatus,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime
                });

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                var queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();

                return new PagedResult<TransferNetworkTaskDto>
                {
                    rows = queryList,
                    records = querySelect.Count(),
                    page = filters.page,
                    pagesize = filters.rows
                };
            }
            catch (Exception ex)
            {
                log.Error($"查询转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 获取车牌列表（从CarDataLibrary）
        /// </summary>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<List<TransferNetworkTaskDto>> GetCarNumListAsync(string searchValue, int pageIndex, int pageSize)
        {
            List<TransferNetworkTaskDto> carNumList = new();

            var queryCarDataLibraries = _context.CarDataLibrary.Where(x => !x.IsDeleted);

            if (searchValue.IsNotBlank())
            {
                queryCarDataLibraries = queryCarDataLibraries.Where(x => x.CarNum.Contains(searchValue));
            }

            if (pageIndex > 0 && pageSize > 0)
            {
                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                queryCarDataLibraries = queryCarDataLibraries.Select(x => x).Skip(skip).Take(pageSize);
            }

            carNumList = await (from b in queryCarDataLibraries
                                      select new TransferNetworkTaskDto
                                      {
                                          CarNum = b.CarNum,
                                          Id = b.Id,
                                      }).ToListAsync();

            return carNumList;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(TransferNetworkTaskAddDto dto)
        {
            try
            {
                var entity = _mapper.Map<TransferNetworkTaskAddDto, TransferNetworkTaskEntity>(dto);
                entity.ProcessState = "待处理";
                entity.SubmitStatus = "未提交";
                entity.ResultStatus = "待处理";

                if (entity.Remarks.IsNotBlank())
                {
                    entity.Remarks = dto.Creator + "-" + DateTime.Now + "-" + entity.Remarks;
                }

                _context.TransferNetworkTask.Add(entity);
                await _context.SaveChangesAsync();
                return entity.Id;
            }
            catch (Exception ex)
            {
                log.Error($"添加转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<TransferNetworkTaskDto> FindAsync(string id)
        {
            try
            {
                var entity = await _context.TransferNetworkTask
                    .Where(x => x.Id == id)
                    .Select(x => new TransferNetworkTaskDto
                    {
                        Id = x.Id,
                        CarNum = x.CarNum,
                        CarType = x.CarType,
                        CustomerUnit = x.CustomerUnit,
                        ContactNumber = x.ContactNumber,
                        Remarks = x.Remarks,
                        ProcessTime = x.ProcessTime,
                        ProcessName = x.ProcessName,
                        ProcessState = x.ProcessState,
                        BackType = x.BackType,
                        BackRemarks = x.BackRemarks,
                        SubmitStatus = x.SubmitStatus,
                        DataIntegrity = x.DataIntegrity,
                        ResultStatus = x.ResultStatus,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime
                    })
                    .FirstOrDefaultAsync();

                if (entity != null)
                {
                    // 获取历史处理记录
                    var processHistory = await _context.TransferNetworkTaskProcess
                        .Where(x => x.TaskId == id)
                        .OrderByDescending(x => x.ProcessTime)
                        .Select(x => new TransferNetworkTaskProcessHistoryDto
                        {
                            Processor = x.Processor,
                            ProcessTime = x.ProcessTime,
                            ActionType = x.ActionType,
                            Remarks = x.Remarks
                        })
                        .ToListAsync();
                    entity.ProcessHistory = processHistory;
                }

                return entity;
            }
            catch (Exception ex)
            {
                log.Error($"查询转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(TransferNetworkTaskUpdateDto dto)
        {
            try
            {
                var entity = await _context.TransferNetworkTask.FindAsync(dto.Id);
                if (entity == null)
                {
                    return false;
                }

                if (dto.NewRemarks.IsNotBlank())
                {
                    dto.NewRemarks = dto.Updater + "-" + DateTime.Now + "-" + dto.NewRemarks;
                    entity.Remarks = dto.NewRemarks + "\n" + entity.Remarks;
                }
                entity.CarType = dto.CarType;
                entity.CustomerUnit = dto.CustomerUnit;
                entity.ContactNumber = dto.ContactNumber;
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;
                entity.ProcessName = null;
                entity.ProcessTime = null;
                entity.ProcessState = "待处理";
                entity.BackType = null;
                entity.BackRemarks = null;
                
                // 编辑重新提交后，待补充状态的数据修改结果状态为已补充待处理，其他状态都修改为待处理
                if (entity.ResultStatus == "待补充")
                {
                    entity.ResultStatus = "已补充、待处理";

                    // 从配置中获取通知设置
                    var config = await _notificationConfigService.GetByNotificationTypeAsync("TransferNetworkTaskAgainAdd");
                    if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                    {
                        await _notificationConfigService.SendNotificationError(config, "TransferNetworkTaskAgainAdd");
                    }
                    else
                    {
                        var message = config.MessageTemplate?
                                    .Replace("{Bussiness}", entity.Creator ?? "")
                                    .Replace("{CarNum}", dto.CarNum ?? "");
                        await _notificationConfigService.SendNotification(config, message);
                    }
                }
                else
                {
                    entity.ResultStatus = "待处理";
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"更新转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="updater">编辑人</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id, string updater)
        {
            try
            {
                var entity = await _context.TransferNetworkTask.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                // 删除关联的 TransferNetworkTaskProcess 子表数据
                var processRecords = await _context.TransferNetworkTaskProcess
                    .Where(x => x.TaskId == id)
                    .ToListAsync();
                
                if (processRecords != null && processRecords.Count > 0)
                {
                    _context.TransferNetworkTaskProcess.RemoveRange(processRecords);
                }

                entity.Updater = updater;
                entity.UpdateTime = DateTime.Now;
                entity.IsDeleted = true;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"删除转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="processName">处理人</param>
        /// <returns></returns>
        public async Task<bool> ProcessAsync(string id, string processName)
        {
            try
            {
                var entity = await _context.TransferNetworkTask.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                entity.ProcessState = "已处理";
                entity.ProcessTime = DateTime.Now;
                entity.ProcessName = processName;
                entity.UpdateTime = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"处理转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 退回任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="processName">处理人</param>
        /// <param name="backType">退回类型</param>
        /// <param name="backRemarks">退回原因</param>
        /// <returns></returns>
        public async Task<bool> BackAsync(string id, string processName, string backType, string backRemarks)
        {
            try
            {
                var entity = await _context.TransferNetworkTask.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                entity.ProcessState = "已退回";
                entity.BackType = backType;
                entity.ProcessName = processName;
                entity.ProcessTime = DateTime.Now;
                entity.BackRemarks = backRemarks;
                entity.UpdateTime = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"退回转网任务失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据车牌号获取CarDataLibrary的附件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AttachmentDto>> GetCarDataLibraryAttachmentsAsync(string carNum)
        {
            try
            {
                if (carNum.IsBlank())
                {
                    return new List<AttachmentDto>();
                }

                // 清理车牌号
                carNum = CleanCarNum(carNum);

                var carDataLibrary = await _context.CarDataLibrary
                    .Where(x => x.CarNum == carNum && !x.IsDeleted)
                    .FirstOrDefaultAsync();

                if (carDataLibrary == null || string.IsNullOrEmpty(carDataLibrary.Enclosure))
                {
                    return new List<AttachmentDto>();
                }

                try
                {
                    var attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(carDataLibrary.Enclosure);
                    return attachments ?? new List<AttachmentDto>();
                }
                catch
                {
                    return new List<AttachmentDto>();
                }
            }
            catch (Exception ex)
            {
                log.Error($"获取车辆资料库附件失败：{ex.Message}", ex);
                return new List<AttachmentDto>();
            }
        }

        /// <summary>
        /// 处理文件上传并保存新增
        /// </summary>
        /// <param name="dto">新增模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="creator">创建者</param>
        /// <param name="carDataLibraryAttachmentsJson">保留的CarDataLibrary附件JSON</param>
        /// <returns></returns>
        public async Task<StatusDto> SaveAddWithFilesAsync(TransferNetworkTaskAddDto dto, IEnumerable<IFormFile> files, string creator, string carDataLibraryAttachmentsJson = null, string carType = null, string customerUnit = null, string customerArchivesId = null, List<IFormFile> customerArchiveFiles = null, string existingCustomerArchiveAttachmentsJson = null)
        {
            try
            {
                // 清理车牌号
                if (dto.CarNum.IsNotBlank())
                {
                    dto.CarNum = CleanCarNum(dto.CarNum);
                }

                // 处理文件上传
                var newAttachments = new List<AttachmentDto>();
                if (files != null && files.Any())
                {
                    newAttachments = await ProcessFileUploadAsync(files);
                }

                // 处理保留的CarDataLibrary附件
                var allAttachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(carDataLibraryAttachmentsJson))
                {
                    try
                    {
                        var carDataLibraryAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(carDataLibraryAttachmentsJson);
                        if (carDataLibraryAttachments != null)
                        {
                            allAttachments.AddRange(carDataLibraryAttachments);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.Error($"解析CarDataLibrary附件失败：{ex.Message}", ex);
                    }
                }

                // 添加新上传的文件
                allAttachments.AddRange(newAttachments);

                dto.Creator = creator;

                // 保存转网任务
                var result = await AddAsync(dto);
                if (string.IsNullOrEmpty(result))
                {
                    return new StatusDto { Success = false, Message = "保存失败" };
                }

                // 更新或创建CarDataLibrary的附件（完全替换，不合并）
                await UpdateOrCreateCarDataLibraryAsync(dto.CarNum, dto.CarType, dto.CustomerUnit, allAttachments, creator, true);

                // 处理客户公共附件（行业车）
                if (!string.IsNullOrEmpty(carType) && carType == "行业车" && !string.IsNullOrEmpty(customerArchivesId))
                {
                    List<AttachmentDto> existingCustomerArchiveAttachments = new List<AttachmentDto>();
                    if (!string.IsNullOrEmpty(existingCustomerArchiveAttachmentsJson))
                    {
                        try
                        {
                            existingCustomerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingCustomerArchiveAttachmentsJson) ?? new List<AttachmentDto>();
                        }
                        catch
                        {
                            existingCustomerArchiveAttachments = new List<AttachmentDto>();
                        }
                    }
                    await SaveOrUpdateCustomerArchiveAttachments(customerArchivesId, existingCustomerArchiveAttachments, customerArchiveFiles);
                }

                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("TransferNetworkTaskAdd");
                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    await _notificationConfigService.SendNotificationError(config, "TransferNetworkTaskAdd");
                }
                else
                {
                    var message = config.MessageTemplate?
                                .Replace("{Bussiness}", creator ?? "")
                                .Replace("{CarNum}", dto.CarNum ?? "");
                    await _notificationConfigService.SendNotification(config, message);
                }

                return new StatusDto { Success = true, Message = "保存成功" };
            }
            catch (Exception ex)
            {
                log.Error($"保存新增转网任务失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 处理文件上传并保存编辑
        /// </summary>
        /// <param name="dto">编辑模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <param name="updater">更新者</param>
        /// <returns></returns>
        public async Task<StatusDto> SaveEditWithFilesAsync(TransferNetworkTaskUpdateDto dto, IEnumerable<IFormFile> files, string existingAttachmentsJson, string updater, string carType = null, string customerUnit = null, string customerArchivesId = null, List<IFormFile> customerArchiveFiles = null, string existingCustomerArchiveAttachmentsJson = null)
        {
            try
            {
                // 获取原有任务信息
                var originalEntity = await _context.TransferNetworkTask.FindAsync(dto.Id);
                if (originalEntity == null)
                {
                    return new StatusDto { Success = false, Message = "转网任务不存在" };
                }

                var oldCarNum = originalEntity.CarNum;
                var newCarNum = dto.CarNum;

                // 清理车牌号
                if (newCarNum.IsNotBlank())
                {
                    newCarNum = CleanCarNum(newCarNum);
                    dto.CarNum = newCarNum;
                }

                var allAttachments = new List<AttachmentDto>();

                // 处理保留的已存在附件
                if (!string.IsNullOrEmpty(existingAttachmentsJson))
                {
                    try
                    {
                        var existingAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingAttachmentsJson);
                        if (existingAttachments != null)
                        {
                            allAttachments.AddRange(existingAttachments);
                        }
                    }
                    catch (Exception ex)
                    {
                        return new StatusDto { Success = false, Message = "处理已存在附件失败: " + ex.Message };
                    }
                }

                // 处理新上传的文件
                if (files != null && files.Any())
                {
                    var newAttachments = await ProcessFileUploadAsync(files);
                    allAttachments.AddRange(newAttachments);
                }

                dto.Updater = updater;
                dto.UpdateTime = DateTime.Now;

                // 保存转网任务
                var result = await UpdateAsync(dto);
                if (!result)
                {
                    return new StatusDto { Success = false, Message = "保存失败" };
                }

                // 更新或创建CarDataLibrary的附件（完全替换，不合并）
                await UpdateOrCreateCarDataLibraryAsync(newCarNum, dto.CarType, dto.CustomerUnit, allAttachments, updater, true);

                // 处理客户公共附件（行业车）
                if (!string.IsNullOrEmpty(carType) && carType == "行业车" && !string.IsNullOrEmpty(customerArchivesId))
                {
                    List<AttachmentDto> existingCustomerArchiveAttachments = new List<AttachmentDto>();
                    if (!string.IsNullOrEmpty(existingCustomerArchiveAttachmentsJson))
                    {
                        try
                        {
                            existingCustomerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingCustomerArchiveAttachmentsJson) ?? new List<AttachmentDto>();
                        }
                        catch
                        {
                            existingCustomerArchiveAttachments = new List<AttachmentDto>();
                        }
                    }
                    await SaveOrUpdateCustomerArchiveAttachments(customerArchivesId, existingCustomerArchiveAttachments, customerArchiveFiles);
                }

                return new StatusDto { Success = true, Message = "保存成功" };
            }
            catch (Exception ex)
            {
                log.Error($"保存编辑转网任务失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 保存/更新客户档案公共附件（保留 + 新增）
        /// </summary>
        private async Task SaveOrUpdateCustomerArchiveAttachments(string customerArchivesId, List<AttachmentDto> existing, List<IFormFile> newFiles)
        {
            if (string.IsNullOrEmpty(customerArchivesId))
            {
                return;
            }

            var customerArchive = await _context.CustomerArchives
                .Where(x => x.Id == customerArchivesId && !x.IsDeleted)
                .FirstOrDefaultAsync();

            if (customerArchive == null)
            {
                return;
            }

            var allAttachments = existing != null ? new List<AttachmentDto>(existing) : new List<AttachmentDto>();

            // 处理新上传文件
            if (newFiles != null && newFiles.Count > 0)
            {
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CustomerArchives");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var allowedExtensions = new List<string> {
                    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
                };

                foreach (var file in newFiles)
                {
                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        continue;
                    }

                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    allAttachments.Add(new AttachmentDto
                    {
                        FileName = file.FileName,
                        FilePath = $"/UploadFile/CustomerArchives/{fileName}",
                        FileSize = file.Length,
                        FileType = fileExtension,
                        UploadTime = DateTime.Now
                    });
                }
            }

            customerArchive.Enclosure = allAttachments != null && allAttachments.Any()
                ? Newtonsoft.Json.JsonConvert.SerializeObject(allAttachments)
                : null;

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// 处理文件上传的公共方法
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        public async Task<List<AttachmentDto>> ProcessFileUploadAsync(IEnumerable<IFormFile> files)
        {
            var attachments = new List<AttachmentDto>();
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "TransferNetworkTask");

            // 确保上传目录存在
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            foreach (var file in files)
            {
                // 验证文件类型
                var allowedExtensions = new List<string> {
                    ".jpg", ".jpeg", ".png", ".gif", ".bmp",
                };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    throw new Exception("只支持图片(JPG/PNG/GIF/BMP）格式");
                }

                // 生成唯一文件名
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadPath, fileName);

                // 保存文件
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // 添加到附件列表
                attachments.Add(new AttachmentDto
                {
                    FileName = file.FileName,
                    FilePath = $"/UploadFile/TransferNetworkTask/{fileName}",
                    FileSize = file.Length,
                    FileType = fileExtension,
                    UploadTime = DateTime.Now
                });
            }

            return attachments;
        }

        /// <summary>
        /// 下载所有文件（压缩包）
        /// </summary>
        /// <param name="id">转网任务ID</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id)
        {
            try
            {
                // 获取转网任务信息
                var dto = await FindAsync(id);
                if (dto == null)
                {
                    throw new Exception("转网任务不存在");
                }

                // 获取CarDataLibrary的附件
                var attachments = await GetCarDataLibraryAttachmentsAsync(dto.CarNum);

                // 获取客户档案附件（如果是行业车）
                List<AttachmentDto> customerArchiveAttachments = null;
                if (dto.CarType == "行业车" && !string.IsNullOrEmpty(dto.CustomerUnit))
                {
                    var customerArchive = await _context.CustomerArchives
                        .Where(x => x.CustomerUnit == dto.CustomerUnit && !x.IsDeleted)
                        .FirstOrDefaultAsync();
                    
                    if (customerArchive != null && !string.IsNullOrEmpty(customerArchive.Enclosure))
                    {
                        try
                        {
                            customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(customerArchive.Enclosure);
                            if (customerArchiveAttachments == null)
                            {
                                customerArchiveAttachments = new List<AttachmentDto>();
                            }
                        }
                        catch
                        {
                            customerArchiveAttachments = new List<AttachmentDto>();
                        }
                    }
                }

                if ((attachments == null || attachments.Count == 0) && 
                    (customerArchiveAttachments == null || customerArchiveAttachments.Count == 0))
                {
                    throw new Exception("没有附件可下载");
                }

                // 清理车牌号，用于文件夹名称
                var folderName = CleanCarNum(dto.CarNum);
                if (string.IsNullOrEmpty(folderName))
                {
                    folderName = $"车辆_{dto.Id}";
                }

                // 创建临时压缩包
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip");
                
				using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                {
					var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    
                    // 添加车辆附件（放在车牌文件夹下）
                    if (attachments != null && attachments.Count > 0)
                    {
                        foreach (var attachment in attachments)
                        {
                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));
                            
                            if (System.IO.File.Exists(filePath))
                            {
                                var safeName = GetSafeFileName(attachment.FileName);
                                var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, folderName, safeName);
                                var entry = zipFile.CreateEntry(uniqueEntryName);
                                using (var entryStream = entry.Open())
                                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                        }
                    }

                    // 添加客户档案附件（如果是行业车且有客户附件，放在车牌文件夹/客户文件夹下）
                    if (customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                    {
                        var customerFolderName = GetSafeFileName(dto.CustomerUnit ?? "客户附件");
                        foreach (var attachment in customerArchiveAttachments)
                        {
                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                            if (System.IO.File.Exists(filePath))
                            {
                                var safeName = GetSafeFileName(attachment.FileName);
                                var customerFolderPath = $"{folderName}/{customerFolderName}";
                                var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, customerFolderPath, safeName);
                                var entry = zipFile.CreateEntry(uniqueEntryName);
                                using (var entryStream = entry.Open())
                                using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                {
                                    await fileStream.CopyToAsync(entryStream);
                                }
                            }
                        }
                    }
                }

                // 读取文件字节
                var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                var fileName = $"{dto.CarNum}_附件_{DateTime.Now:yyyyMMddHHmmss}.zip";
                
                // 清理临时文件
                System.IO.File.Delete(tempZipPath);
                
                return (fileBytes, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"下载转网任务文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 批量下载多个任务的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">转网任务ID列表</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> BatchDownloadFilesAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    throw new Exception("请选择至少一个转网任务");
                }

                // 获取所有任务及其关联的车辆资料信息
                var tasks = await (from t in _context.TransferNetworkTask.Where(x => ids.Contains(x.Id))
                                  join c in _context.CarDataLibrary.Where(z => !z.IsDeleted)
                                      on t.CarNum equals c.CarNum into tc
                                  from c in tc.DefaultIfEmpty()
                                  select new
                                  {
                                      Task = t,
                                      CarType = c != null ? c.CarType : null,
                                      CustomerUnit = c != null ? c.CustomerUnit : null
                                  }).ToListAsync();

                if (tasks.Count == 0)
                {
                    throw new Exception("未找到转网任务");
                }

                // 检查是否所有选中的任务都是同一个客户且都是行业车
                var industryCarTasks = tasks.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit)).ToList();
                bool allSameCustomerAndIndustryCar = false;
                string commonCustomerUnit = null;
                
                if (industryCarTasks.Count > 0 && industryCarTasks.Count == tasks.Count)
                {
                    // 所有任务都是行业车，检查是否都是同一个客户
                    var customerUnits = industryCarTasks.Select(x => x.CustomerUnit).Distinct().ToList();
                    if (customerUnits.Count == 1)
                    {
                        allSameCustomerAndIndustryCar = true;
                        commonCustomerUnit = customerUnits.First();
                    }
                }

                // 获取所有需要的客户档案附件
                var customerUnitList = tasks.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit))
                    .Select(x => x.CustomerUnit)
                    .Distinct()
                    .ToList();
                
                var customerArchiveDict = new Dictionary<string, string>();
                if (customerUnitList.Count > 0)
                {
                    var customerArchives = await _context.CustomerArchives
                        .Where(x => customerUnitList.Contains(x.CustomerUnit) && !x.IsDeleted)
                        .Select(x => new { x.CustomerUnit, x.Enclosure })
                        .ToListAsync();
                    
                    foreach (var archive in customerArchives)
                    {
                        if (!string.IsNullOrEmpty(archive.CustomerUnit))
                        {
                            customerArchiveDict[archive.CustomerUnit] = archive.Enclosure;
                        }
                    }
                }

                // 创建临时压缩包
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"批量转网任务附件_{DateTime.Now:yyyyMMddHHmmss}.zip");
                
				using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                {
					int addedFiles = 0;
					var skippedPlates = new List<string>();
					var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    
                    // 如果所有都是同一客户且都是行业车，先添加客户附件到总文件夹
                    if (allSameCustomerAndIndustryCar && !string.IsNullOrEmpty(commonCustomerUnit))
                    {
                        if (customerArchiveDict.TryGetValue(commonCustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
                        {
                            try
                            {
                                var customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                                if (customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                                {
                                    var customerFolderName = GetSafeFileName(commonCustomerUnit);
                                    foreach (var attachment in customerArchiveAttachments)
                                    {
                                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                                        if (System.IO.File.Exists(filePath))
                                        {
                                            var safeName = GetSafeFileName(attachment.FileName);
                                            var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, customerFolderName, safeName);
                                            var entry = zipFile.CreateEntry(uniqueEntryName);
                                            using (var entryStream = entry.Open())
                                            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                            {
                                                await fileStream.CopyToAsync(entryStream);
                                            }
                                            addedFiles++;
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                // 忽略解析错误
                            }
                        }
                    }

                    // 处理每个任务
                    foreach (var taskInfo in tasks)
                    {
                        var task = taskInfo.Task;
                        
                        // 获取CarDataLibrary的附件
                        var attachments = await GetCarDataLibraryAttachmentsAsync(task.CarNum);

                        // 获取客户档案附件（如果是行业车）
                        List<AttachmentDto> customerArchiveAttachments = null;
                        if (taskInfo.CarType == "行业车" && !string.IsNullOrEmpty(taskInfo.CustomerUnit))
                        {
                            if (customerArchiveDict.TryGetValue(taskInfo.CustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
                            {
                                try
                                {
                                    customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                                    if (customerArchiveAttachments == null)
                                    {
                                        customerArchiveAttachments = new List<AttachmentDto>();
                                    }
                                }
                                catch
                                {
                                    customerArchiveAttachments = new List<AttachmentDto>();
                                }
                            }
                        }

                        if ((attachments == null || attachments.Count == 0) && 
                            (customerArchiveAttachments == null || customerArchiveAttachments.Count == 0))
                        {
							skippedPlates.Add(task.CarNum);
							continue; // 跳过没有附件的记录
                        }

                        // 清理车牌号，用于文件夹名称
                        var folderName = CleanCarNum(task.CarNum);
                        if (string.IsNullOrEmpty(folderName))
                        {
                            folderName = $"车辆_{task.Id}";
                        }

                        // 为每个车牌创建文件夹，并将车辆附件放入对应文件夹
                        if (attachments != null && attachments.Count > 0)
                        {
                            foreach (var attachment in attachments)
                            {
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));
                            
                                if (System.IO.File.Exists(filePath))
                                {
                                    var safeName = GetSafeFileName(attachment.FileName);
                                    var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, folderName, safeName);
                                    var entry = zipFile.CreateEntry(uniqueEntryName);
                                    using (var entryStream = entry.Open())
                                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                    {
                                        await fileStream.CopyToAsync(entryStream);
                                    }
                                    addedFiles++;
                                }
                            }
                        }

                        // 添加客户档案附件
                        // 如果所有都是同一客户且都是行业车，客户附件已经添加到总文件夹，这里跳过
                        // 否则，在每个车牌文件夹下创建客户文件夹
                        if (customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                        {
                            if (!allSameCustomerAndIndustryCar || taskInfo.CustomerUnit != commonCustomerUnit)
                            {
                                // 在车牌文件夹下创建客户文件夹
                                var customerFolderName = GetSafeFileName(taskInfo.CustomerUnit ?? "客户附件");
                                foreach (var attachment in customerArchiveAttachments)
                                {
                                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                                    if (System.IO.File.Exists(filePath))
                                    {
                                        var safeName = GetSafeFileName(attachment.FileName);
                                        var customerFolderPath = $"{folderName}/{customerFolderName}";
                                        var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, customerFolderPath, safeName);
                                        var entry = zipFile.CreateEntry(uniqueEntryName);
                                        using (var entryStream = entry.Open())
                                        using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                        {
                                            await fileStream.CopyToAsync(entryStream);
                                        }
                                        addedFiles++;
                                    }
                                }
                            }
                        }
                    }
					// 如果没有任何文件加入压缩包，抛出包含详细车牌信息的异常
					if (addedFiles == 0)
					{
						var detail = skippedPlates.Count > 0 ? $"：{string.Join(",", skippedPlates.Distinct())}" : string.Empty;
						throw new Exception("选中的转网任务中没有附件可下载" + detail);
					}
                }

                // 读取文件字节
                var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                var fileName = $"批量转网任务附件_{DateTime.Now:yyyyMMddHHmmss}.zip";
                
                // 清理临时文件
                System.IO.File.Delete(tempZipPath);
                
                return (fileBytes, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"批量下载转网任务文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 批量下载多个任务的文件（流式返回，适用于大文件）
        /// </summary>
        /// <param name="ids">转网任务ID列表</param>
        /// <returns>返回临时文件路径和文件名，调用者负责清理临时文件</returns>
        public async Task<(string tempFilePath, string fileName)> BatchDownloadFilesAsStreamAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    throw new Exception("请选择至少一个转网任务");
                }

                // 获取所有任务及其关联的车辆资料信息
                var tasks = await (from t in _context.TransferNetworkTask.Where(x => ids.Contains(x.Id))
                                  join c in _context.CarDataLibrary.Where(z => !z.IsDeleted)
                                      on t.CarNum equals c.CarNum into tc
                                  from c in tc.DefaultIfEmpty()
                                  select new
                                  {
                                      Task = t,
                                      CarType = c != null ? c.CarType : null,
                                      CustomerUnit = c != null ? c.CustomerUnit : null
                                  }).ToListAsync();

                if (tasks.Count == 0)
                {
                    throw new Exception("未找到转网任务");
                }

                // 检查是否所有选中的任务都是同一个客户且都是行业车
                var industryCarTasks = tasks.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit)).ToList();
                bool allSameCustomerAndIndustryCar = false;
                string commonCustomerUnit = null;
                
                if (industryCarTasks.Count > 0 && industryCarTasks.Count == tasks.Count)
                {
                    // 所有任务都是行业车，检查是否都是同一个客户
                    var customerUnits = industryCarTasks.Select(x => x.CustomerUnit).Distinct().ToList();
                    if (customerUnits.Count == 1)
                    {
                        allSameCustomerAndIndustryCar = true;
                        commonCustomerUnit = customerUnits.First();
                    }
                }

                // 获取所有需要的客户档案附件
                var customerUnitList = tasks.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit))
                    .Select(x => x.CustomerUnit)
                    .Distinct()
                    .ToList();
                
                var customerArchiveDict = new Dictionary<string, string>();
                if (customerUnitList.Count > 0)
                {
                    var customerArchives = await _context.CustomerArchives
                        .Where(x => customerUnitList.Contains(x.CustomerUnit) && !x.IsDeleted)
                        .Select(x => new { x.CustomerUnit, x.Enclosure })
                        .ToListAsync();
                    
                    foreach (var archive in customerArchives)
                    {
                        if (!string.IsNullOrEmpty(archive.CustomerUnit))
                        {
                            customerArchiveDict[archive.CustomerUnit] = archive.Enclosure;
                        }
                    }
                }

                // 创建临时压缩包
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"批量转网任务附件_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}.zip");
                
				using (var zipFile = new System.IO.Compression.ZipArchive(System.IO.File.Create(tempZipPath), System.IO.Compression.ZipArchiveMode.Create))
                {
					int addedFiles = 0;
					var skippedPlates = new List<string>();
					var entryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    
                    // 如果所有都是同一客户且都是行业车，先添加客户附件到总文件夹
                    if (allSameCustomerAndIndustryCar && !string.IsNullOrEmpty(commonCustomerUnit))
                    {
                        if (customerArchiveDict.TryGetValue(commonCustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
                        {
                            try
                            {
                                var customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                                if (customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                                {
                                    var customerFolderName = GetSafeFileName(commonCustomerUnit);
                                    foreach (var attachment in customerArchiveAttachments)
                                    {
                                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                                        if (System.IO.File.Exists(filePath))
                                        {
                                            var safeName = GetSafeFileName(attachment.FileName);
                                            var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, customerFolderName, safeName);
                                            var entry = zipFile.CreateEntry(uniqueEntryName);
                                            using (var entryStream = entry.Open())
                                            using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                            {
                                                await fileStream.CopyToAsync(entryStream);
                                            }
                                            addedFiles++;
                                        }
                                    }
                                }
                            }
                            catch
                            {
                                // 忽略解析错误
                            }
                        }
                    }

                    // 处理每个任务
                    foreach (var taskInfo in tasks)
                    {
                        var task = taskInfo.Task;
                        
                        // 获取CarDataLibrary的附件
                        var attachments = await GetCarDataLibraryAttachmentsAsync(task.CarNum);

                        // 获取客户档案附件（如果是行业车）
                        List<AttachmentDto> customerArchiveAttachments = null;
                        if (taskInfo.CarType == "行业车" && !string.IsNullOrEmpty(taskInfo.CustomerUnit))
                        {
                            if (customerArchiveDict.TryGetValue(taskInfo.CustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
                            {
                                try
                                {
                                    customerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(enclosure);
                                    if (customerArchiveAttachments == null)
                                    {
                                        customerArchiveAttachments = new List<AttachmentDto>();
                                    }
                                }
                                catch
                                {
                                    customerArchiveAttachments = new List<AttachmentDto>();
                                }
                            }
                        }

                        if ((attachments == null || attachments.Count == 0) && 
                            (customerArchiveAttachments == null || customerArchiveAttachments.Count == 0))
                        {
							skippedPlates.Add(task.CarNum);
							continue; // 跳过没有附件的记录
                        }

                        // 清理车牌号，用于文件夹名称
                        var folderName = CleanCarNum(task.CarNum);
                        if (string.IsNullOrEmpty(folderName))
                        {
                            folderName = $"车辆_{task.Id}";
                        }

                        // 为每个车牌创建文件夹，并将车辆附件放入对应文件夹
                        if (attachments != null && attachments.Count > 0)
                        {
                            foreach (var attachment in attachments)
                            {
                                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));
                            
                                if (System.IO.File.Exists(filePath))
                                {
                                    var safeName = GetSafeFileName(attachment.FileName);
                                    var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, folderName, safeName);
                                    var entry = zipFile.CreateEntry(uniqueEntryName);
                                    using (var entryStream = entry.Open())
                                    using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                    {
                                        await fileStream.CopyToAsync(entryStream);
                                    }
                                    addedFiles++;
                                }
                            }
                        }

                        // 添加客户档案附件
                        // 如果所有都是同一客户且都是行业车，客户附件已经添加到总文件夹，这里跳过
                        // 否则，在每个车牌文件夹下创建客户文件夹
                        if (customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                        {
                            if (!allSameCustomerAndIndustryCar || taskInfo.CustomerUnit != commonCustomerUnit)
                            {
                                // 在车牌文件夹下创建客户文件夹
                                var customerFolderName = GetSafeFileName(taskInfo.CustomerUnit ?? "客户附件");
                                foreach (var attachment in customerArchiveAttachments)
                                {
                                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", attachment.FilePath.TrimStart('/'));

                                    if (System.IO.File.Exists(filePath))
                                    {
                                        var safeName = GetSafeFileName(attachment.FileName);
                                        var customerFolderPath = $"{folderName}/{customerFolderName}";
                                        var uniqueEntryName = GetUniqueEntryNameFromSet(entryNames, customerFolderPath, safeName);
                                        var entry = zipFile.CreateEntry(uniqueEntryName);
                                        using (var entryStream = entry.Open())
                                        using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                                        {
                                            await fileStream.CopyToAsync(entryStream);
                                        }
                                        addedFiles++;
                                    }
                                }
                            }
                        }
                    }
					// 如果没有任何文件加入压缩包，抛出包含详细车牌信息的异常
					if (addedFiles == 0)
					{
						var detail = skippedPlates.Count > 0 ? $"：{string.Join(",", skippedPlates.Distinct())}" : string.Empty;
						throw new Exception("选中的转网任务中没有附件可下载" + detail);
					}
                }

                var fileName = $"批量转网任务附件_{DateTime.Now:yyyyMMddHHmmss}.zip";

                return (tempZipPath, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"批量下载转网任务文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 更新或创建CarDataLibrary的附件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="attachments">附件列表</param>
        /// <param name="userId">操作人</param>
        /// <param name="replaceAll">是否完全替换（true：完全替换，false：合并）</param>
        /// <returns></returns>
        public async Task<bool> UpdateOrCreateCarDataLibraryAsync(string carNum, string carType, string customerUnit, List<AttachmentDto> attachments, string userId, bool replaceAll = false)
        {
            try
            {
                if (carNum.IsBlank())
                {
                    return false;
                }

                // 清理车牌号
                carNum = CleanCarNum(carNum);

                var carDataLibrary = await _context.CarDataLibrary
                    .Where(x => x.CarNum == carNum && !x.IsDeleted)
                    .FirstOrDefaultAsync();

                if (carDataLibrary == null)
                {
                    // 创建新的CarDataLibrary
                    carDataLibrary = new CarDataLibraryEntity
                    {
                        CarNum = carNum,
                        CarType = carType,
                        CustomerUnit = customerUnit,
                        Remarks = $"从转网任务创建 - {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                    };
                    carDataLibrary.Init();
                    
                    if (userId.IsNotBlank())
                    {
                        var user = await _context.Users.Where(x => x.Id == userId).Select(x => x.RealName).FirstOrDefaultAsync();
                        carDataLibrary.Creator = user ?? userId;
                    }
                    carDataLibrary.DataSource = DataSourceType.PC;
                    _context.CarDataLibrary.Add(carDataLibrary);
                }
                else
                {
                    if (replaceAll)
                    {
                        // 完全替换附件（用于同步删除操作）
                        // attachments 已经是最终要保留的附件列表
                    }
                    else
                    {
                        // 合并现有附件和新附件（兼容旧逻辑）
                        var existingAttachments = new List<AttachmentDto>();
                        if (!string.IsNullOrEmpty(carDataLibrary.Enclosure))
                        {
                            try
                            {
                                existingAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(carDataLibrary.Enclosure) ?? new List<AttachmentDto>();
                            }
                            catch
                            {
                                existingAttachments = new List<AttachmentDto>();
                            }
                        }

                        // 合并附件（避免重复）
                        var allAttachments = new List<AttachmentDto>(existingAttachments);
                        foreach (var newAttachment in attachments)
                        {
                            // 检查是否已存在（通过文件路径判断）
                            if (!allAttachments.Any(a => a.FilePath == newAttachment.FilePath))
                            {
                                allAttachments.Add(newAttachment);
                            }
                        }

                        attachments = allAttachments;
                    }
                }

                // 更新附件（即使为空也要更新，用于删除附件的情况）
                carDataLibrary.Enclosure = attachments != null && attachments.Any() 
                    ? Newtonsoft.Json.JsonConvert.SerializeObject(attachments) 
                    : null;

                carDataLibrary.UpdateTime = DateTime.Now;
                if (userId.IsNotBlank())
                {
                    var user = await _context.Users.Where(x => x.Id == userId).Select(x => x.RealName).FirstOrDefaultAsync();
                    carDataLibrary.Updater = user ?? userId;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"更新或创建车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 清理车牌号（去除空格、tab键和文件名非法字符）
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        private string CleanCarNum(string carNum)
        {
            if (string.IsNullOrEmpty(carNum))
            {
                return carNum;
            }

            // 去除所有空格和tab键
            var cleaned = carNum.Replace(" ", "").Replace("\t", "");
            
            // 去除文件名中的非法字符（Windows文件系统不允许的字符）
            var invalidChars = new[] { "<", ">", ":", "\"", "/", "\\", "|", "?", "*" };
            foreach (var invalidChar in invalidChars)
            {
                cleaned = cleaned.Replace(invalidChar, "");
            }
            
            return cleaned;
        }

		/// <summary>
		/// 获取用于Zip条目的安全文件名：去除路径，仅保留文件名，并替换非法字符
		/// </summary>
		/// <param name="rawName">原始文件名（可能包含路径）</param>
		/// <returns></returns>
		private string GetSafeFileName(string rawName)
		{
			var baseName = Path.GetFileName(rawName ?? string.Empty);
			if (string.IsNullOrWhiteSpace(baseName))
			{
				baseName = $"{Guid.NewGuid():N}";
			}
			foreach (var ch in Path.GetInvalidFileNameChars())
			{
				baseName = baseName.Replace(ch, '_');
			}
			// 避免压缩条目出现目录分隔符再次造成多级目录
			baseName = baseName.Replace('/', '_').Replace('\\', '_');
			return baseName;
		}

		/// <summary>
		/// 获取在Zip包内唯一的条目名称，如有重名则追加 (1)、(2) ...
		/// </summary>
		/// <param name="archive">ZipArchive</param>
		/// <param name="directoryPath">Zip 中的目标目录（可为空或空字符串）</param>
		/// <param name="baseFileName">基础文件名（不含路径）</param>
		/// <returns>唯一的条目完整路径</returns>
		private string GetUniqueEntryName(System.IO.Compression.ZipArchive archive, string directoryPath, string baseFileName)
		{
			string dir = (directoryPath ?? string.Empty).Trim().Trim('/').Trim('\\');
			string fileName = baseFileName ?? string.Empty;
			string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
			string ext = Path.GetExtension(fileName);
			if (string.IsNullOrEmpty(nameWithoutExt))
			{
				nameWithoutExt = $"{Guid.NewGuid():N}";
			}

			int index = 0;
			while (true)
			{
				string candidate = index == 0 ? $"{nameWithoutExt}{ext}" : $"{nameWithoutExt}({index}){ext}";
				string fullEntry = string.IsNullOrEmpty(dir) ? candidate : $"{dir}/{candidate}";
				// ZipArchive.GetEntry 返回 null 代表不存在，可用
				if (archive.GetEntry(fullEntry) == null)
				{
					return fullEntry;
				}
				index++;
			}
		}

		/// <summary>
		/// 使用集合跟踪的方式获取唯一条目名称（适用于ZipArchive Create模式）
		/// </summary>
		/// <param name="existing">已使用的条目名称集合</param>
		/// <param name="directoryPath">Zip 中的目标目录（可为空或空字符串）</param>
		/// <param name="baseFileName">基础文件名（不含路径）</param>
		/// <returns>唯一的条目完整路径，并将其记录到集合</returns>
		private string GetUniqueEntryNameFromSet(ISet<string> existing, string directoryPath, string baseFileName)
		{
			string dir = (directoryPath ?? string.Empty).Trim().Trim('/').Trim('\\');
			string fileName = baseFileName ?? string.Empty;
			string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
			string ext = Path.GetExtension(fileName);
			if (string.IsNullOrEmpty(nameWithoutExt))
			{
				nameWithoutExt = $"{Guid.NewGuid():N}";
			}

			int index = 0;
			while (true)
			{
                string candidate = index == 0 ? $"{nameWithoutExt}{ext}" : $"{nameWithoutExt}({index}){ext}";
                string fullEntry = string.IsNullOrEmpty(dir) ? candidate : $"{dir}/{candidate}";
				if (!existing.Contains(fullEntry))
				{
					existing.Add(fullEntry);
					return fullEntry;
				}
				index++;
			}
		}
        /// <summary>
        /// 构建查询条件
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <returns></returns>
        private IQueryable<TransferNetworkTaskEntity> QueryTransferNetworkTask(TransferNetworkTaskFilters filters)
        {
            var query = _context.TransferNetworkTask.AsQueryable();

            if (!string.IsNullOrEmpty(filters.CarNum))
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }

            if (filters.CarNumArray != null && filters.CarNumArray.Length > 0)
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum));
            }

            if (!string.IsNullOrEmpty(filters.Remarks))
            {
                query = query.Where(x => x.Remarks.Contains(filters.Remarks));
            }

            if (!string.IsNullOrEmpty(filters.SubmitStatus))
            {
                query = query.Where(x => x.SubmitStatus == filters.SubmitStatus);
            }

            if (!string.IsNullOrEmpty(filters.DataIntegrity))
            {
                query = query.Where(x => x.DataIntegrity == filters.DataIntegrity);
            }

            if (!string.IsNullOrEmpty(filters.ResultStatus))
            {
                query = query.Where(x => x.ResultStatus == filters.ResultStatus);
            }

            if (!string.IsNullOrEmpty(filters.CreatorId))
            {
                var user = _context.Users.FirstOrDefault(x => x.Id == filters.CreatorId);
                if (user != null)
                {
                    query = query.Where(x => user.RealName == x.Creator);
                }
            }
            if (!string.IsNullOrEmpty(filters.BackRemarks))
            {
                query = query.Where(x => x.BackRemarks.Contains(filters.BackRemarks));
            }

            if (filters.StartCreateDateTime.HasValue)
            {
                query = query.Where(x => x.CreateDateTime >= filters.StartCreateDateTime.Value);
            }

            if (filters.EndCreateDateTime.HasValue)
            {
                query = query.Where(x => x.CreateDateTime <= filters.EndCreateDateTime.Value);
            }

            return query.Where(x => !x.IsDeleted).OrderByDescending(x => x.CreateDateTime);
        }

        /// <summary>
        /// 获取处理页面DTO
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<TransferNetworkTaskProcessDto> GetProcessDtoAsync(string id)
        {
            try
            {
                var entity = await _context.TransferNetworkTask
                    .Where(x => x.Id == id && !x.IsDeleted)
                    .FirstOrDefaultAsync();

                if (entity == null)
                {
                    return null;
                }

                // 获取历史处理记录
                var processHistory = await _context.TransferNetworkTaskProcess
                    .Where(x => x.TaskId == id)
                    .OrderByDescending(x => x.ProcessTime)
                    .Select(x => new TransferNetworkTaskProcessHistoryDto
                    {
                        Processor = x.Processor,
                        ProcessTime = x.ProcessTime,
                        ActionType = x.ActionType,
                        Remarks = x.Remarks
                    })
                    .ToListAsync();

                var dto = new TransferNetworkTaskProcessDto
                {
                    Id = entity.Id,
                    CarNum = entity.CarNum,
                    Remarks = entity.Remarks,
                    SubmitStatus = "已提交",
                    DataIntegrity = "完整",
                    ResultStatus = "完成",
                    ProcessHistory = processHistory
                };

                return dto;
            }
            catch (Exception ex)
            {
                log.Error($"获取处理页面DTO失败：{ex.Message}", ex);
                throw;
            }
        }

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
        public async Task<bool> SaveProcessAsync(string id, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks, string processor)
        {
            try
            {
                var entity = await _context.TransferNetworkTask.FindAsync(id);
                if (entity == null)
                {
                    return false;
                }

                // 新增处理记录到子表
                var processEntity = new TransferNetworkTaskProcessEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    TaskId = id,
                    Processor = processor,
                    ProcessTime = DateTime.Now,
                    ActionType = resultStatus,
                    Remarks = processRemarks
                };

                _context.TransferNetworkTaskProcess.Add(processEntity);

                // 更新主表
                entity.SubmitStatus = submitStatus;
                entity.DataIntegrity = dataIntegrity;
                entity.ResultStatus = resultStatus;
                entity.BackRemarks = processRemarks; // 将处理备注更新到BackRemarks字段
                entity.ProcessState = "已处理";
                entity.ProcessName = processor;
                entity.ProcessTime = DateTime.Now;
                entity.UpdateTime = DateTime.Now;

                var isBool = await _context.SaveChangesAsync() > 0;
                if (isBool)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.RealName == entity.Creator);
                    if (user != null)
                    {
                        if (user.DUserId.IsNotBlank())
                        {
                            var token = _dingTalkService.GetDingTalkAccessToken();
                            string agentId = Appsettings.app(new string[] { "DingTalkSetting", "AgentId" }).ObjToString();
                            string content =
                                            $"**您有新的转网任务单已处理！**\n\n" +
                                            $"车牌号：{entity.CarNum ?? ""}\n\n" +
                                            $"提交状态：{submitStatus}\n\n" +
                                            $"资料完整性：{dataIntegrity}\n\n" +
                                            $"结果状态：{resultStatus}\n\n" +
                                            $"处理时间：{DateTime.Now.ToString("yyyy-MM-dd")}\n\n" +
                                            $"原因：{processRemarks}。";
                            await _dingTalkService.SendWorkNoticeAsync(token, agentId, user.RealName, user.Id, user.DUserId, "", 3, content, "转网任务已处理提醒", true);
                        }

                        string notificationType = "TransferNetworkTaskProcess";
                        var config = await _notificationConfigService.GetByNotificationTypeAsync(notificationType);

                        if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                        {
                            await _notificationConfigService.SendNotificationError(config, notificationType);
                        }
                        else
                        {
                            var message = config.MessageTemplate?
                                        .Replace("{CarNum}", entity.CarNum ?? "")
                                        .Replace("{SubmitStatus}", submitStatus ?? "")
                                        .Replace("{DataIntegrity}", dataIntegrity ?? "")
                                        .Replace("{ResultStatus}", resultStatus ?? "")
                                        .Replace("{ProcessTime}", DateTime.Now.ToString("yyyy-MM-dd"))
                                        .Replace("{Remarks}", processRemarks ?? "");
                            await _notificationConfigService.SendNotificationToUser(config, message, user.RealName, user.Id);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"保存处理结果失败：{ex.Message}", ex);
                throw;
            }
        }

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
        public async Task<StatusDto> BatchSaveProcessAsync(List<string> ids, string submitStatus, string dataIntegrity, string resultStatus, string processRemarks, string processor)
        {
            try
            {
                int successCount = 0;
                int failCount = 0;
                var failMessages = new List<string>();

                var entityList = await _context.TransferNetworkTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();


                // 批量处理每个任务
                foreach (var entity in entityList)
                {
                    // 新增处理记录到子表
                    var processEntity = new TransferNetworkTaskProcessEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        TaskId = entity.Id,
                        Processor = processor,
                        ProcessTime = DateTime.Now,
                        ActionType = resultStatus,
                        Remarks = processRemarks
                    };

                    _context.TransferNetworkTaskProcess.Add(processEntity);

                    // 更新主表
                    entity.SubmitStatus = submitStatus;
                    entity.DataIntegrity = dataIntegrity;
                    entity.ResultStatus = resultStatus;
                    entity.BackRemarks = processRemarks; // 将处理备注更新到BackRemarks字段
                    entity.ProcessState = "已处理";
                    entity.ProcessName = processor;
                    entity.ProcessTime = DateTime.Now;

                    successCount++;
                }

                // 一次性保存所有更改
                await _context.SaveChangesAsync();

                var message = $"批量处理完成。成功：{successCount} 个";
                if (failCount > 0)
                {
                    message += $"，失败：{failCount} 个";
                    if (failMessages.Count > 0 && failMessages.Count <= 5)
                    {
                        message += "。失败详情：" + string.Join("；", failMessages);
                    }
                    else if (failMessages.Count > 5)
                    {
                        message += "。失败详情：" + string.Join("；", failMessages.Take(5)) + "（还有 " + (failMessages.Count - 5) + " 个失败）";
                    }
                }

                return new StatusDto 
                { 
                    Success = failCount == 0, 
                    Message = message,
                    DataList = new { successCount = successCount, failCount = failCount }
                };
            }
            catch (Exception ex)
            {
                log.Error($"批量保存处理结果失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = $"批量处理失败：{ex.Message}" };
            }
        }

        /// <summary>
        /// 获取任务数
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        public async Task<TransferNetworkTaskStatDto> GetTaskCountAsync(string userId)
        {
            TransferNetworkTaskStatDto dto = new();
            if (userId.IsBlank())
                return dto;

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
                return dto;

            var taskList = await _context.TransferNetworkTask.Where(x => !x.IsDeleted && x.Creator == user.RealName).ToListAsync();
            dto.TotalTaskCount = taskList.Count;
            dto.ExitTaskCount = taskList.Where(x => x.ResultStatus == "退回").Count();
            dto.WaitSubmitPlatformCount = taskList.Where(x => x.ResultStatus != "退回" && x.SubmitStatus =="未提交").Count();
            dto.AlreadySubmitPlatformCount = taskList.Where(x => x.ResultStatus != "退回" && x.ResultStatus != "完成" && x.SubmitStatus == "已提交").Count();
            dto.WaitSupplementCount = taskList.Where(x => x.ResultStatus == "待补充").Count();
            dto.AlreadySupplementCount = taskList.Where(x => x.ResultStatus == "已补充、待处理").Count();
            dto.AlreadyFinishCount = taskList.Where(x => x.ResultStatus == "完成").Count();

            return dto;
        }

        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <param name="apiFilters">入参</param>
        /// <returns></returns>
        public async Task<PagedResult<TransferNetworkTaskDto>> GetTaskListAsync(ApiFilters apiFilters)
        {
            PagedResult<TransferNetworkTaskDto> dtoPage = null;
            if (apiFilters.UserId.IsBlank())
                return dtoPage;

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == apiFilters.UserId);
            if (user == null)
                return dtoPage;

            var query = _context.TransferNetworkTask.Where(x => !x.IsDeleted && x.Creator == user.RealName);

            if (apiFilters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(apiFilters.CarNum));
            }

            var filterValue = apiFilters.FilterValue;

            switch (filterValue)
            {
                case "退回":
                    query = query.Where(x => x.ResultStatus == "退回");
                    break;
                case "待提交（平台）":
                    query = query.Where(x => x.ResultStatus != "退回" && x.SubmitStatus == "未提交");
                    break;
                case "已提交（平台）":
                    query = query.Where(x => x.ResultStatus != "退回" && x.ResultStatus != "完成" && x.SubmitStatus == "已提交");
                    break;
                case "待补充":
                    query = query.Where(x => x.ResultStatus == "待补充");
                    break;
                case "已补充、待处理":
                    query = query.Where(x => x.ResultStatus == "已补充、待处理");
                    break;
                case "已完成":
                    query = query.Where(x => x.ResultStatus == "完成");
                    break;
            }

            dtoPage = await (from t in query
                             join c in _context.CarDataLibrary.Where(z => !z.IsDeleted)
                                on t.CarNum equals c.CarNum into tc
                             from c in tc.DefaultIfEmpty()
                             select new TransferNetworkTaskDto
                             {
                                 Id = t.Id,
                                 CarNum = t.CarNum,
                                 Remarks = t.Remarks,
                                 ProcessTime = t.ProcessTime,
                                 ProcessName = t.ProcessName,
                                 ProcessState = t.ProcessState,
                                 BackType = t.BackType,
                                 BackRemarks = t.BackRemarks,
                                 SubmitStatus = t.SubmitStatus,
                                 DataIntegrity = t.DataIntegrity,
                                 ResultStatus = t.ResultStatus,
                                 CreateDateTime = t.CreateDateTime,
                                 Creator = t.Creator,
                                 Updater = t.Updater,
                                 UpdateTime = t.UpdateTime,
                                 CarType = c != null ? c.CarType : null,
                                 CustomerUnit = c != null ? c.CustomerUnit : null,
                                 ContactNumber = c != null ? c.ContactNumber : null
                             }).PagingAsync(apiFilters.page, apiFilters.rows); 

            return dtoPage;
        }

        /// <summary>
        /// 根据车类型和客户名称获取车辆列表（用于批量下单）
        /// </summary>
        /// <param name="search">搜索关键字</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        public async Task<(List<object> Items, int TotalCount)> GetCarNumsByFilterAsync(string search, string carType, string customerUnit, int pageIndex, int pageSize)
        {
            try
            {
                var query = _context.CarDataLibrary.Where(x => !x.IsDeleted);

                // 根据车类型过滤
                if (!string.IsNullOrEmpty(carType))
                {
                    query = query.Where(x => x.CarType == carType);
                }

                // 根据客户名称过滤（个人车不过滤客户名称，因为个人车没有固定的客户名）
                if (!string.IsNullOrEmpty(customerUnit) && carType != "个人车")
                {
                    query = query.Where(x => x.CustomerUnit == customerUnit);
                }

                // 根据搜索关键字过滤
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(x => x.CarNum.Contains(search));
                }

                var totalCount = await query.CountAsync();

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                var carNums = await query
                    .OrderBy(x => x.CarNum)
                    .Skip(skip)
                    .Take(pageSize)
                    .Select(x => x.CarNum)
                    .ToListAsync();

                // 转换为 select2 需要的格式 - 使用匿名对象列表
                var items = carNums.Select(x => (object)new { id = x, text = x }).ToList();

                return (items, totalCount);
            }
            catch (Exception ex)
            {
                log.Error($"获取车辆列表失败：{ex.Message}", ex);
                return (new List<object>(), 0);
            }
        }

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
        public async Task<StatusDto> BatchSaveAddAsync(List<string> carNums, string carType, string customerUnit, string contactNumber, string remarks, string customerArchivesId, List<IFormFile> customerArchiveFiles, string existingCustomerArchiveAttachmentsJson, string creator)
        {
            try
            {
                if (carNums == null || carNums.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "请至少选择一辆车" };
                }

                int successCount = 0;
                int failCount = 0;
                var failMessages = new List<string>();

                // 处理客户公共附件（行业车）
                if (!string.IsNullOrEmpty(carType) && carType == "行业车" && !string.IsNullOrEmpty(customerArchivesId))
                {
                    await ProcessCustomerArchiveAttachments(customerArchivesId, existingCustomerArchiveAttachmentsJson, customerArchiveFiles);
                }
                var batchPlaceOrderId = Guid.NewGuid().ToString("N");

                // 批量创建转网任务
                foreach (var carNum in carNums)
                {
                    try
                    {
                        var cleanedCarNum = CleanCarNum(carNum);
                        if (string.IsNullOrEmpty(cleanedCarNum))
                        {
                            failCount++;
                            failMessages.Add($"车牌号 {carNum} 无效");
                            continue;
                        }

                        // 验证车辆是否存在且匹配条件
                        var carDataLibrary = await ValidateCarDataLibrary(cleanedCarNum, carType, customerUnit);
                        if (carDataLibrary == null)
                        {
                            failCount++;
                            failMessages.Add($"车牌号 {cleanedCarNum} 不存在或不匹配车类型、客户名称");
                            continue;
                        }

                        // 创建转网任务DTO
                        var dto = CreateTransferNetworkTaskDto(batchPlaceOrderId, cleanedCarNum, carType, customerUnit, contactNumber, remarks, creator);

                        // 保存转网任务
                        var taskId = await AddAsync(dto);
                        if (string.IsNullOrEmpty(taskId))
                        {
                            failCount++;
                            failMessages.Add($"车牌号 {cleanedCarNum} 创建转网任务失败");
                            continue;
                        }

                        // 处理车辆附件（从车辆资料库复制）
                        await CopyCarDataLibraryAttachments(cleanedCarNum, creator);

                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        failMessages.Add($"车牌号 {carNum} 处理失败: {ex.Message}");
                        log.Error($"批量下单处理车牌号 {carNum} 失败：{ex.Message}", ex);
                    }
                }

                var message = $"批量下单完成。成功: {successCount} 个，失败: {failCount} 个";
                if (failCount > 0 && failMessages.Count > 0)
                {
                    message += $"\n失败详情: {string.Join("; ", failMessages.Take(10))}";
                    if (failMessages.Count > 10)
                    {
                        message += $"（还有 {failMessages.Count - 10} 条失败信息）";
                    }
                }

                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("TransferNetworkTaskAdd");
                if (config == null || !config.IsEnabled || config.Users == null || !config.Users.Any())
                {
                    await _notificationConfigService.SendNotificationError(config, "TransferNetworkTaskAdd");
                }
                else
                {
                    var sendMessage = config.MessageTemplate?
                                .Replace("{Bussiness}", creator ?? "")
                                .Replace("{CarNum}", carNums.Count.ToString()+"辆车" ?? "");
                    await _notificationConfigService.SendNotification(config, sendMessage);
                }

                return new StatusDto
                {
                    Success = successCount > 0,
                    Message = message,
                    DataList = new
                    {
                        successCount = successCount,
                        failCount = failCount,
                        failMessages = failMessages
                    }
                };
            }
            catch (Exception ex)
            {
                log.Error($"批量下单失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = $"批量下单失败: {ex.Message}" };
            }
        }

        /// <summary>
        /// 验证车辆资料库是否存在且匹配条件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        private async Task<CarDataLibraryEntity> ValidateCarDataLibrary(string carNum, string carType, string customerUnit)
        {
            try
            {
                var query = _context.CarDataLibrary.Where(x => !x.IsDeleted && x.CarNum == carNum);

                if (!string.IsNullOrEmpty(carType))
                {
                    query = query.Where(x => x.CarType == carType);
                }

                // 个人车不过滤客户名称，因为个人车没有固定的客户名
                if (!string.IsNullOrEmpty(customerUnit) && carType != "个人车")
                {
                    query = query.Where(x => x.CustomerUnit == customerUnit);
                }

                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                log.Error($"验证车辆资料库失败：{ex.Message}", ex);
                return null;
            }
        }

        /// <summary>
        /// 创建转网任务DTO
        /// </summary>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="contactNumber">联系方式</param>
        /// <param name="remarks">备注</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        private TransferNetworkTaskAddDto CreateTransferNetworkTaskDto(string batchPlaceOrderId, string carNum, string carType, string customerUnit, string contactNumber, string remarks, string creator)
        {
            return new TransferNetworkTaskAddDto
            {
                Id = Guid.NewGuid().ToString("N"),
                BatchPlaceOrderId = batchPlaceOrderId,
                CarNum = carNum,
                CarType = carType,
                CustomerUnit = customerUnit,
                ContactNumber = contactNumber,
                Remarks = remarks,
                Creator = creator,
                CreateDateTime = DateTime.Now
            };
        }

        /// <summary>
        /// 复制车辆资料库附件到转网任务
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        private async Task CopyCarDataLibraryAttachments(string carNum, string creator)
        {
            try
            {
                var attachments = await GetCarDataLibraryAttachmentsAsync(carNum);
                if (attachments != null && attachments.Count > 0)
                {
                    // 附件已经在车辆资料库中，转网任务会引用这些附件
                    // 这里不需要额外操作，因为UpdateOrCreateCarDataLibraryAsync会处理
                }
            }
            catch (Exception ex)
            {
                log.Error($"复制车辆资料库附件失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 处理客户公共附件
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户公共附件JSON</param>
        /// <param name="customerArchiveFiles">新上传的客户公共附件文件</param>
        /// <returns></returns>
        private async Task ProcessCustomerArchiveAttachments(string customerArchivesId, string existingCustomerArchiveAttachmentsJson, List<IFormFile> customerArchiveFiles)
        {
            try
            {
                List<AttachmentDto> existingCustomerArchiveAttachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(existingCustomerArchiveAttachmentsJson))
                {
                    try
                    {
                        existingCustomerArchiveAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(existingCustomerArchiveAttachmentsJson) ?? new List<AttachmentDto>();
                    }
                    catch
                    {
                        existingCustomerArchiveAttachments = new List<AttachmentDto>();
                    }
                }
                await SaveOrUpdateCustomerArchiveAttachments(customerArchivesId, existingCustomerArchiveAttachments, customerArchiveFiles);
            }
            catch (Exception ex)
            {
                log.Error($"处理客户公共附件失败：{ex.Message}", ex);
            }
        }

        /// <summary>
        /// 验证车牌号是否符合处理条件
        /// </summary>
        /// <param name="idList">id集合</param>
        /// <returns></returns>
        public async Task<StatusDto> ValidateBatchProcessCarNum(List<string> idList)
        {
            var tasks = await _context.TransferNetworkTask.Where(x => idList.Contains(x.Id)).ToListAsync();

            var message = "";
            var deleteList = tasks.Where(x => x.IsDeleted).Select(x => x.CarNum).ToList();
            if(deleteList.Count > 0)
            {
                message += deleteList.Join(",") + "已被删除，请刷新页面重新选择";
            }
            var exitList = tasks.Where(x => x.ResultStatus == "退回").Select(x => x.CarNum).ToList();
            if (exitList.Count > 0)
            {
                message += exitList.Join(",") + "已退回，请不要重复处理";
            }
            var completedList = tasks.Where(x => x.ResultStatus == "完成").Select(x => x.CarNum).ToList();
            if (completedList.Count > 0)
            {
                message += completedList.Join(",") + "已完成，请不要重复处理";
            }

            StatusDto dto = new()
            {
                Success = message.IsBlank(),
                Message = message
            };

            return dto;
        }

        /// <summary>
        /// 验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        public async Task<StatusDto> ValidateCarNumAsync(string carNum, string carType, string customerUnit)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(carNum))
                {
                    return new StatusDto { Success = false, Message = "车牌号不能为空" };
                }

                var cleanedCarNum = CleanCarNum(carNum);
                if (string.IsNullOrEmpty(cleanedCarNum))
                {
                    return new StatusDto { Success = false, Message = "车牌号格式无效" };
                }

                var carDataLibrary = await ValidateCarDataLibrary(cleanedCarNum, carType, customerUnit);
                if (carDataLibrary == null)
                {
                    return new StatusDto { Success = false, Message = "车牌号不存在或不匹配车类型、客户名称" };
                }

                return new StatusDto { Success = true, Message = "验证通过" };
            }
            catch (Exception ex)
            {
                log.Error($"验证车牌号失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = $"验证失败: {ex.Message}" };
            }
        }

        /// <summary>
        /// 批量验证车牌号是否存在且匹配条件
        /// </summary>
        /// <param name="carNums">车牌号列表</param>
        /// <param name="carType">车类型</param>
        /// <param name="customerUnit">客户名称</param>
        /// <returns>返回验证结果，包含成功和失败的车牌号列表</returns>
        public async Task<StatusDto> BatchValidateCarNumsAsync(List<string> carNums, string carType, string customerUnit)
        {
            try
            {
                if (carNums == null || carNums.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "车牌号列表不能为空" };
                }

                var validCarNums = new List<string>();
                var failedCarNums = new Dictionary<string, List<string>>(); // 错误信息 -> 车牌号列表

                // 批量查询所有车牌号
                var cleanedCarNums = carNums.Select(c => CleanCarNum(c)).Where(c => !string.IsNullOrEmpty(c)).ToList();
                
                if (cleanedCarNums.Count == 0)
                {
                    return new StatusDto 
                    { 
                        Success = false, 
                        Message = "所有车牌号格式无效",
                        DataList = new { validCarNums = new List<string>(), failedCarNums = new Dictionary<string, List<string>>() }
                    };
                }

                // 构建查询条件
                var query = _context.CarDataLibrary.Where(x => !x.IsDeleted && cleanedCarNums.Contains(x.CarNum));

                if (!string.IsNullOrEmpty(carType))
                {
                    query = query.Where(x => x.CarType == carType);
                }

                // 个人车不过滤客户名称，因为个人车没有固定的客户名
                if (!string.IsNullOrEmpty(customerUnit) && carType != "个人车")
                {
                    query = query.Where(x => x.CustomerUnit == customerUnit);
                }

                // 查询匹配的车辆
                var matchedCars = await query.Select(x => x.CarNum).ToListAsync();

                // 分类验证结果
                foreach (var carNum in cleanedCarNums)
                {
                    if (matchedCars.Contains(carNum))
                    {
                        validCarNums.Add(carNum);
                    }
                    else
                    {
                        var errorMsg = "车牌号不存在或不匹配车类型、客户名称";
                        if (!failedCarNums.ContainsKey(errorMsg))
                        {
                            failedCarNums[errorMsg] = new List<string>();
                        }
                        failedCarNums[errorMsg].Add(carNum);
                    }
                }

                // 检查原始车牌号中是否有格式无效的
                var invalidCarNums = new List<string>();
                foreach (var carNum in carNums)
                {
                    var cleaned = CleanCarNum(carNum);
                    if (string.IsNullOrEmpty(cleaned))
                    {
                        invalidCarNums.Add(carNum);
                    }
                }

                if (invalidCarNums.Count > 0)
                {
                    var errorMsg = "车牌号格式无效";
                    if (!failedCarNums.ContainsKey(errorMsg))
                    {
                        failedCarNums[errorMsg] = new List<string>();
                    }
                    failedCarNums[errorMsg].AddRange(invalidCarNums);
                }

                return new StatusDto
                {
                    Success = validCarNums.Count > 0,
                    Message = $"验证完成。成功: {validCarNums.Count} 个，失败: {failedCarNums.Values.Sum(v => v.Count)} 个",
                    DataList = new
                    {
                        validCarNums = validCarNums,
                        failedCarNums = failedCarNums
                    }
                };
            }
            catch (Exception ex)
            {
                log.Error($"批量验证车牌号失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = $"批量验证失败: {ex.Message}" };
            }
        }
    }
}

