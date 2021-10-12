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
    public class DataLogService : IDataLogService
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
        public DataLogService(MySQLContext context, 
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
        public async Task<DataLogDto> FindAsync(string id)
        {
            var entity = await _context.DataLog.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<DataLogEntity, DataLogDto>(entity);
            return dto;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogDto>> SearchAsync(DataLogFilters filters)
        {
            if (filters == null)
                return new PagedResult<DataLogDto>(1, 0);

            var query = _context.DataLog.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.EntityName.Contains(filters.keywords));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new DataLogDto
                {
                    Id = x.Id,
                    EntityName = x.EntityName,
                    Name = x.Name,
                    EntityKey = x.EntityKey,
                    //OperateType = x.OperateType,
                    OperateType = (OperatingType)x.OperateType,
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据主键查外键关系表信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogDto>> FindAsyncKey(string id, OperateLogFilters filters)
        {
            //OperatingType enumList = new OperatingType();

            var query = _context.DataLog.Where(item => !item.IsDeleted && item.OperateId == id);
            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new DataLogDto
                {
                    Id = x.Id,
                    Name = x.Name,//实体名称
                    EntityName = x.EntityName,//类型名称
                    OperateType = (OperatingType)x.OperateType,//操作类型（枚举的使用）
                    CreateDateTime = x.CreateDateTime,//操作时间

                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据主键操作记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PagedResult<DataLogDto>> FindAsyncRecord(string id, OperateLogFilters filters)
        {
            //反查询查出操作用户
            var entity = await _context.DataLog.FirstOrDefaultAsync(u => u.EntityKey == id);
            //if (entity.EntityName == "Jcts.Core.Data.Entity.WaybillhistoryEntity")
            //{
            //    var waybillhistory = await _context.Waybillhistory.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            //    if (waybillhistory != null)
            //    {
            //        var waybill = await _context.Waybill.FirstOrDefaultAsync(x => !x.IsDeleted && x.Waybillnum == waybillhistory.Waybillnum);
            //        if (waybill != null)
            //        {
            //            entity = await _context.DataLog.FirstOrDefaultAsync(u => u.EntityKey == waybill.Id);
            //        }
            //    }
            //}
            //var username = entity1.OperatorName;

            List<DataLogDto> list = new List<DataLogDto>();

            //运单表与datalog详细表的关联
            //关联：waybill.id = DataLog.EntityKey
            var query = _context.DataLog.Where(item => !item.IsDeleted && item.EntityKey == id).OrderByDescending(x => x.CreateDateTime);
            foreach (var dataentity in query)
            {
                var entity1 = await _context.OperateLog.FirstOrDefaultAsync(u => u.Id == dataentity.OperateId);
                DataLogDto d = new DataLogDto();
                d.Id = dataentity.Id;
                d.OperatorName = entity1.OperatorName;
                d.OperateType = (OperatingType)dataentity.OperateType;//操作类型（枚举的使用）
                d.CreateDateTime = dataentity.CreateDateTime;//操作时间
                list.Add(d);
            }
            //list = list.OrderByDescending(x => x.CreateDateTime);
            //组装数据
            PagedResult<DataLogDto> pList = new PagedResult<DataLogDto>();
            pList.rows = list.Skip((filters.page - 1) * filters.rows).Take(filters.rows).ToList();
            pList.pagesize = filters.rows;
            pList.page = filters.page;
            pList.records = list.Count;
            return pList;
        }


    }
}
