using AutoMapper;
using JC.Core.Data.Entity.XJData;
using JC.Core.Interfaces.XJData;
using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.XJData
{
    public class FaultDescriptionService : IFaultDescriptionService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public FaultDescriptionService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="FaultDescription"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(FaultDescriptionAddDto faultdescription)
        {
            var entity = _mapper.Map<FaultDescriptionAddDto, FaultDescriptionEntity>(faultdescription);
            entity.Init();
            _context.FaultDescription.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(FaultDescriptionUpdateDto dto)
        {
            var entity = _context.FaultDescription.FirstOrDefault(u => u.Id == dto.Id);
            entity.FaultDescription = dto.FaultDescription;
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
        public async Task<FaultDescriptionDto> FindAsync(string id)
        {
            var entity = await _context.FaultDescription.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<FaultDescriptionEntity, FaultDescriptionDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.FaultDescription.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<FaultDescriptionDto>> SearchAsync(FaultDescriptionFilters filters)
        {
            if (filters == null)
                return new PagedResult<FaultDescriptionDto>(1, 0);

            var query = _context.FaultDescription.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.FaultDescription.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.FaultDescription)
                .Select(x => new FaultDescriptionDto
                {
                    FaultDescription = x.FirstOrDefault().FaultDescription,
                    Id = x.FirstOrDefault().Id,
                    CreateDateTime = x.FirstOrDefault().CreateDateTime,
                    Creator = x.FirstOrDefault().Creator,
                    Updater = x.FirstOrDefault().Updater,
                    UpdateTime = x.FirstOrDefault().UpdateTime,
                    IsDeleted = x.FirstOrDefault().IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).GroupBy(x => x.FaultDescription)
                    .Select(x => new FaultDescriptionDto
                    {
                        FaultDescription = x.FirstOrDefault().FaultDescription,
                        Id = x.FirstOrDefault().Id,
                        CreateDateTime = x.FirstOrDefault().CreateDateTime,
                        Creator = x.FirstOrDefault().Creator,
                        Updater = x.FirstOrDefault().Updater,
                        UpdateTime = x.FirstOrDefault().UpdateTime,
                        IsDeleted = x.FirstOrDefault().IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).GroupBy(x => x.FaultDescription)
                    .Select(x => new FaultDescriptionDto
                    {
                        FaultDescription = x.FirstOrDefault().FaultDescription,
                        Id = x.FirstOrDefault().Id,
                        CreateDateTime = x.FirstOrDefault().CreateDateTime,
                        Creator = x.FirstOrDefault().Creator,
                        Updater = x.FirstOrDefault().Updater,
                        UpdateTime = x.FirstOrDefault().UpdateTime,
                        IsDeleted = x.FirstOrDefault().IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
    }
}
