using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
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

                // 序列化附件信息
                if (dto.Attachments != null && dto.Attachments.Any())
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Attachments);
                }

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

                entity.Remarks = dto.Remarks;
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
        /// <param name="attachment">文件</param>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<StatusDto> UploadFileAsync(IFormFile file, string id)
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

                var attachment =await GetAttachmentDto(file);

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
                if (attachment != null )
                {
                    entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(attachmentList);
                }

                entity.UpdateTime = DateTime.Now;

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
        /// 根据id删除车辆资料
        /// </summary>
        /// <param name="filePath">文件名</param>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<bool> DeleteFileAsync(string filePath, string id)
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
