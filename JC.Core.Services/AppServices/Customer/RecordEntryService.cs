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
using JctsSafe.Core.Infrastructure.Utilities;
using JC.Core.Data.Entity;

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
            if (filters.EntryBusinessId != null)
            {
                var users =await _context.Users.Where(x => x.Id == filters.EntryBusinessId).FirstOrDefaultAsync();
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryBusiness == users.RealName);
            }
            if (filters.BelongingBusinessId != null)
            {
                var users = await _context.Users.Where(x => x.Id == filters.BelongingBusinessId).FirstOrDefaultAsync();
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.BelongingBusiness == users.RealName);
            }

            var queryRecordEntryIndustryList =await queryRecordEntryIndustry.OrderByDescending(x => x.UpdateTime).ToListAsync();

            var queryRecordEntryFoundationList = await queryRecordEntryFoundation.ToListAsync();

            var queryRecordEntryFoundationGroupBy = queryRecordEntryFoundationList.GroupBy(x => new { x.CostomerUnit, x.CostType, x.IndustryCustomerAccountId }).Select(x=>x.First()).ToList();
            
            var query = (from r in queryRecordEntryIndustryList
                        join q in queryRecordEntryFoundationGroupBy on r.CostomerUnit equals q.CostomerUnit
                        where r.IndustryCustomerAccountId == q.IndustryCustomerAccountId && r.CostType == q.CostType
                        select new
                        {
                            r.Id,
                            r.CostomerUnit,
                            r.CustomerType,
                            r.CostType,
                            r.CarSum,
                            r.IndustryCustomerAccountId,
                            q.EntryBusiness,
                            q.EntryDate,
                            q.BelongingBusiness,
                        }).ToList();

            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    query = query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    query = query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            //分页
            var queryList = query.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CustomerType = x.CustomerType,
                CostType = x.CostType,
                EntryDate = x.EntryDate,
                BelongingBusiness = x.BelongingBusiness,
                EntryBusiness = x.EntryBusiness,
                CarSum = x.CarSum,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
            }).Skip(skip).Take(filters.rows).ToList();

            //循环集合，依次给数据赋值入账车辆数
            foreach (var item in queryList)
            {
                var entryCarNumList = queryRecordEntryFoundationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).ToList();
                item.EntryCarNum = entryCarNumList.GroupBy(a => new { a.CarNum }).Select(b => b.First()).Count().ToString();
                item.EntryAmounts = entryCarNumList.Sum(a => a.EntryAmount );

            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 按客户分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> SearchCollectionDataByCustomerAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryIndustryDto>(1, 0);

            IQueryable<RecordEntryIndustryEntity> queryRecordEntryIndustry = _context.RecordEntryIndustry;
            var queryCollection = _context.Collection.Where(item => !item.IsDeleted && item.CarType == "行业车");

            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
                queryCollection = queryCollection.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }

            //对基础数据跟行业表数据进行过滤
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                queryCollection = queryCollection.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                queryCollection = queryCollection.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate <= filters.EndEntryDate);
            }

            queryRecordEntryIndustry = queryRecordEntryIndustry.OrderByDescending(x => x.UpdateTime);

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

            var costomerUnitArray = queryList.rows.Select(x => x.CostomerUnit).ToArray();

            var queryCollectionList = await queryCollection.Where(x=> costomerUnitArray.Contains(x.CostomerUnit)).ToListAsync();

            //去掉客户单位下重复的车辆，用于统计入账车辆数
            var queryCollectionGroupByCarNumList = queryCollectionList.GroupBy(x => new { x.CarNum }).Select(x => x.First());

            //对过滤后的数据进行分组，得到入账总金额
            var queryEntryAmounts = from r in queryCollectionList
                                    group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                    select new
                                    {
                                        grp.Key.IndustryCustomerAccountId,
                                        grp.Key.CostType,
                                        grp.Key.CostomerUnit,
                                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                                    };

            //对过滤后的数据进行分组，得到入账总车辆
            var queryEntryCarNum = from r in queryCollectionGroupByCarNumList
                                   group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                   select new
                                   {
                                       grp.Key.IndustryCustomerAccountId,
                                       grp.Key.CostType,
                                       grp.Key.CostomerUnit,
                                       EntryCarNum = grp.Count(t => t.EntryAmount != 0).ToString(),
                                   };

            //循环集合，依次给数据赋值入账车辆数
            foreach (var item in queryList.rows)
            {
                var entryCarNumList = queryCollectionList.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).ToList();
                item.EntryCarNum = entryCarNumList.GroupBy(a => new { a.CarNum }).Select(b => b.First()).Count().ToString();
                item.EntryAmounts = queryEntryAmounts.FirstOrDefault(a => a.CostomerUnit == item.CostomerUnit && a.IndustryCustomerAccountId == item.IndustryCustomerAccountId && a.CostType == item.CostType).EntryAmounts;
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList.rows,
                records = queryList.records,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryVehicleDto>> VehicleSearchAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryVehicleDto>(1, 0);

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
            if (filters.EntryBusinessId.IsNotBlank())
            {
                var users = await _context.Users.Where(x => x.Id == filters.EntryBusinessId).FirstOrDefaultAsync();
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.EntryBusiness == users.RealName);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                var users = await _context.Users.Where(x => x.Id == filters.BelongingBusinessId).FirstOrDefaultAsync();
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.BelongingBusiness == users.RealName);
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            var queryRecordEntryFoundationList =await queryRecordEntryFoundation.ToListAsync();

            if (filters.sidx.IsNotBlank())
            {
                if (filters.sord.Equals("asc"))
                {
                    queryRecordEntryFoundationList = queryRecordEntryFoundationList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryRecordEntryFoundationList = queryRecordEntryFoundationList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }

            IEnumerable<RecordEntryVehicleDto> queryList =  queryRecordEntryFoundationList.Select(s => new RecordEntryVehicleDto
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
                BelongingBusiness=s.BelongingBusiness,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<RecordEntryVehicleDto>
            {
                rows = queryList.ToList(),
                records = queryRecordEntryFoundationList.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 按车辆分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryVehicleDto>> SearchCollectionDataByVehicleAsync(RecordEntryFilters filters)
        {
            if (filters == null)
                return new PagedResult<RecordEntryVehicleDto>(1, 0);

            var queryCollection = _context.Collection.Where(x => !x.IsDeleted);

            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryCollection = queryCollection.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (filters.CarType.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CarType == filters.CarType);
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.StartEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate <= filters.EndEntryDate);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.CarNum == filters.CarNum);
            }
            if (filters.TerminalID.IsNotBlank())
            {
                queryCollection = queryCollection.Where(x => x.TerminalID == filters.TerminalID);
            }

            queryCollection = queryCollection.OrderByDescending(x => x.CreateDateTime);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            IEnumerable<RecordEntryVehicleDto> queryList = await queryCollection.Select(s => new RecordEntryVehicleDto
            {
                Id = s.Id,
                CostomerUnit = s.CostomerUnit,
                CarNum = s.CarNum,
                TerminalID = s.TerminalID,
                EntryType = s.EntryType,
                EntryAmount = s.EntryAmount,
                EntryDate = s.EntryDate,
                EntryBusiness = s.EntryBusiness,
                CustomerType = s.CostomerType,
                CostType = s.CostType,
            }).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<RecordEntryVehicleDto>
            {
                rows = queryList.ToList(),
                records = queryCollection.Count(),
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

                queryRecordEntryFoundation = queryRecordEntryFoundation.OrderByDescending(x => x.CarNum);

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
        /// 车辆明细分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryDetailedDto>> CollectionDetailedAsync(VehicleDetailedFilters filters)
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

                var skip = Math.Max((filters.page - 1) * filters.rows, 0);

                //查询回款表数据，筛选出行业车
                var queryCollection = _context.Collection.Where(item => item.CostomerUnit == costomerUnit && item.IndustryCustomerAccountId == industryCustomerAccountId && item.CostType == costType && item.CarType == "行业车");

                if (filters.CostomerUnit.IsNotBlank())
                {
                    queryCollection = queryCollection.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                }
                if (filters.CustomerType.IsNotBlank())
                {
                    queryCollection = queryCollection.Where(x => x.CostomerType.Contains(filters.CustomerType));
                }
                if (filters.StartEntryDate != null)
                {
                    queryCollection = queryCollection.Where(x => x.EntryDate >= filters.StartEntryDate);
                }
                if (filters.EndEntryDate != null)
                {
                    queryCollection = queryCollection.Where(x => x.EntryDate <= filters.EndEntryDate);
                }

                queryCollection = queryCollection.OrderByDescending(x => x.CarNum);

                queryList = await queryCollection.Select(x => new RecordEntryDetailedDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    SelfMadeNumber = x.SelfMadeNumber,
                    ReceivablesTime = x.ThisTimePayDate,
                    TerminalID = x.TerminalID,
                    EntryType = x.EntryType,
                    NextTimePayDate = x.NextTimePayDate,
                    EntryBusiness = x.EntryBusiness,
                    EntryDate = x.EntryDate,
                    EntryAmount = x.EntryAmount,
                }).Skip(skip).Take(filters.rows).ToListAsync();

                records = queryCollection.Count();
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
        /// <param name="filters">查询过滤参数</param>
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
            //对过滤后的数据进行分组，得到入账总金额
            var queryRecordEntryFoundationGroup = from r in queryRecordEntryFoundation
                                                  where r.CarType == "行业车"
                                                  group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                                  select new
                                                  {
                                                      grp.Key.IndustryCustomerAccountId,
                                                      grp.Key.CostType,
                                                      grp.Key.CostomerUnit,
                                                  };

            var queryList = from r in queryRecordEntryIndustry
                            join q in queryRecordEntryFoundationGroup on r.CostomerUnit equals q.CostomerUnit
                            where r.IndustryCustomerAccountId == q.IndustryCustomerAccountId && r.CostType == q.CostType
                            select new { r };

            var queryIndustryCount = await queryList.CountAsync();
            var queryFoundationCount = await queryRecordEntryFoundation.Where(it => it.CarType == "个人车辆").CountAsync();

            return queryIndustryCount.ToString() + ";" + queryFoundationCount.ToString();
        }

        /// <summary>
        /// 车类型模块数量
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<string> VehicleCategoryCountStr(RecordEntryFilters filters)
        {
            IQueryable<RecordEntryIndustryEntity> queryRecordEntryIndustry = _context.RecordEntryIndustry;
            var queryCollection = _context.Collection.Where(x => !x.IsDeleted);

            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                //查询入账记录查询行业表数据
                queryRecordEntryIndustry = _context.RecordEntryIndustry.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
                queryCollection = queryCollection.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            //对数据进行过滤处理
            if (filters.CostomerUnit.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
                queryCollection = queryCollection.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CustomerType.IsNotBlank())
            {
                queryRecordEntryIndustry = queryRecordEntryIndustry.Where(x => x.CustomerType.Contains(filters.CustomerType));
                queryCollection = queryCollection.Where(x => x.CostomerType.Contains(filters.CustomerType));
            }
            if (filters.StartEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate >= filters.StartEntryDate);
            }
            if (filters.EndEntryDate != null)
            {
                queryCollection = queryCollection.Where(x => x.EntryDate <= filters.EndEntryDate);
            }

            var queryIndustryCount = await queryRecordEntryIndustry.CountAsync();
            var queryCollectionCount = await queryCollection.Where(it => it.CarType == "个人车辆").CountAsync();

            return queryIndustryCount.ToString() + ";" + queryCollectionCount.ToString();
        }

        /// <summary>
        /// 定时存储行业客户统计数据
        /// </summary>  
        /// <returns></returns>
        public async Task<bool> InitRecordEntryIndustryData()
        {
            #region 使用回款表后，需要删掉的
            List<RecordEntryIndustryEntity> recordEntryIndustryList = await FillRecordEntryIndustryList();
            #endregion
            #region 使用回款表后，需要走的逻辑
            //List<RecordEntryIndustryEntity> recordEntryIndustryList = await FillCollectionToRecordEntryIndustryList();
            #endregion
            //将RecordEntryIndustry表里的数据清空
            var queryRemoveList = await _context.RecordEntryIndustry.ToListAsync();
            _context.RecordEntryIndustry.RemoveRange(queryRemoveList);

            _context.RecordEntryIndustry.AddRange(recordEntryIndustryList);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 填充新装回款和服务费回款表数据到入账记录行业表
        /// </summary
        /// <returns></returns>
        private async Task<List<RecordEntryIndustryEntity>> FillRecordEntryIndustryList()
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
                                               //去掉客户名称中的空格、回车、tab以及空行
                                               CostomerUnit = r.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                                               Id = r.Id,
                                               CostType = r.CostType,
                                               CustomerType = r.CostomerType,
                                               EntryBusiness = (r.IndustryCustomerAccountId == null ? null : r.EntryBusiness),
                                               BelongingBusinessId = r.BelongingBusinessId,
                                               CarSum = t.CarSum,
                                               IndustryCustomerAccountId = r.IndustryCustomerAccountId,
                                               EntryDate = (r.IndustryCustomerAccountId == null ? null : r.EntryDate),
                                               UpdateTime = (r.UpdateTime == null ? r.CreateDateTime : r.UpdateTime),
                                           }).ToList();
            return recordEntryIndustryList;
        }

        /// <summary>
        /// 填充回款表中新装回款和服务费回款表数据到入账记录行业表
        /// </summary>
        /// <returns></returns>
        private async Task<List<RecordEntryIndustryEntity>> FillCollectionToRecordEntryIndustryList()
        {
            var collectionList = await _context.Collection.Where(x => !x.IsDeleted && x.CarType == "行业车").ToListAsync();

            var installCollectionList = (from i in collectionList
                                         where i.CostType == "安装费" && i.IndustryCustomerAccountId == null
                                         select new
                                         {
                                             i.CostomerUnit,
                                             i.Id,
                                             i.CostType,
                                             i.EntryBusiness,
                                             i.EntryAmount,
                                             i.CostomerType,
                                             i.EntryDate,
                                             i.IsDeleted,
                                             i.BelongingBusinessId,
                                             i.IndustryCustomerAccountId,
                                             i.UpdateTime,
                                             i.CreateDateTime,
                                         }).ToList();

            var serviceFeeCollectionList = (from i in collectionList
                                            where i.CostType == "服务费" && i.IndustryCustomerAccountId == null
                                            select new
                                            {
                                                i.CostomerUnit,
                                                i.Id,
                                                i.CostType,
                                                i.EntryBusiness,
                                                i.EntryAmount,
                                                i.CostomerType,
                                                i.EntryDate,
                                                i.IsDeleted,
                                                i.BelongingBusinessId,
                                                i.IndustryCustomerAccountId,
                                                i.UpdateTime,
                                                i.CreateDateTime,
                                            }).ToList();

            var industryInstallCollectionList = (from i in collectionList
                                                 where i.CostType == "安装费" && i.IndustryCustomerAccountId != null
                                                 select new
                                                 {
                                                     i.CostomerUnit,
                                                     i.Id,
                                                     i.CostType,
                                                     i.EntryBusiness,
                                                     i.EntryAmount,
                                                     i.CostomerType,
                                                     i.EntryDate,
                                                     i.IsDeleted,
                                                     i.BelongingBusinessId,
                                                     i.IndustryCustomerAccountId,
                                                     i.UpdateTime,
                                                     i.CreateDateTime,
                                                 }).ToList();

            var industryServiceFeeCollectionList = (from i in collectionList
                                                    where i.CostType == "服务费" && i.IndustryCustomerAccountId != null
                                                    select new
                                                    {
                                                        i.CostomerUnit,
                                                        i.Id,
                                                        i.CostType,
                                                        i.EntryBusiness,
                                                        i.EntryAmount,
                                                        i.CostomerType,
                                                        i.EntryDate,
                                                        i.IsDeleted,
                                                        i.BelongingBusinessId,
                                                        i.IndustryCustomerAccountId,
                                                        i.UpdateTime,
                                                        i.CreateDateTime,
                                                    }).ToList();

            //筛选出基础资料里的行业车数据
            var basicInformationList = await _context.BasicInformation.Where(x => x.CarType == "行业车" && !x.IsDeleted).ToListAsync();

            //去掉基础资料下重复的车辆
            var basicInformationGroupList = basicInformationList.GroupBy(x => new { x.CostomerUnit, x.CarNum }).Select(x => x.First());

            //查询基础资料表每个客户下的总车辆
            var basicInformationGroupByCostomerUnitList = (from q in basicInformationGroupList
                                                           group q by new { q.CostomerUnit } into grp
                                                           select new
                                                           {
                                                               CarSum = grp.Count().ToString(),
                                                               grp.Key.CostomerUnit
                                                           });
            // 新装回款按客户分组取第一条数据组成列表
            var installCollectionGroupList = installCollectionList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
            // 服务费回款按客户分组取第一条数据组成列表
            var serviceFeeCollectionGroupList = serviceFeeCollectionList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
            // 行业客户新装回款按行业客户入账id分组取第一条数据组成列表
            var industryInstallCollectionGroupList = industryInstallCollectionList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();
            // 行业客户服务费回款按行业客户入账id分组取第一条数据组成列表
            var industryServiceFeeCollectionGroupList = industryServiceFeeCollectionList.GroupBy(x => x.IndustryCustomerAccountId).Select(x => x.First()).ToList();

            // 统计新装回款和服务费数据中相同客户单位的数据
            var basicCollectionList = (from i in installCollectionGroupList
                                       join s in serviceFeeCollectionGroupList on i.CostomerUnit equals s.CostomerUnit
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

            var basicCollectionCostomerUnitList = basicCollectionList.Select(it => it.CostomerUnit).ToList();
            var installCollectionCostomerUnitList = installCollectionGroupList.Select(it => it.CostomerUnit).ToList();
            var serviceFeeCollectionCostomerUnitList = serviceFeeCollectionGroupList.Select(it => it.CostomerUnit).ToList();
            var industryInstallCollectionCostomerUnitList = industryInstallCollectionGroupList.Select(it => it.IndustryCustomerAccountId).ToList();
            var industryServiceFeeCollectionCostomerUnitList = industryServiceFeeCollectionGroupList.Select(it => it.IndustryCustomerAccountId).ToList();

            // 在 installCollectionGroupList 中存在的客户单位
            string[] installCollectionCostomerUnitArray = installCollectionCostomerUnitList.ToArray();
            // 只在 serviceFeeCollectionGroupList 中存在的客户单位
            string[] onlyInserviceFeeCollectionCostomerUnitArray = serviceFeeCollectionCostomerUnitList.Except(basicCollectionCostomerUnitList).ToArray();
            //行业客户统一入账时的数据需要单独读取出
            string[] industryInstallCollectionCostomerUnitArray = industryInstallCollectionCostomerUnitList.ToArray();
            string[] industryServiceFeeCollectionCostomerUnitArray = industryServiceFeeCollectionCostomerUnitList.ToArray();

            // 将在新装回款中存在的客户单位数据添加到 basicCollectionList
            if (null != installCollectionCostomerUnitArray && !installCollectionCostomerUnitArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempInstallCollectionList = installCollectionGroupList.Where(x => installCollectionCostomerUnitArray.Contains(x.CostomerUnit)).ToList();
                basicCollectionList = basicCollectionList.Concat(tempInstallCollectionList).ToList();
            }

            // 将只在服务费中存在的客户单位数据添加到 basicCollectionList
            if (null != onlyInserviceFeeCollectionCostomerUnitArray && !onlyInserviceFeeCollectionCostomerUnitArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempServiceFeeCollectionList = serviceFeeCollectionGroupList.Where(x => onlyInserviceFeeCollectionCostomerUnitArray.Contains(x.CostomerUnit)).ToList();
                basicCollectionList = basicCollectionList.Concat(tempServiceFeeCollectionList).ToList();
            }

            // 将在客户管理处入账的新装回款数据添加到 basicCollectionList
            if (null != industryInstallCollectionCostomerUnitArray && !industryInstallCollectionCostomerUnitArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempIndustryInstallCollectionList = industryInstallCollectionGroupList.Where(x => industryInstallCollectionCostomerUnitArray.Contains(x.IndustryCustomerAccountId)).ToList();
                basicCollectionList = basicCollectionList.Concat(tempIndustryInstallCollectionList).ToList();
            }

            // 将在客户管理处入账的服务费回款数据添加到 basicCollectionList
            if (null != industryServiceFeeCollectionCostomerUnitArray && !industryServiceFeeCollectionCostomerUnitArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var tempIndustryServiceFeeCollectionList = industryServiceFeeCollectionGroupList.Where(x => industryServiceFeeCollectionCostomerUnitArray.Contains(x.IndustryCustomerAccountId)).ToList();
                basicCollectionList = basicCollectionList.Concat(tempIndustryServiceFeeCollectionList).ToList();
            }

            var recordEntryIndustryList = (from r in basicCollectionList
                                           join t in basicInformationGroupByCostomerUnitList on r.CostomerUnit equals t.CostomerUnit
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
                                               EntryDate = (r.IndustryCustomerAccountId == null ? null : r.EntryDate),
                                               UpdateTime = (r.UpdateTime == null ? r.CreateDateTime : r.UpdateTime),
                                           }).ToList();

            return recordEntryIndustryList;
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
                                           //去掉客户名称中的空格、回车、tab以及空行
                                           CostomerUnit = i.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                                           EntryAmount = i.EntryAmount,
                                           CustomerType = b.CostomerType,
                                           CarType = b.CarType,
                                           BelongingBusiness=b.BelongingBusiness,
                                           BelongingBusinessId = b.BelongingBusinessId,
                                           CreateDateTime = i.CreateDateTime,
                                           CostType = i.CostType,
                                           EntryBusiness = i.EntryBusiness,
                                           EntryBusinessId=i.EntryBusinessId,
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
                                              //去掉客户名称中的空格、回车、tab以及空行
                                              CostomerUnit = s.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                                              EntryAmount = s.EntryAmount,
                                              BelongingBusiness = b.BelongingBusiness,
                                              BelongingBusinessId = b.BelongingBusinessId,
                                              CustomerType = b.CostomerType,
                                              CarType = b.CarType,
                                              CreateDateTime = s.CreateDateTime,
                                              CostType = s.CostType,
                                              EntryBusiness = s.EntryBusiness,
                                              EntryBusinessId = s.EntryBusinessId,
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

        // <summary>
        /// 更新时间
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ChangeDate()
        {
            var basicInformationList =await _context.BasicInformation.Where(x => !x.IsDeleted && x.InstallDate == Convert.ToDateTime("2000-01-01") && x.TerminalID.Contains("0139")).ToListAsync();

            List<BasicInformationEntity> basicInformationEntityList = new();
            foreach (var item in basicInformationList)
            {
                if (item.TerminalID.Substring(0, 4) == "0139")
                {
                    if (Convert.ToInt32(item.TerminalID.Substring(6, 2)) <= 12 && Convert.ToInt32(item.TerminalID.Substring(8, 2)) <= 31)
                    {
                        string dateString = "20" + item.TerminalID.Substring(4, 2) + "-" + item.TerminalID.Substring(6, 2) + "-" + item.TerminalID.Substring(8, 2);
                        item.InstallDate = Convert.ToDateTime(dateString);
                        item.FirstSigningTime = Convert.ToDateTime(dateString);
                        basicInformationEntityList.Add(item);
                    }
                }
            }

            _context.BasicInformation.UpdateRange(basicInformationEntityList);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
