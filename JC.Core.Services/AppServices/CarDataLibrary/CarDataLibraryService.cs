using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Filters.CarDataLibrary;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.CarDataLibrary
{
    /// <summary>
    /// 车辆资料库服务实现
    /// </summary>
    public class CarDataLibraryService : ICarDataLibraryService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CarDataLibraryService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">条件过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<CarDataLibraryDto>> SearchAsync(CarDataLibraryFilters filters)
        {
            try
            {
                IQueryable<CarDataLibraryEntity> query = QueryCarDataLibrary(filters);

                var querySelect = query.Select(x => new CarDataLibraryDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CustomerUnit = x.CustomerUnit,
                    CarType = x.CarType,
                    ContactNumber = x.ContactNumber,
                    Enclosure = x.Enclosure,
                    Remarks = x.Remarks,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime
                });

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                var queryList = await querySelect.Skip(skip).Take(filters.rows).ToListAsync();

                return new PagedResult<CarDataLibraryDto>
                {
                    rows = queryList,
                    records = querySelect.Count(),
                    page = filters.page,
                    pagesize = filters.rows
                };
            }
            catch (Exception ex)
            {
                log.Error($"查询车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<List<CarDataLibraryDto>> GetCarNumListAsync(string searchValue, int pageIndex, int pageSize)
        {
            List<CarDataLibraryDto> carNumList = new();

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
                                select new CarDataLibraryDto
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
        public async Task<string> AddAsync(CarDataLibraryAddDto dto)
        {
            try
            {
                // 验证车牌号是否已存在
                if (await ExistsByCarNumAsync(dto.CarNum))
                {
                    throw new Exception("该车辆已存在资料库，请不要重复添加");
                }

                var entity = _mapper.Map<CarDataLibraryAddDto, CarDataLibraryEntity>(dto);
                entity.CustomerUnit = dto.CustomerUnit;
                entity.CarType = dto.CarType;
                entity.ContactNumber = dto.ContactNumber;

                // 序列化附件信息
                if (dto.Attachments != null && dto.Attachments.Any())
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Attachments);
                }

                if (entity.Remarks.IsNotBlank())
                {
                    entity.Remarks = dto.Creator + "-" + DateTime.Now + "-" + entity.Remarks;
                }

                entity.DataSource = DataSourceType.PC;
                _context.CarDataLibrary.Add(entity);
                await _context.SaveChangesAsync();
                return entity.Id;
            }
            catch (Exception ex)
            {
                log.Error($"添加车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CarDataLibraryDto> FindAsync(string id)
        {
            try
            {
                var entity = await _context.CarDataLibrary
                    .Where(x => x.Id == id)
                    .Select(x => new CarDataLibraryDto
                    {
                        Id = x.Id,
                        CarNum = x.CarNum,
                        CustomerUnit = x.CustomerUnit,
                        CarType = x.CarType,
                        ContactNumber = x.ContactNumber,
                        Enclosure = x.Enclosure,
                        Remarks = x.Remarks,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime
                    })
                    .FirstOrDefaultAsync();

                return entity;
            }
            catch (Exception ex)
            {
                log.Error($"查询车辆资料库详情失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CarDataLibraryUpdateDto dto)
        {
            try
            {
                var entity = await _context.CarDataLibrary.FindAsync(dto.Id);
                if (entity == null)
                {
                    return false;
                }

                // 序列化附件信息
                if (dto.Attachments != null && dto.Attachments.Any())
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Attachments);
                }
                else if (!string.IsNullOrEmpty(dto.Enclosure))
                {
                    // 如果没有新的附件，保持原有的Enclosure值
                    entity.Enclosure = dto.Enclosure;
                }
                entity.CustomerUnit = dto.CustomerUnit;
                entity.CarType = dto.CarType;
                entity.ContactNumber = dto.ContactNumber;
                if(dto.CarNum != entity.CarNum)
                {
                    entity.Remarks = dto.Updater + "-" + DateTime.Now + "-修改车牌号，原：" + entity.CarNum + "-新：" + dto.CarNum + "\n" + entity.Remarks;
                    entity.CarNum = dto.CarNum;
                }
                if (dto.NewRemarks.IsNotBlank())
                {
                    dto.NewRemarks = dto.Updater + "-" + DateTime.Now + "-" + dto.NewRemarks;
                    entity.Remarks = dto.NewRemarks + "\n" + entity.Remarks;
                }
                entity.Updater = dto.Updater;
                entity.UpdateTime = dto.UpdateTime;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"更新车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 验证车牌号是否存在
        /// </summary>
        /// <param name="carNum">车牌号</param>
        /// <param name="id">排除的ID（编辑时使用）</param>
        /// <returns></returns>
        public async Task<bool> ExistsByCarNumAsync(string carNum, string id = null)
        {
            try
            {
                // 清理车牌号（去除空格和tab键）
                if (carNum.IsNotBlank())
                {
                    carNum = CleanCarNum(carNum);
                }

                var query = _context.CarDataLibrary.Where(x => x.CarNum == carNum);

                if (!string.IsNullOrEmpty(id))
                {
                    query = query.Where(x => x.Id != id);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                log.Error($"验证车牌号是否存在失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 获取车牌下拉框
        /// </summary>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> GetBasicInformationCarNumAsync(CarDataLibraryFilters filters)
        {
            if (filters == null)
                return new PagedResult<BasicInformationDto>(1, 0);

            int page = Math.Max(filters.page, 1);
            int pageSize = Math.Max(filters.rows, 1);

            var query = _context.BasicInformation
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filters.CarNum))
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));

            var pagedData = await query
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new BasicInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync();

            var distinctData = pagedData
                .GroupBy(x => x.CarNum)
                .Select(g => g.OrderByDescending(x => x.CreateDateTime).First())
                .OrderByDescending(x => x.CreateDateTime)
                .ToList();

            return new PagedResult<BasicInformationDto>
            {
                rows = distinctData,
                records = distinctData.Count,
                page = page,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 根据id上传车辆资料
        /// </summary>
        /// <param name="file">文件</param>
        /// <param name="id">id</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        public async Task<StatusDto> UploadFileAsync(IFormFile file, string id, string userId)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new StatusDto { Success = false, Message = "文件不能为空" };
                }

                if (string.IsNullOrEmpty(id))
                {
                    return new StatusDto { Success = false, Message = "ID不能为空" };
                }

                var attachment = await GetAttachmentDto(file);

                var entity = await _context.CarDataLibrary.FindAsync(id);
                if (entity == null)
                    return new StatusDto { Success = false, Message = "查询不到车辆资料" };

                List<AttachmentDto> attachmentList = new();
                if (entity.Enclosure != null && entity.Enclosure.Length > 0)
                {
                    attachmentList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(entity.Enclosure);
                }

                attachmentList.Add(attachment);

                // 序列化附件信息
                if (attachment != null)
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachmentList);
                }

                entity.UpdateTime = DateTime.Now;

                if (userId.IsNotBlank())
                {
                    var user = await _context.Users.Where(x => x.Id == userId).Select(x => x.RealName).FirstOrDefaultAsync();
                    entity.Updater = user;
                }

                StatusDto dto = new();
                dto.Success = await _context.SaveChangesAsync() > 0;
                dto.Message = dto.Success ? "上传成功" : "上传失败";

                return dto;
            }
            catch (Exception ex)
            {
                log.Error($"更新车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 新增车辆资料
        /// </summary>
        /// <param name="files">文件</param>
        /// <param name="customersFiles">客户文件</param>
        /// <param name="carNum">车牌号</param>
        /// <param name="remarks">备注</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        public async Task<StatusDto> AddCarDataLibrarAsync(
            List<IFormFile> files,
            string carNum,
            string carType,
            string customerUnit,
            string contactNumber,
            string remarks,
            string userId
            )
        {
            try
            {
                if (carNum.IsBlank())
                {
                    return new StatusDto { Success = false, Message = "车牌号不能为空" };
                }

                if (carNum.IsNotBlank())
                {
                    carNum = CleanCarNum(carNum);
                }

                if (await ExistsByCarNumAsync(carNum))
                {
                    return new StatusDto { Success = false, Message = "该车辆已存在资料库，请不要重复添加" };
                }

                if (files == null || files.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "文件不能为空" };
                }

                List<AttachmentDto> attachmentList = new();
                foreach (var file in files)
                {
                    var attachment = await GetAttachmentDto(file);
                    attachmentList.Add(attachment);
                }
                var creator = "";
                if (userId.IsNotBlank())
                {
                    var user = await _context.Users.Where(x => x.Id == userId).Select(x => x.RealName).FirstOrDefaultAsync();
                    creator = user;
                }

                if (remarks.IsNotBlank())
                {
                    remarks = creator + "-" + DateTime.Now + "-" + remarks;
                }

                CarDataLibraryEntity entity = new()
                {
                    CarNum = carNum,
                    CarType = carType,
                    CustomerUnit = customerUnit,
                    ContactNumber = contactNumber,
                    Remarks = remarks,
                    Creator = creator
                };

                entity.Init();
                if (attachmentList.Count > 0)
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachmentList);
                }

                entity.DataSource = DataSourceType.DingTalk;
                _context.CarDataLibrary.Add(entity);

                StatusDto dto = new();
                dto.Success = await _context.SaveChangesAsync() > 0;
                dto.Message = dto.Success ? "保存成功" : "保存失败";

                return dto;
            }
            catch (Exception ex)
            {
                log.Error($"新增车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 根据id删除车辆资料
        /// </summary>
        /// <param name="filePath">文件名</param>
        /// <param name="id">id</param>
        /// <param name="userId">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteFileAsync(string filePath, string id, string userId)
        {
            try
            {
                var entity = await _context.CarDataLibrary.FindAsync(id);
                if (entity == null || entity.Enclosure == null || entity.Enclosure.Length <= 0)
                {
                    return false;
                }

                List<AttachmentDto> attachmentList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(entity.Enclosure);
                attachmentList = attachmentList.Where(x => x.FilePath != filePath).ToList();

                // 序列化附件信息
                if (attachmentList != null)
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachmentList);
                }

                entity.UpdateTime = DateTime.Now;

                if (userId.IsNotBlank())
                {
                    var user = await _context.Users.Where(x => x.Id == userId).Select(x => x.RealName).FirstOrDefaultAsync();
                    entity.Updater = user;
                }

                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                log.Error($"删除车辆资料库失败：{ex.Message}", ex);
                throw;
            }
        }

        private async Task<AttachmentDto> GetAttachmentDto(IFormFile file)
        {

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CarDataLibrary");
            // 确保目录存在
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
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
            var attachment = new AttachmentDto
            {
                FileName = file.FileName,
                FilePath = $"/UploadFile/CarDataLibrary/{fileName}",
                FileSize = file.Length,
                FileType = fileExtension,
                UploadTime = DateTime.Now
            };

            return attachment;
        }

        /// <summary>
        /// 处理文件上传并保存新增
        /// </summary>
        /// <param name="dto">新增模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户档案附件JSON</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        public async Task<StatusDto> SaveAddWithFilesAsync(CarDataLibraryAddDto dto, IFormFileCollection files, string existingCustomerArchiveAttachmentsJson, string creator)
        {
            try
            {
                // 验证文件
                if (files == null || files.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "请选择附件" };
                }

                // 清理车牌号（去除空格和tab键）
                if (dto.CarNum.IsNotBlank())
                {
                    dto.CarNum = CleanCarNum(dto.CarNum);
                }

                // 分离车辆附件和客户档案附件
                var vehicleFiles = new List<IFormFile>();
                var customerArchiveFiles = new List<IFormFile>();
                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        if (file.Name == "customerArchiveFiles")
                        {
                            customerArchiveFiles.Add(file);
                        }
                        else
                        {
                            vehicleFiles.Add(file);
                        }
                    }
                }

                // 验证车辆附件
                if (vehicleFiles.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "请选择车辆附件" };
                }

                // 处理车辆文件上传
                var attachments = await ProcessFileUploadAsync(vehicleFiles);
                dto.Attachments = attachments;
                dto.Creator = creator;

                // 保存数据
                var result = await AddAsync(dto);
                if (!string.IsNullOrEmpty(result))
                {
                    // 如果是行业车且有客户档案ID，处理客户档案附件
                    if (dto.CarType == "行业车" && !string.IsNullOrEmpty(dto.CustomerArchivesId))
                    {
                        await SaveCustomerArchiveFilesWithExistingAsync(dto.CustomerArchivesId, customerArchiveFiles, existingCustomerArchiveAttachmentsJson);
                    }

                    return new StatusDto { Success = true, Message = "保存成功" };
                }

                return new StatusDto { Success = false, Message = "保存失败" };
            }
            catch (Exception ex)
            {
                log.Error($"保存新增车辆资料失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 处理文件上传并保存编辑
        /// </summary>
        /// <param name="dto">编辑模型</param>
        /// <param name="files">上传的文件集合</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <param name="existingCustomerArchiveAttachmentsJson">已存在的客户档案附件JSON</param>
        /// <param name="updater">更新者</param>
        /// <returns></returns>
        public async Task<StatusDto> SaveEditWithFilesAsync(CarDataLibraryUpdateDto dto, IFormFileCollection files, string existingAttachmentsJson, string existingCustomerArchiveAttachmentsJson, string updater)
        {
            try
            {
                dto.CarNum = CleanCarNum(dto.CarNum);
                var entity = await _context.CarDataLibrary.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id != dto.Id && x.CarNum == dto.CarNum);
                if (entity != null)
                {
                    return new StatusDto { Success = false, Message = "编辑失败，该车牌已存在资料库，不能重复创建" };
                }

                var allAttachments = new List<AttachmentDto>();
                var customerArchiveFiles = new List<IFormFile>();

                // 分离车辆附件和客户档案附件
                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        if (file.Name == "customerArchiveFiles")
                        {
                            customerArchiveFiles.Add(file);
                        }
                        else
                        {
                            // 车辆附件
                        }
                    }
                }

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

                // 处理新上传的车辆文件
                var vehicleFiles = files?.Where(f => f.Name != "customerArchiveFiles").ToList();
                if (vehicleFiles != null && vehicleFiles.Count > 0)
                {
                    var newAttachments = await ProcessFileUploadAsync(vehicleFiles);
                    allAttachments.AddRange(newAttachments);
                }

                // 设置附件信息
                dto.Attachments = allAttachments;
                dto.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(allAttachments);
                dto.Updater = updater;
                dto.UpdateTime = DateTime.Now;

                // 保存数据
                var result = await UpdateAsync(dto);
                if (result)
                {
                    // 如果是行业车且有客户档案ID，处理客户档案附件
                    if (dto.CarType == "行业车" && !string.IsNullOrEmpty(dto.CustomerArchivesId))
                    {
                        await SaveCustomerArchiveFilesWithExistingAsync(dto.CustomerArchivesId, customerArchiveFiles, existingCustomerArchiveAttachmentsJson);
                    }

                    return new StatusDto { Success = true, Message = "保存成功" };
                }

                return new StatusDto { Success = false, Message = "保存失败" };
            }
            catch (Exception ex)
            {
                log.Error($"保存编辑车辆资料失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 处理文件上传的公共方法（重载）
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <returns></returns>
        public async Task<List<AttachmentDto>> ProcessFileUploadAsync(IEnumerable<IFormFile> files)
        {
            var attachments = new List<AttachmentDto>();
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CarDataLibrary");

            // 确保上传目录存在
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            if (files == null)
            {
                return attachments;
            }

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                {
                    continue;
                }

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
                    FilePath = $"/UploadFile/CarDataLibrary/{fileName}",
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
        /// <param name="id">车辆资料ID</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> DownloadAllFilesAsync(string id)
        {
            try
            {
                // 获取车辆资料信息
                var dto = await FindAsync(id);
                if (dto == null)
                {
                    throw new Exception("车辆资料不存在");
                }

                // 解析附件信息
                var attachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(dto.Enclosure))
                {
                    try
                    {
                        attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                    }
                    catch
                    {
                        attachments = new List<AttachmentDto>();
                    }
                }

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
                log.Error($"下载车辆资料文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 批量下载多个车辆的文件（压缩包，每个车牌一个文件夹）
        /// </summary>
        /// <param name="ids">车辆资料ID列表</param>
        /// <returns></returns>
        public async Task<(byte[] fileBytes, string fileName)> BatchDownloadFilesAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    throw new Exception("请选择至少一个车辆资料");
                }

                // 获取所有车辆资料
                var carDataLibraries = await _context.CarDataLibrary.Where(x => ids.Contains(x.Id)).ToListAsync();

                if (carDataLibraries.Count == 0)
                {
                    throw new Exception("未找到车辆资料");
                }

                // 检查是否所有选中的车辆都是同一个客户且都是行业车
                var industryCarList = carDataLibraries.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit)).ToList();
                bool allSameCustomerAndIndustryCar = false;
                string commonCustomerUnit = null;
                
                if (industryCarList.Count > 0 && industryCarList.Count == carDataLibraries.Count)
                {
                    // 所有车辆都是行业车，检查是否都是同一个客户
                    var customerUnits = industryCarList.Select(x => x.CustomerUnit).Distinct().ToList();
                    if (customerUnits.Count == 1)
                    {
                        allSameCustomerAndIndustryCar = true;
                        commonCustomerUnit = customerUnits.First();
                    }
                }

                // 获取所有需要的客户档案附件
                var customerUnitList = carDataLibraries.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit))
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
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"批量车辆附件_{DateTime.Now:yyyyMMddHHmmss}.zip");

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

                    // 处理每个车辆资料
                    foreach (var dto in carDataLibraries)
                    {
                        // 解析附件信息
                        var attachments = new List<AttachmentDto>();
                        if (!string.IsNullOrEmpty(dto.Enclosure))
                        {
                            try
                            {
                                attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                            }
                            catch
                            {
                                attachments = new List<AttachmentDto>();
                            }
                        }

                        // 获取客户档案附件（如果是行业车）
                        List<AttachmentDto> customerArchiveAttachments = null;
                        if (dto.CarType == "行业车" && !string.IsNullOrEmpty(dto.CustomerUnit))
                        {
                            if (customerArchiveDict.TryGetValue(dto.CustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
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
							skippedPlates.Add(dto.CarNum);
							continue; // 跳过没有附件的记录
                        }

                        // 清理车牌号，用于文件夹名称（去除非法字符）
                        var folderName = CleanCarNum(dto.CarNum);
                        if (string.IsNullOrEmpty(folderName))
                        {
                            folderName = $"车辆_{dto.Id}";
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
                            if (!allSameCustomerAndIndustryCar || dto.CustomerUnit != commonCustomerUnit)
                            {
                                // 在车牌文件夹下创建客户文件夹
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
						throw new Exception("选中的车辆资料中没有附件可下载" + detail);
					}
                }

                // 读取文件字节
                var fileBytes = await System.IO.File.ReadAllBytesAsync(tempZipPath);
                var fileName = $"批量车辆附件_{DateTime.Now:yyyyMMddHHmmss}.zip";

                // 清理临时文件
                System.IO.File.Delete(tempZipPath);

                return (fileBytes, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"批量下载车辆资料文件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 批量下载多个车辆的文件（流式返回，适用于大文件）
        /// </summary>
        /// <param name="ids">车辆资料ID列表</param>
        /// <returns>返回临时文件路径和文件名，调用者负责清理临时文件</returns>
        public async Task<(string tempFilePath, string fileName)> BatchDownloadFilesAsStreamAsync(List<string> ids)
        {
            try
            {
                if (ids == null || ids.Count == 0)
                {
                    throw new Exception("请选择至少一个车辆资料");
                }

                // 获取所有车辆资料
                var carDataLibraries = await _context.CarDataLibrary.Where(x => ids.Contains(x.Id)).ToListAsync();

                if (carDataLibraries.Count == 0)
                {
                    throw new Exception("未找到车辆资料");
                }

                // 检查是否所有选中的车辆都是同一个客户且都是行业车
                var industryCarList = carDataLibraries.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit)).ToList();
                bool allSameCustomerAndIndustryCar = false;
                string commonCustomerUnit = null;
                
                if (industryCarList.Count > 0 && industryCarList.Count == carDataLibraries.Count)
                {
                    // 所有车辆都是行业车，检查是否都是同一个客户
                    var customerUnits = industryCarList.Select(x => x.CustomerUnit).Distinct().ToList();
                    if (customerUnits.Count == 1)
                    {
                        allSameCustomerAndIndustryCar = true;
                        commonCustomerUnit = customerUnits.First();
                    }
                }

                // 获取所有需要的客户档案附件
                var customerUnitList = carDataLibraries.Where(x => x.CarType == "行业车" && !string.IsNullOrEmpty(x.CustomerUnit))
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
                var tempZipPath = Path.Combine(Path.GetTempPath(), $"批量车辆附件_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}.zip");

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

                    // 处理每个车辆资料
                    foreach (var dto in carDataLibraries)
                    {
                        // 解析附件信息
                        var attachments = new List<AttachmentDto>();
                        if (!string.IsNullOrEmpty(dto.Enclosure))
                        {
                            try
                            {
                                attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                            }
                            catch
                            {
                                attachments = new List<AttachmentDto>();
                            }
                        }

                        // 获取客户档案附件（如果是行业车）
                        List<AttachmentDto> customerArchiveAttachments = null;
                        if (dto.CarType == "行业车" && !string.IsNullOrEmpty(dto.CustomerUnit))
                        {
                            if (customerArchiveDict.TryGetValue(dto.CustomerUnit, out var enclosure) && !string.IsNullOrEmpty(enclosure))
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
							skippedPlates.Add(dto.CarNum);
							continue; // 跳过没有附件的记录
                        }

                        // 清理车牌号，用于文件夹名称（去除非法字符）
                        var folderName = CleanCarNum(dto.CarNum);
                        if (string.IsNullOrEmpty(folderName))
                        {
                            folderName = $"车辆_{dto.Id}";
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
                            if (!allSameCustomerAndIndustryCar || dto.CustomerUnit != commonCustomerUnit)
                            {
                                // 在车牌文件夹下创建客户文件夹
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
						throw new Exception("选中的车辆资料中没有附件可下载" + detail);
					}
                }

                var fileName = $"批量车辆附件_{DateTime.Now:yyyyMMddHHmmss}.zip";

                return (tempZipPath, fileName);
            }
            catch (Exception ex)
            {
                log.Error($"批量下载车辆资料文件失败：{ex.Message}", ex);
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
        /// 批量保存新增（根据二级文件夹名称作为车牌号）
        /// </summary>
        /// <param name="files">文件集合</param>
        /// <param name="creator">创建者</param>
        /// <returns></returns>
        public async Task<StatusDto> BatchSaveAddWithFilesAsync(
            IFormFileCollection files, 
            string creator, 
            Dictionary<string, string> carNumMapping = null,
            Dictionary<string, string> contactNumberMapping = null,
            string carType = "个人车",
            string customerUnit = "",
            string customerArchivesId = "",
            List<IFormFile> customerArchiveFiles = null,
            List<AttachmentDto> existingCustomerArchiveAttachments = null)
        {
            try
            {
                if (files == null || files.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "请选择文件夹" };
                }

                // 按车牌号分组文件（根据二级文件夹名称）
                var carNumGroups = new Dictionary<string, List<IFormFile>>();
                var carNumToOriginalMapping = new Dictionary<string, string>(); // 保存最终车牌号到原始车牌号的映射
                var allowedExtensions = new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

                foreach (var file in files)
                {
                    // 检查文件扩展名
                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        continue; // 跳过不支持的文件类型
                    }

                    // 从文件名中提取相对路径
                    // 浏览器上传文件夹时，文件名可能包含路径信息（如：主文件夹/二级文件夹/文件名.jpg）
                    var relativePath = file.FileName;
                    
                    // 如果文件名包含路径分隔符，说明是从文件夹上传的
                    if (!relativePath.Contains('/') && !relativePath.Contains('\\'))
                    {
                        // 如果文件名不包含路径信息，尝试从Content-Disposition头获取
                        if (!string.IsNullOrEmpty(file.ContentDisposition))
                        {
                            // 尝试提取完整路径
                            var contentDisposition = file.ContentDisposition;
                            var filenameMatch = System.Text.RegularExpressions.Regex.Match(contentDisposition, @"filename\*=UTF-8''(.+?)(?:;|$)");
                            if (!filenameMatch.Success)
                            {
                                filenameMatch = System.Text.RegularExpressions.Regex.Match(contentDisposition, @"filename=""(.+?)""");
                            }
                            if (filenameMatch.Success)
                            {
                                var decodedPath = System.Net.WebUtility.UrlDecode(filenameMatch.Groups[1].Value);
                                if (!string.IsNullOrEmpty(decodedPath) && (decodedPath.Contains('/') || decodedPath.Contains('\\')))
                                {
                                    relativePath = decodedPath;
                                }
                            }
                        }
                    }

                    // 从相对路径中提取二级文件夹名称（车牌号）
                    var pathParts = relativePath.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                    string carNum = null;

                    if (pathParts.Length >= 2)
                    {
                        // 二级文件夹名称（索引为1，索引0是主文件夹）
                        carNum = pathParts[1];
                    }
                    else if (pathParts.Length == 1)
                    {
                        // 如果只有文件名，无法确定车牌号，跳过
                        continue;
                    }

                    if (string.IsNullOrEmpty(carNum))
                    {
                        continue;
                    }

                    // 清理车牌号
                    carNum = CleanCarNum(carNum);

                    if (string.IsNullOrEmpty(carNum))
                    {
                        continue;
                    }

                    // 如果提供了车牌号映射，使用映射后的车牌号
                    string finalCarNum = carNum;
                    if (carNumMapping != null && carNumMapping.ContainsKey(carNum))
                    {
                        var mappedCarNum = carNumMapping[carNum];
                        if (!string.IsNullOrEmpty(mappedCarNum))
                        {
                            finalCarNum = CleanCarNum(mappedCarNum);
                            if (string.IsNullOrEmpty(finalCarNum))
                            {
                                // 如果映射后的车牌号无效，使用原始车牌号
                                finalCarNum = carNum;
                            }
                        }
                    }

                    // 按车牌号分组（使用最终的车牌号），同时保存原始车牌号用于查找联系电话
                    if (!carNumGroups.ContainsKey(finalCarNum))
                    {
                        carNumGroups[finalCarNum] = new List<IFormFile>();
                    }
                    carNumGroups[finalCarNum].Add(file);
                    
                    // 保存原始车牌号到最终车牌号的映射，用于后续查找联系电话
                    if (!carNumToOriginalMapping.ContainsKey(finalCarNum))
                    {
                        carNumToOriginalMapping[finalCarNum] = carNum;
                    }
                }

                if (carNumGroups.Count == 0)
                {
                    return new StatusDto { Success = false, Message = "未检测到有效的文件夹结构，请确保文件夹内包含二级文件夹，且二级文件夹名称作为车牌号" };
                }

                // 批量处理每个车牌号
                var successCount = 0;
                var failCount = 0;
                var failMessages = new List<string>();

                foreach (var kvp in carNumGroups)
                {
                    var carNum = kvp.Key;
                    var carFiles = kvp.Value;

                    try
                    {
                        // 检查车牌号是否已存在
                        if (await ExistsByCarNumAsync(carNum))
                        {
                            failCount++;
                            failMessages.Add($"车牌号 {carNum} 已存在，跳过");
                            continue;
                        }

                        // 处理文件上传
                        var attachments = new List<AttachmentDto>();
                        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CarDataLibrary");

                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        foreach (var file in carFiles)
                        {
                            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                            var fileName = $"{Guid.NewGuid()}{fileExtension}";
                            var filePath = Path.Combine(uploadPath, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            attachments.Add(new AttachmentDto
                            {
                                FileName = file.FileName,
                                FilePath = $"/UploadFile/CarDataLibrary/{fileName}",
                                FileSize = file.Length,
                                FileType = fileExtension,
                                UploadTime = DateTime.Now
                            });
                        }

                        // 处理客户公共附件（仅对行业车且选择了客户时）
                        List<AttachmentDto> customerArchiveAttachments = null;
                        if (carType == "行业车" && !string.IsNullOrEmpty(customerArchivesId))
                        {
                            customerArchiveAttachments = new List<AttachmentDto>();

                            // 添加已存在的客户公共附件
                            if (existingCustomerArchiveAttachments != null && existingCustomerArchiveAttachments.Count > 0)
                            {
                                customerArchiveAttachments.AddRange(existingCustomerArchiveAttachments);
                            }

                            // 上传新的客户公共附件文件
                            if (customerArchiveFiles != null && customerArchiveFiles.Count > 0)
                            {
                                var customerArchiveUploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CustomerArchives");
                                if (!Directory.Exists(customerArchiveUploadPath))
                                {
                                    Directory.CreateDirectory(customerArchiveUploadPath);
                                }

                                foreach (var archiveFile in customerArchiveFiles)
                                {
                                    var archiveFileExtension = Path.GetExtension(archiveFile.FileName).ToLowerInvariant();
                                    var archiveFileName = $"{Guid.NewGuid()}{archiveFileExtension}";
                                    var archiveFilePath = Path.Combine(customerArchiveUploadPath, archiveFileName);

                                    using (var stream = new FileStream(archiveFilePath, FileMode.Create))
                                    {
                                        await archiveFile.CopyToAsync(stream);
                                    }

                                    customerArchiveAttachments.Add(new AttachmentDto
                                    {
                                        FileName = archiveFile.FileName,
                                        FilePath = $"/UploadFile/CustomerArchives/{archiveFileName}",
                                        FileSize = archiveFile.Length,
                                        FileType = archiveFileExtension,
                                        UploadTime = DateTime.Now
                                    });
                                }
                            }
                        }

                        // 获取联系电话（根据原始车牌号查找）
                        string contactNumber = null;
                        if (contactNumberMapping != null && carNumToOriginalMapping.ContainsKey(carNum))
                        {
                            var originalCarNum = carNumToOriginalMapping[carNum];
                            if (contactNumberMapping.ContainsKey(originalCarNum))
                            {
                                contactNumber = contactNumberMapping[originalCarNum];
                            }
                        }

                        // 创建车辆资料库记录
                        var entity = new CarDataLibraryEntity
                        {
                            CarNum = carNum,
                            CarType = carType,
                            CustomerUnit = customerUnit,
                            ContactNumber = contactNumber,
                            Creator = creator,
                            Remarks = $"批量上传-{DateTime.Now:yyyy-MM-dd HH:mm:ss}"
                        };

                        entity.Init();

                        if (attachments.Count > 0)
                        {
                            entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachments);
                        }

                        entity.DataSource = DataSourceType.PC;
                        _context.CarDataLibrary.Add(entity);
                        await _context.SaveChangesAsync();

                        // 如果是行业车且选择了客户，更新客户档案的公共附件
                        if (carType == "行业车" && !string.IsNullOrEmpty(customerArchivesId) && customerArchiveAttachments != null && customerArchiveAttachments.Count > 0)
                        {
                            var customerArchive = await _context.CustomerArchives
                                .Where(x => x.Id == customerArchivesId && !x.IsDeleted)
                                .FirstOrDefaultAsync();
                            
                            if (customerArchive != null)
                            {
                                customerArchive.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(customerArchiveAttachments);
                                await _context.SaveChangesAsync();
                            }
                        }

                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        failMessages.Add($"车牌号 {carNum} 处理失败: {ex.Message}");
                        log.Error($"批量上传处理车牌号 {carNum} 失败：{ex.Message}", ex);
                    }
                }

                var message = $"批量上传完成。成功: {successCount} 个，失败: {failCount} 个";
                if (failCount > 0 && failMessages.Count > 0)
                {
                    message += $"\n失败详情: {string.Join("; ", failMessages.Take(10))}";
                    if (failMessages.Count > 10)
                    {
                        message += $"（还有 {failMessages.Count - 10} 条失败信息）";
                    }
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
                log.Error($"批量上传车辆资料失败：{ex.Message}", ex);
                return new StatusDto { Success = false, Message = $"批量上传失败: {ex.Message}" };
            }
        }

        /// <summary>
        /// 保存客户档案附件
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <param name="files">文件集合</param>
        /// <param name="fileFieldName">文件字段名（可选，用于过滤）</param>
        /// <returns></returns>
        private async Task SaveCustomerArchiveFilesAsync(string customerArchivesId, IFormFileCollection files, string fileFieldName = null)
        {
            if (string.IsNullOrEmpty(customerArchivesId) || files == null || files.Count == 0)
            {
                return;
            }

            try
            {
                var customerArchive = await _context.CustomerArchives.FindAsync(customerArchivesId);
                if (customerArchive == null)
                {
                    log.Warn($"客户档案不存在: {customerArchivesId}");
                    return;
                }

                // 获取现有的附件列表
                var existingAttachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(customerArchive.Enclosure))
                {
                    try
                    {
                        existingAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(customerArchive.Enclosure);
                        if (existingAttachments == null)
                        {
                            existingAttachments = new List<AttachmentDto>();
                        }
                    }
                    catch
                    {
                        existingAttachments = new List<AttachmentDto>();
                    }
                }

                // 处理上传的文件
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CustomerArchives");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var allowedExtensions = new List<string> {
                    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
                };

                foreach (var file in files)
                {
                    // 如果指定了文件字段名，只处理匹配的文件
                    if (!string.IsNullOrEmpty(fileFieldName) && file.Name != fileFieldName)
                    {
                        continue;
                    }

                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        continue;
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
                    existingAttachments.Add(new AttachmentDto
                    {
                        FileName = file.FileName,
                        FilePath = $"/UploadFile/CustomerArchives/{fileName}",
                        FileSize = file.Length,
                        FileType = fileExtension,
                        UploadTime = DateTime.Now
                    });
                }

                // 更新客户档案的附件字段
                customerArchive.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(existingAttachments);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error($"保存客户档案附件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 保存客户档案附件（包含已存在的附件和新上传的附件）
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <param name="newFiles">新上传的文件列表</param>
        /// <param name="existingAttachmentsJson">已存在的附件JSON</param>
        /// <returns></returns>
        private async Task SaveCustomerArchiveFilesWithExistingAsync(string customerArchivesId, List<IFormFile> newFiles, string existingAttachmentsJson)
        {
            if (string.IsNullOrEmpty(customerArchivesId))
            {
                return;
            }

            try
            {
                var customerArchive = await _context.CustomerArchives.FindAsync(customerArchivesId);
                if (customerArchive == null)
                {
                    log.Warn($"客户档案不存在: {customerArchivesId}");
                    return;
                }

                // 获取保留的已存在附件列表
                var allAttachments = new List<AttachmentDto>();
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
                        log.Warn($"解析已存在客户档案附件失败: {ex.Message}");
                    }
                }

                // 处理新上传的文件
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

                        // 生成唯一文件名
                        var fileName = $"{Guid.NewGuid()}{fileExtension}";
                        var filePath = Path.Combine(uploadPath, fileName);

                        // 保存文件
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // 添加到附件列表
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

                // 更新客户档案的附件字段
                customerArchive.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(allAttachments);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error($"保存客户档案附件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 保存客户档案附件（重载方法，接受文件列表）
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <param name="files">文件列表</param>
        /// <returns></returns>
        private async Task SaveCustomerArchiveFilesAsync(string customerArchivesId, List<IFormFile> files)
        {
            if (string.IsNullOrEmpty(customerArchivesId) || files == null || files.Count == 0)
            {
                return;
            }

            try
            {
                var customerArchive = await _context.CustomerArchives.FindAsync(customerArchivesId);
                if (customerArchive == null)
                {
                    log.Warn($"客户档案不存在: {customerArchivesId}");
                    return;
                }

                // 获取现有的附件列表
                var existingAttachments = new List<AttachmentDto>();
                if (!string.IsNullOrEmpty(customerArchive.Enclosure))
                {
                    try
                    {
                        existingAttachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(customerArchive.Enclosure);
                        if (existingAttachments == null)
                        {
                            existingAttachments = new List<AttachmentDto>();
                        }
                    }
                    catch
                    {
                        existingAttachments = new List<AttachmentDto>();
                    }
                }

                // 处理上传的文件
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadFile", "CustomerArchives");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var allowedExtensions = new List<string> {
                    ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".doc", ".docx", ".xls", ".xlsx"
                };

                foreach (var file in files)
                {
                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        continue;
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
                    existingAttachments.Add(new AttachmentDto
                    {
                        FileName = file.FileName,
                        FilePath = $"/UploadFile/CustomerArchives/{fileName}",
                        FileSize = file.Length,
                        FileType = fileExtension,
                        UploadTime = DateTime.Now
                    });
                }

                // 更新客户档案的附件字段
                customerArchive.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(existingAttachments);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                log.Error($"保存客户档案附件失败：{ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// 构建查询条件
        /// </summary>
        /// <param name="filters">过滤条件</param>
        /// <returns></returns>
        private IQueryable<CarDataLibraryEntity> QueryCarDataLibrary(CarDataLibraryFilters filters)
        {
            var query = _context.CarDataLibrary.AsQueryable();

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

            if (!string.IsNullOrEmpty(filters.CreatorId))
            {
                var user = _context.Users.FirstOrDefault(x => x.Id == filters.CreatorId);
                query = query.Where(x => user.RealName == x.Creator);
            }

            return query.OrderByDescending(x => x.CreateDateTime);
        }
    }
}
