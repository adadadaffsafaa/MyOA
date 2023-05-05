using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.Cost;
using JC.Core.Models;
using JC.Core.Models.Customer;
using Microsoft.EntityFrameworkCore;
using NPOI.OpenXmlFormats.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static log4net.Appender.RollingFileAppender;

namespace JC.Core.Services.AppServices.Api.Cost
{
    public class CostService : ICostService
    {
        private readonly MySQLContext _context;

        public CostService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetLastThreeMonthsInstallUnCollectedCarCountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int count = 0; //近三月未回安装费的车辆数

            List<InstallAccountEntity> installAccountList = new();

            installAccountList = await GetLastThreeMonthsInstallAccountListAsync(dateStr, belongingBusinessIdArray, installAccountList);

            if (installAccountList.Count > 0)
                count = installAccountList.Count;

            return count;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetLastThreeMonthsInstallUnCollectedAmountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? amount = 0;//近三月未安装未回款总金额

            List<InstallAccountEntity> installAccountList = new();

            installAccountList = await GetLastThreeMonthsInstallAccountListAsync(dateStr, belongingBusinessIdArray, installAccountList);

            if (installAccountList.Count > 0)
                amount = installAccountList.Sum(x => x.NotReceivedAmount);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款数据
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="installAccountList">初始化新装挂账列表</param>
        /// <returns></returns>
        private async Task<List<InstallAccountEntity>> GetLastThreeMonthsInstallAccountListAsync(string dateStr, string[] belongingBusinessIdArray, List<InstallAccountEntity> installAccountList)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var endDate = DateTime.Parse(dateStr);

                var startDate = endDate.AddMonths(-3);

                installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.InstallDate >= startDate && x.InstallDate < endDate).ToListAsync();
            }

            return installAccountList;
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetMoreThanThreeMonthsInstallUnCollectedCarCountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int count = 0; //超三月未回安转费的车辆数

            List<InstallAccountEntity> installAccountList = new();

            installAccountList = await GetMoreThanThreeMonthsInstallAccountListAsync(dateStr, belongingBusinessIdArray, installAccountList);

            if (installAccountList.Count > 0)
                count = installAccountList.Count;

            return count;
        }

        /// <summary>
        /// 选定月份超过三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsInstallUnCollectedAmountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? amount = 0;//超过三月的安装未回款总额

            List<InstallAccountEntity> installAccountList = new();

            installAccountList = await GetMoreThanThreeMonthsInstallAccountListAsync(dateStr, belongingBusinessIdArray, installAccountList);

            if (installAccountList.Count > 0)
                amount = installAccountList.Sum(x => x.NotReceivedAmount);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款数据
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="installAccountList">初始化新装挂账列表</param>
        /// <returns></returns>
        private async Task<List<InstallAccountEntity>> GetMoreThanThreeMonthsInstallAccountListAsync(string dateStr, string[] belongingBusinessIdArray, List<InstallAccountEntity> installAccountList)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(-3);

                installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.InstallDate < dateTime).ToListAsync();
            }

            return installAccountList;
        }

        /// <summary>
        /// 获取选定月份服务费到期客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetThisMonthCustomerCountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int count = 0; //该月到期的客户数

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetThisMonthBasicInformationListAsync(dateStr, belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                count = basicInformationList.GroupBy(x => x.CostomerUnit).Count();

            return count;
        }

        /// <summary>
        /// 获取选定月份服务费到期总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetThisMonthServiceFeeAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? amount = 0; //本月到期服务费总金额

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetThisMonthBasicInformationListAsync(dateStr, belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                amount = basicInformationList.Sum(x => x.ServiceFee);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取选定月份基础资料数据
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="basicInformationList">初始化基础信息列表</param>
        /// <returns></returns>
        private async Task<List<BasicInformationEntity>> GetThisMonthBasicInformationListAsync(string dateStr, string[] belongingBusinessIdArray, List<BasicInformationEntity> basicInformationList)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(dateStr);

                var endDate = startDate.AddMonths(1);

                basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate).ToListAsync();
            }

            return basicInformationList;
        }

        /// <summary>
        /// 获取选定月份近三月内服务费到期客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetLastThreeMonthsCustomerCountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int count = 0; //拥有差三月服务费到期车辆的客户数

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetLastThreeMonthsBasicInformationListAsync(dateStr, belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                count = basicInformationList.GroupBy(x => x.CostomerUnit).Count();

            return count;
        }

        /// <summary>
        /// 获取选定月份近三月内到期服务费总额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetLastThreeMonthsServiceFeeAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? amount = 0; //三月内到期的应收服务费总数

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetLastThreeMonthsBasicInformationListAsync(dateStr, belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                amount = basicInformationList.Sum(x => x.ServiceFee);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取选定月份近三月内基础资料数据
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="basicInformationList">初始化基础信息列表</param>
        /// <returns></returns>
        private async Task<List<BasicInformationEntity>> GetLastThreeMonthsBasicInformationListAsync(string dateStr, string[] belongingBusinessIdArray, List<BasicInformationEntity> basicInformationList)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(dateStr);

                var endDate = startDate.AddMonths(3);

                basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate).ToListAsync();
            }

            return basicInformationList;
        }

        /// <summary>
        /// 获取当前服务费已到期的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetExpireCustomerCountAsync(string[] belongingBusinessIdArray)
        {
            int count = 0; //服务费超期总客户数

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetExpireBasicInformationListAsync(belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                count = basicInformationList.GroupBy(x => x.CostomerUnit).Count();

            return count;
        }

        /// <summary>
        /// 获取当前服务费已到期的总金额
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetExpireServiceFeeAsync(string[] belongingBusinessIdArray)
        {
            decimal? amount = 0; //服务费超期总金额

            List<BasicInformationEntity> basicInformationList = new();

            basicInformationList = await GetExpireBasicInformationListAsync(belongingBusinessIdArray, basicInformationList);

            if (basicInformationList.Count > 0)
                amount = basicInformationList.Sum(x => x.ServiceFee);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取服务费已到期的基础资料数据
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="basicInformationList">初始化基础信息列表</param>
        /// <returns></returns>
        private async Task<List<BasicInformationEntity>> GetExpireBasicInformationListAsync(string[] belongingBusinessIdArray, List<BasicInformationEntity> basicInformationList)
        {
            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

                basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate < currentDate).ToListAsync();
            }

            return basicInformationList;
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的入账总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetRecordedAmountAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);
            
            decimal? amount = await _context.RecordEntryFoundation.Where(it =>belongingBusinessIdArray.Contains(it.BelongingBusinessId) && it.EntryDate >= startDate && it.EntryDate < endDate).SumAsync(x=>x.EntryAmount);

            return amount == null ? 0 : (decimal)amount;
        }

        /// <summary>
        /// 获取登录用户所属小组名下各业务员该月的入账金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<List<RecordEntryFoundationDto>> GetbelongingBusinessIdRecordedAmountListAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            List<RecordEntryFoundationDto> recordEntryFoundationList = new(); 

            //行业入账
            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(it => belongingBusinessIdArray.Contains(it.BelongingBusinessId) && it.CarType == "行业车" && it.EntryDate >= startDate && it.EntryDate < endDate).ToListAsync();
            
            var queryUsersList = await _context.Users.Where(x => !x.IsDeleted).ToListAsync();
            
            //个人货车入账
            var queryPersonalRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(item => belongingBusinessIdArray.Contains(item.BelongingBusinessId) && item.CarType == "个人车辆" && item.EntryDate >= startDate && item.EntryDate < endDate).ToListAsync();
            
            foreach (var item in belongingBusinessIdArray)
            {
                var queryRecordEntryFoundation = queryRecordEntryFoundationList.Where(x => x.BelongingBusinessId == item);
                var queryPersonalRecordEntryFoundation = queryPersonalRecordEntryFoundationList.Where(x => x.BelongingBusinessId == item);

                RecordEntryFoundationDto recordEntryFoundationDto = new();
                recordEntryFoundationDto.BelongingBusinessId = item;
                recordEntryFoundationDto.BelongingBusinessName = queryUsersList.Where(x => x.Id == item).FirstOrDefault().RealName;

                if (queryRecordEntryFoundation.ToList().Count > 0)
                {
                    decimal? entryAmount = queryRecordEntryFoundation.Sum(x => x.EntryAmount);
                    recordEntryFoundationDto.EntryAmount = (entryAmount == null ? 0 : (decimal)entryAmount);
                }
                else
                {
                    recordEntryFoundationDto.EntryAmount = 0 ;
                }

                if (queryPersonalRecordEntryFoundation.ToList().Count > 0)
                {
                    decimal? personalEntryAmount = queryPersonalRecordEntryFoundation.Sum(x => x.EntryAmount);
                    recordEntryFoundationDto.PersonalEntryAmount = (personalEntryAmount == null ? 0 : (decimal)personalEntryAmount);
                }
                else
                {
                    recordEntryFoundationDto.PersonalEntryAmount = 0;
                }

                recordEntryFoundationList.Add(recordEntryFoundationDto);

            }

            return recordEntryFoundationList;
        }


        /// <summary>
        /// 获取用户该月的行业入账客户列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetbelongingBusinessIdRecordedCustomerListAsync(string dateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            //查询入账记录查询基础数据
            var queryRecordEntryFoundationList =await _context.RecordEntryFoundation.Where(it =>it.BelongingBusinessId == belongingBusinessId && it.CarType == "行业车" && it.EntryDate >= startDate && it.EntryDate < endDate).ToListAsync();
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryRecordEntryFoundationList = queryRecordEntryFoundationList.Where(x => x.CostomerUnit.Contains(searchValue)).ToList();
            }

            //查询入账记录查询行业表数据
            var queryRecordEntryIndustryList =await _context.RecordEntryIndustry.Where(x=>x.BelongingBusinessId == belongingBusinessId).ToListAsync();

            //对过滤后的数据进行分组，得到入账总金额
            var queryEntryAmounts = from r in queryRecordEntryFoundationList
                                    group r by new { r.CostomerUnit, r.CostType, r.IndustryCustomerAccountId } into grp
                                    select new
                                    {
                                        grp.Key.IndustryCustomerAccountId,
                                        grp.Key.CostType,
                                        grp.Key.CostomerUnit,
                                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                                    };

            var queryFromList = from a in queryRecordEntryIndustryList
                        from r in queryEntryAmounts 
                        where a.CostomerUnit ==r.CostomerUnit && a.IndustryCustomerAccountId == r.IndustryCustomerAccountId && a.CostType == r.CostType 
                        select new
                        {
                            a.CostomerUnit,
                            a.CarSum,
                            a.IndustryCustomerAccountId,
                            a.CostType,
                            r.EntryAmounts,
                        };

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            //分页
            var queryList = queryFromList.Select(x => new RecordEntryIndustryDto
            {
                CostomerUnit = x.CostomerUnit,
                EntryAmounts = x.EntryAmounts,
                CarSum = x.CarSum,
                IndustryCustomerAccountId = x.IndustryCustomerAccountId,
                CostType =x.CostType,
            }).Skip(skip).Take(pageSize).ToList();

            foreach(var item in queryList)
            {
                var entryCarNumList = queryRecordEntryFoundationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).ToList();
                item.EntryCarNum = entryCarNumList.GroupBy(a => new { a.CarNum }).Select(b => b.First()).Count().ToString();

                var queryRecordEntryFoundation = queryRecordEntryFoundationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).FirstOrDefault();
                if(queryRecordEntryFoundation != null)
                {
                    item.EntryDateStr = queryRecordEntryFoundation.EntryDate.Value.ToString("yyyy-MM-dd");
                    item.EntryBusiness = queryRecordEntryFoundation.EntryBusiness;
                    item.EntryType = queryRecordEntryFoundation.EntryType;
                }
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = queryFromList.Count(),
                page = pageIndex,
                pagesize = pageSize
            };

        }

        /// <summary>
        /// 获取用户该月的个人货车入账客户列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryVehicleDto>> GetbelongingBusinessIdPersonalRecordedCustomerListAsync(string dateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            //个人货车入账
            var queryPersonalRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(item => belongingBusinessId==item.BelongingBusinessId && item.CarType == "个人车辆" && item.EntryDate >= startDate && item.EntryDate < endDate).ToListAsync();
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryPersonalRecordEntryFoundationList = queryPersonalRecordEntryFoundationList.Where(x => x.CostomerUnit.Contains(searchValue)).ToList();
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            //分页
            var queryList = queryPersonalRecordEntryFoundationList.Select(x => new RecordEntryVehicleDto
            {
                Id=x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryAmount = x.EntryAmount,
                CarNum=x.CarNum,
                CostType = x.CostType,
                EntryDateStr =x.EntryDate.Value.ToString("yyyy-MM-dd"),
                EntryType=x.EntryType,
            }).Skip(skip).Take(pageSize).ToList();

            return new PagedResult<RecordEntryVehicleDto>
            {
                rows = queryList,
                records = queryPersonalRecordEntryFoundationList.Count(),
                page = pageIndex,
                pagesize = pageSize
            };
        }

            /// <summary>
            /// 获取客户该批次的车辆明细列表
            /// </summary>
            /// <param name="industryCustomerAccountId">入账id</param>
            /// <param name="costomerUnit">客户名称</param>
            /// <param name="costType">费用类型</param>
            /// <param name="dateStr">日期字符串</param>
            /// <param name="pageIndex">当前页数</param>
            /// <param name="pageSize">每页显示数据量</param>
            /// <returns></returns>
            public async Task<PagedResult<RecordEntryDetailedDto>> GetRecordedCustomerDetailedListAsync(string industryCustomerAccountId, string costomerUnit, string costType,string dateStr, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            industryCustomerAccountId = ( industryCustomerAccountId == "null" ? null : industryCustomerAccountId);

            var queryRecordEntryFoundationList = _context.RecordEntryFoundation.Where(item => item.CostomerUnit == costomerUnit && item.IndustryCustomerAccountId == industryCustomerAccountId && item.CostType == costType && item.CarType == "行业车" && item.EntryDate >= startDate && item.EntryDate < endDate);

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            var queryList = await queryRecordEntryFoundationList.Select(x => new RecordEntryDetailedDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                NextTimePayDateStr = x.NextTimePayDate.Value.ToString("yyyy-MM-dd"),
                EntryDateStr = x.EntryDate.Value.ToString("yyyy-MM-dd"),
                EntryBusiness = x.EntryBusiness,
                EntryAmount = x.EntryAmount,
            }).Skip(skip).Take(pageSize).ToListAsync();

            return new PagedResult<RecordEntryDetailedDto>
            {
                rows = queryList,
                records = queryRecordEntryFoundationList.Count(),
                page = pageIndex,
                pagesize = pageSize
            };
        }
        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期客户数和安装未回款车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string[] belongingBusinessIdArray)
        {
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate < currentDate).ToListAsync();

            var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.InstallDate < currentDate).ToListAsync();

            var usersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            List<AppCarCostInformationDto> appCarCostInformationList = new();

            foreach (var belongingBusinessId in belongingBusinessIdArray)
            {
                var costomerUnitCount = basicInformationList.Where(x => x.BelongingBusinessId == belongingBusinessId).ToList().GroupBy(x => x.CostomerUnit).Select(x => x.First()).Count().ToString();
                var installCount = installAccountList.Where(x => x.BelongingBusinessId == belongingBusinessId).Count().ToString();
                var serviceFeeAmount = basicInformationList.Where(x => x.BelongingBusinessId == belongingBusinessId).Sum(x => x.ServiceFee).ToString();
                var installFeeAmount = installAccountList.Where(x => x.BelongingBusinessId == belongingBusinessId).Sum(x => x.NotReceivedAmount).ToString();
                var belongingBusiness = usersList.FirstOrDefault(x => x.Id == belongingBusinessId)?.RealName;

                AppCarCostInformationDto appCarCostInformationDto = new()
                {
                    ServiceFeeExpireCostomerUnitCount = costomerUnitCount,
                    InstallFeeExpireCarCount = installCount,
                    ServiceFeeExpireAmount = serviceFeeAmount,
                    InstallFeeExpireAmount = installFeeAmount,
                    BelongingBusiness = belongingBusiness,
                    BelongingBusinessId = belongingBusinessId,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该业务员所有的服务费超期数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeDataByBelongingBusinessIdAsync(string belongingBusinessId, int pageIndex, int pageSize)
        {
            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && belongingBusinessId.Equals(x.BelongingBusinessId) && x.NextTimePayDate < currentDate).OrderBy(x => x.CostomerUnit);

            appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                CostType = "服务费",
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return appCarCostInformationSelect;
        }

        /// <summary>
        /// 获取该业务员所有的安装费超期数据
        /// </summary>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireInstallFeeDataByBelongingBusinessIdAsync(string belongingBusinessId, int pageIndex, int pageSize)
        {
            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var installAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && belongingBusinessId.Equals(x.BelongingBusinessId) && x.InstallDate < currentDate);

            appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                CostType = "安装费",
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return appCarCostInformationSelect;
        }

        /// <summary>
        /// 获取该业务员所属小组成员的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateType">时间类型（近三月、超三月、本月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationListAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string dateType, string searchValue, int pageIndex, int pageSize)
        {
            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            if (costType == "服务费")
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (dateType == "本月")
                {
                    queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
                }
                else if (dateType == "近三月")
                {
                    endDate = startDate.AddMonths(3);
                    queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
                }
                else if (dateType == "已到期")
                {
                    var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                    queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
                }

                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));
                }

                appCarCostInformationSelect = await queryBasicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    CostType = "服务费",
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                }).PagingAsync(pageIndex, pageSize);
            }
            else if (costType == "安装费")
            {
                var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (dateType == "近三月")
                {
                    endDate = DateTime.Parse(dateStr);
                    startDate = endDate.AddMonths(-3);
                    queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate >= startDate && x.InstallDate < endDate);
                }
                else if (dateType == "超三月")
                {
                    var dateTime = DateTime.Parse(dateStr).AddMonths(-3);
                    queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < dateTime);
                }

                if (!string.IsNullOrEmpty(searchValue))
                {
                    queryInstallAccount = queryInstallAccount.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));
                }

                appCarCostInformationSelect = await queryInstallAccount.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    CostType = "安装费",
                    NextTimePayDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"), //用NextTimePayDate来接收InstallDate，方便前端处理数据
                }).PagingAsync(pageIndex, pageSize);
            }

            return appCarCostInformationSelect;
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationInThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string carNum, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            if (costType == "服务费")
            {
                var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(carNum))
                {
                    basicInformation = basicInformation.Where(x => x.CarNum == carNum);
                }

                count = basicInformation.Count();

                appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                }).PagingAsync(pageIndex, pageSize);
            }
            else if (costType == "安装费")
            {
                var installAccount = _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(carNum))
                {
                    installAccount = installAccount.Where(x => x.CarNum == carNum);
                }

                count = installAccount.Count();

                appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                }).PagingAsync(pageIndex, pageSize);
            }

                return new PagedResult<AppCarCostInformationDto>
                {
                    rows = appCarCostInformationSelect.rows,
                    records = count,
                    page = pageIndex,
                    pagesize = pageSize,
                };
        }

        /// <summary>
        /// 根据Id获取基础资料数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetBasicInformationByIdAsync(string id)
        {
            var appCarCostInformationDto = new AppCarCostInformationDto();

            var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (basicInformation != null)
            {
                appCarCostInformationDto.CarNum = basicInformation.CarNum;
                appCarCostInformationDto.CostomerUnit = basicInformation.CostomerUnit;
                appCarCostInformationDto.CarType = basicInformation.CarType;
                appCarCostInformationDto.InstallationMode = basicInformation.InstallationMode;
                appCarCostInformationDto.CostomerType = basicInformation.CostomerType;
                appCarCostInformationDto.SimId = basicInformation.SimID;
                appCarCostInformationDto.TerminalID = basicInformation.TerminalID;
                appCarCostInformationDto.MotorCade = basicInformation.MotorCade;
                appCarCostInformationDto.InstallDate = Convert.ToDateTime(basicInformation.InstallDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.Business = basicInformation.Business;
                appCarCostInformationDto.EntryBusiness = basicInformation.EntryBusiness;
                appCarCostInformationDto.BelongingBusiness = basicInformation.BelongingBusiness;
                appCarCostInformationDto.FirstSigner = basicInformation.FirstSigner;
                appCarCostInformationDto.FirstSigningTime = Convert.ToDateTime(basicInformation.FirstSigningTime).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ServiceFee = basicInformation.ServiceFee.ToString();
                appCarCostInformationDto.ServiceFeeUnit = basicInformation.ServiceFeeUnit;
                appCarCostInformationDto.InstallFee = basicInformation.InstallFee.ToString();
                appCarCostInformationDto.ReceivedAmount = "0";
                appCarCostInformationDto.NotReceivedAmount = basicInformation.ServiceFee.ToString();
                appCarCostInformationDto.NextTimePayDate = Convert.ToDateTime(basicInformation.NextTimePayDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ContactMode = basicInformation.ContactMode;
            }

            return appCarCostInformationDto;
        }

        /// <summary>
        /// 根据Id获取新装挂账数据
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetInstallAccountByIdAsync(string id)
        {
            var appCarCostInformationDto = new AppCarCostInformationDto();

            var installAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (installAccount != null)
            {
                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == installAccount.BasicInformationId);
                appCarCostInformationDto.CarNum = installAccount.CarNum;
                appCarCostInformationDto.CostomerUnit = installAccount.CostomerUnit;
                appCarCostInformationDto.CarType = basicInformation.CarType;
                appCarCostInformationDto.InstallationMode = basicInformation.InstallationMode;
                appCarCostInformationDto.CostomerType = basicInformation.CostomerType;
                appCarCostInformationDto.SimId = basicInformation.SimID;
                appCarCostInformationDto.TerminalID = installAccount.TerminalID;
                appCarCostInformationDto.MotorCade = installAccount.MotorCade;
                appCarCostInformationDto.InstallDate = installAccount.InstallDate == null ? "" : Convert.ToDateTime(installAccount.InstallDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.Business = installAccount.Business;
                appCarCostInformationDto.EntryBusiness = installAccount.EntryBusiness;
                appCarCostInformationDto.BelongingBusiness = installAccount.BelongingBusiness;
                appCarCostInformationDto.FirstSigner = installAccount.FirstSigner;
                appCarCostInformationDto.FirstSigningTime = installAccount.FirstSigningTime == null ? "" : Convert.ToDateTime(installAccount.FirstSigningTime).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ServiceFee = installAccount.ServiceFee.ToString();
                appCarCostInformationDto.ServiceFeeUnit = basicInformation.ServiceFeeUnit;
                appCarCostInformationDto.InstallFee = installAccount.InstallFee.ToString();
                appCarCostInformationDto.ReceivedAmount = installAccount.ReceivedAmount.ToString();
                appCarCostInformationDto.NotReceivedAmount = installAccount.NotReceivedAmount.ToString();
                appCarCostInformationDto.NextTimePayDate = basicInformation.NextTimePayDate == null ? "" : Convert.ToDateTime(basicInformation.NextTimePayDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ContactMode = basicInformation.ContactMode;
            }

            return appCarCostInformationDto;
        }

        /// <summary>
        /// 获取该业务员小组的服务费车辆信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetServiceFeeBasicInformationByCustomerUnitAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string searchValue, int pageIndex, int pageSize)
        {
            var count = 0;

            IEnumerable<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车");
            
            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            else if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));
            }

            if (dateType == "本月")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
            }
            else if (dateType == "近三月")
            {
                endDate = startDate.AddMonths(3);
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
            }
            else if (dateType == "已到期")
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }
            else
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }

            var basicInformationList = await queryBasicInformation.ToListAsync();

            var basicInformation = basicInformationList.OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in basicInformation)
            {
                if (item.BelongingBusiness == null)
                {
                    item.BelongingBusiness = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.BelongingBusiness != null).Select(x=>x.BelongingBusiness).FirstOrDefault();
                }
            }

            count = basicInformation.Count();

            appCarCostInformationSelect = basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                BelongingBusinessId = x.BelongingBusinessId,
                BelongingBusiness = x.BelongingBusiness,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                CarCount = basicInformationList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationByCustomerUnitAsync(string dateStr, string costomerUnit, string belongingBusinessId, string dateType, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(dateStr);

            var endDate = startDate.AddMonths(1);

            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);
            
            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }

            if (dateType == "本月")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
            }
            else if (dateType == "近三月")
            {
                endDate = startDate.AddMonths(3);
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= startDate && x.NextTimePayDate < endDate);
            }
            else if (dateType == "已到期")
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }
            else
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }

            count = queryBasicInformation.Count();

            queryBasicInformation = queryBasicInformation.OrderBy(x => x.NextTimePayDate);

            appCarCostInformationSelect = await queryBasicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                ServiceFee = x.ServiceFee.ToString(),
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationByCustomerUnitAsync(string costomerUnit, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网" && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).OrderBy(x=>x.NextTimePayDate);

            count = basicInformation.Count();

            appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                ServiceFee = x.ServiceFee.ToString(),
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该业务员小组的安装费车辆挂账信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetInstallFeeInstallAccountByCustomerUnitAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string costomerUnit, int pageIndex, int pageSize)
        {
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款");

            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            else if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (!string.IsNullOrEmpty(costomerUnit))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.CostomerUnit.Contains(costomerUnit));
            }

            if (dateType == "近三月")
            {
                var endDate = DateTime.Parse(dateStr);
                var startDate = endDate.AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate >= startDate && x.InstallDate < endDate);
            }
            else if (dateType == "超三月")
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < dateTime);
            }
            else
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < currentDate);
            }

            var installAccountList = await queryInstallAccount.ToListAsync();

            var installAccount = installAccountList.OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in installAccount)
            {
                if (item.BelongingBusiness == null)
                {
                    item.BelongingBusiness = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.BelongingBusiness != null).Select(x => x.BelongingBusiness).FirstOrDefault();
                }
                if (item.InstallDate == null)
                {
                    item.InstallDate = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.InstallDate != null).Select(x => x.InstallDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                BelongingBusinessId = x.BelongingBusinessId,
                BelongingBusiness = x.BelongingBusiness,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                CarCount = installAccountList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下未回款挂账明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInstallAccountByCustomerUnitAsync(string dateStr, string costomerUnit, string belongingBusinessId, string dateType, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit);

            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }

            if (dateType == "近三月")
            {
                var endDate = DateTime.Parse(dateStr);
                var startDate = endDate.AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate >= startDate && x.InstallDate < endDate);
            }
            else if (dateType == "超三月")
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < dateTime);
            }
            else
            {
                var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < currentDate);
            }

            count = queryInstallAccount.Count();

            queryInstallAccount = queryInstallAccount.OrderBy(x => x.InstallDate);

            appCarCostInformationSelect = await queryInstallAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                NotReceivedAmount = x.NotReceivedAmount.ToString(),
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取车辆数据
        /// </summary>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetVehicleListAsync(string searchValue, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = new();

            if (!string.IsNullOrEmpty(searchValue))
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarNum == searchValue);

                count = queryBasicInformation.Count();

                appCarCostInformationSelect = await queryBasicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                }).PagingAsync(pageIndex, pageSize);
            }

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取近三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            var installAccount = _context.InstallAccount.Where(x => x.InstallDate >= startTime && x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                installAccount = installAccount.Where(x => x.CarNum == carNum);
            }

            var appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取超三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            var installAccount = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                installAccount = installAccount.Where(x => x.CarNum == carNum);
            }

            var appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取本月服务费超期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && x.NextTimePayDate >= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformation = basicInformation.Where(x => x.CarNum == carNum);
            }

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = selectTimes.AddMonths(3);

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformation = basicInformation.Where(x => x.CarNum == carNum);
            }

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationAsync(string[] belongingBusinessIdArray, string carNum, int pageIndex, int pageSize)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformation = basicInformation.Where(x => x.CarNum == carNum);
            }

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CostomerUnit = x.CostomerUnit,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取选定日期安装未回款近三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate >= startTime && x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                installAccountEntities = installAccountEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var installAccountList = await installAccountEntities.ToListAsync();

            var installAccount = installAccountList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in installAccount)
            {
                if (item.InstallDate == null)
                {
                    var FirstExpireTime = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.InstallDate != null).OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.InstallDate = FirstExpireTime.Select(x => x.InstallDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                CarCount = installAccountList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取选定日期安装未回款超三个月的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                installAccountEntities = installAccountEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var installAccountList = await installAccountEntities.ToListAsync();

            var installAccount = installAccountList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in installAccount)
            {
                if (item.InstallDate == null)
                {
                    var FirstExpireTime = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.InstallDate != null).OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.InstallDate = FirstExpireTime.Select(x => x.InstallDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                CarCount = installAccountList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取选定日期该月服务费到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var endTime = selectTimes.AddMonths(1);

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                CarCount = basicInformationList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = selectTimes.AddMonths(3);

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                CarCount = basicInformationList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationByCustomerAsync(string[] belongingBusinessIdArray, string costomerUnit, int pageIndex, int pageSize)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }
            }

            var appCarCostInformationSelect = basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                CarCount = basicInformationList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
            }).Skip(skip).Take(pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 根据传入ID获取该安装未回款的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetExpireInstallFeeCarDetailAsync(string id)
        {
            var appCarCostInformationDto = new AppCarCostInformationDto();

            var installAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => x.Id == id);

            if (installAccount != null)
            {
                var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == installAccount.BasicInformationId);
                appCarCostInformationDto.CarNum = installAccount.CarNum;
                appCarCostInformationDto.CostomerUnit = installAccount.CostomerUnit;
                appCarCostInformationDto.CarType = basicInformation.CarType;
                appCarCostInformationDto.InstallationMode = basicInformation.InstallationMode;
                appCarCostInformationDto.CostomerType = basicInformation.CostomerType;
                appCarCostInformationDto.SimId = basicInformation.SimID;
                appCarCostInformationDto.TerminalID = installAccount.TerminalID;
                appCarCostInformationDto.MotorCade = installAccount.MotorCade;
                appCarCostInformationDto.InstallDate = installAccount.InstallDate == null ? "" : Convert.ToDateTime(installAccount.InstallDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.Business = installAccount.Business;
                appCarCostInformationDto.EntryBusiness = installAccount.EntryBusiness;
                appCarCostInformationDto.BelongingBusiness = installAccount.BelongingBusiness;
                appCarCostInformationDto.FirstSigner = installAccount.FirstSigner;
                appCarCostInformationDto.FirstSigningTime = installAccount.FirstSigningTime == null ? "" : Convert.ToDateTime(installAccount.FirstSigningTime).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ServiceFee = installAccount.ServiceFee.ToString();
                appCarCostInformationDto.ServiceFeeUnit = basicInformation.ServiceFeeUnit;
                appCarCostInformationDto.InstallFee = installAccount.InstallFee.ToString();
                appCarCostInformationDto.ReceivedAmount = installAccount.ReceivedAmount.ToString();
                appCarCostInformationDto.NotReceivedAmount = installAccount.NotReceivedAmount.ToString();
                appCarCostInformationDto.NextTimePayDate = basicInformation.NextTimePayDate == null ? "" : Convert.ToDateTime(basicInformation.NextTimePayDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ContactMode = basicInformation.ContactMode;
            }
            return appCarCostInformationDto;
        }

        /// <summary>
        /// 根据传入ID获取该服务费超期的车辆明细
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetExpireServiceFeeCarDetailAsync(string id)
        {
            var appCarCostInformationDto = new AppCarCostInformationDto();

            var basicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => x.Id == id);

            if (basicInformation != null)
            {
                appCarCostInformationDto.CarNum = basicInformation.CarNum;
                appCarCostInformationDto.CostomerUnit = basicInformation.CostomerUnit;
                appCarCostInformationDto.CarType = basicInformation.CarType;
                appCarCostInformationDto.InstallationMode = basicInformation.InstallationMode;
                appCarCostInformationDto.CostomerType = basicInformation.CostomerType;
                appCarCostInformationDto.SimId = basicInformation.SimID;
                appCarCostInformationDto.TerminalID = basicInformation.TerminalID;
                appCarCostInformationDto.MotorCade = basicInformation.MotorCade;
                appCarCostInformationDto.InstallDate = Convert.ToDateTime(basicInformation.InstallDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.Business = basicInformation.Business;
                appCarCostInformationDto.EntryBusiness = basicInformation.EntryBusiness;
                appCarCostInformationDto.BelongingBusiness = basicInformation.BelongingBusiness;
                appCarCostInformationDto.FirstSigner = basicInformation.FirstSigner;
                appCarCostInformationDto.FirstSigningTime = Convert.ToDateTime(basicInformation.FirstSigningTime).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ServiceFee = basicInformation.ServiceFee.ToString();
                appCarCostInformationDto.ServiceFeeUnit = basicInformation.ServiceFeeUnit;
                appCarCostInformationDto.InstallFee = basicInformation.InstallFee.ToString();
                appCarCostInformationDto.ReceivedAmount = "0";
                appCarCostInformationDto.NotReceivedAmount = basicInformation.ServiceFee.ToString();
                appCarCostInformationDto.NextTimePayDate = Convert.ToDateTime(basicInformation.NextTimePayDate).ToString("yyyy-MM-dd");
                appCarCostInformationDto.ContactMode = basicInformation.ContactMode;
            }
            return appCarCostInformationDto;
        }

        /// <summary>
        /// 获取该客户名下新装入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireInstallFeeCarDetailWithinThisCustomerAsync(string costomerUnit, int pageIndex, int pageSize)
        {
            var installAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                ServiceFee = x.ServiceFee.ToString(),
            }).PagingAsync(pageIndex, pageSize); ;

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireServiceFeeCarDetailWithinThisCustomerAsync(string costomerUnit, int pageIndex, int pageSize)
        {
            PagedResult<AppCarCostInformationDto> pagedResult = new PagedResult<AppCarCostInformationDto>();

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                ServiceFee = x.ServiceFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取客户名下近三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarNumberWithinThreeMonthsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            var installAccount = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && startTime <= x.InstallDate && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                InstallFee = x.InstallFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取客户名下超三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarNumberThreeMonthsAgoByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            var installAccount = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                InstallFee = x.InstallFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = installAccount.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取客户名下该月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireTotalServiceFreeCurrentMothsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < nextMonth && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                ServiceFee = x.ServiceFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下近三月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCustomerNumberAfterThreeMonthsByCustomerAsync(string dateStr, string costomerUnit, int pageIndex, int pageSize)
        {
            var nextMonth = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = nextMonth.AddMonths(3);

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate >= nextMonth && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                ServiceFee = x.ServiceFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取客户名下截止当前时间，服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCustomerNumberByCustomerAsync(string costomerUnit, int pageIndex, int pageSize)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

            var appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                ServiceFee = x.ServiceFee.ToString(),
            }).PagingAsync(pageIndex, pageSize);

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.rows,
                records = basicInformation.Count(),
                page = pageIndex,
                pagesize = pageSize,
            };
        }
    }
}
