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
    public class DataLogItemService : IDataLogItemService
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
        public DataLogItemService(MySQLContext context, 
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
        public async Task<DataLogItemDto> FindAsync(string id)
        {
            var entity = await _context.DataLogItem.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<DataLogItemEntity, DataLogItemDto>(entity);
            return dto;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogItemDto>> SearchAsync(DataLogItemFilters filters)
        {
            if (filters == null)
                return new PagedResult<DataLogItemDto>(1, 0);

            var query = _context.DataLogItem.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.FieldName.Contains(filters.keywords));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new DataLogItemDto
                {
                    Id = x.Id,
                    Field = x.Field,
                    FieldName = x.FieldName,
                    OriginalValue = x.OriginalValue,
                    NewValue = x.NewValue,
                    DataType = x.DataType,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据主键查外键关系表信息(查询操作详情明细)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogItemDto>> FindAsyncKey(string id, OperateLogFilters filters)
        {
            //查询语句条件
            var query = _context.DataLogItem.Where(item => !item.IsDeleted && item.DataLogId == id && item.NewValue != item.OriginalValue && item.NewValue != null);

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new DataLogItemDto
                {
                    Id = x.Id,
                    DataType = x.DataType,//数据类型
                    Field = x.Field,//字段
                    FieldName = x.FieldName,//字段名
                    NewValue = x.NewValue,//新值
                    OriginalValue = x.OriginalValue//旧值

                }).PagingAsync(filters.page, filters.rows);


        }


    }
}
