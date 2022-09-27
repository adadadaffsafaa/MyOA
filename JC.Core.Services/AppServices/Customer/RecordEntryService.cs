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
using JC.Core.Data.Entity.Customer;

namespace JC.Core.Services.AppServices.Customer
{
    public class RecordEntryService : IRecordEntryService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public RecordEntryService(MySQLContext context)
        {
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

            IQueryable<RecordEntryFoundationEntity> queryRecordEntryFoundation;
            IQueryable<RecordEntryIndustryEntity> queryRecordEntryIndustry;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(it => it.CarType == "行业车");

                //查询入账记录查询行业表数据
                queryRecordEntryIndustry = _context.RecordEntryIndustry;
            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.CarType == "行业车" && filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));

                //查询入账记录查询行业表数据
                queryRecordEntryIndustry = _context.RecordEntryIndustry.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }

            //对基础数据跟行业表数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }

            queryRecordEntryIndustry = queryRecordEntryIndustry.OrderByDescending(x => x.UpdateTime);

            var queryRecordEntryFoundationList = await queryRecordEntryFoundation.ToListAsync();

            //去掉客户单位下重复的车辆，用于统计入账车辆数
            var queryRecordEntryFoundationCarNumList = queryRecordEntryFoundationList.GroupBy(x => new {x.CarNum }).Select(x => x.First());

            //对过滤后的数据进行分组，得到入账总金额
            var queryEntryAmounts = from r in queryRecordEntryFoundation
                                    group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                    select new
                                    {
                                        grp.Key.IndustryCustomerAccountId,
                                        grp.Key.CostType,
                                        grp.Key.CostomerUnit,
                                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                                        /*EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),*/
                                    };

            //对过滤后的数据进行分组，得到入账总车辆
            var queryEntryCarNum = from r in queryRecordEntryFoundationCarNumList
                                   group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                   select new
                                   {
                                       grp.Key.IndustryCustomerAccountId,
                                       grp.Key.CostType,
                                       grp.Key.CostomerUnit,
                                       EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                                   };

            //将过滤后的行业表数据跟分组后的基础数据根据客户名称进行联查
            //var query = from r in queryRecordEntryIndustry
            //            join a in queryEntryAmounts on r.CostomerUnit equals a.CostomerUnit
            //            where r.IndustryCustomerAccountId == a.IndustryCustomerAccountId
            //            select new
            //            {
            //                r.Id,
            //                r.CostomerUnit,
            //                r.CustomerType,
            //                r.CostType,
            //                r.EntryBusiness,
            //                r.CarSum,
            //                a.EntryAmounts
            //            };

            //分页
            var queryList = await queryRecordEntryIndustry.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CustomerType,
                CostType = x.CostType,
                EntryBusiness = x.EntryBusiness,
                EntryAmounts = x.EntryAmounts,
                CarSum = x.CarSum,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                EntryDate = x.EntryDate,
            }).PagingAsync(filters.page, filters.rows);

            //循环集合，依次给数据赋值入账车辆数
            foreach (var item in queryList.rows)
            {
                var entryCarNumList = queryRecordEntryFoundation.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).ToList();
                item.EntryCarNum = entryCarNumList.GroupBy(a => new { a.CarNum }).Select(b => b.First()).Count().ToString();
                item.EntryAmounts = queryEntryAmounts.FirstOrDefault(a => a.CostomerUnit == item.CostomerUnit && a.IndustryCustomerAccountId == item.IndustryCustomerAccountId && a.CostType == item.CostType).EntryAmounts;
                
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList.rows,
                records = queryRecordEntryIndustry.Count(),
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

            IQueryable<RecordEntryFoundationEntity> queryRecordEntryFoundation;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation;
            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }
            //对数据进行过滤
            if (filters.CarType.IsNotBlank())
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CarType == filters.CarType);
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.StartEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CarNum == filters.CarNum);
            }
            if (filters.TerminalID.IsNotBlank())
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.TerminalID == filters.TerminalID);
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryPselectDto> queryList = await queryRecordEntryFoundation.Select(s => new RecordEntryPselectDto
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
                records = queryRecordEntryFoundation.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 车辆明细分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryDetailedDto>> DetailedAsync(VehicleDetailedFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryDetailedDto>(1, 0);

            List<RecordEntryDetailedDto> queryList = new();
            int records = 0;

            //查询入账查询记录表里面对应母表传过来的Id的客户名称
            var queryCostomerUnit = (from s in _context.RecordEntryIndustry
                                     where s.Id == filters.Id
                                     select new { s.CostomerUnit, s.IndustryCustomerAccountId, s.CostType }).ToList();

            if (queryCostomerUnit != null && queryCostomerUnit.Count > 0)
            {
                var costomerUnit = queryCostomerUnit[0].CostomerUnit.ToString();
                var industryCustomerAccountId = queryCostomerUnit[0].IndustryCustomerAccountId;
                var costType = queryCostomerUnit[0].CostType;

                //将查询出来的客户名称去除前缀“{ CostomerUnit =” 跟后缀“ }”
                //var costomerUnit = query_CostomerUnit[0].ToString().Remove(0, 17).Replace(" }", "");

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                //查询入账记录查询基础数据，筛选出行业车
                var queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(item => item.CostomerUnit == costomerUnit && item.IndustryCustomerAccountId == industryCustomerAccountId && item.CostType == costType && item.CarType == "行业车");

                if (filters.CostomerUnit.IsNotBlank())
                {
                    queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                }
                if (filters.CustomerType.IsNotBlank())
                {
                    queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
                }
                if (filters.StartEntryDate != null)
                {
                    queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
                }
                if (filters.EndEntryDate != null)
                {
                    queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
                }

                queryList = await queryRecordEntryFoundation.Select(x => new RecordEntryDetailedDto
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

                records = queryRecordEntryFoundation.Count();
            }

            return new PagedResult<RecordEntryDetailedDto>
            {
                rows = queryList,
                records = records,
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
            IQueryable<RecordEntryIndustryEntity> queryRecordEntryIndustry;
            IQueryable<RecordEntryFoundationEntity> queryRecordEntryFoundation;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询入账记录查询行业表数据
                queryRecordEntryIndustry = _context.RecordEntryIndustry;

                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation;
            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询入账记录查询行业表数据
                queryRecordEntryIndustry = _context.RecordEntryIndustry.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));

                //查询入账记录查询基础数据
                queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }

            //对数据进行过滤处理
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CustomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryDate <= filters.EndEntryDate);
            }

            var queryIndustryCount = await queryRecordEntryIndustry.CountAsync();
            var queryFoundationCount = await queryRecordEntryFoundation.Where(it => it.CarType == "个人车辆").CountAsync();

            return queryIndustryCount.ToString() + ";" + queryFoundationCount.ToString();
        }

        /// <summary>
        /// 定时存储行业客户统计数据
        /// </summary>  
        /// <returns></returns>
        public async Task<bool> InitRecordEntryIndustryData()
        {
            //查询新款回款表的基础字段
            var queryInstallPayment = from i in _context.InstallPayment
                                      join a in _context.InstallAccount on i.InstallAccountId equals a.Id
                                      join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                      where !i.IsDeleted && !a.IsDeleted && !b.IsDeleted && b.CarType == "行业车" && i.IndustryCustomerAccountId == null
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
                                          i.IndustryCustomerAccountId,
                                          i.UpdateTime,
                                          i.CreateDateTime,
                                      };

            var queryIndustryInstallPayment = from i in _context.InstallPayment
                                              join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                              where !i.IsDeleted && !b.IsDeleted && b.CarType == "行业车" && i.IndustryCustomerAccountId != null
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
                                                  i.IndustryCustomerAccountId,
                                                  i.UpdateTime,
                                                  i.CreateDateTime,
                                              };

            //查询服务收款表的基础字段
            var queryServiceFeeRecords = from s in _context.ServiceFeeRecords
                                         join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                         where !s.IsDeleted && !b.IsDeleted && b.CarType == "行业车" && s.IndustryCustomerAccountId == null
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
                                             s.IndustryCustomerAccountId,
                                             s.UpdateTime,
                                             s.CreateDateTime,
                                         };

            var queryIndustryServiceFeeRecords = from s in _context.ServiceFeeRecords
                                                 join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                                 where !s.IsDeleted && !b.IsDeleted && b.CarType == "行业车" && s.IndustryCustomerAccountId != null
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
                                                     s.IndustryCustomerAccountId,
                                                     s.UpdateTime,
                                                     s.CreateDateTime,
                                                 };

            //筛选出基础资料里的行业车数据
            var queryBasicInformationList = await _context.BasicInformation.Where(x => x.CarType == "行业车" && !x.IsDeleted).ToListAsync();

            //去掉基础资料下重复的车辆
            var queryBasicInformationCarNumList = queryBasicInformationList.GroupBy(x => new { x.CostomerUnit, x.CarNum }).Select(x => x.First());

            //查询基础资料表每个客户下的总车辆
            var queryTotal = (from q in queryBasicInformationCarNumList
                              group q by new { q.CostomerUnit } into grp
                              select new
                              {
                                  CarSum = grp.Count().ToString(),
                                  grp.Key.CostomerUnit
                              });

            var queryInstallPaymentList = await queryInstallPayment.ToListAsync();
            var queryServiceFeeRecordsList = await queryServiceFeeRecords.ToListAsync();
            var queryIndustryInstallPaymentList = await queryIndustryInstallPayment.ToListAsync();
            var queryIndustryServiceFeeRecordsList = await queryIndustryServiceFeeRecords.ToListAsync();

            var queryInstallPaymentGroupList = queryInstallPaymentList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
            var queryServiceFeeRecordsGroupList = queryServiceFeeRecordsList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
            var queryIndustryInstallPaymentGroupList = queryIndustryInstallPaymentList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();
            var queryIndustryServiceFeeRecordsGroupList = queryIndustryServiceFeeRecordsList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();

            //统计新装回款和服务费表中相同客户单位的车辆数
            var basicFieldList = (from s in queryServiceFeeRecordsGroupList
                                  join i in queryInstallPaymentGroupList on s.CostomerUnit equals i.CostomerUnit
                                  select new
                                  {
                                      s.CostomerUnit,
                                      s.Id,
                                      s.CostType,
                                      s.EntryBusiness,
                                      s.EntryAmount,
                                      s.CostomerType,
                                      s.EntryDate,
                                      s.IsDeleted,
                                      s.BelongingBusinessId,
                                      s.IndustryCustomerAccountId,
                                      s.UpdateTime,
                                      s.CreateDateTime,
                                  }).ToList();

            var basicFieldListCostomerUnitList = basicFieldList.Select(it => it.CostomerUnit).ToList();
            var queryInstallPaymentCostomerUnitList = queryInstallPaymentGroupList.Select(it => it.CostomerUnit).ToList();
            var queryServiceFeeRecordsCostomerUnitList = queryServiceFeeRecordsGroupList.Select(it => it.CostomerUnit).ToList();
            var queryIndustryInstallPaymentCostomerUnitList = queryIndustryInstallPaymentGroupList.Select(it => it.IndustryCustomerAccountId).ToList();
            var queryIndustryServiceFeeRecordsCostomerUnitList = queryIndustryServiceFeeRecordsGroupList.Select(it => it.IndustryCustomerAccountId).ToList();

            // 只在 queryInstallPayment 中存在的客户单位
            string[] itemsOnlyInQueryInstallPayment = queryInstallPaymentCostomerUnitList.ToArray();
            // 只在 queryServiceFeeRecords 中存在的客户单位
            string[] itemsOnlyInQueryServiceFeeRecords = queryServiceFeeRecordsCostomerUnitList.Except(basicFieldListCostomerUnitList).ToArray();
            //行业客户统一入账时的数据需要单独读取出
            string[] itemsOnlyInQueryIndustryInstallPayment = queryIndustryInstallPaymentCostomerUnitList.ToArray();
            string[] itemsOnlyInQueryIndustryServiceFeeRecords = queryIndustryServiceFeeRecordsCostomerUnitList.ToArray();

            // 将只在新装回款中存在的客户单位数据添加到 basicFieldList
            if (null != itemsOnlyInQueryInstallPayment && !itemsOnlyInQueryInstallPayment.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempInstalList = queryInstallPaymentGroupList.Where(x => itemsOnlyInQueryInstallPayment.Contains(x.CostomerUnit)).ToList();
                basicFieldList = basicFieldList.Concat(tempInstalList).ToList();
            }

            // 将只在服务费中存在的客户单位数据添加到 basicFieldList
            if (null != itemsOnlyInQueryServiceFeeRecords && !itemsOnlyInQueryServiceFeeRecords.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempServiceList = queryServiceFeeRecordsGroupList.Where(x => itemsOnlyInQueryServiceFeeRecords.Contains(x.CostomerUnit)).ToList();
                basicFieldList = basicFieldList.Concat(tempServiceList).ToList();
            }

            // 将在客户管理处入账的数据添加到表中
            if (null != itemsOnlyInQueryIndustryInstallPayment && !itemsOnlyInQueryIndustryInstallPayment.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempServiceList = queryIndustryInstallPaymentGroupList.Where(x => itemsOnlyInQueryIndustryInstallPayment.Contains(x.IndustryCustomerAccountId)).ToList();
                basicFieldList = basicFieldList.Concat(tempServiceList).ToList();
            }

            if (null != itemsOnlyInQueryIndustryServiceFeeRecords && !itemsOnlyInQueryIndustryServiceFeeRecords.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempServiceList = queryIndustryServiceFeeRecordsGroupList.Where(x => itemsOnlyInQueryIndustryServiceFeeRecords.Contains(x.IndustryCustomerAccountId)).ToList();
                basicFieldList = basicFieldList.Concat(tempServiceList).ToList();
            }

            var recordEntryIndustryList = (from r in basicFieldList
                                           join t in queryTotal on r.CostomerUnit equals t.CostomerUnit
                                           select new RecordEntryIndustryEntity
                                           {
                                               CostomerUnit = r.CostomerUnit,
                                               Id = r.Id,
                                               CostType = r.CostType,
                                               CustomerType = r.CostomerType,
                                               EntryBusiness = (r.IndustryCustomerAccountId == null ? null : r.EntryBusiness),
                                               BelongingBusinessId = r.BelongingBusinessId,
                                               CarSum = t.CarSum,
                                               IndustryCustomerAccountId = r.IndustryCustomerAccountId,
                                               EntryDate = (r.IndustryCustomerAccountId == null ? null :r.EntryDate),
                                               UpdateTime = (r.UpdateTime == null ? r.CreateDateTime : r.UpdateTime),
                                           }).ToList();

            //将RecordEntryIndustry表里的数据清空
            var queryRemoveList = await _context.RecordEntryIndustry.ToListAsync();

            _context.RecordEntryIndustry.RemoveRange(queryRemoveList);
            _context.RecordEntryIndustry.AddRange(recordEntryIndustryList);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 定时存储基础数据
        /// </summary>  
        /// <returns></returns>
        public async Task<bool> InitRecordEntryFoundationData()
        {
            var queryInstallPayment = (from i in _context.InstallPayment
                                       join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                       where !i.IsDeleted && !b.IsDeleted && (b.CarType == "个人车辆" || b.CarType == "行业车")
                                       select new RecordEntryFoundationEntity
                                       {
                                           Id = i.Id,
                                           EntryDate = i.EntryDate,
                                           CostomerUnit = i.CostomerUnit,
                                           EntryAmount = i.EntryAmount,
                                           CustomerType = b.CostomerType,
                                           CarType = b.CarType,
                                           BelongingBusinessId = b.BelongingBusinessId,
                                           CreateDateTime = i.CreateDateTime,
                                           CostType = i.CostType,
                                           EntryBusiness = i.EntryBusiness,
                                           CarNum = i.CarNum,
                                           TerminalID = i.TerminalID,
                                           EntryType = i.EntryType,
                                           SelfMadeNumber = i.SelfMadeNumber,
                                           NextTimePayDate = i.NextTimePayDate,
                                           IndustryCustomerAccountId = i.IndustryCustomerAccountId,
                                       });

            var queryServiceFeeRecords = (from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted && (b.CarType == "个人车辆" || b.CarType == "行业车")
                                          select new RecordEntryFoundationEntity
                                          {
                                              Id = s.Id,
                                              EntryDate = s.EntryDate,
                                              CostomerUnit = s.CostomerUnit,
                                              EntryAmount = s.EntryAmount,
                                              BelongingBusinessId = b.BelongingBusinessId,
                                              CustomerType = b.CostomerType,
                                              CarType = b.CarType,
                                              CreateDateTime = s.CreateDateTime,
                                              CostType = s.CostType,
                                              EntryBusiness = s.EntryBusiness,
                                              CarNum = s.CarNum,
                                              TerminalID = s.TerminalID,
                                              EntryType = s.EntryType,
                                              SelfMadeNumber = s.SelfMadeNumber,
                                              NextTimePayDate = s.NextTimePayDate,
                                              IndustryCustomerAccountId = s.IndustryCustomerAccountId,
                                          });

            var queryServiceFeeRecordsList = await queryServiceFeeRecords.ToListAsync();
            var queryInstallPaymentList = await queryInstallPayment.ToListAsync();

            var query = queryServiceFeeRecordsList.Concat(queryInstallPaymentList);

            //将RecordEntryFoundation表里的数据清空
            var queryRemoveList = await _context.RecordEntryFoundation.ToListAsync();

            _context.RecordEntryFoundation.RemoveRange(queryRemoveList);
            _context.RecordEntryFoundation.AddRange(query);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
