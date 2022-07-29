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
using JC.Core.Data.Entity.Customer;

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
        public async Task<PagedResult<RecordEntryIndustryDto>> CustomerSearchAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryIndustryDto>(1, 0);

            //查询新款回款表用于过滤入账时间
            var query_InstallPayment = from i in _context.InstallPayment
                                       join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                       where !i.IsDeleted && !a.IsDeleted
                                       select new
                                       {
                                           BasicInformationId = i.BasicInformationId,
                                           CostomerUnit = i.CostomerUnit,
                                           EntryDate = i.EntryDate,
                                           EntryAmount = i.EntryAmount,
                                       };

            //查询服务收款表用于过滤入账时间
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          where !s.IsDeleted
                                          select new
                                          {
                                              BasicInformationId = s.BasicInformationId,
                                              CostomerUnit = s.CostomerUnit,
                                              EntryDate = s.EntryDate,
                                              EntryAmount = s.EntryAmount,

                                          };
            if (filters.StartEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();
            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();

            //将服务费表跟新装回款表过滤入账时间后的数据合并在一起
            var query_Merge = query_ServiceFeeRecordsList.Concat(query_InstallPaymentList);
            var queryMergeList = query_Merge.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(x => x.First());

            //查询入账记录查询行业表数据
            var queery_RecordEntryIndustry = _context.RecordEntryIndustry.Where(item => item.Id != null);

            if (filters.CostomerUnit.IsNotBlank())
            {
                queery_RecordEntryIndustry = queery_RecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queery_RecordEntryIndustry = queery_RecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            var queery_RecordList = await queery_RecordEntryIndustry.ToListAsync();

            var query = from r in queery_RecordList
                        join m in queryMergeList on r.CostomerUnit equals m.CostomerUnit
                        select new
                        {
                            r.CostomerUnit,
                            r.Id,
                            r.CostType,
                            r.CustomerType,
                            r.EntryBusiness,
                        };
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryIndustryDto> queryList = null;

            //分页搜索，一次赋值十五条
            queryList = query.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CustomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
            }).Skip(skip).Take(filters.rows).ToList();

            //利用for循环依次给queryList集合十五条数据的统计字段赋值
            foreach (var item in queryList)
            {
                //查询服务费表统计的字段
                var query_Service = (from q in query_ServiceFeeRecords
                                     join b in _context.BasicInformation on q.BasicInformationId equals b.Id
                                     where (q.CostomerUnit == item.CostomerUnit)
                                     group q by new { q.CostomerUnit } into grp
                                     select new
                                     {
                                         CarSum = grp.Count().ToString(),
                                         CostomerUnit = grp.Key.CostomerUnit,
                                         EntryAmounts = grp.Sum(o => o.EntryAmount),
                                         EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                                     });
                //查询新装回款表统计的字段
                var query_Instal = (from q in query_InstallPayment
                                    join b in _context.BasicInformation on q.BasicInformationId equals b.Id
                                    where (q.CostomerUnit == item.CostomerUnit)
                                    group q by new { q.CostomerUnit } into grp
                                    select new
                                    {
                                        CarSum = grp.Count().ToString(),
                                        CostomerUnit = grp.Key.CostomerUnit,
                                        EntryAmounts = grp.Sum(o => o.EntryAmount),
                                        EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                                    });
                //查询两张表相同的字段相加后的数值
                var query_Total = await (from s in query_Service
                                         join i in query_Instal on s.CostomerUnit equals i.CostomerUnit
                                         select new
                                         {
                                             CarSum = (Convert.ToInt32(s.CarSum) + Convert.ToInt32(i.CarSum)).ToString(),
                                             CostomerUnit = s.CostomerUnit,
                                             EntryAmounts = s.EntryAmounts + i.EntryAmounts,
                                             EntryCarNum = (Convert.ToInt32(s.EntryCarNum) + Convert.ToInt32(i.EntryCarNum)).ToString(),
                                         }).ToListAsync();
                var query_ServiceList = await query_Service.ToListAsync();
                var query_InstalList = await query_Instal.ToListAsync();

                //将服务费表统计表集合跟两表相同字段相加后的数值表集合相加在一起，
                var query_TotalList = query_Total.Concat(query_ServiceList);
                //在跟新装回款统计表集合数据相加在一起
                query_TotalList = query_TotalList.Concat(query_InstalList);
                //将相加后的数据根据客户名称排序，然后根据客户名称分组，最后只取第一条数据，达到去重的效果
                query_TotalList = query_TotalList.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                //给queryList集合的统计字段赋值
                item.CarSum = query_TotalList.Where(x => x.CostomerUnit == item.CostomerUnit).Select(x => x.CarSum).Join("") ?? "";
                item.EntryAmounts = Convert.ToDecimal(query_TotalList.Where(x => x.CostomerUnit == item.CostomerUnit).Select(x => x.EntryAmounts).Join("") ?? "");
                item.EntryCarNum = query_TotalList.Where(x => x.CostomerUnit == item.CostomerUnit).Select(x => x.EntryCarNum).Join("") ?? "";
            }

            return new PagedResult<RecordEntryIndustryDto>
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

            var query_InstallPayment = from i in _context.InstallPayment
                                       join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                       join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                       where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted
                                       select new RecordEntryPselectDto()
                                       {
                                           Id = i.Id,
                                           CostomerUnit = i.CostomerUnit,
                                           CarNum = i.CarNum,
                                           TerminalID = i.TerminalID,
                                           EntryType = i.EntryType,
                                           EntryAmount = i.EntryAmount,
                                           EntryDate = i.EntryDate,
                                           EntryBusiness = i.EntryBusiness,
                                           BasicInformationId = i.BasicInformationId,
                                           CostType = i.CostType,
                                           CustomerType = b.CostomerType,
                                       };
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select new RecordEntryPselectDto()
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
                                              CostType = s.CostType,
                                              CustomerType = b.CostomerType,
                                          };

            if (filters.CostomerUnit.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                query_InstallPayment = query_InstallPayment.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.StartEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CustomerType.Contains(filters.CustomerType));
                query_InstallPayment = query_InstallPayment.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();
            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
            var query = query_ServiceFeeRecordsList.Concat(query_InstallPaymentList);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryPselectDto> queryList = null;
            queryList = query.Select(s => new RecordEntryPselectDto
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
                CostType = s.CostType,
                CustomerType = s.CustomerType,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<RecordEntryPselectDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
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

            //查询入账查询记录表里面对应母表传过来的Id的客户名称
            var query_CostomerUnit = (from s in _context.RecordEntryIndustry
                                      where s.Id == filters.Id
                                      select new { s.CostomerUnit }).ToList();

            //将查询出来的客户名称去除前缀“{ CostomerUnit =” 跟后缀“ }”
            var costomerUnit = query_CostomerUnit[0].ToString().Remove(0, 17).Replace(" }", "");

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var query_InstallPayment = (from i in _context.InstallPayment
                                        join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                        join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                        where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted && i.CostomerUnit == costomerUnit
                                        select new
                                        {
                                            i.CostomerUnit,
                                            i.CarNum,
                                            i.SelfMadeNumber,
                                            i.TerminalID,
                                            i.EntryType,
                                            i.NextTimePayDate,
                                            i.EntryBusiness,
                                            i.EntryDate,
                                            i.EntryAmount,
                                            i.Id,
                                            i.Updater,
                                            i.UpdateTime,
                                            b.CostomerType,
                                        });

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
                query_InstallPayment = query_InstallPayment.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.CostomerType.Contains(filters.CustomerType));
                query_InstallPayment = query_InstallPayment.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_ServiceFeeRecords = query_ServiceFeeRecords.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
                query_InstallPayment = query_InstallPayment.Where(x => x.EntryDate.Value <= filters.EndEntryDate);
            }
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();
            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();

            var commissionList = await _context.Commission.Where(x => !x.IsDeleted).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

            var query_S = (from s in query_ServiceFeeRecordsList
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
            var query_I = (from i in query_InstallPaymentList
                           join c in commission on i.Id equals c.ForeignKeysId into gj
                           from x in gj.DefaultIfEmpty()
                           select new
                           {
                               CostomerUnit = i.CostomerUnit,
                               CarNum = i.CarNum,
                               SelfMadeNumber = i.SelfMadeNumber,
                               TerminalID = i.TerminalID,
                               ReceivablesTime = x?.ReceivablesTime,
                               EntryType = i.EntryType,
                               NextTimePayDate = i.NextTimePayDate,
                               EntryBusiness = i.EntryBusiness,
                               EntryDate = i.EntryDate,
                               EntryAmount = i.EntryAmount,
                               Id = i.Id,
                               Updater = i.Updater,
                               UpdateTime = i.UpdateTime
                           }).ToList();
            var query = query_S.Concat(query_I);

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
        /// 各类模块状态数量
        /// </summary>
        /// <returns></returns>
        public async Task<string> TruckCategoryCount()
        {
            var query_InstallPayment = from i in _context.InstallPayment
                                       join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                       join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                       where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted
                                       select new { i.Id,i.CostomerUnit };
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select new {s.Id ,s.CostomerUnit};

            //将服务收款表跟新款回款表结合
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();
            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
            var query = query_ServiceFeeRecordsList.Concat(query_InstallPaymentList);


            //查询服务费表统计的字段
            var query_Service = (from q in query_ServiceFeeRecords
                                 group q by new { q.CostomerUnit } into grp
                                 select new
                                 {
                                     CostomerUnit = grp.Key.CostomerUnit,
                                 });
            //查询新装回款表统计的字段
            var query_Instal = (from q in query_InstallPayment
                                group q by new { q.CostomerUnit } into grp
                                select new
                                {
                                    CostomerUnit = grp.Key.CostomerUnit,
                                });
            var query_ServiceList = await query_Service.ToListAsync();
            var query_InstalList = await query_Instal.ToListAsync();

            //将两张统计的表结合在一起，然后根据客户全称排序分组，只取每组第一条数据，达到去重的效果
            var query_TotalList = query_InstalList.Concat(query_ServiceList);
            query_TotalList = query_TotalList.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var IselectCount = query_TotalList.Count();
            var PselectCount = query.Count();

            return IselectCount.ToString() + ";" + PselectCount.ToString() ;
        }

        /// <summary>
        /// 定时存储行业客户统计数据
        /// </summary>  
        /// <returns></returns>
        public async Task<bool> CustomerStat_XJData()
        {
            //查询新款回款表的基础字段
            var query_InstallPayment = from i in _context.InstallPayment
                                       join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                       join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                       where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted
                                       select new
                                       {
                                           CostomerUnit = i.CostomerUnit,
                                           Id = i.Id,
                                           CostType = i.CostType,
                                           EntryBusiness = i.EntryBusiness,
                                           EntryAmount = i.EntryAmount,
                                           CustomerType = b.CostomerType,
                                           EntryDate = i.EntryDate,
                                           IsDeleted = i.IsDeleted,
                                       };

            //查询服务收款表的基础字段
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select new
                                          {
                                              CostomerUnit = s.CostomerUnit,
                                              Id = s.Id,
                                              CostType = s.CostType,
                                              EntryBusiness = s.EntryBusiness,
                                              EntryAmount = s.EntryAmount,
                                              CustomerType = b.CostomerType,
                                              EntryDate = s.EntryDate,
                                              IsDeleted = s.IsDeleted,
                                          };

            //查询服务费表统计的字段
            var query_Service = (from q in query_ServiceFeeRecords
                                 where (!q.IsDeleted)
                                 group q by new { q.CostomerUnit } into grp
                                 select new
                                 {
                                     grp.Key.CostomerUnit,
                                 });
            //查询新装回款表统计的字段
            var query_Instal = (from q in query_InstallPayment
                                where (!q.IsDeleted)
                                group q by new { q.CostomerUnit } into grp
                                select new
                                {
                                     grp.Key.CostomerUnit,

                                });
            var query_ServiceList = await query_Service.ToListAsync();
            var query_InstalList = await query_Instal.ToListAsync();

            //将服务费表统计表集合跟新装回款统计表集合以及两表相同字段相加后的数值表集合数据整合在一起，
            var query_TotalList = query_InstalList.Concat(query_ServiceList);
            //然后根据客户全称排序分组，只取每组第一条数据，达到去重的效果
            query_TotalList = query_TotalList.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(x => x.First());

            //将服务费表跟新装回款表的基础字段数据合并在一起
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();
            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
            var query = query_ServiceFeeRecordsList.Concat(query_InstallPaymentList);

            //先按创建时间降序排序，然后根据客户分组，相同的组，只取第一条数据，这样就起到了按客户去重的效果
            var resultList = query.OrderByDescending(x => x.CostomerUnit).GroupBy(x => x.CostomerUnit).Select(g => g.First());

            var queryOverall = (from r in resultList
                                join t in query_TotalList on r.CostomerUnit equals t.CostomerUnit
                                select new
                                {
                                    r.CostomerUnit,
                                    r.Id,
                                    r.CostType,
                                    r.CustomerType,
                                    r.EntryBusiness,
                                }).ToList();

            //将RecordEntryIndustry表里的数据清空
            var query1 = _context.RecordEntryIndustry.Where(item => item.Id != null).ToList();

            foreach (var ite in query1)
            {
                _context.RecordEntryIndustry.Remove(ite);
            }
            await _context.SaveChangesAsync();

            //将查询出来的总数据赋值给RecordEntryIndustry表
            var addList = (queryOverall.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CustomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
                CreateDateTime = DateTime.Now,
            })).ToList();
            foreach (var item in addList)
            {
                var entity = _mapper.Map<RecordEntryIndustryDto, RecordEntryIndustryEntity>(item);
                _context.RecordEntryIndustry.Add(entity);
            }
            await _context.SaveChangesAsync();

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
