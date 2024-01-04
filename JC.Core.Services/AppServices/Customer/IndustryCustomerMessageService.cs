using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Customer;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using JctsSafe.Core.Infrastructure.Utilities;
using log4net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Customer
{

    public class IndustryCustomerMessageService : IIndustryCustomerMessageService
    {
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>   
        public IndustryCustomerMessageService(MySQLContext context, IDataCacheService dataCacheService)
        {
            _context = context;
            _dataCacheService = dataCacheService;
        }

        /// <summary>
        /// 行业客户信息分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageIndexDto>> SearchAsync(IndustryCustomerMessageFilters filters)
        {
            if (filters == null)
                return new PagedResult<IndustryCustomerMessageIndexDto>(1, 0);

            IQueryable<BasicInformationEntity> queryBasicInformation;
            IQueryable<CustomerArchivesEntity> queryCustomerArchives;

            //判断所属业务员id数组是否为空（为空说明没有分组）
            if (filters.BelongingBusinessIdArray == null || filters.BelongingBusinessIdArray.Length == 0)
            {
                //查询基础资料数据
                queryBasicInformation = _context.BasicInformation.Where(item => !item.IsDeleted && item.CarType == "行业车" );

                //查询客户档案数据
                queryCustomerArchives = _context.CustomerArchives.Where(item => !item.IsDeleted);

            }
            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            else
            {
                //查询基础资料数据
                queryBasicInformation = _context.BasicInformation.Where(item => !item.IsDeleted && filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId) && item.CarType == "行业车" );
                //查询客户档案数据
                queryCustomerArchives = _context.CustomerArchives.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId) && !item.IsDeleted);
            }
            //对基础资料数据进行过滤
            if (filters.CustomerUnit.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CostomerUnit.Contains(filters.CustomerUnit));
                /*query_CarCount = query_CarCount.Where(x => x.CostomerUnit.Contains(filters.CustomerUnit));*/
                queryCustomerArchives = queryCustomerArchives.Where(x => x.CustomerUnit.Contains(filters.CustomerUnit));
            }

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var query_CarCount = from b in queryBasicInformation
                                 group b by new { b.CostomerUnit } into grp
                                 select new
                                 {
                                     grp.Key.CostomerUnit,
                                     CarCount = grp.Count(),
                                 };

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryBasicInformationList = queryBasicInformation.ToList();

            //对基础资料数据按最早到期时间排序，然后根据客户分组只取第一条，达到去重的效果(查询出分组后去重的客户组)
            var queryGroup = queryBasicInformationList.OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());
            var queryGroupList = queryGroup.ToList();

            //循环遍历找出客户信息中最早的下次缴费时间里有空的数据
            foreach (var item in queryGroupList)
            {
                if (item.NextTimePayDate == null)
                {
                    //当最早到期时间为空时，取去除空值后最早的下次缴费时间
                    var queryFirstExpireTime = queryBasicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());
                    //将去除空值后最早的下次缴费时间赋值给下次缴费时间
                    item.NextTimePayDate = queryFirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }
            }

            //基础资料表与分组数据联查，给基础资料数据赋值上车辆数
            var query = (from b in queryGroupList
                         join a in queryCustomerArchives on b.CostomerUnit equals a.CustomerUnit
                         join c in query_CarCount on b.CostomerUnit equals c.CostomerUnit
                         select new IndustryCustomerMessageIndexDto
                         {
                             Id = b.Id,
                             CustomerUnit = c.CostomerUnit,
                             MemberShipGroup = a.MemberShipGroup,
                             CustomerType = a.CustomerType,
                             FirstSigner = a.FirstSigner,
                             FirstSigningTime = a.FirstSigningTime,
                             BelongingBusiness = a.BelongingBusiness,
                             FirstExpireTime = b.NextTimePayDate,
                             CarCount = c.CarCount,
                         });

            //对客户组query_Group进行条件过滤
            if (filters.StartFirstExpireTime != null)
            {
                query = query.Where(x => x.FirstExpireTime >= filters.StartFirstExpireTime);
            }
            if (filters.EndFirstExpireTime != null)
            {
                query = query.Where(x => x.FirstExpireTime <= filters.EndFirstExpireTime);
            }

            if (filters.State.IsNotBlank())
            {
                if (filters.State == "已到期")
                {
                    query = query.Where(x => x.FirstExpireTime < DateTime.Now || x.FirstExpireTime == null);
                }
                else if (filters.State == "近三个月到期")
                {
                    query = query.Where(x => x.FirstExpireTime < DateTime.Now.AddMonths(3) && x.FirstExpireTime >= DateTime.Now);
                }
                else if (filters.State == "未到期")
                {
                    query = query.Where(x => x.FirstExpireTime >= DateTime.Now.AddMonths(3));
                }
            }

            var queryList = query.Select(x => new IndustryCustomerMessageIndexDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
                MemberShipGroup = x.MemberShipGroup,
                CustomerType = x.CustomerType,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                FirstExpireTime = x.FirstExpireTime,
                CarCount = x.CarCount,
                State = (x.FirstExpireTime < DateTime.Now || x.FirstExpireTime == null) ? "已过期" : x.FirstExpireTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期",
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<IndustryCustomerMessageIndexDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 个人客户信息分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerMessageIndexDto>> PersonalSearchAsync(IndustryCustomerMessageFilters filters)
        {
            if (filters == null)
                return new PagedResult<IndustryCustomerMessageIndexDto>(1, 0);

            IQueryable<BasicInformationEntity> queryBasicInformation = _context.BasicInformation.Where(item => !item.IsDeleted && item.CarType == "个人车辆"); ;

            //当所属业务员id数组不为空时，过滤出该业务员成员组的数据
            if (!filters.IsPrivateCarFlag && (filters.BelongingBusinessIdArray != null && filters.BelongingBusinessIdArray.Length > 0))
            {
                //查询基础资料数据
                queryBasicInformation = queryBasicInformation.Where(item => filters.BelongingBusinessIdArray.Contains(item.BelongingBusinessId));
            }
            //对基础资料数据进行过滤
            if (filters.CustomerUnit.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CostomerUnit.Contains(filters.CustomerUnit));
            }
            //对基础资料数据进行过滤
            if (filters.PersonalCostomerUnit.IsNotBlank())
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CostomerUnit.Contains(filters.PersonalCostomerUnit));
            }

            //对基础资料数据根据客户分组，得到每个客户下的车辆总数
            var query_CarCount = from b in queryBasicInformation
                                 group b by new { b.CostomerUnit } into grp
                                 select new
                                 {
                                     grp.Key.CostomerUnit,
                                     CarCount = grp.Count(),
                                 };

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryBasicInformationList =await queryBasicInformation.ToListAsync();

            //对基础资料数据按最早到期时间排序，然后根据客户分组只取第一条，达到去重的效果(查询出分组后去重的客户组)
            var queryGroup = queryBasicInformationList.OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());
            var queryGroupList = queryGroup.ToList();

            //循环遍历找出客户信息中最早的下次缴费时间里有空的数据
            foreach (var item in queryGroupList)
            {
                if (item.NextTimePayDate == null)
                {
                    //当最早到期时间为空时，取去除空值后最早的下次缴费时间
                    var queryFirstExpireTime = queryBasicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());
                    //将去除空值后最早的下次缴费时间赋值给下次缴费时间
                    item.NextTimePayDate = queryFirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }
            }

            //基础资料表与分组数据联查，给基础资料数据赋值上车辆数
            var query = (from b in queryGroupList
                         join c in query_CarCount on b.CostomerUnit equals c.CostomerUnit
                         select new IndustryCustomerMessageIndexDto
                         {
                             Id = b.Id,
                             CustomerUnit = c.CostomerUnit,
                             CustomerType = b.CostomerType,
                             FirstSigner = b.FirstSigner,
                             FirstSigningTime = b.FirstSigningTime,
                             BelongingBusiness = b.BelongingBusiness,
                             FirstExpireTime = b.NextTimePayDate,
                             CarCount = c.CarCount,
                         });

            //对客户组query_Group进行条件过滤
            if (filters.StartFirstExpireTime != null)
            {
                query = query.Where(x => x.FirstExpireTime >= filters.StartFirstExpireTime);
            }
            if (filters.EndFirstExpireTime != null)
            {
                query = query.Where(x => x.FirstExpireTime <= filters.EndFirstExpireTime);
            }

            if (filters.State.IsNotBlank())
            {
                if (filters.State == "已到期")
                {
                    query = query.Where(x => x.FirstExpireTime < DateTime.Now || x.FirstExpireTime == null);
                }
                else if (filters.State == "近三个月到期")
                {
                    query = query.Where(x => x.FirstExpireTime < DateTime.Now.AddMonths(3) && x.FirstExpireTime >= DateTime.Now);
                }
                else if (filters.State == "未到期")
                {
                    query = query.Where(x => x.FirstExpireTime >= DateTime.Now.AddMonths(3));
                }
            }

            var queryList = query.Select(x => new IndustryCustomerMessageIndexDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
                MemberShipGroup = x.MemberShipGroup,
                CustomerType = x.CustomerType,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                FirstExpireTime = x.FirstExpireTime,
                CarCount = x.CarCount,
                State = (x.FirstExpireTime < DateTime.Now || x.FirstExpireTime == null) ? "已过期" : x.FirstExpireTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期",
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<IndustryCustomerMessageIndexDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 行业客户信息查看车辆明细
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public List<BasicInformationDto> FindAsync(IndustryCustomerMessageEditFilters filters)
        {
            if (filters.CarType == null)
            {
                filters.CarType = "行业车";
            }

            var query = _context.BasicInformation.Where(x => x.CostomerUnit.Equals(filters.CostomerUnit) && x.CarType == filters.CarType && !x.IsDeleted);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate >= filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate <= filters.EndNextTimePayDate);
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
                CacheNoExistCarNum(filters, query);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (filters.FilterBasicInformationId && !string.IsNullOrWhiteSpace(filters.IndustryCustomerAccountId))
            {
                filters.BasicInformationIdArray = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId.Equals(filters.IndustryCustomerAccountId)).Select(x=>x.BasicinformationId).ToArray();
                if (null != filters.BasicInformationIdArray && !filters.BasicInformationIdArray.Any(x => string.IsNullOrEmpty(x)))
                    query = query.Where(x => !filters.BasicInformationIdArray.Contains(x.Id));
            }
            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "安装费")
            {
                query = from b in query
                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                        where !a.IsDeleted && a.CostomerUnit.Equals(filters.CostomerUnit) && a.PaymentState != "已回款"
                        select b;
            }else if(filters.FeeType == "服务费")
            {
                query = query.Where(x => x.ServiceFee != 0);
            }
            var queryList = query.Select(x => new BasicInformationDto
            {
                CarNum = x.CarNum,
                SelfMadeNumber = x.SelfMadeNumber,
                TerminalID = x.TerminalID,
                NextTimePayDate = x.NextTimePayDate,
                LastPayDate = x.LastPayDate,
                UseState = x.UseState,
                ServiceFee = x.ServiceFee,
                InstallFee = x.InstallFee,
                InstallDate = x.InstallDate,
                MotorCade = x.MotorCade,
                Id = x.Id,
            }).ToList();

            if (filters.sidx.IsNotBlank() && filters.sidx != "carSum")
            {
                if (filters.sord.Equals("asc"))
                {
                    queryList = queryList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryList = queryList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            else
            {
                queryList = queryList.OrderByDescending(x => x.CarNum).ToList();
            }

            if (queryList.Count > 0)
            {
                queryList[0].CarCount = queryList.Count.ToString();
            }

            return queryList;
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="queryList"></param>
        private  void CacheNoExistCarNum(IndustryCustomerMessageEditFilters filters, IQueryable<BasicInformationEntity> query)
        {
            string[] queryCarNumArray =  query.Select(a => a.CarNum.Trim()).ToArray();
            string[] queryCarNum_queryArray =  query.Select(a => a.CarNum_query.Trim()).ToArray();
            string[] carNumArray = queryCarNumArray.Union(queryCarNum_queryArray).ToArray<string>(); //剔除重复项
            string[] differenceCarNumArray = filters.CarNumArray.Except(carNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceCarNumArrayString, options);
        }

        /// <summary>
        /// 查看ID对应的客户名称
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public IndustryCustomerMessageEditDto GetCostomerUnit(IndustryCustomerMessageEditFilters filters)
        {
            if (filters.CarType == null)
            {
                filters.CarType = "行业车";
            }
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == filters.CarType);

            //查询行业客户信息首页传过来的Id的客户名称
            var CostomerUnit = queryBasicInformation.Where(x => x.Id == filters.Id).Select(x=>x.CostomerUnit).FirstOrDefault();

            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "安装费")
            {
                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && b.CostomerUnit.Equals(CostomerUnit) && a.CostomerUnit.Equals(CostomerUnit) && a.PaymentState != "已回款"
                                        select b;
            }
            var CarCount = queryBasicInformation.Where(x => x.CostomerUnit.Equals(CostomerUnit)).Count();

            IndustryCustomerMessageEditDto dto = new()
            {
                CostomerUnit = CostomerUnit,
                CarCount = CarCount,
                FeeType = filters.FeeType,
                CarType=filters.CarType,
            };

            return dto;
        }

        /// <summary>
        /// 获取客户车辆数
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public int GetCustomerVehicleCount(IndustryCustomerMessageEditFilters filters)
        {

            if (!string.IsNullOrWhiteSpace(filters.IndustryCustomerAccountId))
            {
                var queryIndustryCustomerMessageList = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.CostomerUnit.Equals(filters.CostomerUnit) && x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId).ToList();

                filters.CarType = queryIndustryCustomerMessageList.Select(x => x.CarType).FirstOrDefault();

                filters.BasicInformationIdArray = queryIndustryCustomerMessageList.Select(x => x.BasicinformationId).ToArray();
            }

            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CostomerUnit.Equals(filters.CostomerUnit));

            if (null != filters.BasicInformationIdArray && !filters.BasicInformationIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryBasicInformation = queryBasicInformation.Where(x => !filters.BasicInformationIdArray.Contains(x.Id));
            }
            if (null != filters.CarType)
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarType == filters.CarType);
            }

            //如果此次需要回款的是安装费
            if (filters.FeeType == "安装费")
            {
                //查询出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && b.CostomerUnit.Equals(filters.CostomerUnit) && a.CostomerUnit.Equals(filters.CostomerUnit) && a.PaymentState != "已回款"
                                        select b;
            }
            else if (filters.FeeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            var carCount = queryBasicInformation.Count();

            return carCount;
        }

        /// <summary>
        /// 查询全部车辆付款申请信息
        /// </summary>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="feeType">回款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        public async Task<IndustryCustomerMessageAllCarFiledDto> FindAllCar(string costomerUnit, string feeType, string carType)
        {
            if (carType == null)
            {
                carType = "行业车";
            }
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType && x.CostomerUnit == costomerUnit);

            //判断当前客户下的车辆是安装费还是服务费
            if (feeType == "安装费")
            {
                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && a.CostomerUnit.Equals(costomerUnit) && a.PaymentState != "已回款"
                                        select b;
            }
            else if(feeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            var basicInformation = await queryBasicInformation.FirstOrDefaultAsync();

            IndustryCustomerMessageAllCarFiledDto icma = new()
            {
                Id = basicInformation.Id,
                CostomerUnit = basicInformation.CostomerUnit,
                CostomerType = basicInformation.CostomerType,
                CarCount = queryBasicInformation.Count(),
                MemberShipGroup = "",
                CarType = carType,
                ReceivableAmoneySum = feeType == "安装费" ? (await queryBasicInformation.SumAsync(x => x.InstallFee)).Value :(await queryBasicInformation.SumAsync(x => x.ServiceFee)).Value,
            };

            if (carType == "行业车")
            {
                icma.MemberShipGroup = _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerUnit == icma.CostomerUnit).Select(x => x.MemberShipGroup).FirstOrDefault();
            }
            return icma;
        }

        /// <summary>
        /// 查询所选车辆付款申请信息
        /// </summary>
        /// <param name="ids">前端数组</param>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="feeType">回款类型</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        public async Task<IndustryCustomerMessageAllCarFiledDto> FindSelectedCar(string[] ids, string costomerUnit, string feeType, string carType)
        {
            if (carType == null)
            {
                carType = "行业车";
            }
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted &&  x.CostomerUnit.Equals(costomerUnit) && ids.Contains(x.Id) && x.CarType == carType);

            //所选车辆的车牌号字符串
            var CarNum = queryBasicInformation.Select(x=>x.CarNum).Join(",");

            var basicInformation = await queryBasicInformation.FirstOrDefaultAsync();

            IndustryCustomerMessageAllCarFiledDto icma = new()
            {
                Id = basicInformation.Id,
                CostomerUnit = basicInformation.CostomerUnit,
                CostomerType = basicInformation.CostomerType,
                CarCount = queryBasicInformation.Count(),
                SelectedCarMessage = CarNum,
                SelectedIdArray = ids,
                MemberShipGroup = "",
                FeeType = feeType,
                CarType = carType,
                ReceivableAmoneySum = feeType == "安装费" ? (await queryBasicInformation.SumAsync(x => x.InstallFee)).Value : (await queryBasicInformation.SumAsync(x => x.ServiceFee)).Value,
            };

            if (carType == "行业车")
            {
                icma.MemberShipGroup = _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerUnit == icma.CostomerUnit).Select(x => x.MemberShipGroup).FirstOrDefault();
            }

            return icma;
        }

        /// <summary>
        /// 查询付款申请车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<List<IndustryCustomerMessageEditDto>> FindFiledCar(IndustryCustomerMessageEditFilters filters)
        {
            if (filters.CarType == null)
            {
                filters.CarType = "行业车";
            }
            var queryBasicInformation = _context.BasicInformation.Where(x => x.CostomerUnit == filters.CostomerUnit && !x.IsDeleted && x.CarType == filters.CarType);

            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "安装费")
            {
                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && a.CostomerUnit.Equals(filters.CostomerUnit) && a.PaymentState != "已回款"
                                        select new BasicInformationEntity
                                        {
                                            Id = b.Id,
                                            MotorCade = b.MotorCade,
                                            CarNum = b.CarNum,
                                            TerminalID = b.TerminalID,
                                            NextTimePayDate = b.NextTimePayDate,
                                            CostomerUnit = b.CostomerUnit,
                                            SelfMadeNumber = b.SelfMadeNumber,
                                            UseState = b.UseState,
                                            InstallId = a.Id,
                                            CostomerType = b.CostomerType,
                                            FirstSigner = b.FirstSigner,
                                            FirstSigningTime = b.FirstSigningTime,
                                            BelongingBusiness = b.BelongingBusiness,
                                            BelongingBusinessId = b.BelongingBusinessId,
                                            FirstSignerId = b.FirstSignerId,
                                        };
            }
            else if(filters.FeeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            if (filters.SelectedIdArray != null)
            {
                queryBasicInformation = queryBasicInformation.Where(x => filters.SelectedIdArray.Contains(x.Id));
            }

            List<IndustryCustomerMessageEditDto> query = new();

            if (filters.CarType == "行业车")
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => x.CustomerUnit == filters.CostomerUnit && !x.IsDeleted);

                //基础资料表与分组数据联查，给基础资料数据赋值上车辆数
                query = await (from b in queryBasicInformation
                               join c in queryCustomerArchives on b.CostomerUnit equals c.CustomerUnit
                               select new IndustryCustomerMessageEditDto
                               {
                                   Id = b.Id,
                                   MotorCade = b.MotorCade,
                                   CarNum = b.CarNum,
                                   TerminalID = b.TerminalID,
                                   ServiceBeginTime = b.NextTimePayDate,
                                   CostomerUnit = b.CostomerUnit,
                                   CostomerType = c.CustomerType,
                                   FirstSigner = c.FirstSigner,
                                   FirstSigningTime = c.FirstSigningTime,
                                   BelongingBusiness = c.BelongingBusiness,
                                   SelfMadeNumber = b.SelfMadeNumber,
                                   UseState = b.UseState,
                                   BelongingBusinessId = c.BelongingBusinessId,
                                   MemberShipGroup = c.MemberShipGroup,
                                   InstallAccountId = b.InstallId,
                                   FirstSignerId = c.FirstSignerId,
                               }).ToListAsync();
            }
            else if (filters.CarType == "个人车辆")
            {
                query = await (from b in queryBasicInformation
                               select new IndustryCustomerMessageEditDto
                               {
                                   Id = b.Id,
                                   MotorCade = b.MotorCade,
                                   CarNum = b.CarNum,
                                   TerminalID = b.TerminalID,
                                   ServiceBeginTime = b.NextTimePayDate,
                                   CostomerUnit = b.CostomerUnit,
                                   CostomerType = b.CostomerType,
                                   FirstSigner = b.FirstSigner,
                                   FirstSigningTime = b.FirstSigningTime,
                                   BelongingBusiness = b.BelongingBusiness,
                                   SelfMadeNumber = b.SelfMadeNumber,
                                   UseState = b.UseState,
                                   BelongingBusinessId = b.BelongingBusinessId,
                                   MemberShipGroup = "",
                                   InstallAccountId = b.InstallId,
                                   FirstSignerId = b.FirstSignerId,
                               }).ToListAsync();
            }

            var queryList = query.Select(x => new IndustryCustomerMessageEditDto
            {
                Id = x.Id,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ServiceBeginTime = x.ServiceBeginTime,
                ServiceEndTime = x.ServiceBeginTime?.AddYears(1),
                Month = "12",
                Money = 0,
                InstallFee = 0,
                ServiceFee = 0,
                PreferentialMonths = 0,
                PreferentialAmount = 0,
                CostomerUnit = x.CostomerUnit,
                State = (x.ServiceBeginTime < DateTime.Now || x.ServiceBeginTime == null) ? "已过期" : x.ServiceBeginTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期",
                MemberShipGroup = x.MemberShipGroup,
                CostomerType = x.CostomerType,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                SelfMadeNumber = x.SelfMadeNumber,
                BelongingBusinessId = x.BelongingBusinessId,
                InstallAccountId = x.InstallAccountId,
                UseState = x.UseState,
                FirstSignerId = x.FirstSignerId,
                CarType=filters.CarType,

            }).ToList();

            //得到要申请的总车辆数
            var queryCount = queryList.Count;

            //应收金额除于总车辆得到平均每辆车的金额
            var averageMoeny = filters.Money / Convert.ToDecimal(queryCount);

            averageMoeny = averageMoeny < 0 ? 0 : averageMoeny;

            averageMoeny = Math.Floor(averageMoeny);

            //初始化安装费跟服务费
            decimal? serviceFee = 0.00m;
            decimal? installFee = 0.00m;

            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "服务费")
            {
                serviceFee = averageMoeny;
            }
            else
            {
                installFee = averageMoeny;
            }

            //循环给金额赋值
            foreach (var item in queryList)
            {
                item.Money = averageMoeny;
                item.ServiceFee = serviceFee;
                item.InstallFee = installFee;
            }

            //求出平均每辆车的金额后剩下的余数
            var balanceMoeny = Convert.ToDecimal(filters.Money) - (queryCount * averageMoeny);

            //当余数不为零时，需要将余数赋值给最后一辆车上
            if (balanceMoeny > 0)
            {
                //取到集合的最后一个元素
                var lastInt = queryList.Last();

                //给最后一个元素重新赋值
                lastInt.Money = averageMoeny + balanceMoeny;
                if (filters.FeeType == "服务费")
                {
                    lastInt.ServiceFee = serviceFee + balanceMoeny;
                }
                else
                {
                    lastInt.InstallFee = installFee + balanceMoeny;
                }

                //将原来的最后一个元素删除
                queryList.RemoveAt(queryList.Count - 1);

                //将重新赋值的最后一个元素添加到集合里
                queryList.Add(lastInt);
            }

            queryList = queryList.OrderByDescending(x => x.CarNum).ToList();

            return queryList;
        }

        /// <summary>
        /// 查询编辑车辆信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public IndustryCustomerMessageEditDto FindEditCar(IndustryCustomerMessageEditFilters filters)
        {
            var queryBasicInformation = _context.BasicInformation.Where(x => x.CostomerUnit == filters.CostomerUnit && !x.IsDeleted);
            if (filters.SelectedIdArray != null)
            {
                queryBasicInformation = queryBasicInformation.Where(x => filters.SelectedIdArray.Contains(x.Id));
            }
            var query = queryBasicInformation.Select(x => new IndustryCustomerMessageEditDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
            }).ToList();

            var queryGroupBy = query.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            IndustryCustomerMessageEditDto icme = new()
            {
                Id = queryGroupBy.Select(x => x.Id).FirstOrDefault(),
                Money = filters.Money,
                CarCount = filters.CarCount,
                FeeType = filters.FeeType,
                SelectedIdArray = filters.SelectedIdArray,
                CostomerUnit = queryGroupBy.Select(x => x.CostomerUnit).FirstOrDefault()
            };

            return icme;
        }

        /// <summary>
        /// 向数据库存储客户信息数组
        /// </summary>
        /// <param name="customerArray">前端数组</param>
        /// <returns></returns>
        public async Task<bool> StorageCustomerArray(List<IndustryCustomerMessageEntity> customerArray)
        {
            foreach(var item in customerArray)
            {
                //去掉客户名称中的空格、回车、tab以及空行
                item.CostomerUnit = item.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", "");
            }
            _context.IndustryCustomerMessage.AddRange(customerArray);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 添加付款的车辆信息
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        public async Task<List<IndustryCustomerMessageEntity>> AddSelectedCar(IndustryCustomerMessageEditFilters filters, string creator)
        {
            var createDateTime = DateTime.Now;
            List<IndustryCustomerMessageEntity> industryCustomerMessageList = new();
            var carType =await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.IndustryCustomerAccountId == filters.IndustryCustomerAccountId).Select(x => x.CarType).FirstOrDefaultAsync();
            
            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType && x.CostomerUnit == filters.CostomerUnit);
            if (null != filters.BasicInformationIdArray && !filters.BasicInformationIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryBasicInformation = queryBasicInformation.Where(x => filters.BasicInformationIdArray.Contains(x.Id));
            }

            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "安装费")
            {
                //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                queryBasicInformation = from b in queryBasicInformation
                                        join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                                        where !a.IsDeleted && a.CostomerUnit.Equals(filters.CostomerUnit) && a.PaymentState != "已回款"
                                        select new BasicInformationEntity
                                        {
                                            Id = b.Id,
                                            MotorCade = b.MotorCade ?? "",
                                            CarNum = b.CarNum,
                                            TerminalID = b.TerminalID ?? "",
                                            NextTimePayDate = b.NextTimePayDate,
                                            CostomerUnit = b.CostomerUnit,
                                            SelfMadeNumber = b.SelfMadeNumber,
                                            UseState = b.UseState,
                                            InstallId = a.Id,
                                            CostomerType = b.CostomerType,
                                            FirstSigner = b.FirstSigner,
                                            FirstSigningTime = b.FirstSigningTime,
                                            BelongingBusiness = b.BelongingBusiness,
                                            BelongingBusinessId = b.BelongingBusinessId,
                                            FirstSignerId = b.FirstSignerId,
                                        };
            }
            else if(filters.FeeType == "服务费")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
            }

            List<IndustryCustomerMessageEntity> query = new();

            if (carType == "行业车")
            {
                var queryCustomerArchives = _context.CustomerArchives.Where(x => x.CustomerUnit == filters.CostomerUnit && !x.IsDeleted);

                //基础资料表与分组数据联查，给基础资料数据赋值上车辆数
                query = await (from b in queryBasicInformation
                               join c in queryCustomerArchives on b.CostomerUnit equals c.CustomerUnit
                               select new IndustryCustomerMessageEntity
                               {
                                   Id = b.Id,
                                   MotorCade = b.MotorCade,
                                   CarNum = b.CarNum,
                                   TerminalID = b.TerminalID,
                                   ServiceBeginTime = b.NextTimePayDate,
                                   CostomerUnit = b.CostomerUnit,
                                   CostomerType = c.CustomerType,
                                   FirstSigner = c.FirstSigner,
                                   FirstSigningTime = c.FirstSigningTime,
                                   BelongingBusiness = c.BelongingBusiness,
                                   SelfMadeNumber = b.SelfMadeNumber,
                                   UseState = b.UseState,
                                   BelongingBusinessId = c.BelongingBusinessId,
                                   MemberShipGroup = c.MemberShipGroup,
                                   InstallAccountId = b.InstallId,
                                   FirstSignerId = c.FirstSignerId,
                               }).ToListAsync();
            }
            else if(carType == "个人车辆")
            {
                query = await (from b in queryBasicInformation
                               select new IndustryCustomerMessageEntity
                               {
                                   Id = b.Id,
                                   MotorCade = b.MotorCade,
                                   CarNum = b.CarNum,
                                   TerminalID = b.TerminalID,
                                   ServiceBeginTime = b.NextTimePayDate,
                                   CostomerUnit = b.CostomerUnit,
                                   CostomerType = b.CostomerType,
                                   FirstSigner = b.FirstSigner,
                                   FirstSigningTime = b.FirstSigningTime,
                                   BelongingBusiness = b.BelongingBusiness,
                                   SelfMadeNumber = b.SelfMadeNumber,
                                   UseState = b.UseState,
                                   BelongingBusinessId = b.BelongingBusinessId,
                                   MemberShipGroup = "",
                                   InstallAccountId = b.InstallId,
                                   FirstSignerId = b.FirstSignerId,
                               }).ToListAsync();
            }
           
            industryCustomerMessageList = query.Select(x => new IndustryCustomerMessageEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = creator,
                CreateDateTime = createDateTime,
                BasicinformationId = x.Id,
                EntryAuditState = "未入账",
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = filters.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                FeeType = filters.FeeType,
                IndustryCustomerAccountId = filters.IndustryCustomerAccountId,
                BusinessContacts = creator,
                ReceivablesMoney = filters.Money,
                MotorCade = x.MotorCade,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ServiceBeginTime = x.ServiceBeginTime,
                ServiceEndTime = x.ServiceBeginTime?.AddYears(1),
                Month = "12",
                Money = 0,
                InstallFee = 0,
                ServiceFee = 0,
                State = (x.ServiceBeginTime < DateTime.Now || x.ServiceBeginTime == null) ? "已过期" : x.ServiceBeginTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期",
                MemberShipGroup = x.MemberShipGroup,
                CostomerType = x.CostomerType,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                SelfMadeNumber = x.SelfMadeNumber,
                BelongingBusinessId = x.BelongingBusinessId,
                InstallAccountId = x.InstallAccountId,
                UseState = x.UseState,
                FirstSignerId = x.FirstSignerId,
                CarType = carType,
                PreferentialAmount=0,
                PreferentialMonths=0,

            }).ToList();

            var queryCount = industryCustomerMessageList.Count; // 现在新添加的
            // 原有的
            var industryCustomerMessageCount = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted  && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId.Equals(filters.IndustryCustomerAccountId)).CountAsync();
            queryCount += industryCustomerMessageCount; // 现在添加的+原有的

            //应收金额除于总车辆得到平均每辆车的金额
            var averageMoeny = filters.Money / Convert.ToDecimal(queryCount);
            averageMoeny = averageMoeny < 0 ? 0 : averageMoeny;
            averageMoeny = Math.Floor(averageMoeny);

            //初始化安装费跟服务费
            decimal? serviceFee = 0.00m;
            decimal? installFee = 0.00m;

            //判断当前客户下的车辆是安装费还是服务费
            if (filters.FeeType == "服务费")
                serviceFee = averageMoeny;
            else
                installFee = averageMoeny;

            //循环给金额赋值
            foreach (var item in industryCustomerMessageList)
            {
                item.Money = averageMoeny;
                item.ServiceFee = serviceFee;
                item.InstallFee = installFee;
            }

            //求出平均每辆车的金额后剩下的余数
            var balanceMoeny = Convert.ToDecimal(filters.Money) - (queryCount * averageMoeny);

            //当余数不为零时，需要将余数赋值给最后一辆车上
            if (balanceMoeny > 0)
            {
                //取到集合的最后一个元素
                var lastInt = industryCustomerMessageList.Last();

                //给最后一个元素重新赋值
                lastInt.Money = averageMoeny + balanceMoeny;
                if (filters.FeeType == "服务费")
                    lastInt.ServiceFee = serviceFee + balanceMoeny;
                else
                    lastInt.InstallFee = installFee + balanceMoeny;

                //将原来的最后一个元素删除
                industryCustomerMessageList.RemoveAt(industryCustomerMessageList.Count - 1);

                //将重新赋值的最后一个元素添加到集合里
                industryCustomerMessageList.Add(lastInt);
            }

            return  industryCustomerMessageList ;
        }

        /// <summary>
        /// 下载付款申请单
        /// </summary>
        /// <param name="allArray">前端数组</param>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="fileName">导出表格名称</param>
        ///  <param name="industryCustomerAccountId">入账id</param>
        ///  <param name="isDownloadSelfMadeNumber">是否导出自编号</param>
        /// <returns></returns>
        public bool DownloadApplicationForm(List<IndustryCustomerMessageEntity> allArray, string costomerUnit, string fileName,string industryCustomerAccountId, bool isDownloadSelfMadeNumber)
        {
            bool flag = false;
            try
            {
                var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(x => x.CostomerUnit.Equals(costomerUnit) && !x.IsDeleted && x.DataSource == DataSourceType.PC && x.IndustryCustomerAccountId == industryCustomerAccountId );
                if (allArray != null)
                {
                    //前端数组的id数组
                    string[] idArray = new string[allArray.Count()];
                    int i = 0;
                    foreach (var item in allArray)
                    {
                        item.CreateDateTime = DateTime.Now;
                        idArray[i] = item.Id;
                        i += 1;
                    }
                    queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => idArray.Contains(x.BasicinformationId) && x.CarType == allArray[0].CarType);
                }

                var query = queryIndustryCustomerMessage.Select(x => new IndustryCustomerMessageDto
                {
                    CostomerUnit = x.CostomerUnit,
                    FeeType = x.FeeType,
                    Id = x.Id,
                    MotorCade = x.MotorCade,
                    CarNum = x.CarNum,
                    TerminalID = x.TerminalID,
                    ServiceBeginTime = x.ServiceBeginTime,
                    ServiceEndTime = x.ServiceEndTime,
                    Month = x.Month,
                    ServiceFee = x.ServiceFee,
                    InstallFee = x.InstallFee,
                    Money = x.Money,
                    Remarks = x.Remarks,
                    ReceivablesMoney = x.ReceivablesMoney,
                    BusinessContacts = x.BusinessContacts,
                    PreferentialAmount = x.PreferentialAmount,
                    PreferentialMonths = x.PreferentialMonths,
                    SelfMadeNumber = x.SelfMadeNumber,
                });

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("序号", typeof(int));
                dt.Columns.Add("车队", typeof(string));
                dt.Columns.Add("车牌号", typeof(string));
                if (isDownloadSelfMadeNumber)
                {
                    dt.Columns.Add("自编号", typeof(string));
                }
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("服务起始时间", typeof(string));
                dt.Columns.Add("服务截止时间", typeof(string));
                dt.Columns.Add("月份", typeof(string));
                dt.Columns.Add("服务费/年", typeof(string));
                dt.Columns.Add("设备费/年", typeof(string));
                dt.Columns.Add("金额", typeof(string));
                dt.Columns.Add("优惠金额", typeof(string));
                dt.Columns.Add("优惠月份", typeof(string));
                dt.Columns.Add("备注", typeof(string));

                int num = 1;
                foreach (IndustryCustomerMessageDto ve in query)
                {
                    DataRow row = dt.NewRow();
                    row["序号"] = num;
                    row["车队"] = ve.MotorCade;
                    row["车牌号"] = ve.CarNum;
                    if (isDownloadSelfMadeNumber)
                    {
                        row["自编号"] = ve.SelfMadeNumber;
                    }
                    row["车载号"] = ve.TerminalID;
                    row["服务起始时间"] = ve.ServiceBeginTime == null ? "" : Convert.ToDateTime(ve.ServiceBeginTime).ToString("yyyy-MM-dd");
                    row["服务截止时间"] = ve.ServiceEndTime == null ? "" : Convert.ToDateTime(ve.ServiceEndTime).ToString("yyyy-MM-dd");
                    row["月份"] = ve.Month;
                    row["服务费/年"] = String.Format("{0:N2}", ve.ServiceFee); 
                    row["设备费/年"] = String.Format("{0:N2}", ve.InstallFee); 
                    row["金额"] = String.Format("{0:N2}", ve.Money); 
                    row["优惠金额"] = String.Format("{0:N2}", ve.PreferentialAmount); 
                    row["优惠月份"] = String.Format("{0:N2}", ve.PreferentialMonths); 
                    row["备注"] = ve.Remarks;
                    dt.Rows.Add(row);
                    num += 1;
                }
                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;

                var customerUnit = query.ToList()[0].CostomerUnit.ToString();
                var feeType = query.ToList()[0].FeeType.ToString();
                var smallMoney = query.ToList()[0].ReceivablesMoney;
                var bigMoney = ConvertToChinese(smallMoney);
                var businessContacts = query.ToList()[0].BusinessContacts.ToString();

                var sheetName = "";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportPaymentExcel(dt, file, customerUnit, feeType, smallMoney, bigMoney, businessContacts, "", sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【付款申请单导出】" + ex.ToString());
            }
            return flag;
        }

        /// <summary>
        /// 导出车辆明细
        /// </summary>
        /// <param name="costomerUnit">客户全称</param>
        /// <param name="fileName">导出表格名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="feeType">费用类型</param>
        /// <returns></returns>
        public async Task<bool> ExportCarExcal(string costomerUnit, string fileName, string carType, string feeType)
        {
            bool flag = false;
            if(carType == null)
            {
                carType = "行业车";
            }
            try
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => x.CostomerUnit.Equals(costomerUnit) && x.CarType == carType && !x.IsDeleted);

                //判断当前客户下的车辆是安装费还是服务费
                if (feeType == "安装费")
                {
                    queryBasicInformation = from b in queryBasicInformation
                            join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                            where !a.IsDeleted && a.CostomerUnit.Equals(costomerUnit) && a.PaymentState != "已回款"
                            select b;
                }
                else if (feeType == "服务费")
                {
                    queryBasicInformation = queryBasicInformation.Where(x => x.ServiceFee != 0);
                }

                var queryList = await (queryBasicInformation.Select(x => new BasicInformationDto
                {
                    CarNum = x.CarNum,
                    SelfMadeNumber = x.SelfMadeNumber,
                    TerminalID = x.TerminalID,
                    NextTimePayDate = x.NextTimePayDate,
                    LastPayDate = x.LastPayDate,
                    UseState = x.UseState,
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    MotorCade = x.MotorCade,
                })).ToListAsync();

                //标题名称
                string CostomerUnit = queryList.Select(x => x.CostomerUnit).FirstOrDefault();
                string heading = "客户名称：" + CostomerUnit + "，车辆数：" + queryList.Count;

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("序号", typeof(int));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车队", typeof(string));
                dt.Columns.Add("自编号", typeof(string));
                dt.Columns.Add("车载号", typeof(string));
                dt.Columns.Add("下次缴费时间", typeof(string));
                dt.Columns.Add("最后回款时间", typeof(string));
                dt.Columns.Add("使用状态", typeof(string));

                int num = 1;
                foreach (var ve in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["序号"] = num;
                    row["车牌号"] = ve.CarNum;
                    row["车队"] = ve.MotorCade;
                    row["自编号"] = ve.SelfMadeNumber;
                    row["车载号"] = ve.TerminalID;
                    row["下次缴费时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                    row["最后回款时间"] = ve.LastPayDate == null ? "" : Convert.ToDateTime(ve.LastPayDate).ToString("yyyy-MM-dd");
                    row["使用状态"] = ve.UseState;
                    dt.Rows.Add(row);
                    num += 1;
                }
                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;

                var sheetName = "车辆明细";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportExcel(dt, file, heading, sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【车辆明细】" + ex.ToString());
            }
            return flag;
        }

        /// <summary>
        /// 导出付款申请
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="feeType">费用类型</param>
        /// <param name="isDownloadSelfMadeNumber">是否附带自编号</param>
        /// <param name="fileName">导出表格名称</param>
        /// <returns></returns>
        public bool ExportPaymentRequestForm(string[] ids, string costomerUnit, string feeType, bool isDownloadSelfMadeNumber, string fileName)
        {
            bool flag = false;
            try
            {
                var query = _context.BasicInformation.Where(x => x.CostomerUnit == costomerUnit && !x.IsDeleted);
                if (ids != null && ids.Length > 0 && ids[0] != null)
                {
                    query = query.Where(x => ids.Contains(x.Id));
                }
               
                //判断当前客户下的车辆是安装费还是服务费
                if (feeType == "安装费")
                {
                    //如果是安装费就将新装挂帐表跟基础表联查，目的是为了过滤出基础资料表跟新装挂账表里都存在的车辆
                    query = from b in query
                            join a in _context.InstallAccount on b.Id equals a.BasicInformationId
                            where !a.IsDeleted && a.CostomerUnit.Equals(costomerUnit) && a.PaymentState != "已回款"
                            select b;
                }
                else if (feeType == "服务费")
                {
                    query = query.Where(x => x.ServiceFee != 0);
                }

                var queryList = query.Select(x => new BasicInformationDto
                {
                    CostomerUnit = x.CostomerUnit,
                    Id = x.Id,
                    CarNum = x.CarNum,
                    TerminalID = x.TerminalID,
                    NextTimePayDate = x.NextTimePayDate,
                    InstallDate = x.InstallDate,
                    ServiceFee = x.ServiceFee,
                    InstallFee = x.InstallFee,
                    BelongingBusiness = x.BelongingBusiness,
                    SelfMadeNumber = x.SelfMadeNumber,
                    MotorCade = x.MotorCade,
                }).ToList();

                //添加Excel列头
                DataTable dt = new();
                dt.Columns.Add("序号", typeof(int));
                dt.Columns.Add("车牌号", typeof(string));
                dt.Columns.Add("车队", typeof(string));
                if (isDownloadSelfMadeNumber)
                {
                    dt.Columns.Add("自编号", typeof(string));
                }
                dt.Columns.Add("车载号", typeof(string));
                if (feeType == "服务费")
                {
                    dt.Columns.Add("服务起始时间", typeof(string));
                    dt.Columns.Add("服务截止时间", typeof(string));
                    dt.Columns.Add("服务费/年", typeof(string));
                }
                else if (feeType == "安装费")
                {
                    dt.Columns.Add("安装时间", typeof(string));
                    dt.Columns.Add("服务截止时间", typeof(string));
                    dt.Columns.Add("设备费/年", typeof(string));
                }
                dt.Columns.Add("备注", typeof(string));

                int num = 1;
                foreach (var ve in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["序号"] = num;
                    row["车队"] = ve.MotorCade;
                    row["车牌号"] = ve.CarNum;
                    if (isDownloadSelfMadeNumber)
                    {
                        row["自编号"] = ve.SelfMadeNumber;
                    }
                    row["车载号"] = ve.TerminalID;
                    if (feeType == "服务费")
                    {
                        row["服务起始时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                        row["服务截止时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate?.AddYears(1)).ToString("yyyy-MM-dd");
                        row["服务费/年"] = String.Format("{0:N2}", ve.ServiceFee);
                    }else if(feeType == "安装费")
                    {
                        row["安装时间"] = ve.InstallDate == null ? "" : Convert.ToDateTime(ve.InstallDate).ToString("yyyy-MM-dd");
                        row["服务截止时间"] = ve.NextTimePayDate == null ? "" : Convert.ToDateTime(ve.NextTimePayDate).ToString("yyyy-MM-dd");
                        row["设备费/年"] = String.Format("{0:N2}", ve.InstallFee);
                    }
                    row["备注"] = "";

                    dt.Rows.Add(row);
                    num += 1;
                }
                //IO文件流
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName;

                var customerUnit = query.ToList()[0].CostomerUnit.ToString();
                var smallMoney = (feeType == "服务费"? queryList.Sum(x => x.ServiceFee): queryList.Sum(x => x.InstallFee)).Value;
                var bigMoney = ConvertToChinese(smallMoney);
                var businessContacts = queryList.Select(x => x.BelongingBusiness).FirstOrDefault();

                var sheetName = "";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                flag = EPPlusExcelExportHelper.ExportPaymentRequestExcel(dt, file, customerUnit, feeType, smallMoney, bigMoney, businessContacts, "", sheetName, false, null);
            }
            catch (Exception ex)
            {
                flag = false;
                log.Error("【付款申请单导出】" + ex.ToString());
            }
            return flag;
        }

        /// <summary>
        /// 查询该客户下是否已经存在申请单
        /// </summary>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <returns></returns>
        public bool GetExistRequestList(string costomerUnit,string carType)
        {
            var query = _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.DataSource == DataSourceType.PC && x.CostomerUnit == costomerUnit && x.CarType== carType && x.EntryAuditState != "已审核").ToList();

            return query.Count > 0 ? false : true;
        }

        /// <summary>
        /// 将金额转化为大写
        /// </summary>
        /// <param name="money">金额小写</param>
        /// <returns></returns>
        public static string ConvertToChinese(decimal money)
        {
            money = Math.Round(money, 2);//四舍五入到两位小数，即分
            string[] n = { "零", "壹", "贰", "叁", "肆", "伍", "陆", "柒", "捌", "玖" };
            //数字转大写
            string[] d = { "", "分", "角", "元", "拾", "佰", "仟", "万", "拾", "佰", "仟", "亿" };
            //不同位置的数字要加单位
            List<string> needReplace = new List<string> { "零拾", "零佰", "零仟", "零万", "零亿", "亿万", "零元", "零零", "零角", "零分" };
            List<string> afterReplace = new List<string> { "零", "零", "零", "万", "亿", "亿", "元", "零", "", "" };//特殊情况用replace剔除
            string e = money % 1 == 0 ? "整" : "";//金额是整数要加一个“整”结尾
            string re = "";
            Int64 a = (Int64)(money * 100);
            int k = 1;
            while (a != 0)
            {//初步转换为大写+单位
                re = n[a % 10] + d[k] + re;
                a = a / 10;
                k = k < 11 ? k + 1 : 4;
            }
            string need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            while (need != null)
            {
                int i = needReplace.IndexOf(need);
                re = re.Replace(needReplace[i], afterReplace[i]);
                need = needReplace.Where(tb => re.Contains(tb)).FirstOrDefault<string>();
            }//循环排除特殊情况
            re = re == "" ? "" : re + e;
            return re;
        }
    }
}

