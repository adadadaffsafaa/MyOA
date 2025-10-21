using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.CarDataLibrary;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.CarDataLibrary;
using JC.Core.Models;
using JC.Core.Models.CarDataLibrary;
using JC.Core.Models.Filters.CarDataLibrary;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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
