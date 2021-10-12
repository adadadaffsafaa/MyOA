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
    public class OperateLogService : IOperateLogService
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
        public OperateLogService(MySQLContext context, 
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
        public async Task<OperateLogDto> FindAsync(string id)
        {
            var entity = await _context.OperateLog.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<OperateLogEntity, OperateLogDto>(entity);
            return dto;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OperateLogDto>> SearchAsync(OperateLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<OperateLogDto>(1, 0);

            var query = _context.OperateLog.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.FunctionName.Contains(filters.keywords));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new OperateLogDto
                {
                    Id = x.Id,
                    FunctionName = x.FunctionName,
                    CreateDateTime = x.CreateDateTime,
                    CreateDateTimeString = x.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    OperatorName = x.OperatorName
                }).PagingAsync(filters.page, filters.rows);
        }

        
    }
}
