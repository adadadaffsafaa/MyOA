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
using JC.Core.Models.BasicData;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 客户分类
    /// </summary>
    public class CostomerTypeService : ICostomerTypeService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public CostomerTypeService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CostomerTypeAddDto dto)
        {
            var entity = _mapper.Map<CostomerTypeAddDto, CostomerTypeEntity>(dto);
            entity.Init();
            var dbSet = _context.CostomerType;
            dbSet.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新菜单
        /// </summary>
        /// <param name="dto">菜单模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CostomerTypeUpdateDto dto)
        {
            var dbSet = _context.CostomerType;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.CostomerType = dto.CostomerType;
            entity.ServiceStandard = dto.ServiceStandard;
            entity.XJDay = dto.XJDay;
            entity.MaintainDay = dto.MaintainDay;
            entity.Remarks = dto.Remarks;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CostomerTypeDto> FindAsync(string id)
        {
            var dbSet = _context.CostomerType;
            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == id);
            var dto = _mapper.Map<CostomerTypeEntity, CostomerTypeDto>(entity);

            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.CostomerType;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var CostomerTypeEntity in entities)
            {
                var qure_XJUser = await _context.XJUser.Where(item =>item.CostomerName== CostomerTypeEntity.CostomerType).ToListAsync();
                if (qure_XJUser.Count == 0)
                {
                    //CostomerTypeEntity.IsDeleted = true;
                    dbSet.Remove(CostomerTypeEntity);
                }
                else
                {
                    continue;
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<string> DeleteplAsync(string ids)
        {
            var dbSet = _context.CostomerType;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            var tishi = "";
            foreach (var CostomerTypeEntity in entities)
            {
                var qure_XJUser = await _context.XJUser.Where(item => item.CostomerTypeName == CostomerTypeEntity.CostomerType).ToListAsync();
                if (qure_XJUser.Count == 0)
                {
             //       CostomerTypeEntity.IsDeleted = true;
                    dbSet.Remove(CostomerTypeEntity);
                    tishi = "删除成功";
                }
                else
                {
                    tishi = "还有用户在使用该客户级别";
                }
            }
            if (tishi != "还有用户在使用该客户级别" && tishi.Length!=0)
            {
                await _context.SaveChangesAsync();
                tishi = "删除成功";
            }
            return tishi;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CostomerTypeDto>> SearchAsync(CostomerTypeFilters filters)
        {
            if (filters == null)
                return new PagedResult<CostomerTypeDto>();

            var dbSet = _context.CostomerType;
            var query = dbSet.Where(item => !item.IsDeleted);
            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.CostomerType.Contains(filters.keywords));

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new CostomerTypeDto
                {
                    Id = item.Id,
                    CostomerType = item.CostomerType,
                    ServiceStandard = item.ServiceStandard,
                    XJDay=item.XJDay,
                    MaintainDay=item.MaintainDay,
                    Remarks = item.Remarks
                }).PagingAsync(filters.page, filters.rows);
        }
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TypeDto>> RegionSearchAsync(CostomerTypeFilters filters)
        {
            if (filters == null)
                return new PagedResult<TypeDto>();
            var typegroup = await _context.TypeGroup.FirstOrDefaultAsync(x => !x.IsDeleted && x.TypeGroupName == "巡检区域");
            var dbSet = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            if (filters.keywords.IsNotBlank())
                query = query.Where(item => item.TypeName.Contains(filters.keywords));

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new TypeDto
                {
                    Id = item.Id,
                    TypeCode = item.TypeCode,
                    TypeGroupId = item.TypeGroupId,
                    TypeGroupName = item.TypeGroupId,
                    TypeName = item.TypeName,
                }).PagingAsync(filters.page, filters.rows);
        }
    }
}
