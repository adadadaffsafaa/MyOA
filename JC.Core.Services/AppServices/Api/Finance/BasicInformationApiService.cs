using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Api.Finance;
using JC.Core.Data.Entity.Finance;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Finance;
using log4net;
using Microsoft.EntityFrameworkCore;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats.Dml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Finance
{
    public class BasicInformationApiService : IBasicInformationApiService
    {
        private readonly MySQLContext _context;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;
        private readonly ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public BasicInformationApiService(MySQLContext context, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService)
        {
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
        }

        /// <summary>
        /// 获取服务费小组次月到期和已到期汇总数据
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <returns></returns>
        public async Task<string> GetGroupServiceFeeSummaryDateAsync(string groupMembers)
        {
            int groupNextMonthExpireIndustryCustomers = 0;     //小组次月到期行业客户
            decimal? groupNextMonthExpireIndustryCost = 0;    //小组次月到期行业费用
            int groupNextMonthExpireTrucksCount = 0;       //小组次月到期货车车数
            decimal? groupNextMonthExpireTrucksCost = 0;      //小组次月到期货车费用

            int groupExpireIndustryCustomers = 0;       //小组已到期行业客户
            decimal? groupExpireIndustryCost = 0;      //小组已到期行业费用
            int groupExpireTrucksCount = 0;         //小组已到期货车车数
            decimal? groupExpireTrucksCost = 0;        //小组已到期货车费用

            int groupNoCollectionIndustryCustomers = 0;   //安装未回款行业客户
            decimal? groupNoCollectionIndustryCost = 0;   //安装未回款行业费用
            int groupNoCollectionTrucksCount = 0;         //安装未回款货车车数
            decimal? groupNoCollectionTrucksCost = 0;     //安装未回款货车费用
            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();

                var queryList = await _context.BasicInformation.Where(x => !x.IsDeleted && businessArray.Contains(x.EntryBusiness)).ToListAsync();

                //小组次月到期数据
                var queryNextMonthExpire = queryList.Where(x => Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate));
                //小组已到期数据
                var queryExpire = queryList.Where(x => x.NextTimePayDate < DateTime.Now);

                //小组次月到期行业客户
                groupNextMonthExpireIndustryCustomers = queryNextMonthExpire.Where(x => x.CarType == "行业车").GroupBy(x => x.CostomerUnit).Count();
                //小组次月到期行业费用
                groupNextMonthExpireIndustryCost = queryNextMonthExpire.Where(x => x.CarType == "行业车").Sum(x => x.ServiceFee);
                //小组次月到期货车车数
                groupNextMonthExpireTrucksCount = queryNextMonthExpire.Where(x => x.CarType == "个人车辆").Count();
                //小组次月到期货车费用
                groupNextMonthExpireTrucksCost = queryNextMonthExpire.Where(x => x.CarType == "个人车辆").Sum(x => x.ServiceFee);

                //小组已到期行业客户
                groupExpireIndustryCustomers = queryExpire.Where(x => x.CarType == "行业车").GroupBy(x => x.CostomerUnit).Count();
                //小组已到期行业费用
                groupExpireIndustryCost = queryExpire.Where(x => x.CarType == "行业车").Sum(x => x.ServiceFee);
                //小组已到期货车车数
                groupExpireTrucksCount = queryExpire.Where(x => x.CarType == "个人车辆").Count();
                //小组已到期货车费用
                groupExpireTrucksCost = queryExpire.Where(x => x.CarType == "个人车辆").Sum(x => x.ServiceFee);

                var groupNoCollectionQuery = await (from i in _context.InstallAccount
                                                    join b in _context.BasicInformation on i.BasicInformationId equals b.Id
                                                    where !b.IsDeleted && !i.IsDeleted && businessArray.Contains(i.Business) && i.PaymentState != "已回款"
                                                    select new { b.CarType, i }).ToListAsync();

                var groupNoCollectionIndustry = groupNoCollectionQuery.Where(x => x.CarType == "行业车");
                var groupNoCollectionTrucks = groupNoCollectionQuery.Where(x => x.CarType == "个人车辆");

                groupNoCollectionIndustryCustomers = groupNoCollectionIndustry.GroupBy(x => x.i.CostomerUnit).Count();
                groupNoCollectionIndustryCost = groupNoCollectionIndustry.Sum(x => x.i.NotReceivedAmount);
                groupNoCollectionTrucksCount = groupNoCollectionTrucks.Count();
                groupNoCollectionTrucksCost = groupNoCollectionTrucks.Sum(x => x.i.NotReceivedAmount);
            }

            return groupNextMonthExpireIndustryCustomers + "," + Convert.ToInt32(groupNextMonthExpireIndustryCost) + "," + groupNextMonthExpireTrucksCount + "," + Convert.ToInt32(groupNextMonthExpireTrucksCost) + "," + groupExpireIndustryCustomers + "," + Convert.ToInt32(groupExpireIndustryCost) + "," + groupExpireTrucksCount + "," + Convert.ToInt32(groupExpireTrucksCost) + "," + groupNoCollectionIndustryCustomers + "," + Convert.ToInt32(groupNoCollectionIndustryCost) + "," + groupNoCollectionTrucksCount + "," + Convert.ToInt32(groupNoCollectionTrucksCost);
        }

        /// <summary>
        /// 获取小组服务费次月到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireIndustryCustomersListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                query = query.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费次月到期"
                    };
                    if (!basicInformationApiList.Where(x => x.costomerunit == basicInformationApiEntity.costomerunit).Any())
                        basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组次月到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireIndustryCostListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费次月到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组次月到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireTrucksCountListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费次月到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组次月到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupNextMonthExpireTrucksCostListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费次月到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组已到期行业客户列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireIndustryCustomersListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && x.NextTimePayDate < DateTime.Now).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                query = query.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费已到期"
                    };
                    if (!basicInformationApiList.Where(x => x.costomerunit == basicInformationApiEntity.costomerunit).Any())
                        basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组已到期行业费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireIndustryCostLisAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && x.NextTimePayDate < DateTime.Now).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费已到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组已到期货车列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireTrucksCountListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && x.NextTimePayDate < DateTime.Now).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费已到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取小组已到期货车费用列表
        /// </summary>
        /// <param name="groupMembers">前小组人员的拼接，用逗号分隔</param>
        /// <param name="carType">车类型【行业车或是个人车辆】</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostGroupExpireTrucksCostListAsync(string groupMembers, string carType, int pageIndex = 1, int pageSize = 10, string key = "")
        {
            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == carType).ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessArray.Contains(x.EntryBusiness) && x.NextTimePayDate < DateTime.Now).ToList();

                if (!string.IsNullOrEmpty(key))
                {
                    query = query.Where(x => x.CostomerType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
                }

                var pagedQuery = query
                   .Skip((pageIndex - 1) * pageSize)
                   .Take(pageSize);

                var basicInformationList = pagedQuery.ToList();
                foreach (var item in basicInformationList)
                {
                    BasicInformationApiEntity basicInformationApiEntity = new()
                    {
                        id = item.Id,
                        installationmode = item.InstallationMode,
                        carnum = item.CarNum,
                        secondcarnum = item.SecondCarNum,
                        selfmadenumber = item.SelfMadeNumber,
                        costomerunit = item.CostomerUnit,
                        costomertype = item.CostomerType,
                        simid = item.SimID,
                        terminalid = item.TerminalID,
                        framenumber = item.FrameNumber,
                        motorcade = item.MotorCade,
                        equipmentname = item.EquipmentName,
                        installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                        departmentname = item.DepartmentName,
                        business = item.Business,
                        entrybusiness = item.EntryBusiness,
                        firstsigner = item.FirstSigner,
                        firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                        platformtype = item.PlatformType,
                        servicefee = item.ServiceFee,
                        servicefeeunit = item.ServiceFeeUnit,
                        paymentmode = item.PaymentMode,
                        installfee = item.InstallFee,
                        thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                        nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                        lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        usestate = item.UseState,
                        usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                        contactmode = item.ContactMode,
                        marketfee = item.MarketFee,
                        isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                        checkstatus = item.CheckStatus,
                        cartype = item.CarType,
                        overduestatus = "服务费已到期"
                    };

                    basicInformationApiList.Add(basicInformationApiEntity);
                }
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取当前入账业务员次月到期数、已到期服务费
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <returns></returns>
        public async Task<string> GetEntryBusinessServiceFeeAsync(string entryBusiness)
        {
            decimal? nextMonthExpireIndustryCost = 0;    //当前入账业务员次月到期行业费用
            decimal? nextMonthExpireTrucksCost = 0;    //当前入账业务员次月到期货车费用

            decimal? expireIndustryCost = 0;    //当前入账业务员已到期行业费用
            decimal? expireTrucksCost = 0;    //当前入账业务员已到期货车费用

            decimal? totalNextMonthExpireCost = 0;              //次月到期总数
            decimal? totalExpireCost = 0;                       //已到期总数

            var queryIndustry = await _context.BasicInformation.Where(x => !x.IsDeleted && x.EntryBusiness == entryBusiness && x.CarType == "行业车").ToListAsync();
            var queryTrucks = await _context.BasicInformation.Where(x => !x.IsDeleted && x.EntryBusiness == entryBusiness && x.CarType == "个人车辆").ToListAsync();

            //次月到期
            var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
            var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();
            nextMonthExpireIndustryCost = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).Sum(x => x.ServiceFee);
            nextMonthExpireTrucksCost = queryTrucks.Where(x => Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).Sum(x => x.ServiceFee);
            totalNextMonthExpireCost = nextMonthExpireIndustryCost + nextMonthExpireTrucksCost;

            //已到期
            expireIndustryCost = queryIndustry.Where(x => x.NextTimePayDate < DateTime.Now).Sum(x => x.ServiceFee);
            expireTrucksCost = queryTrucks.Where(x => x.NextTimePayDate < DateTime.Now).Sum(x => x.ServiceFee);
            totalExpireCost = expireIndustryCost + expireTrucksCost;

            return Convert.ToInt32(totalNextMonthExpireCost) + "," + Convert.ToInt32(totalExpireCost);
        }

        /// <summary>
        /// 获取当前组入账业务员次月到期数、已到期服务费数据
        /// </summary>
        /// <param name="groupMembers">当前小组人员的拼接，格式为名称|id,名称|id...</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ServiceFeeCollectEntity>> PostGroupEntryBusinessServiceFeeListAsync(string groupMembers, int pageIndex, int pageSize, string key)
        {
            decimal? nextMonthExpireIndustryCost = 0;    //当前入账业务员次月到期行业费用
            decimal? nextMonthExpireTrucksCost = 0;    //当前入账业务员次月到期货车费用

            decimal? expireIndustryCost = 0;    //当前入账业务员已到期行业费用
            decimal? expireTrucksCost = 0;    //当前入账业务员已到期货车费用

            decimal? totalNextMonthExpireCost = 0;              //次月到期总数
            decimal? totalExpireCost = 0;                       //已到期总数

            PagedResult<ServiceFeeCollectEntity> pagedResult = new();
            List<ServiceFeeCollectEntity> serviceFeeCollectList = new();
            var queryIndustry = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车").ToListAsync();
            var queryTrucks = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆").ToListAsync();

            string[] businessArray = groupMembers.Split(',');
            Dictionary<string, int> businessext = new();

            if (null != businessArray && !businessArray.Any(x => string.IsNullOrEmpty(x)))
            {
                string[] businessArrayExt = new string[businessArray.Length];
                for (int j = 0; j < businessArray.Length; j++)
                {
                    var tempArr = businessArray[j].Split('|');
                    businessArrayExt[j] = tempArr[0];
                    businessext.Add(tempArr[0], Convert.ToInt32(tempArr[1]));
                }
                queryIndustry = queryIndustry.Where(x => businessArrayExt.Contains(x.EntryBusiness)).ToList();
                queryTrucks = queryTrucks.Where(x => businessArrayExt.Contains(x.EntryBusiness)).ToList();

                //次月到期
                var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
                var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();

                var queryNextMonthExpireIndustryList = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();
                var queryNextMonthExpireTrucksList = queryTrucks.Where(x => Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)).ToList();

                //已到期
                var queryExpireIndustryList = queryIndustry.Where(x => x.NextTimePayDate < DateTime.Now).ToList();
                var queryExpireTrucksList = queryTrucks.Where(x => x.NextTimePayDate < DateTime.Now).ToList();

                for (int i = 0; i < businessArrayExt.Length; i++)
                {
                    //次月到期
                    nextMonthExpireIndustryCost = queryNextMonthExpireIndustryList.Where(x => x.EntryBusiness == businessArrayExt[i]).Sum(x => x.ServiceFee);
                    nextMonthExpireTrucksCost = queryNextMonthExpireTrucksList.Where(x => x.EntryBusiness == businessArrayExt[i]).Sum(x => x.ServiceFee);
                    totalNextMonthExpireCost = nextMonthExpireIndustryCost + nextMonthExpireTrucksCost;

                    //已到期
                    expireIndustryCost = queryExpireIndustryList.Where(x => x.EntryBusiness == businessArrayExt[i]).Sum(x => x.ServiceFee);
                    expireTrucksCost = queryExpireTrucksList.Where(x => x.EntryBusiness == businessArrayExt[i]).Sum(x => x.ServiceFee);
                    totalExpireCost = expireIndustryCost + expireTrucksCost;

                    ServiceFeeCollectEntity serviceFeeCollectEntity = new()
                    {
                        entrybusiness = businessArrayExt[i],
                        shouquanid = businessext.ContainsKey(businessArrayExt[i]) ? businessext[businessArrayExt[i]].ToString() : "",
                        totalnextmonthexpirecost = Convert.ToInt32(totalNextMonthExpireCost),
                        totalexpirecost = Convert.ToInt32(totalExpireCost)
                    };

                    serviceFeeCollectList.Add(serviceFeeCollectEntity);
                }
            }

            pagedResult.rows = serviceFeeCollectList;
            pagedResult.records = serviceFeeCollectList.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 获取当前入账业务员次月到期、已到期服务费数据
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的数据量</param>
        /// <param name="key">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationApiEntity>> PostEntryBusinessServiceFeeListAsync(string entryBusiness, int pageIndex, int pageSize, string key = "")
        {
            string overdueStatus = ""; //到期状态

            PagedResult<BasicInformationApiEntity> pagedResult = new();
            List<BasicInformationApiEntity> basicInformationApiList = new();

            var startDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).ToShortDateString();
            var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(2).AddDays(-1).ToShortDateString();

            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && x.EntryBusiness == entryBusiness).ToListAsync();
            query = query.Where(x => (x.CarType == "行业车" || x.CarType == "个人车辆") && ((Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(endDate)) || x.NextTimePayDate < DateTime.Now)).ToList();

            if (!string.IsNullOrEmpty(key))
            {
                query = query.Where(x => x.CarType.Contains(key) || x.CostomerUnit.Contains(key) || x.ContactMode.Contains(key)).ToList();
            }

            var pagedQuery = query
               .Skip((pageIndex - 1) * pageSize)
               .Take(pageSize);

            var basicInformationList = pagedQuery.ToList();
            foreach (var item in basicInformationList)
            {
                if (item.NextTimePayDate < DateTime.Now)
                    overdueStatus = "已到期";
                else
                    overdueStatus = "次月到期";

                BasicInformationApiEntity basicInformationApiEntity = new()
                {
                    id = item.Id,
                    installationmode = item.InstallationMode,
                    carnum = item.CarNum,
                    secondcarnum = item.SecondCarNum,
                    selfmadenumber = item.SelfMadeNumber,
                    costomerunit = item.CostomerUnit,
                    costomertype = item.CostomerType,
                    simid = item.SimID,
                    terminalid = item.TerminalID,
                    framenumber = item.FrameNumber,
                    motorcade = item.MotorCade,
                    equipmentname = item.EquipmentName,
                    installdatestr = item.InstallDate == null ? null : Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd"),
                    departmentname = item.DepartmentName,
                    business = item.Business,
                    entrybusiness = item.EntryBusiness,
                    firstsigner = item.FirstSigner,
                    firstsigningtimestr = item.FirstSigningTime == null ? null : Convert.ToDateTime(item.FirstSigningTime).ToString("yyyy-MM-dd"),
                    platformtype = item.PlatformType,
                    servicefee = item.ServiceFee,
                    servicefeeunit = item.ServiceFeeUnit,
                    paymentmode = item.PaymentMode,
                    installfee = item.InstallFee,
                    thistimepaydatestr = item.ThisTimePayDate == null ? null : Convert.ToDateTime(item.ThisTimePayDate).ToString("yyyy-MM-dd"),
                    nexttimepaydatestr = item.NextTimePayDate == null ? null : Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd"),
                    lastpaydatestr = item.LastPayDate == null ? null : Convert.ToDateTime(item.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                    usestate = item.UseState,
                    usestatedatestr = item.UseStateDate == null ? null : Convert.ToDateTime(item.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                    contactmode = item.ContactMode,
                    marketfee = item.MarketFee,
                    isaccount = item.IsOnAccount == true ? "已挂账" : "未挂账",
                    checkstatus = item.CheckStatus,
                    cartype = item.CarType,
                    overduestatus = overdueStatus
                };

                basicInformationApiList.Add(basicInformationApiEntity);
            }

            pagedResult.rows = basicInformationApiList;
            pagedResult.records = query.Count;
            pagedResult.page = pageIndex;
            pagedResult.pagesize = pageSize;

            return pagedResult;
        }

        /// <summary>
        /// 根据id查询判断是否存在基础资料实体
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        public async Task<bool> IsExistBasicInformationAsync(string Id)
        {
            int count = await _context.BasicInformation.Where(x => !x.IsDeleted && x.Id == Id).CountAsync();
            return count > 0;
        }

        /// <summary>
        /// 根据id获取基础资料实体数据
        /// </summary>
        /// <param name="Id">基础资料Id</param>
        /// <returns></returns>
        public async Task<BasicInformationApiEntity> GetBasicInformationEntityAsync(string Id)
        {
            BasicInformationEntity basicInformationEntity = new();
            if (!string.IsNullOrEmpty(Id))
                basicInformationEntity = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == Id);

            BasicInformationApiEntity basicInformationApiEntity = new()
            {
                id = basicInformationEntity.Id,
                installationmode = basicInformationEntity.InstallationMode,
                carnum = basicInformationEntity.CarNum,
                secondcarnum = basicInformationEntity.SecondCarNum,
                selfmadenumber = basicInformationEntity.SelfMadeNumber,
                costomerunit = basicInformationEntity.CostomerUnit,
                costomertype = basicInformationEntity.CostomerType,
                simid = basicInformationEntity.SimID,
                terminalid = basicInformationEntity.TerminalID,
                framenumber = basicInformationEntity.FrameNumber,
                motorcade = basicInformationEntity.MotorCade,
                equipmentname = basicInformationEntity.EquipmentName,
                installdatestr = basicInformationEntity.InstallDate == null ? null : Convert.ToDateTime(basicInformationEntity.InstallDate).ToString("yyyy-MM-dd"),
                departmentname = basicInformationEntity.DepartmentName,
                business = basicInformationEntity.Business,
                entrybusiness = basicInformationEntity.EntryBusiness,
                firstsigner = basicInformationEntity.FirstSigner,
                firstsigningtimestr = basicInformationEntity.FirstSigningTime == null ? null : Convert.ToDateTime(basicInformationEntity.FirstSigningTime).ToString("yyyy-MM-dd"),
                platformtype = basicInformationEntity.PlatformType,
                servicefee = basicInformationEntity.ServiceFee,
                servicefeeunit = basicInformationEntity.ServiceFeeUnit,
                paymentmode = basicInformationEntity.PaymentMode,
                installfee = basicInformationEntity.InstallFee,
                thistimepaydatestr = basicInformationEntity.ThisTimePayDate == null ? null : Convert.ToDateTime(basicInformationEntity.ThisTimePayDate).ToString("yyyy-MM-dd"),
                nexttimepaydatestr = basicInformationEntity.NextTimePayDate == null ? null : Convert.ToDateTime(basicInformationEntity.NextTimePayDate).ToString("yyyy-MM-dd"),
                lastpaydatestr = basicInformationEntity.LastPayDate == null ? null : Convert.ToDateTime(basicInformationEntity.LastPayDate).ToString("yyyy-MM-dd HH:mm:ss"),
                usestate = basicInformationEntity.UseState,
                usestatedatestr = basicInformationEntity.UseStateDate == null ? null : Convert.ToDateTime(basicInformationEntity.UseStateDate).ToString("yyyy-MM-dd HH:mm:ss"),
                contactmode = basicInformationEntity.ContactMode,
                marketfee = basicInformationEntity.MarketFee,
                isaccount = basicInformationEntity.IsOnAccount == true ? "已挂账" : "未挂账",
                checkstatus = basicInformationEntity.CheckStatus,
                cartype = basicInformationEntity.CarType
            };

            return basicInformationApiEntity;
        }

        /// <summary>
        /// 获取在基础资料表中不存在的车牌号
        /// </summary>
        /// <param name="carnumstr">逗号拼接的车牌号字符串</param>
        /// <returns></returns>
        public async Task<string> GetNoExistCarNums(string carnumstr)
        {
            var carnumArr = carnumstr.Replace(" ", "").Split(',');
            var query = _context.BasicInformation.Where(item => !item.IsDeleted && carnumArr.Contains(item.CarNum));

            string[] queryCarNumArray = await query.Select(a => a.CarNum.Trim()).ToArrayAsync();
            string[] differenceCarNumArray = carnumArr.Except(queryCarNumArray).ToArray();
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "";

            return differenceCarNumArrayString;
        }

        /// <summary>
        /// 提交服务费数据到新OA数据库
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="custfinaClassToJson">封装的Json数据</param>
        /// <param name="costomerunit">客户名称</param>
        /// <param name="collectiontype">收款项目</param>
        /// <param name="collectionAmount">收款金额</param>
        /// <param name="entryType">收款方式</param>
        /// <param name="entryDate">入账时间</param>
        /// <param name="entryBusiness">入账业务员</param>
        /// <returns></returns>
        public async Task<bool> PostServiceFeeData(string id, string custfinaClassToJson, string costomerunit, string collectiontype, string collectionAmount, string entryType, string entryDate, string entryBusiness)
        {
            var result = true;
            var serviceFeeIds = ""; //新装回款或是服务费回款数据ID集
            var entryBusinessId = ""; //入账业务员ID

            CustfinaRecordsEntity custfinaRecords = null;

            if (string.IsNullOrEmpty(custfinaClassToJson))
            {
                custfinaRecords = _context.CustfinaRecords.OrderByDescending(x => x.CreateDateTime).FirstOrDefault(x => !x.IsDeleted && x.CustfinaId == Convert.ToInt32(id));
                if (custfinaRecords != null)
                {
                    custfinaClassToJson = custfinaRecords.CustfinaData;
                }
            }

            if (!string.IsNullOrEmpty(custfinaClassToJson))
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    BasicInformationEntity basicInformationEntity = null;
                    InstallAccountEntity installAccountEntity = null;
                    CustfinaRecordsEntity custfinaRecordsEntity = new(); //记录下入账单操作信息，为了更新、删除操作
                    custfinaRecordsEntity.Init();
                    custfinaRecordsEntity.CustfinaId = string.IsNullOrEmpty(id) ? 0 : Convert.ToInt32(id);
                    custfinaRecordsEntity.CustfinaData = custfinaClassToJson;
                    custfinaRecordsEntity.CostomerUnit = costomerunit;
                    custfinaRecordsEntity.CollectionType = collectiontype.Replace("\"", "");
                    custfinaRecordsEntity.CollectionAmount = Convert.ToDecimal(collectionAmount);
                    custfinaRecordsEntity.EntryType = entryType.Replace("\"", "");
                    custfinaRecordsEntity.EntryDate = Convert.ToDateTime(entryDate);
                    custfinaRecordsEntity.EntryBusiness = entryBusiness;
                    custfinaRecordsEntity.Creator = entryBusiness;

                    JObject jObject = (JObject)JsonConvert.DeserializeObject(custfinaClassToJson);

                    if (custfinaRecordsEntity.CollectionType == "服务费" || custfinaRecordsEntity.CollectionType.Contains("设备费", StringComparison.CurrentCulture))
                    {
                        JArray relationArr = (JArray)JsonConvert.DeserializeObject(jObject["dataStore"].ToString());

                        entryBusinessId = GetEntryBusinessId(entryBusiness);

                        if (relationArr.Count > 0)
                        {
                            DelServiceFeeOrInstallPaymentData(id, entryBusiness);

                            foreach (var item in relationArr)
                            {
                                var itemArr = item.ToArray();
                                if (itemArr.Length == 12)
                                {
                                    ServiceFeeDataApiEntity serviceFeeDataApiEntity = InitServiceFeeDataApiEntity(itemArr);

                                    var entities = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarNum == serviceFeeDataApiEntity.CarNum).OrderByDescending(x => x.CreateDateTime).ToList();
                                    if (entities != null && entities.Count > 0)
                                    {
                                        basicInformationEntity = entities[0];

                                        var serviceFeeId = "";

                                        if (custfinaRecordsEntity.CollectionType == "服务费") //添加到服务费
                                        {
                                            serviceFeeId = AddServiceFeeRecords(entryBusinessId, custfinaRecordsEntity, basicInformationEntity, serviceFeeDataApiEntity);
                                        }
                                        else //添加到新装入账
                                        {
                                            if (!basicInformationEntity.IsOnAccount)
                                            {
                                                basicInformationEntity.IsOnAccount = true;
                                                basicInformationEntity.Updater = entryBusiness;
                                                basicInformationEntity.UpdateTime = DateTime.Now;

                                                installAccountEntity = AddInstallAccountEntity(basicInformationEntity, entryBusiness, serviceFeeDataApiEntity.Money);

                                                AddInstallAccountRecordsEntity(entryBusiness, id, installAccountEntity.Id);
                                            }
                                            else
                                            {
                                                installAccountEntity = UpdateInstallAccountEntity(basicInformationEntity.Id, entryBusiness, serviceFeeDataApiEntity.Money);
                                            }

                                            if (installAccountEntity != null)
                                            {
                                                #region 使用回款表，经测试使用无Bug问题后，再删除
                                                serviceFeeId = AddInstallPayment(entryBusinessId, custfinaRecordsEntity, installAccountEntity, serviceFeeDataApiEntity);
                                                #endregion
                                                #region 使用回款表后，需要走的逻辑
                                                // serviceFeeId = AddInstallCollection(custfinaRecordsEntity, installAccountEntity,serviceFeeDataApiEntity, basicInformationEntity, serviceFeeId, entryBusinessId);
                                                #endregion
                                            }
                                        }

                                        if (serviceFeeIds == "")
                                            serviceFeeIds = serviceFeeId;
                                        else
                                            serviceFeeIds += "," + serviceFeeId;
                                    }
                                }
                            }
                            custfinaRecordsEntity.ServiceFeeIds = serviceFeeIds;
                            _context.CustfinaRecords.Add(custfinaRecordsEntity);

                            result = await _context.SaveChangesAsync() > 0;
                        }
                    }

                    transaction.Commit();
                }
            }

            return result;
        }

        /// <summary>
        /// 获取入账业务员ID
        /// </summary>
        /// <param name="entryBusiness">入账业务员真实名称</param>
        /// <returns></returns>
        private string GetEntryBusinessId(string entryBusiness)
        {
            var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == entryBusiness);
            if (user != null)
                return user.Id;

            return "";
        }

        /// <summary>
        /// 删除提交到新OA数据库的服务费数据
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="operate">操作人</param>
        /// <returns></returns>
        public async Task<bool> DelServiceFeeData(string id, string operate)
        {
            log.Info("操作人：" + operate + "在" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "时刻，删除的id为：" + id + "的入账单");
            var result = true;
            using (var transaction = _context.Database.BeginTransaction())
            {
                DelServiceFeeOrInstallPaymentData(id, operate);

                result = await _context.SaveChangesAsync() > 0;

                transaction.Commit();
            }

            return result;
        }

        /// <summary>
        /// 更新服务费或是新装入账数据
        /// </summary>
        /// <param name="id">客户管理系统入账表ID</param>
        /// <param name="operate">操作人</param>
        private void DelServiceFeeOrInstallPaymentData(string id, string operate)
        {
            if (!string.IsNullOrEmpty(id))
            {
                var custfinaRecords = _context.CustfinaRecords.OrderByDescending(x => x.CreateDateTime).FirstOrDefault(x => !x.IsDeleted && x.CustfinaId == Convert.ToInt32(id));
                if (custfinaRecords != null)
                {
                    string[] serviceFeeIdArr;
                    if (!string.IsNullOrEmpty(custfinaRecords.ServiceFeeIds))
                    {
                        serviceFeeIdArr = custfinaRecords.ServiceFeeIds.Split(",");

                        if (custfinaRecords.CollectionType == "服务费")
                        {
                            foreach (string serviceFeeRecordsId in serviceFeeIdArr)
                            {
                                DelServiceFeeRecords(serviceFeeRecordsId, operate);
                            }
                        }
                        else if (custfinaRecords.CollectionType.Contains("设备费", StringComparison.CurrentCulture))
                        {
                            #region 使用回款表后，需要删掉的
                            var installPaymentList = _context.InstallPayment.Where(x => !x.IsDeleted && serviceFeeIdArr.Contains(x.Id)).ToList();
                            #endregion
                            #region 使用回款表后，需要走的逻辑
                            // var installPaymentList = _context.Collection.Where(x => !x.IsDeleted && x.CostType == "安装费" && (serviceFeeIdArr.Contains(x.Id) || serviceFeeIdArr.Contains(x.OldId))).ToList();
                            #endregion
                            var installAccountIdArr = installPaymentList.Select(x => x.InstallAccountId).ToArray();
                            var installAccountRecordsList = _context.InstallAccountRecords.Where(x => !x.IsDeleted && x.CustfinaId == Convert.ToInt32(id) && installAccountIdArr.Contains(x.InstallAccountId)).ToList();
                            var installAccountList = _context.InstallAccount.Where(x => !x.IsDeleted && installAccountIdArr.Contains(x.Id)).ToList();
                            var basicInformationIdArr = installAccountList.Select(x => x.BasicInformationId).ToArray();
                            var basicInformationList = _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArr.Contains(x.Id)).ToList();

                            //如果存在之前基础资料未挂账数据
                            //客户管理系统录入新装回款数据后，会自动创建挂账数据，再添加新装回款数据
                            //所以这里删除的时候，要相应的恢复之前的数据
                            foreach (var installAccountRecords in installAccountRecordsList)
                            {
                                installAccountRecords.IsDeleted = true;
                                installAccountRecords.Updater = operate;
                                installAccountRecords.UpdateTime = DateTime.Now;

                                var installAccount = installAccountList.FirstOrDefault(x => x.Id == installAccountRecords.InstallAccountId);
                                if (installAccount != null)
                                {
                                    installAccount.IsDeleted = true;
                                    installAccount.Updater = operate;
                                    installAccount.UpdateTime = DateTime.Now;

                                    var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == installAccount.BasicInformationId);
                                    if (basicInformation != null)
                                    {
                                        basicInformation.IsOnAccount = false;
                                        basicInformation.Updater = operate;
                                        basicInformation.UpdateTime = DateTime.Now;
                                    }
                                }
                            }

                            foreach (var installPayment in installPaymentList)
                            {
                                DelInstallPayment(installPayment.Id, operate);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 单条取消服务费入账
        /// </summary>
        /// <param name="serviceFeeRecordsId">服务费入账ID</param>
        /// <param name="operate">操作人</param>
        /// <returns></returns>
        public void DelServiceFeeRecords(string serviceFeeRecordsId, string operate)
        {
            #region 使用回款表，经测试使用无Bug问题后，再删除，需要将 serviceFeeRecordsEntity 修改为 serviceFeeRecords
            var serviceFeeRecordsEntity = _context.ServiceFeeRecords.FirstOrDefault(item => !item.IsDeleted && item.Id == serviceFeeRecordsId);
            #endregion
            #region 使用回款表后，需要走的逻辑
            // var serviceFeeRecordsEntity = _context.Collection.FirstOrDefault(item => !item.IsDeleted && item.CostType == "服务费" && (item.Id == serviceFeeRecordsId || item.OldId == serviceFeeRecordsId));
            #endregion
            if (null != serviceFeeRecordsEntity) //取消服务费入账，需要逻辑删掉服务费收款记录数据
            {
                #region 使用回款表后，测试阶段还是要 ServiceFeeRecords 的逻辑
                //if (null != serviceFeeRecords)
                //{
                //    serviceFeeRecords.Remarks = serviceFeeRecords.Remarks + " 【在" + basicInformationIdEntity.UpdateTime + "时刻，" + basicInformationIdEntity.Updater + "操作了取消入账】";
                //    serviceFeeRecords.IsDeleted = true;
                //    serviceFeeRecords.Updater = operate;
                //    serviceFeeRecords.UpdateTime = basicInformationIdEntity.UpdateTime;
                //}
                #endregion
                var basicInformationIdEntity = _context.BasicInformation.FirstOrDefault(item => !item.IsDeleted && serviceFeeRecordsEntity.BasicInformationId == item.Id);
                if (null != basicInformationIdEntity && basicInformationIdEntity.OldContent != null)
                {
                    //恢复基础资料相关字段数据
                    var arrs = basicInformationIdEntity.OldContent.Split('|');
                    foreach (var arr in arrs)
                    {
                        var item = arr.Split('：');
                        if (item[0] == "ThisTimePayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.ThisTimePayDate = Convert.ToDateTime(item[1]);
                        }
                        else if (item[0] == "NextTimePayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.NextTimePayDate = Convert.ToDateTime(item[1]);
                        }
                        else if (item[0] == "LastPayDate")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.LastPayDate = Convert.ToDateTime(item[1]);
                        }
                        else if (item[0] == "MarketFee")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.MarketFee = Convert.ToDecimal(item[1]);
                        }
                        else if (item[0] == "EntryBusinessId")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.EntryBusinessId = item[1];
                        }
                        else if (item[0] == "EntryBusiness")
                        {
                            if (!string.IsNullOrEmpty(item[1]))
                                basicInformationIdEntity.EntryBusiness = item[1];
                        }
                    }
                }

                basicInformationIdEntity.Updater = operate;
                basicInformationIdEntity.UpdateTime = DateTime.Now;

                serviceFeeRecordsEntity.Remarks = serviceFeeRecordsEntity.Remarks + " 【在" + basicInformationIdEntity.UpdateTime + "时刻，" + basicInformationIdEntity.Updater + "操作了取消入账】";
                serviceFeeRecordsEntity.IsDeleted = true;
                serviceFeeRecordsEntity.Updater = operate;
                serviceFeeRecordsEntity.UpdateTime = basicInformationIdEntity.UpdateTime;
            }
        }

        /// <summary>
        /// 单条取消新装入账
        /// </summary>
        /// <param name="installPaymentId">新装入账ID</param>
        /// <param name="operate">操作人</param>
        /// <returns></returns>
        public void DelInstallPayment(string installPaymentId, string operate)
        {
            #region 使用回款表，经测试使用无Bug问题后，再删除，需要将 installPaymentEntity 修改为 installPayment
            var installPaymentEntity = _context.InstallPayment.FirstOrDefault(item => !item.IsDeleted && item.Id == installPaymentId);
            #endregion
            #region 使用回款表后，需要走的逻辑
            // var installPaymentEntity = _context.Collection.FirstOrDefault(item => !item.IsDeleted && item.CostType == "安装费" && (item.Id == installPaymentId || item.OldId == installPaymentId));
            #endregion
            if (null != installPaymentEntity)
            {
                #region 使用回款表后，测试阶段还是要 installPayment 的逻辑
                //if (null != installPayment)
                //{
                //    installPayment.Remarks = installPayment.Remarks + " 【在" + installAccountEntity.UpdateTime + "时刻，" + installAccountEntity.Updater + "在客户管理系统端删除了入账单数据】";
                //    installPayment.IsDeleted = true;
                //    installPayment.Updater = operate;
                //    installPayment.UpdateTime = installAccountEntity.UpdateTime;
                //}
                #endregion
                var installAccountEntity = _context.InstallAccount.FirstOrDefault(item => !item.IsDeleted && installPaymentEntity.InstallAccountId == item.Id);
                if (null != installAccountEntity)
                {
                    installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount + installPaymentEntity.EntryAmount + installPaymentEntity.PreferentialAmount;
                    installAccountEntity.ReceivedAmount -= installPaymentEntity.EntryAmount;
                    installAccountEntity.NotReceivedAmount = installAccountEntity.NotReceivedAmount > installAccountEntity.ReceivableAmount ? installAccountEntity.ReceivableAmount : installAccountEntity.NotReceivedAmount;
                    installAccountEntity.ReceivedAmount = installAccountEntity.ReceivedAmount < 0 ? 0 : installAccountEntity.ReceivedAmount;
                    installAccountEntity.Updater = operate;
                    installAccountEntity.UpdateTime = DateTime.Now;
                    installAccountEntity.PaymentState = SetPaymentState(installAccountEntity.NotReceivedAmount, installAccountEntity.ReceivedAmount);
                }

                installPaymentEntity.Remarks = installPaymentEntity.Remarks + " 【在" + installAccountEntity.UpdateTime + "时刻，" + installAccountEntity.Updater + "在客户管理系统端删除了入账单数据】";
                installPaymentEntity.IsDeleted = true;
                installPaymentEntity.Updater = operate;
                installPaymentEntity.UpdateTime = installAccountEntity.UpdateTime;
            }
        }

        /// <summary>
        /// 将获取数据初始化到ServiceFeeDataApiEntity实体
        /// </summary>
        /// <param name="itemArr">数组数据</param>
        /// <returns></returns>
        private static ServiceFeeDataApiEntity InitServiceFeeDataApiEntity(JToken[] itemArr)
        {
            return new ServiceFeeDataApiEntity
            {
                Number = itemArr[0].ToString(),
                MotorCade = itemArr[1].ToString(),
                CarNum = itemArr[2].ToString().Replace(" ", ""),
                CarNumber = itemArr[3].ToString(),
                StartDate = Convert.ToDateTime(itemArr[4]),
                EndDate = Convert.ToDateTime(itemArr[5].ToString()),
                Month = itemArr[6].ToString(),
                UnitPayment = Convert.ToDecimal(itemArr[7]),
                Money = Convert.ToDecimal(itemArr[8]),
                Remarks = itemArr[9].ToString()
            };
        }

        /// <summary>
        /// 添加服务费收款记录
        /// </summary>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <param name="custfinaRecordsEntity">入账数据记录表</param>
        /// <param name="basicInformationEntity">基础资料实体</param>
        /// <param name="serviceFeeDataApiEntity">获取到的收款数据</param>
        private string AddServiceFeeRecords(string entryBusinessId, CustfinaRecordsEntity custfinaRecordsEntity, BasicInformationEntity basicInformationEntity, ServiceFeeDataApiEntity serviceFeeDataApiEntity)
        {
            var serviceFeeRecordsId = Guid.NewGuid().ToString("N");

            basicInformationEntity.OldContent = "ThisTimePayDate：" + basicInformationEntity.ThisTimePayDate + "|NextTimePayDate：" + basicInformationEntity.NextTimePayDate + "|LastPayDate：" + basicInformationEntity.LastPayDate
                                               + "|MarketFee：" + basicInformationEntity.MarketFee + "|EntryBusinessId：" + basicInformationEntity.EntryBusinessId + "|EntryBusiness：" + basicInformationEntity.EntryBusiness;

            decimal? receivableAmount = _serviceFeeBatchPaymentService.CalculateReceivableAmount(basicInformationEntity.ServiceFee, basicInformationEntity.ServiceFeeUnit, basicInformationEntity.PaymentMode);
            DateTime? thisTimePayDate = basicInformationEntity.NextTimePayDate;
            DateTime? nextTimePayDate = _serviceFeeBatchPaymentService.CalculateNextTimePayDate(basicInformationEntity.PaymentMode, thisTimePayDate, 0);

            basicInformationEntity.ThisTimePayDate = thisTimePayDate;
            basicInformationEntity.NextTimePayDate = nextTimePayDate;
            basicInformationEntity.LastPayDate = custfinaRecordsEntity.EntryDate;
            basicInformationEntity.EntryBusinessId = entryBusinessId;
            basicInformationEntity.EntryBusiness = custfinaRecordsEntity.EntryBusiness;
            #region 使用回款表，经测试使用无Bug问题后，再删除
            FillServiceFeeRecords(custfinaRecordsEntity, basicInformationEntity, serviceFeeDataApiEntity, serviceFeeRecordsId, receivableAmount, thisTimePayDate, nextTimePayDate, entryBusinessId);
            #endregion
            #region 使用回款表后，需要走的逻辑
            // serviceFeeRecordsId = FillServiceCollection(custfinaRecordsEntity, basicInformationEntity, serviceFeeDataApiEntity, serviceFeeRecordsId, receivableAmount, thisTimePayDate, nextTimePayDate, entryBusinessId);
            #endregion

            return serviceFeeRecordsId;
        }

        /// <summary>
        /// 填充数据到服务费回款表
        /// </summary>
        /// <param name="custfinaRecordsEntity">入账数据记录实体</param>
        /// <param name="basicInformationEntity">基础资料实体</param>
        /// <param name="serviceFeeDataApiEntity">服务费API接口数据</param>
        /// <param name="serviceFeeRecordsId">服务费收款记录表Id</param>
        /// <param name="receivableAmount">应收金额</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <param name="nextTimePayDate">下次缴费时间</param>
        /// <param name="entryBusinessId">入账业务员Id</param>
        private void FillServiceFeeRecords(CustfinaRecordsEntity custfinaRecordsEntity, BasicInformationEntity basicInformationEntity, ServiceFeeDataApiEntity serviceFeeDataApiEntity, string serviceFeeRecordsId, decimal? receivableAmount, DateTime? thisTimePayDate, DateTime? nextTimePayDate, string entryBusinessId)
        {
            _context.ServiceFeeRecords.Add(new ServiceFeeRecordsEntity
            {
                Id = serviceFeeRecordsId,
                CreateDateTime = DateTime.Now,
                Creator = custfinaRecordsEntity.EntryBusiness,
                IsDeleted = false,
                BasicInformationId = basicInformationEntity.Id,
                InstallId = basicInformationEntity.InstallId,
                BatchId = "",
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = custfinaRecordsEntity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = serviceFeeDataApiEntity.MotorCade,
                CarNum = basicInformationEntity.CarNum,
                CarNum_query = basicInformationEntity.CarNum_query,
                SelfMadeNumber = basicInformationEntity.SelfMadeNumber,
                TerminalID = basicInformationEntity.TerminalID,
                EquipmentName = basicInformationEntity.EquipmentName,
                DepartmentId = basicInformationEntity.DepartmentId,
                DepartmentName = basicInformationEntity.DepartmentName,
                BusinessId = basicInformationEntity.BusinessId,
                Business = basicInformationEntity.Business,
                FirstSignerId = basicInformationEntity.FirstSignerId,
                FirstSigner = basicInformationEntity.FirstSigner,
                FirstSigningTime = basicInformationEntity.FirstSigningTime,
                InstallDate = basicInformationEntity.InstallDate,
                ReceivableAmount = receivableAmount,
                EntryAmount = serviceFeeDataApiEntity.Money,
                EntryDate = custfinaRecordsEntity.EntryDate,
                EntryType = custfinaRecordsEntity.EntryType,
                ThisTimePayDate = thisTimePayDate,
                NextTimePayDate = nextTimePayDate,
                CostType = "服务费",
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                IsAbnormal = false,
                Remarks = serviceFeeDataApiEntity.Remarks,
                MarketFee = 0,
                EntryBusinessId = entryBusinessId,
                EntryBusiness = custfinaRecordsEntity.EntryBusiness
            });
        }

        /// <summary>
        /// 填充服务费数据到回款表
        /// </summary>
        /// <param name="custfinaRecordsEntity">入账数据记录实体</param>
        /// <param name="basicInformationEntity">基础资料实体</param>
        /// <param name="serviceFeeDataApiEntity">服务费API接口数据</param>
        /// <param name="serviceFeeRecordsId">服务费收款记录表Id</param>
        /// <param name="receivableAmount">应收金额</param>
        /// <param name="thisTimePayDate">本次应缴费时间</param>
        /// <param name="nextTimePayDate">下次缴费时间</param>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <returns></returns>
        public string FillServiceCollection(CustfinaRecordsEntity custfinaRecordsEntity, BasicInformationEntity basicInformationEntity, ServiceFeeDataApiEntity serviceFeeDataApiEntity, string serviceFeeRecordsId, decimal? receivableAmount, DateTime? thisTimePayDate, DateTime? nextTimePayDate, string entryBusinessId)
        {
            var collectionId = Guid.NewGuid().ToString("N");
            _context.Collection.Add(new CollectionEntity
            {
                Id = collectionId,
                OldId = serviceFeeRecordsId,
                CreateDateTime = DateTime.Now,
                Creator = custfinaRecordsEntity.EntryBusiness,
                IsDeleted = false,
                BasicInformationId = basicInformationEntity.Id,
                InstallId = basicInformationEntity.InstallId,
                BatchId = "",
                CostomerUnit = custfinaRecordsEntity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = serviceFeeDataApiEntity.MotorCade,
                CarNum = basicInformationEntity.CarNum,
                CarNum_query = basicInformationEntity.CarNum_query,
                SelfMadeNumber = basicInformationEntity.SelfMadeNumber,
                TerminalID = basicInformationEntity.TerminalID,
                EquipmentName = basicInformationEntity.EquipmentName,
                DepartmentId = basicInformationEntity.DepartmentId,
                DepartmentName = basicInformationEntity.DepartmentName,
                BusinessId = basicInformationEntity.BusinessId,
                Business = basicInformationEntity.Business,
                FirstSignerId = basicInformationEntity.FirstSignerId,
                FirstSigner = basicInformationEntity.FirstSigner,
                FirstSigningTime = basicInformationEntity.FirstSigningTime,
                InstallDate = basicInformationEntity.InstallDate,
                ReceivableAmount = receivableAmount,
                EntryAmount = serviceFeeDataApiEntity.Money,
                EntryDate = custfinaRecordsEntity.EntryDate,
                EntryType = custfinaRecordsEntity.EntryType,
                ThisTimePayDate = thisTimePayDate,
                NextTimePayDate = nextTimePayDate,
                CostType = "服务费",
                PreferentialAmount = 0,
                PreferentialMonths = 0,
                IsAbnormal = false,
                Remarks = serviceFeeDataApiEntity.Remarks,
                MarketFee = 0,
                EntryBusinessId = entryBusinessId,
                EntryBusiness = custfinaRecordsEntity.EntryBusiness,
                CostomerType = basicInformationEntity.CostomerType,
                BelongingBusinessId = basicInformationEntity.BelongingBusinessId,
                BelongingBusiness = basicInformationEntity.BelongingBusiness,
                CarType = basicInformationEntity.CarType,
            });

            return collectionId;
        }

        /// <summary>
        /// 添加新装挂账实体数据
        /// </summary>
        /// <param name="basicInformationEntity">基础信息实体</param>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="receivedAmount">收款金额</param>
        /// <returns></returns>
        private InstallAccountEntity AddInstallAccountEntity(BasicInformationEntity basicInformationEntity, string entryBusiness, decimal receivedAmount)
        {
            InstallAccountEntity installAccountEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = entryBusiness,
                IsDeleted = false,
                BasicInformationId = basicInformationEntity.Id,
                InstallId = basicInformationEntity.InstallId,
                BatchId = "",
                CostomerUnit = basicInformationEntity.CostomerUnit,
                MotorCade = basicInformationEntity.MotorCade,
                CarNum = basicInformationEntity.CarNum,
                CarNum_query = basicInformationEntity.CarNum_query,
                SelfMadeNumber = basicInformationEntity.SelfMadeNumber,
                TerminalID = basicInformationEntity.TerminalID,
                EquipmentName = basicInformationEntity.EquipmentName,
                DepartmentId = basicInformationEntity.DepartmentId,
                DepartmentName = basicInformationEntity.DepartmentName,
                BusinessId = basicInformationEntity.BusinessId,
                Business = basicInformationEntity.Business,
                EntryBusinessId = basicInformationEntity.EntryBusinessId,
                EntryBusiness = basicInformationEntity.EntryBusiness,
                FirstSignerId = basicInformationEntity.FirstSignerId,
                FirstSigner = basicInformationEntity.FirstSigner,
                FirstSigningTime = basicInformationEntity.FirstSigningTime,
                InstallDate = basicInformationEntity.InstallDate,
                PaymentMode = basicInformationEntity.PaymentMode,
                InstallFee = basicInformationEntity.InstallFee,
                ServiceFee = basicInformationEntity.ServiceFee,
                ReceivableAmount = basicInformationEntity.InstallFee,
                MarketFee = basicInformationEntity.MarketFee,
                ReceivedAmount = receivedAmount,
                NotReceivedAmount = basicInformationEntity.InstallFee - receivedAmount,
                DataSource = DataSourceType.CustomerManage,//数据来源：客户管理系统
            };

            installAccountEntity.PaymentState = SetPaymentState(installAccountEntity.NotReceivedAmount, installAccountEntity.ReceivedAmount);

            _context.InstallAccount.Add(installAccountEntity);

            return installAccountEntity;
        }

        /// <summary>
        /// 添加入账数据挂账记录数据
        /// </summary>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="custfinaId">客户管理系统入账表ID</param>
        /// <param name="installAccountId">挂账表ID</param>
        /// <returns></returns>
        private InstallAccountRecordsEntity AddInstallAccountRecordsEntity(string entryBusiness, string custfinaId, string installAccountId)
        {
            InstallAccountRecordsEntity installAccountRecordsEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                CreateDateTime = DateTime.Now,
                Creator = entryBusiness,
                IsDeleted = false,
                CustfinaId = Convert.ToInt32(custfinaId),
                InstallAccountId = installAccountId
            };

            _context.InstallAccountRecords.Add(installAccountRecordsEntity);

            return installAccountRecordsEntity;
        }

        /// <summary>
        /// 更新新装挂账实体数据
        /// </summary>
        /// <param name="basicInformationId">基础资料表Id</param>
        /// <param name="entryBusiness">入账业务员</param>
        /// <param name="receivedAmount">收款金额</param>
        /// <returns></returns>
        private InstallAccountEntity UpdateInstallAccountEntity(string basicInformationId, string entryBusiness, decimal receivedAmount)
        {
            InstallAccountEntity installAccountEntity = _context.InstallAccount.FirstOrDefault(x => !x.IsDeleted && x.BasicInformationId == basicInformationId);
            if (installAccountEntity != null)
            {
                var oldReceivedAmount = installAccountEntity.ReceivedAmount == null ? 0 : installAccountEntity.ReceivedAmount; //该车已收金额

                installAccountEntity.ReceivedAmount = oldReceivedAmount + receivedAmount;
                installAccountEntity.NotReceivedAmount = installAccountEntity.ReceivableAmount - installAccountEntity.ReceivedAmount;
                installAccountEntity.PaymentState = SetPaymentState(installAccountEntity.NotReceivedAmount, installAccountEntity.ReceivedAmount);
                installAccountEntity.Updater = entryBusiness;
                installAccountEntity.UpdateTime = DateTime.Now;
            }

            return installAccountEntity;
        }

        /// <summary>
        /// 添加新装回款数据
        /// </summary>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <param name="custfinaRecordsEntity">入账数据记录表</param>
        /// <param name="installAccountEntity">新装挂账实体</param>
        /// <param name="serviceFeeDataApiEntity">获取到的收款数据</param>
        private string AddInstallPayment(string entryBusinessId, CustfinaRecordsEntity custfinaRecordsEntity, InstallAccountEntity installAccountEntity, ServiceFeeDataApiEntity serviceFeeDataApiEntity)
        {
            var id = Guid.NewGuid().ToString("N");
            _context.InstallPayment.Add(new InstallPaymentEntity
            {
                Id = id,
                CreateDateTime = DateTime.Now,
                Creator = custfinaRecordsEntity.EntryBusiness,
                IsDeleted = false,
                InstallAccountId = installAccountEntity.Id,
                BasicInformationId = installAccountEntity.BasicInformationId,
                InstallId = installAccountEntity.InstallId,
                BatchId = "",
                //去掉客户名称中的空格、回车、tab以及空行
                CostomerUnit = custfinaRecordsEntity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = serviceFeeDataApiEntity.MotorCade,
                CarNum = installAccountEntity.CarNum,
                CarNum_query = installAccountEntity.CarNum_query,
                SelfMadeNumber = installAccountEntity.SelfMadeNumber,
                TerminalID = installAccountEntity.TerminalID,
                EquipmentName = installAccountEntity.EquipmentName,
                DepartmentId = installAccountEntity.DepartmentId,
                DepartmentName = installAccountEntity.DepartmentName,
                BusinessId = installAccountEntity.BusinessId,
                Business = installAccountEntity.Business,
                EntryBusinessId = entryBusinessId,
                EntryBusiness = custfinaRecordsEntity.EntryBusiness,
                FirstSignerId = installAccountEntity.FirstSignerId,
                FirstSigner = installAccountEntity.FirstSigner,
                FirstSigningTime = installAccountEntity.FirstSigningTime,
                InstallDate = installAccountEntity.InstallDate,
                InstallFee = installAccountEntity.InstallFee,
                NextTimePayDate = serviceFeeDataApiEntity.EndDate,
                EntryAmount = serviceFeeDataApiEntity.Money,
                EntryDate = custfinaRecordsEntity.EntryDate,
                EntryType = custfinaRecordsEntity.EntryType,
                CostType = "安装费",
                CheckStatus = "未审核",
                MarketFee = 0,
                PreferentialAmount = 0,
                Remarks = serviceFeeDataApiEntity.Remarks
            });

            return id;
        }

        /// <summary>
        /// 添加新装回款数据到回款表
        /// </summary>
        /// <param name="custfinaRecordsEntity">入账数据记录表</param>
        /// <param name="installAccountEntity">新装挂账实体</param>
        /// <param name="serviceFeeDataApiEntity">获取到的收款数据</param>
        /// <param name="basicInformation">基础资料表数据</param>
        /// <param name="installPaymentId">新装回款表Id</param>
        /// <param name="entryBusinessId">入账业务员Id</param>
        /// <returns></returns>
        private string AddInstallCollection(CustfinaRecordsEntity custfinaRecordsEntity, InstallAccountEntity installAccountEntity, ServiceFeeDataApiEntity serviceFeeDataApiEntity, BasicInformationEntity basicInformation, string installPaymentId, string entryBusinessId)
        {
            var id = Guid.NewGuid().ToString("N");

            _context.Collection.Add(new CollectionEntity
            {
                Id = id,
                OldId = installPaymentId,
                CreateDateTime = DateTime.Now,
                Creator = custfinaRecordsEntity.EntryBusiness,
                IsDeleted = false,
                InstallAccountId = installAccountEntity.Id,
                BasicInformationId = installAccountEntity.BasicInformationId,
                InstallId = installAccountEntity.InstallId,
                BatchId = "",
                CostomerUnit = custfinaRecordsEntity.CostomerUnit.Replace(" ", "").Replace("\r", "").Replace("\n", "").Replace("\t", ""),
                MotorCade = serviceFeeDataApiEntity.MotorCade,
                CarNum = installAccountEntity.CarNum,
                CarNum_query = installAccountEntity.CarNum_query,
                SelfMadeNumber = installAccountEntity.SelfMadeNumber,
                TerminalID = installAccountEntity.TerminalID,
                EquipmentName = installAccountEntity.EquipmentName,
                DepartmentId = installAccountEntity.DepartmentId,
                DepartmentName = installAccountEntity.DepartmentName,
                BusinessId = installAccountEntity.BusinessId,
                Business = installAccountEntity.Business,
                EntryBusinessId = entryBusinessId,
                EntryBusiness = custfinaRecordsEntity.EntryBusiness,
                FirstSignerId = installAccountEntity.FirstSignerId,
                FirstSigner = installAccountEntity.FirstSigner,
                FirstSigningTime = installAccountEntity.FirstSigningTime,
                InstallDate = installAccountEntity.InstallDate,
                InstallFee = installAccountEntity.InstallFee,
                NextTimePayDate = serviceFeeDataApiEntity.EndDate,
                EntryAmount = serviceFeeDataApiEntity.Money,
                EntryDate = custfinaRecordsEntity.EntryDate,
                EntryType = custfinaRecordsEntity.EntryType,
                CostType = "安装费",
                CheckStatus = "未审核",
                MarketFee = 0,
                PreferentialAmount = 0,
                Remarks = serviceFeeDataApiEntity.Remarks,
                CostomerType = basicInformation.CostomerType,
                BelongingBusinessId = basicInformation.BelongingBusinessId,
                BelongingBusiness = basicInformation.BelongingBusiness,
                CarType = basicInformation.CarType,
            });

            return id;
        }

        /// <summary>
        /// 设置回款状态
        /// </summary>
        /// <param name="notReceivedAmount">未收金额</param>
        /// <param name="receivedAmount">已收金额</param>
        /// <returns></returns>
        private static string SetPaymentState(decimal? notReceivedAmount, decimal? receivedAmount)
        {
            string paymentState = "未回款";
            if (notReceivedAmount == 0)
            {
                paymentState = "已回款";
            }
            else if (receivedAmount > 0 && notReceivedAmount > 0)
            {
                paymentState = "部分回款";
            }
            else if (receivedAmount == 0)
            {
                paymentState = "未回款";
            }

            return paymentState;
        }
    }
}
