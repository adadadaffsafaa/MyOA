using AutoMapper;
using JC.Core.Data.Entity;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class CommissionModelService : ICommissionModelService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CommissionModelService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="CommissionModel"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(CommissionModelAddDto commissionmodel)
        {
            _context.CommissionModel.Add(new CommissionModelEntity
            {
                Id = commissionmodel.Id,
                Model = commissionmodel.Model,
                CreateDateTime = commissionmodel.CreateDateTime,
                Creator = commissionmodel.Creator,
                Updater = commissionmodel.Updater,
                UpdateTime = commissionmodel.UpdateTime,
                IsDeleted = commissionmodel.IsDeleted
            });

            return await _context.SaveChangesAsync() > 0 ? commissionmodel.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CommissionModelUpdateDto dto)
        {
            var entity = _context.CommissionModel.FirstOrDefault(u => u.Id == dto.Id);
            entity.Model = dto.Model;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<CommissionModelDto> FindAsync(string id)
        {
            var entity = await _context.CommissionModel.FirstOrDefaultAsync(u => u.Id == id);
            CommissionModelDto dto = new CommissionModelDto
            {
                Id = entity.Id,
                Model = entity.Model,
                CreateDateTime = entity.CreateDateTime,
                Creator = entity.Creator,
                Updater = entity.Updater,
                UpdateTime = entity.UpdateTime,
                IsDeleted = entity.IsDeleted
            };
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.CommissionModel.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<CommissionModelDto>> SearchAsync(CommissionModelFilters filters)
        {
            if (filters == null)
                return new PagedResult<CommissionModelDto>(1, 0);

            var query = _context.CommissionModel.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new CommissionModelDto
                {
                    Model = x.Model,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new CommissionModelDto
                    {
                        Model = x.Model,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new CommissionModelDto
                    {
                        Model = x.Model,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
    }
}
