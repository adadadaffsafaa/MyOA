using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 区域分配
    /// </summary>
    public class DistributionAreaService : IDistributionAreaService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public DistributionAreaService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加区域
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(DistributionAreaAddDto dto)
        {
            var entity = _mapper.Map<DistributionAreaAddDto, DistributionAreaEntity>(dto);
            entity.Init();
            var dbSet = _context.DistributionArea;           
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新菜单
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(DistributionAreaDto dto)
        {
            var dbSet = _context.DistributionArea;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.AreaName = dto.AreaName;
            entity.XJAreaName = dto.XJAreaName;
            entity.JFAreaName = dto.JFAreaName;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<DistributionAreaDto> FindAsync(string id)
        {
            var dbSet = _context.DistributionArea;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == id);
            var dto = _mapper.Map<DistributionAreaEntity, DistributionAreaDto>(entity);
            
            return dto;
        }
        /// <summary>
        /// 根据行政区域查询模型
        /// </summary>
        /// <param name="areaName">行政区域</param>
        /// <returns></returns>
        public async Task<DistributionAreaDto> FindByAreaAsync(string areaName)
        {
            var dbSet = _context.DistributionArea;
            var entity = await dbSet.FirstOrDefaultAsync(m => !m.IsDeleted && m.AreaName == areaName);
            var dto = _mapper.Map<DistributionAreaEntity, DistributionAreaDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.DistributionArea;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var DistributionAreaEntity in entities)
            {
          //      DistributionAreaEntity.IsDeleted = true;
                dbSet.Remove(DistributionAreaEntity);
            }
            
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DistributionAreaDto>> SearchAsync(DistributionAreaFilters filters)
        {
            if (filters == null)
                return new PagedResult<DistributionAreaDto>();

            var dbSet = _context.DistributionArea;
            var query = dbSet.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.AreaName.Contains(filters.keywords)|| item.XJAreaName.Contains(filters.keywords) || item.JFAreaName.Contains(filters.keywords));          

            return await query.OrderByDescending(item => item.AreaName)
                .Select(item => new DistributionAreaDto
                {
                    Id = item.Id,
                    AreaName = item.AreaName,
                    XJAreaName = item.XJAreaName,
                    JFAreaName = item.JFAreaName                    
                }).PagingAsync(filters.page, filters.rows);
        }
        
        /// <summary>
        /// 获取所有区域
        /// </summary>
        /// <returns></returns>
        public async Task<List<DistributionAreaEntity>> GetAllAre()
        {
            var dbSet = _context.DistributionArea;
            List<DistributionAreaEntity> areaDtos = await dbSet.Where(item => item.IsDeleted == false).ToListAsync();
            return areaDtos;
        }

        /// <summary>
        /// 校验行政区域
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> ExistsAreaNameAsync(string areaName)
        {
            var query = _context.DistributionArea.Where(x => !x.IsDeleted && x.AreaName == areaName);
            return await query.AnyAsync();

        }
    }
}
