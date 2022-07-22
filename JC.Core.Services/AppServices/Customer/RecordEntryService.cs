using AutoMapper;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Interfaces.Customer;
using JC.Core.Models.Customer;
using System.Linq;
using JC.Core.Models.Filters.Customer;
using System.Threading.Tasks;
using JC.Core.Infrastructure.Extentions;
using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using JC.Core.Data.Entity;

namespace JC.Core.Services.AppServices.Customer
{
    public class RecordEntryService : IRecordEntryService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>   
        public RecordEntryService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 按客户分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryDto>> CustomerSearchAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryDto>(1, 0);

            IQueryable<ServiceFeeRecordsEntity> query_ServiceFeeRecords = QueryServiceFeeRecords(filters);
            IQueryable<BasicInformationEntity> query_BasicInformation = QueryBasicInformation(filters);

            //查询需要统计的字段
            var query_Total = from s in query_ServiceFeeRecords
                              where (!s.IsDeleted)
                              group s by new { s.CostomerUnit } into grp
                              select new
                              {
                                  CarSum = grp.Count().ToString(),
                                  CostomerUnit = grp.Key.CostomerUnit,
                                  EntryAmounts = grp.Sum(o => o.EntryAmount),
                                  EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                              };

            var result = await (from s in query_ServiceFeeRecords
                                join b in query_BasicInformation on s.BasicInformationId equals b.Id
                                where (!s.IsDeleted && !b.IsDeleted)
                                select new
                                {
                                    s.CostomerUnit,
                                    s.Id,
                                    s.CostType,
                                    b.CostomerType,
                                    s.EntryBusiness,
                                }).ToListAsync();

            //先按创建时间降序排序，然后根据客户分组，相同的组，只取第一条数据，这样就起到了按客户去重的效果
            var resultList = result.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(g => g.First());

            var query = (from r in resultList
                         join t in query_Total on r.CostomerUnit equals t.CostomerUnit
                         select new
                         {
                             r.CostomerUnit,
                             r.Id,
                             r.CostType,
                             r.CostomerType,
                             r.EntryBusiness,
                             t.CarSum,
                             t.EntryAmounts,
                             t.EntryCarNum,
                         }).ToList();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryDto> queryList = null;

            queryList = query.Select(x => new RecordEntryDto
            {
                Id = x.Id,
                CarSum = x.CarSum,
                EntryAmounts = x.EntryAmounts,
                CostomerUnit = x.CostomerUnit,
                EntryCarNum = x.EntryCarNum,
                CustomerType = x.CostomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<RecordEntryDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryPselectDto>> VehicleSearchAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryPselectDto>(1, 0);

            IQueryable<ServiceFeeRecordsEntity> query_ServiceFeeRecords = QueryServiceFeeRecords(filters);
            IQueryable<BasicInformationEntity> query_BasicInformation = QueryBasicInformation(filters);

            var data = await query_ServiceFeeRecords.OrderByDescending(s => s.CreateDateTime)
                    .Select(s => new RecordEntryPselectDto
                    {
                        Id = s.Id,
                        CostomerUnit = s.CostomerUnit,
                        CarNum = s.CarNum,
                        TerminalID = s.TerminalID,
                        EntryType = s.EntryType,
                        EntryAmount = s.EntryAmount,
                        EntryDate = s.EntryDate,
                        EntryBusiness = s.EntryBusiness,
                        BasicInformationId = s.BasicInformationId,
                        CostType = s.CostType
                    }).PagingAsync(filters.page, filters.rows);

            foreach (var serviceFeeRecords in data.rows)
            {
                serviceFeeRecords.CustomerType = query_BasicInformation.Where(b => b.Id == serviceFeeRecords.BasicInformationId).Select(x => x.CarType).Join("") ?? "";
            }

            return new PagedResult<RecordEntryPselectDto>
            {
                rows = data.rows,
                records = query_ServiceFeeRecords.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 车辆明细分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryDetailedDto>> FindAsync(VehicleDetailedFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryDetailedDto>(1, 0);

            var query_cu = (from s in _context.ServiceFeeRecords
                            where s.Id == filters.Id
                            select new { s.CostomerUnit }).ToList();
            //将查询出来的CostomerUnit字符串去除前缀{ CostomerUnit = 跟后缀 }
            var costomerUnit = query_cu[0].ToString().Remove(0, 17).Replace(" }", "");

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var query_ServiceFeeRecords = (from s in _context.ServiceFeeRecords
                                           join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                           where !s.IsDeleted && !b.IsDeleted && s.CostomerUnit == costomerUnit
                                           select new
                                           {
                                               s.CostomerUnit,
                                               s.CarNum,
                                               b.SelfMadeNumber,
                                               s.TerminalID,
                                               s.EntryType,
                                               s.NextTimePayDate,
                                               s.EntryBusiness,
                                               s.EntryDate,
                                               s.EntryAmount,
                                               s.Id,
                                               s.Updater,
                                               s.UpdateTime,
                                               b.CostomerType
                                           });

            if (filters.CostomerUnit.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();

            var commissionList = await _context.Commission.Where(x => !x.IsDeleted).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

            var query = (from s in query_ServiceFeeRecordsList
                         join c in commission on s.Id equals c.ForeignKeysId into gj
                         from x in gj.DefaultIfEmpty()
                         select new
                         {
                             CostomerUnit = s.CostomerUnit,
                             CarNum = s.CarNum,
                             SelfMadeNumber = s.SelfMadeNumber,
                             TerminalID = s.TerminalID,
                             ReceivablesTime = x?.ReceivablesTime,
                             EntryType = s.EntryType,
                             NextTimePayDate = s.NextTimePayDate,
                             EntryBusiness = s.EntryBusiness,
                             EntryDate = s.EntryDate,
                             EntryAmount = s.EntryAmount,
                             Id = s.Id,
                             Updater = s.Updater,
                             UpdateTime = s.UpdateTime
                         }).ToList();
            IEnumerable<RecordEntryDetailedDto> queryList = null;

            queryList = query.Select(x => new RecordEntryDetailedDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                ReceivablesTime = x.ReceivablesTime,
                TerminalID = x.TerminalID,
                EntryType = x.EntryType,
                NextTimePayDate = x.NextTimePayDate,
                EntryBusiness = x.EntryBusiness,
                EntryDate = x.EntryDate,
                EntryAmount = x.EntryAmount,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<RecordEntryDetailedDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 服务费收款记录表查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<ServiceFeeRecordsEntity> QueryServiceFeeRecords(RecordEntryFilters filters)
        {
            var query_ServiceFeeRecords = _context.ServiceFeeRecords.Where(item => !item.IsDeleted);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.StartEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            return query_ServiceFeeRecords;
        }
        /// <summary>
        /// 基础资料表查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryBasicInformation(RecordEntryFilters filters)
        {
            var query_BasicInformation = _context.BasicInformation.Where(item => !item.IsDeleted);

            if (filters.CustomerType.IsNotBlank())
            {
                query_BasicInformation = query_BasicInformation.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            return query_BasicInformation;

        }
    }
}
