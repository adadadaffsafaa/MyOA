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
using JC.Core.Data.Entity.XJData;
using JC.Core.Data.Entity.Sys;
using JC.Core.Models.XJData;
using JC.Core.Models.Filters.XJData;
using JC.Core.Interfaces.Sys;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using JC.Core.Models.logging;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public class OperateDataLogService : IOperateDataLogService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ISysService _sysService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public OperateDataLogService(MySQLContext context,
            IMapper mapper, ISysService sysService)
        {
            _mapper = mapper;
            _context = context;
            _sysService = sysService;
        }


        /// <summary>
        /// 操作记录
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<OperateDataLogDto>> SearchAsync_OperateDataLog(string id, DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<OperateDataLogDto>();
            var entity = await _context.DataLog.FirstOrDefaultAsync(u => u.EntityKey == id);
            List<OperateDataLogDto> list = new List<OperateDataLogDto>();
            var query = _context.DataLog.Where(item => !item.IsDeleted && item.EntityKey == id).OrderByDescending(x => x.CreateDateTime);
            foreach (var dataentity in query)
            {
                var entity1 = await _context.OperateLog.FirstOrDefaultAsync(u => u.Id == dataentity.OperateId);
                OperateDataLogDto d = new OperateDataLogDto();
                d.Id = dataentity.Id;
                d.FunctionName = entity1.FunctionName;
                d.OperatorName = entity1.OperatorName;
                d.OperateType = (OperatingType)dataentity.OperateType;//操作类型（枚举的使用）
                d.CreateDateTimeString = Convert.ToDateTime(dataentity.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss");//操作时间
               
                list.Add(d);
            }

            PagedResult<OperateDataLogDto> pList = new PagedResult<OperateDataLogDto>();
            pList.rows = list.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = list.Count;
            return pList;
        }




        ///// <summary>
        ///// 操作记录
        ///// </summary>
        ///// <param name="filters">查询过滤参数</param>
        ///// <returns></returns>
        //public async Task<PagedResult<OperateLogDto>> SearchAsync_Operatelog(string id, DataLogFilters filters)
        //{
        //    if (filters == null)
        //        return new PagedResult<OperateLogDto>();

        //    var dbSet = _context.OperateLog;
        //    var query = dbSet.Where(item => !item.IsDeleted && item.DataId == id);

        //    return await query.OrderByDescending(item => item.CreateDateTime)
        //        .Select(item => new OperateLogDto
        //        {
        //            Id = item.Id,
        //            FunctionName = item.FunctionName,
        //            OperatorName = item.OperatorName,
        //            CreateDateTime = item.CreateDateTime,
        //            CreateDateTimeString = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss")

        //        }).PagingAsync(filters.page, filters.rows);
        //}

        ///// <summary>
        ///// 操作记录类型
        ///// </summary>
        ///// <param name="filters">查询过滤参数</param>
        ///// <returns></returns>
        //public async Task<PagedResult<DataLogDto>> SearchAsync_DataLog(string id, DataLogFilters filters)
        //{
        //    if (filters == null)
        //        return new PagedResult<DataLogDto>();

        //    var dbSet = _context.DataLog;
        //    var query = dbSet.Where(item => !item.IsDeleted && item.OperateId == id);

        //    return await query.OrderByDescending(item => item.CreateDateTime)
        //        .Select(item => new DataLogDto
        //        {
        //            Id = item.Id,
        //            EntityName = item.EntityName,
        //            Name = item.Name,
        //            EntityKey = item.EntityKey,
        //            OperateType = (OperatingType)item.OperateType,
        //            CreateDateTime = item.CreateDateTime,
        //            CreateDateTimeString = Convert.ToDateTime(item.CreateDateTime).ToString("yyyy-MM-dd HH:mm:ss")
        //        }).PagingAsync(filters.page, filters.rows);
        //}

        ///// <summary>
        ///// 操作记录详情
        ///// </summary>
        ///// <param name="filters">查询过滤参数</param>
        ///// <returns></returns>
        //public async Task<PagedResult<DataLogItemDto>> SearchAsync_DataLogItem(string id, DataLogFilters filters)
        //{
        //    if (filters == null)
        //        return new PagedResult<DataLogItemDto>();

        //    var dbSet = _context.DataLogItem;
        //    var query = dbSet.Where(item => !item.IsDeleted && item.DataLogId == id);

        //    return await query.OrderByDescending(item => item.CreateDateTime)
        //        .Select(item => new DataLogItemDto
        //        {
        //            Id = item.Id,
        //            Field = item.Field,
        //            FieldName = item.FieldName,
        //            OriginalValue = item.OriginalValue,
        //            NewValue = item.NewValue,
        //            DataType = item.DataType,
        //        }).PagingAsync(filters.page, filters.rows);
        //}


        /// <summary>
        /// 操作记录详情
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogItemDto>> SearchAsync_DataLogItem(string id, DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<DataLogItemDto>();
            List<DataLogItemDto> list = new List<DataLogItemDto>();
            var dbSet = _context.DataLogItem;
            var query = dbSet.Where(item => !item.IsDeleted && item.DataLogId == id);

            foreach (var dataentity in query)
            {

                DataLogItemDto d = new DataLogItemDto();
                if (dataentity.NewValue!= dataentity.OriginalValue && dataentity.NewValue!= "null")
                {
                    d.Id = dataentity.Id;

                    d.Field = dataentity.Field;
                    d.FieldName = dataentity.FieldName;
                    d.OriginalValue = dataentity.OriginalValue;
                    d.NewValue = dataentity.NewValue;
                    d.DataType = dataentity.DataType;

                    list.Add(d);
                }
              
            }

            PagedResult<DataLogItemDto> pList = new PagedResult<DataLogItemDto>();
            pList.rows = list.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = list.Count;
            return pList;
        }

    }
}
