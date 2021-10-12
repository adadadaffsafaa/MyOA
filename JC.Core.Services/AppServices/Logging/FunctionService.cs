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
using JC.Core.Models.logging;
using JC.Core.Data.Entity.logging;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 客户契约服务
    /// </summary>
    public class FunctionService : IFunctionService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        //private readonly IPathCodeService _pathCodeService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public FunctionService(MySQLContext context, 
            IMapper mapper,
            IPathCodeService pathCodeService)
        {
            _mapper = mapper;
            //_pathCodeService = pathCodeService;
            _context = context;
        }

        
        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<FunctionDto> FindAsync(string id)
        {
            var entity = await _context.Function.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<FunctionEntity, FunctionDto>(entity);
            return dto;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="dto">功能日志</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(FunctionDto dto)
        {
            var entity = _context.Function.FirstOrDefault(u => u.Id == dto.Id);
            entity.DataLogEnabled = (dto.DataLogEnabled == "是") ? true : false;
            entity.OperateLogEnabled = (dto.OperateLogEnabled == "是") ? true : false;
            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<FunctionDto>> SearchAsync(FunctionFilters filters)
        {
            if (filters == null)
                return new PagedResult<FunctionDto>(1, 0);

            var query = _context.Function.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Name.Contains(filters.keywords) || x.Area.Contains(filters.keywords));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new FunctionDto
                {
                    Id = x.Id,
                    Area = x.Area,
                    Name = x.Name,
                    DataLogEnabled = (x.DataLogEnabled == true) ? "是" : "否",
                    Controller = x.Controller,
                    Action = x.Action,
                    //FunctionType = x.FunctionType,
                    IsTypeChanged = (x.IsTypeChanged == true)? "是": "否",
                    OperateLogEnabled = (x.OperateLogEnabled == true) ? "是" : "否",
                    CacheExpirationSeconds = x.CacheExpirationSeconds,
                    Url = x.Url,
                    IsDeleted = x.IsDeleted
                            //CreateDateTime = x.CreateDateTime
                }).PagingAsync(filters.page, filters.rows);
        }

        
    }
}
