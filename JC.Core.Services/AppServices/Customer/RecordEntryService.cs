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

            IQueryable<RecordEntryFoundationEntity> query_RecordEntryFoundation ;
            IQueryable<RecordEntryIndustryEntity> query_RecordEntryIndustry ;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询基础数据
                 query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.Id!=null);

                //查询入账记录查询行业表数据
                 query_RecordEntryIndustry = _context.RecordEntryIndustry.Where(item => item.Id != null);
            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询基础数据
                 query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));

                //查询入账记录查询行业表数据
                 query_RecordEntryIndustry = _context.RecordEntryIndustry.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }

            //对基础数据跟行业表数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                query_RecordEntryIndustry = query_RecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_RecordEntryIndustry = query_RecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            //对过滤后的数据进行分组，得到入账车辆数，入账总金额
            var query_Total = from r in query_RecordEntryFoundation
                              group r by new { r.CostomerUnit } into grp
                              select new
                              {
                                  grp.Key.CostomerUnit,
                                  EntryAmounts=grp.Sum(t=>t.EntryAmount),
                                  EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                              };

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryIndustryDto> queryList = null;

            //将过滤后的行业表数据跟分组后的基础数据根据客户名称进行联查
            var query = from r in query_RecordEntryIndustry
                        join t in query_Total on r.CostomerUnit equals t.CostomerUnit
                        select new
                        {
                            r.Id,
                            r.CostomerUnit,
                            r.CustomerType,
                            r.CostType,
                            r.EntryBusiness,
                            r.CarSum,
                            t.EntryCarNum,
                            t.EntryAmounts,
                            
                        };

            //分页搜索，一次赋值十五条
            queryList =await query.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CustomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
                EntryAmounts = x.EntryAmounts,
                EntryCarNum = x.EntryCarNum,
                CarSum =x.CarSum,
            }).Skip(skip).Take(filters.rows).ToListAsync();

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

            IQueryable<RecordEntryFoundationEntity> query_RecordEntryFoundation;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询基础数据
                query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.Id!=null);

            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询基础数据
                query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }
            //对数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.StartEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryPselectDto> queryList = null;
            queryList =await query_RecordEntryFoundation.Select(s => new RecordEntryPselectDto
            {
                Id = s.Id,
                CostomerUnit = s.CostomerUnit,
                CarNum = s.CarNum,
                TerminalID = s.TerminalID,
                EntryType = s.EntryType,
                EntryAmount = s.EntryAmount,
                EntryDate = s.EntryDate,
                EntryBusiness = s.EntryBusiness,
                CostType = s.CostType,
                CustomerType = s.CustomerType,
            }).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<RecordEntryPselectDto>
            {
                rows = queryList.ToList(),
                records = query_RecordEntryFoundation.Count(),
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

            //查询入账记录查询基础数据
            var query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.CostomerUnit== costomerUnit);

            if (filters.CostomerUnit.IsNotBlank())
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            

            IEnumerable<RecordEntryDetailedDto> queryList = null;

            queryList =await query_RecordEntryFoundation.Select(x => new RecordEntryDetailedDto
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
            }).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<RecordEntryDetailedDto>
            {
                rows = queryList.ToList(),
                records = query_RecordEntryFoundation.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 各类模块状态数量
        /// </summary>
        /// <returns></returns>
        public async Task<string> TruckCategoryCount(RecordEntryFilters filters)
        {
            IQueryable<RecordEntryFoundationEntity> query_RecordEntryFoundation;
            IQueryable<RecordEntryIndustryEntity> query_RecordEntryIndustry;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray==null||filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询基础数据
                query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.Id != null);

                //查询入账记录查询行业表数据
                query_RecordEntryIndustry = _context.RecordEntryIndustry.Where(item => item.Id != null);
            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询基础数据
                query_RecordEntryFoundation = _context.RecordEntryFoundation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));

                //查询入账记录查询行业表数据
                query_RecordEntryIndustry = _context.RecordEntryIndustry.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }

            //对数据进行过滤处理
            if (filters.CostomerUnit.IsNotBlank())
            {
                query_RecordEntryIndustry = query_RecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));

            }
            if (filters.CustomerType.IsNotBlank())
            {
                query_RecordEntryIndustry = query_RecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                query_RecordEntryFoundation = query_RecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            //将过滤后的基础数据进行分组
            var query_Total = from r in query_RecordEntryFoundation
                              group r by new { r.CostomerUnit } into grp
                              select new
                              {
                                  grp.Key.CostomerUnit,
                              };
            //分组后的基础数据跟行业表数据进行联查，为了对行业表数据进行入账时间的过滤
            var query = from r in query_RecordEntryIndustry
                        join t in query_Total on r.CostomerUnit equals t.CostomerUnit
                        select new
                        {
                            r.Id,
                            r.CostomerUnit,
                        };
            var query_IndustryList = await query.ToListAsync();
            var query_FoundationList = await query_RecordEntryFoundation.ToListAsync();

            var IselectCount = query_IndustryList.Count;
            var PselectCount = query_FoundationList.Count;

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
                                           i.CostomerUnit,
                                           i.Id,
                                           i.CostType,
                                           i.EntryBusiness,
                                           i.EntryAmount,
                                           b.CostomerType,
                                           i.EntryDate,
                                           i.IsDeleted,
                                           b.BelongingBusinessId,
                                       };

            //查询服务收款表的基础字段
            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select new
                                          {
                                              s.CostomerUnit,
                                              s.Id,
                                              s.CostType,
                                              s.EntryBusiness,
                                              s.EntryAmount,
                                              b.CostomerType,
                                              s.EntryDate,
                                              s.IsDeleted,
                                              b.BelongingBusinessId,
                                          };

            //查询服务费表统计的字段
            var query_Service = (from q in query_ServiceFeeRecords
                                 where (!q.IsDeleted)
                                 group q by new { q.CostomerUnit } into grp
                                 select new
                                 {
                                     CarSum=grp.Count().ToString(),
                                     grp.Key.CostomerUnit,
                                 });
            //查询新装回款表统计的字段
            var query_Instal = (from q in query_InstallPayment
                                where (!q.IsDeleted)
                                group q by new { q.CostomerUnit } into grp
                                select new
                                {
                                    CarSum = grp.Count().ToString(),
                                    grp.Key.CostomerUnit,

                                });
            //查询两张表相同的字段相加后的数值
            var query_Total = await (from s in query_Service
                                     join i in query_Instal on s.CostomerUnit equals i.CostomerUnit
                                     select new
                                     {
                                         CarSum = (Convert.ToInt32(s.CarSum) + Convert.ToInt32(i.CarSum)).ToString(),
                                         CostomerUnit = s.CostomerUnit,
                                     }).ToListAsync();
            var query_ServiceList = await query_Service.ToListAsync();
            var query_InstalList = await query_Instal.ToListAsync();

            //将服务费表统计表集合跟两表相同字段相加后的数值表集合相加在一起，
            var query_TotalList = query_Total.Concat(query_ServiceList);
            //在跟新装回款统计表集合数据相加在一起
            query_TotalList = query_TotalList.Concat(query_InstalList);
            //将相加后的数据根据客户名称排序，然后根据客户名称分组，最后只取第一条数据，达到去重的效果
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
                                    r.CostomerType,
                                    r.EntryBusiness,
                                    r.BelongingBusinessId,
                                    t.CarSum,
                                }).ToList();

            //将RecordEntryIndustry表里的数据清空
            var query_Remove = _context.RecordEntryIndustry.Where(item => item.Id != null).ToList();

            foreach (var ite in query_Remove)
            {
                _context.RecordEntryIndustry.Remove(ite);
            }
            await _context.SaveChangesAsync();

            //将查询出来的总数据赋值给RecordEntryIndustry表
            var addList = (queryOverall.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CostomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                CarSum=x.CarSum,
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

        /// <summary>
        /// 定时存储基础数据
        /// </summary>  
        /// <returns></returns>
        public async Task<bool> DoundationDataAsync_XJData()
        {
            var query_InstallPayment = (from i in _context.InstallPayment
                                        join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                        join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                        where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted
                                        select new
                                        {
                                            i.Id,
                                            i.EntryDate,
                                            i.CostomerUnit,
                                            i.EntryAmount,
                                            b.CostomerType,
                                            b.BelongingBusinessId,
                                            i.CreateDateTime,
                                            i.CostType,
                                            i.EntryBusiness,
                                            i.CarNum,
                                            i.TerminalID,
                                            i.EntryType,
                                            i.SelfMadeNumber,
                                            i.NextTimePayDate,
                                        });

            var query_ServiceFeeRecords = (from s in _context.ServiceFeeRecords
                                           join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                           where !s.IsDeleted && !b.IsDeleted
                                           select new
                                           {
                                               s.Id,
                                               s.EntryDate,
                                               s.CostomerUnit,
                                               s.EntryAmount,
                                               b.BelongingBusinessId,
                                               b.CostomerType,
                                               s.CreateDateTime,
                                               s.CostType,
                                               s.EntryBusiness,
                                               s.CarNum,
                                               s.TerminalID,
                                               s.EntryType,
                                               s.SelfMadeNumber,
                                               s.NextTimePayDate,
                                           });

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
                               s.Id,
                               s.EntryDate,
                               s.CostomerUnit,
                               s.EntryAmount,
                               s.CostomerType,
                               s.CreateDateTime,
                               s.CostType,
                               s.EntryBusiness,
                               s.CarNum,
                               s.TerminalID,
                               s.EntryType,
                               s.SelfMadeNumber,
                               s.NextTimePayDate,
                               s.BelongingBusinessId,
                               x?.ReceivablesTime,
                           }).ToList();
            var query_I = (from i in query_InstallPaymentList
                           join c in commission on i.Id equals c.ForeignKeysId into gj
                           from x in gj.DefaultIfEmpty()
                           select new
                           {
                               i.Id,
                               i.EntryDate,
                               i.CostomerUnit,
                               i.EntryAmount,
                               i.CostomerType,
                               i.CreateDateTime,
                               i.CostType,
                               i.EntryBusiness,
                               i.CarNum,
                               i.TerminalID,
                               i.EntryType,
                               i.SelfMadeNumber,
                               i.NextTimePayDate,
                               i.BelongingBusinessId,
                               x?.ReceivablesTime,
                           }).ToList();
            var query = query_S.Concat(query_I);


            //将RecordEntryFoundation表里的数据清空
            var query_Remove = _context.RecordEntryFoundation.Where(item => item.Id != null).ToList();

            foreach (var ite in query_Remove)
            {
                _context.RecordEntryFoundation.Remove(ite);
            }
            await _context.SaveChangesAsync();

            //将查询出来的总数据赋值给RecordEntryFoundation表
            var addList = (query.Select(x => new RecordEntryFoundationDto
            {
                Id = x.Id,
                EntryDate = x.EntryDate,
                CostomerUnit = x.CostomerUnit,
                EntryAmount = x.EntryAmount,
                CustomerType = x.CostomerType,
                CreateDateTime = DateTime.Now,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                EntryType = x.EntryType,
                SelfMadeNumber = x.SelfMadeNumber,
                NextTimePayDate = x.NextTimePayDate,
                ReceivablesTime = x.ReceivablesTime,
                BelongingBusinessId=x.BelongingBusinessId,
            })).ToList();
            foreach (var item in addList)
            {
                var entity = _mapper.Map<RecordEntryFoundationDto, RecordEntryFoundationEntity>(item);
                _context.RecordEntryFoundation.Add(entity);
            }
            await _context.SaveChangesAsync();

            return await _context.SaveChangesAsync() > 0;

        }
    }
}
