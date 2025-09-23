using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Customer;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Customer
{
    /// <summary>
    /// 客户合同服务实现
    /// </summary>
    public class CustomerArcovenantService : ICustomerArcovenantService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        public CustomerArcovenantService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 分页查询客户合同
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        public async Task<PagedResult<CustomerArcovenantDto>> SearchAsync(CustomerArcovenantFilters filters)
        {
            var query = _context.CustomerArcovenant.AsQueryable();

            // 应用过滤条件
            if (!string.IsNullOrEmpty(filters.CustomerArchivesId))
            {
                query = query.Where(x => x.CustomerArchivesId == filters.CustomerArchivesId);
            }

            if (!string.IsNullOrEmpty(filters.CustomerUnit))
            {
                query = query.Where(x => x.CustomerUnit.Contains(filters.CustomerUnit));
            }

            if (!string.IsNullOrEmpty(filters.CovenantName))
            {
                query = query.Where(x => x.CovenantName.Contains(filters.CovenantName));
            }

            if (filters.StartCovenantStartDate.HasValue)
            {
                query = query.Where(x => x.CovenantStartDate >= filters.StartCovenantStartDate.Value);
            }

            if (filters.EndCovenantStartDate.HasValue)
            {
                query = query.Where(x => x.CovenantStartDate <= filters.EndCovenantStartDate.Value);
            }

            if (filters.StartCovenantExpireDate.HasValue)
            {
                query = query.Where(x => x.CovenantExpireDate >= filters.StartCovenantExpireDate.Value);
            }

            if (filters.EndCovenantExpireDate.HasValue)
            {
                query = query.Where(x => x.CovenantExpireDate <= filters.EndCovenantExpireDate.Value);
            }

            // 排序
            query = query.Where(x=>!x.IsDeleted).OrderByDescending(x => x.CreateDateTime);

            // 分页
            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((filters.PageIndex - 1) * filters.PageSize)
                .Take(filters.PageSize)
                .ToListAsync();

            var dtos = _mapper.Map<List<CustomerArcovenantDto>>(items);

            return new PagedResult<CustomerArcovenantDto>
            {
                rows = dtos,
                records = totalCount,
                page = filters.PageIndex,
                pagesize = filters.PageSize
            };
        }

        /// <summary>
        /// 根据ID获取合同详情
        /// </summary>
        /// <param name="id">合同ID</param>
        /// <returns></returns>
        public async Task<CustomerArcovenantDto> FindAsync(string id)
        {
            var entity = await _context.CustomerArcovenant.FindAsync(id);
            if (entity == null)
                return null;

            var dto = _mapper.Map<CustomerArcovenantDto>(entity);
            
            // 解析附件信息
            if (!string.IsNullOrEmpty(entity.Enclosure))
            {
                try
                {
                    dto.Attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(entity.Enclosure);
                }
                catch
                {
                    dto.Attachments = new List<AttachmentDto>();
                }
            }

            return dto;
        }

        /// <summary>
        /// 添加合同
        /// </summary>
        /// <param name="dto">合同信息</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CustomerArcovenantAddDto dto)
        {
            var entity = _mapper.Map<CustomerArcovenantAddDto, CustomerArcovenantEntity>(dto);
            entity.Init();

            // 序列化附件信息
            if (dto.Attachments != null && dto.Attachments.Any())
            {
                entity.Enclosure = Newtonsoft.Json.JsonConvert.SerializeObject(dto.Attachments);
            }

            _context.CustomerArcovenant.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        /// <summary>
        /// 删除合同
        /// </summary>
        /// <param name="ids">合同ID列表</param>
        /// <param name="userName">操作用户</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(List<string> ids, string userName)
        {
            var entities = await _context.CustomerArcovenant
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            if (!entities.Any())
                return false;

            foreach(var item in entities)
            {
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
                item.IsDeleted = true;
            }

            _context.CustomerArcovenant.UpdateRange(entities);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// 根据客户档案ID获取合同列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <returns></returns>
        public async Task<List<CustomerArcovenantDto>> GetByCustomerArchivesIdAsync(string customerArchivesId)
        {
            var entities = await _context.CustomerArcovenant
                .Where(x => x.CustomerArchivesId == customerArchivesId)
                .OrderByDescending(x => x.CreateDateTime)
                .ToListAsync();

            var dtos = _mapper.Map<List<CustomerArcovenantDto>>(entities);

            // 解析附件信息
            foreach (var dto in dtos)
            {
                if (!string.IsNullOrEmpty(dto.Enclosure))
                {
                    try
                    {
                        dto.Attachments = Newtonsoft.Json.JsonConvert.DeserializeObject<List<AttachmentDto>>(dto.Enclosure);
                    }
                    catch
                    {
                        dto.Attachments = new List<AttachmentDto>();
                    }
                }
            }

            return dtos;
        }
    }
}
