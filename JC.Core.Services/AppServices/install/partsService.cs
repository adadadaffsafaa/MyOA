using AutoMapper;
using JC.Core.Models.parts;
using JC.Core.Models.Filters.parts;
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
using JC.Core.Interfaces.Install;
using JC.Core.Data.Entity.Install;
using JC.Core.Infrastructure.Enums;

namespace JC.Core.Services.AppServices.Install
{
    public class partsService:IpartsService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 常规配件-接口实现
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public partsService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="parts"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(partsAddDto parts)
        {
            var entity = _mapper.Map<partsAddDto, partsEntity>(parts);
            entity.Init();
            //数据来源：客户管理系统
            entity.DataSource = DataSourceType.CustomerManage;
            _context.parts.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(partsUpdateDto dto)
        {
            var entity = _context.parts.FirstOrDefault(u => u.Id == dto.Id);
            			entity.PartsName=dto.PartsName;
			entity.PartsNum=dto.PartsNum;
			entity.PartsType=dto.PartsType;
			entity.InstallID=dto.InstallID;
			entity.CreateDateTime=dto.CreateDateTime;
			entity.Creator=dto.Creator;
			entity.Updater=dto.Updater;
			entity.UpdateTime=dto.UpdateTime;
			entity.IsDeleted=dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<partsDto> FindAsync(string id)
        {
            var entity = await _context.parts.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<partsEntity, partsDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.parts.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<partsDto>> SearchAsync(partsFilters filters)
        {
            if (filters == null)
                return new PagedResult<partsDto>(1, 0);

            var query = _context.parts.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new partsDto
                {
                    					PartsName=x.PartsName,
					PartsNum=x.PartsNum,
					PartsType=x.PartsType,
					InstallID=x.InstallID,
					Id=x.Id,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new partsDto
                    {
                        					PartsName=x.PartsName,
					PartsNum=x.PartsNum,
					PartsType=x.PartsType,
					InstallID=x.InstallID,
					Id=x.Id,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new partsDto
                    {
                        					PartsName=x.PartsName,
					PartsNum=x.PartsNum,
					PartsType=x.PartsType,
					InstallID=x.InstallID,
					Id=x.Id,
					CreateDateTime=x.CreateDateTime,
					Creator=x.Creator,
					Updater=x.Updater,
					UpdateTime=x.UpdateTime,
					IsDeleted=x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
    }
}
