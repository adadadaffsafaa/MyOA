using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.Cost;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Customer;
using JC.Core.Models.Enum;
using JC.Core.Models.OneStop;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NPOI.OpenXmlFormats.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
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
        /// 获取选定月份安装未回款统计
        /// </summary>
        public async Task<InstallUnCollectedStatDto> GetInstallUnCollectedStatAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var date = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var oneMonthAgo = date.AddMonths(-1);
            var threeMonthsAgo = date.AddMonths(-3);
            var halfYearAgo = date.AddMonths(-6);

            // 一次性查出所有满足条件的记录
            var installAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted
                            && x.NotReceivedAmount > 0
                            && x.PaymentState != "已回款"
                            && x.BelongingBusinessId != null
                            && belongingBusinessIdArray.Contains(x.BelongingBusinessId)
                            && x.InstallDate <= date)
                .ToListAsync();

            var lastOneToThreeMonthsList = installAccountList.Where(x => x.InstallDate >= threeMonthsAgo && x.InstallDate < oneMonthAgo).ToList();
            var moreThanThreeToHalfYearList = installAccountList.Where(x => x.InstallDate >= halfYearAgo && x.InstallDate < threeMonthsAgo).ToList();
            var moreThanHalfYearList = installAccountList.Where(x => x.InstallDate < halfYearAgo).ToList();

            var dto = new InstallUnCollectedStatDto
            {
                TotalAmount = installAccountList.Sum(x => x.NotReceivedAmount),
                TotalCarCount = installAccountList.Count,

                // 超一月到近三月
                LastOneToThreeMonthsAmount = lastOneToThreeMonthsList.Sum(x => x.NotReceivedAmount),
                LastOneToThreeMonthsCarCount = lastOneToThreeMonthsList.Count,

                // 超三月到近半年
                MoreThanThreeToHalfYearAmount = moreThanThreeToHalfYearList.Sum(x => x.NotReceivedAmount),
                MoreThanThreeToHalfYearCarCount = moreThanThreeToHalfYearList.Count,

                // 超半年
                MoreThanHalfYearAmount = moreThanHalfYearList.Sum(x => x.NotReceivedAmount),
                MoreThanHalfYearCarCount = moreThanHalfYearList.Count
            };

            return dto;
        }

        /// <summary>
        /// 获取安装未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsNoFollowInstallUnCollectedCountAsync(string[] belongingBusinessIdArray)
        {
            int count = 0;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.CarType == "行业车" && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var installAccountGroupByList = installAccountList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
                var costomerUnitList = installAccountGroupByList.Select(x => x.CostomerUnit).ToList();
                var customerFollowRecordList = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && costomerUnitList.Contains(x.CustomerName)).ToListAsync();
                var customerFollowRecordGroupByList = customerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerName).Select(g => g.First()).ToList();

                var queryList = (from i in installAccountGroupByList
                                 join a in customerFollowRecordGroupByList on i.CostomerUnit equals a.CustomerName into gj
                                 from x in gj.DefaultIfEmpty()
                                 select new AppCarCostInformationDto()
                                 {
                                     Id = i.Id,
                                     LastFollowUpDate = x?.LastFollowUpDate
                                 }).ToList();

                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

                count = queryList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < dateTime).Count();

            }

            return count;
        }

        /// <summary>
        /// 获取安装未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsNoFollowInstallUnPrivateCarCountAsync(string[] belongingBusinessIdArray)
        {
            int count = 0;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.CarType == "个人车辆" && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                var basicInformationIdList = installAccountList.Select(x => x.BasicInformationId).ToList();
                var privateTruckChangeContentList = await _context.PrivateTruckChangeContent.Where(x => basicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
                var privateTruckChangeContentGroupByList = privateTruckChangeContentList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BasicInformationId).Select(g => g.First()).ToList();

                var queryList = (from i in installAccountList
                                 join a in privateTruckChangeContentGroupByList on i.BasicInformationId equals a.BasicInformationId into gj
                                 from x in gj.DefaultIfEmpty()
                                 select new AppCarCostInformationDto()
                                 {
                                     Id = i.Id,
                                     LastFollowUpDate = x?.CreateDateTime
                                 }).ToList();

                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

                count = queryList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < dateTime).Count();
            }

            return count;
        }

        /// <summary>
        /// 获取服务未回款超三月未跟进的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsNoFollowServiceUnCollectedCountAsync(string[] belongingBusinessIdArray)
        {
            int count = 0;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && x.CarType == "行业车" && x.UseState == "在网" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate < dateTime).ToListAsync();
                // 获取基础信息的ID数组
                var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

                // 获取不挂账且未回款的安装账户列表
                var queryInstallAccountList = await _context.InstallAccount
                    .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                    .ToListAsync();

                // 使用字典来加快查找速度
                var installAccountDict = queryInstallAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                if (basicInformationList.Count > 0)
                {
                    basicInformationList = basicInformationList
                            .Where(item => !installAccountDict.ContainsKey(item.Id))
                            .ToList();
                }
                var basicInformationGroupByList = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

                var costomerUnitList = basicInformationGroupByList.Select(x => x.CostomerUnit).ToList();
                var customerFollowRecordList = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && costomerUnitList.Contains(x.CustomerName)).ToListAsync();
                var customerFollowRecordGroupByList = customerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).GroupBy(x => x.CustomerName).Select(g => g.First()).ToList();

                var queryList = (from i in basicInformationGroupByList
                                 join a in customerFollowRecordGroupByList on i.CostomerUnit equals a.CustomerName into gj
                                 from x in gj.DefaultIfEmpty()
                                 select new AppCarCostInformationDto()
                                 {
                                     Id = i.Id,
                                     LastFollowUpDate = x?.LastFollowUpDate
                                 }).ToList();

                var threeMonthsDateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

                count = queryList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime).Count();
            }

            return count;
        }

        /// <summary>
        /// 获取服务未回款超三月未跟进的个人车辆数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsNoFollowServiceUnPrivateCarCountAsync(string[] belongingBusinessIdArray)
        {
            int count = 0;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && x.CarType == "个人车辆" && x.UseState == "在网" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.NextTimePayDate < dateTime).ToListAsync();
                // 获取基础信息的ID数组
                var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

                // 获取不挂账且未回款的安装账户列表
                var queryInstallAccountList = await _context.InstallAccount
                    .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                    .ToListAsync();

                // 使用字典来加快查找速度
                var installAccountDict = queryInstallAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                if (basicInformationList.Count > 0)
                {
                    basicInformationList = basicInformationList
                            .Where(item => !installAccountDict.ContainsKey(item.Id))
                            .ToList();
                }

                var basicInformationIdList = basicInformationList.Select(x => x.Id).ToList();
                var privateTruckChangeContentList = await _context.PrivateTruckChangeContent.Where(x => basicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
                var privateTruckChangeContentGroupByList = privateTruckChangeContentList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BasicInformationId).Select(g => g.First()).ToList();

                var queryList = (from b in basicInformationList
                                 join a in privateTruckChangeContentGroupByList on b.Id equals a.BasicInformationId into gj
                                 from x in gj.DefaultIfEmpty()
                                 select new AppCarCostInformationDto()
                                 {
                                     Id = b.Id,
                                     LastFollowUpDate = x?.CreateDateTime
                                 }).ToList();

                var threeMonthsDateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);
                count = queryList.Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime).Count();
            }

            return count;
        }

        /// <summary>
        /// 获取选定月份服务到期未回款统计
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<ServiceUnCollectedStatDto> GetServiceUnCollectedStatAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var currentDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var threeMonthsAgo = currentDate.AddMonths(-3);
            var halfYearAgo = currentDate.AddMonths(-6);

            // 先查 BasicInformation
            var queryList = await _context.BasicInformation
                .Where(b => !b.IsDeleted
                            && b.ServiceFee > 0
                            && b.UseState == "在网"
                            && b.BelongingBusinessId != null
                            && belongingBusinessIdArray.Contains(b.BelongingBusinessId)
                            && b.NextTimePayDate < currentDate)
                .Select(b => new BasicInformationEntity
                {
                    Id = b.Id,
                    NextTimePayDate = b.NextTimePayDate,
                    ServiceFee = b.ServiceFee,
                    CostomerUnit = b.CostomerUnit
                })
                .ToListAsync();

            var basicInformationIdArray = queryList.Select(x => x.Id).ToArray();

            // 查询安装账户（未回款、未删除）
            var queryInstallAccountList = await _context.InstallAccount
                                        .Where(x => !x.IsDeleted
                                                    && basicInformationIdArray.Contains(x.BasicInformationId)
                                                    && x.PaymentState != "已回款")
                                        .Select(x => new AppInstallAccountDto
                                        {
                                            BasicInformationId = x.BasicInformationId,
                                            PaymentMode = x.PaymentMode,
                                            InstallDate = x.InstallDate
                                        })
                                        .ToListAsync();

            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());


            // ============ 分组筛选 ============
            var thisMonthList = queryList
                .Where(x => x.NextTimePayDate >= firstDayOfMonth && x.NextTimePayDate <= lastDayOfMonth)
                .ToList();

            var moreThanThreeToHalfYearList = queryList
                .Where(x => x.NextTimePayDate >= halfYearAgo && x.NextTimePayDate < threeMonthsAgo)
                .ToList();

            var moreThanHalfYearList = queryList
                .Where(x => x.NextTimePayDate < halfYearAgo)
                .ToList();

            // ============ 构造结果 ============
            var dto = new ServiceUnCollectedStatDto
            {
                TotalAmount = CalcServiceFee(queryList, installAccountDict, currentDate),
                TotalCostomerUnitCount = CalcCustomerUnitCount(queryList),

                ThisMonthAmount = CalcServiceFee(thisMonthList, installAccountDict, currentDate),
                ThisMonthCostomerUnitCount = CalcCustomerUnitCount(thisMonthList),

                MoreThanThreeToHalfYearAmount = CalcServiceFee(moreThanThreeToHalfYearList, installAccountDict, currentDate),
                MoreThanThreeToHalfYearCostomerUnitCount = CalcCustomerUnitCount(moreThanThreeToHalfYearList),

                MoreThanHalfYearAmount = CalcServiceFee(moreThanHalfYearList, installAccountDict, currentDate),
                MoreThanHalfYearCostomerUnitCount = CalcCustomerUnitCount(moreThanHalfYearList)
            };

            return dto;
        }

        private decimal CalcServiceFee(IEnumerable<BasicInformationEntity> list,
                               Dictionary<string, List<AppInstallAccountDto>> installAccountDict,
                               DateTime currentDate)
        {
            decimal serviceFee = 0;

            foreach (var item in list)
            {
                if (!item.ServiceFee.HasValue) continue;

                DateTime? startDate = null;

                // ① 挂账安装费未回款
                if (installAccountDict.ContainsKey(item.Id))
                {
                    var acc = installAccountDict[item.Id]
                              .OrderByDescending(x => x.InstallDate)
                              .FirstOrDefault();

                    if (acc != null && acc.InstallDate.HasValue && !string.IsNullOrWhiteSpace(acc.PaymentMode))
                    {
                        var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                        if (startDate == null || tmpStartDate > startDate.Value)
                        {
                            startDate = tmpStartDate;
                        }
                    }
                }

                // ② 比较 NextTimePayDate
                if (item.NextTimePayDate.HasValue)
                {
                    if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                    {
                        startDate = item.NextTimePayDate.Value;
                    }
                }

                if (startDate == null) continue;
                if (startDate > currentDate) continue;

                int years = currentDate.Year - startDate.Value.Year;
                if (startDate.Value.Month <= currentDate.Month)
                    years++;

                years = years <= 0 ? 1 : years;

                serviceFee += item.ServiceFee.Value * years;
            }

            return serviceFee;
        }

        private decimal CalcServiceFee(IEnumerable<BasicInformationEntity> list, DateTime currentDate)
        {
            return list.Sum(x =>
            {
                if (!x.ServiceFee.HasValue) return 0m;
                if (!x.NextTimePayDate.HasValue) return x.ServiceFee.Value;

                var nextPayDate = x.NextTimePayDate.Value;

                var years = currentDate.Year - nextPayDate.Year;

                // 如果 nextPayDate 的月份 <= 当前月份，则要额外多算一年
                if (nextPayDate.Month <= currentDate.Month)
                {
                    years++;
                }

                years = years <= 0 ? 1 : years;

                return x.ServiceFee.Value * years;
            });
        }


        private int CalcCustomerUnitCount(IEnumerable<BasicInformationEntity> list)
        {
            return list.Select(x => x.CostomerUnit).Distinct().Count();
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的入账总金额
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetRecordedAmountAsync(string startDateStr, string endDateStr, string[] belongingBusinessIdArray)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            //入账已审核费用
            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(it => belongingBusinessIdArray.Contains(it.EntryBusinessId) && it.EntryDate >= startDate && it.EntryDate <= endDate).ToListAsync();
            //入账未审核费用
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.EntryAuditState == "已入账,未审核" && belongingBusinessIdArray.Contains(x.EntryBusinessId) && x.EntryTime >= startDate && x.EntryTime <= endDate).ToListAsync();
            //年审入账费用
            var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //年检入账费用
            var queryOneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //从业资格证入账费用
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //过户入账费用
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //工商营业执照入账费用
            var queryOneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //保险入账费用
            var queryOneStopInSuranceList = await (from x in _context.OneStopInSurance
                                                   join s in _context.OneStopinSurancePurchaseTypes
                                                   on x.Id equals s.OneStopinSuranceId
                                                   where !x.IsDeleted && !s.IsDeleted && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate 
                                                   select new OneStopDto
                                                   {
                                                       EntryMoney = s.CommissionOneMoney,
                                                       BelongsPerson = x.BelongsPerson,
                                                       BelongsPersonId = x.BelongsPersonId
                                                   }).ToListAsync();

            var mount = queryIndustryCustomerMessageList.Sum(x => x.Money) + queryRecordEntryFoundationList.Sum(x => x.EntryAmount) + queryOneStopAnnualAuditList.Sum(x => x.AnnualAuditFees) + queryOneStopAnnualDetectionList.Sum(x => x.DetectionFees) + queryOneStopQualificationList.Sum(x => x.Amount) + queryOneStopTransferList.Sum(x => x.TransferFees) + queryOneStopBusinessLicenseList.Sum(x => x.BusinessLicenseFees) + queryOneStopInSuranceList.Sum(x => x.EntryMoney);

            return mount == null ? 0 : mount.Value;
        }

        /// <summary>
        /// 获取登录用户所属小组名下各业务员该月的入账金额
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<List<RecordEntryFoundationDto>> GetbelongingBusinessIdRecordedAmountListAsync(string startDateStr, string endDateStr, string[] belongingBusinessIdArray)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            List<RecordEntryFoundationDto> queryList = new();

            //入账已审核费用
            var queryRecordEntryFoundationList = await _context.RecordEntryFoundation.Where(it => belongingBusinessIdArray.Contains(it.EntryBusinessId) && it.EntryDate >= startDate && it.EntryDate <= endDate).ToListAsync();
            //入账未审核费用
            var queryIndustryCustomerMessageList = await _context.IndustryCustomerMessage.Where(x => !x.IsDeleted && x.EntryAuditState == "已入账,未审核" && belongingBusinessIdArray.Contains(x.EntryBusinessId) && x.EntryTime >= startDate && x.EntryTime <= endDate).ToListAsync();
            //年审入账费用
            var queryOneStopAnnualAuditList = await _context.OneStopAnnualAudit.Where(x => !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //年检入账费用
            var queryOneStopAnnualDetectionList = await _context.OneStopAnnualDetection.Where(x => !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //从业资格证入账费用
            var queryOneStopQualificationList = await _context.OneStopQualification.Where(x => !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //过户入账费用
            var queryOneStopTransferList = await _context.OneStopTransfer.Where(x => !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //工商营业执照入账费用
            var queryOneStopBusinessLicenseList = await _context.OneStopBusinessLicense.Where(x => !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate).ToListAsync();
            //保险入账费用
            var queryOneStopInSuranceList = await (from x in _context.OneStopInSurance
                                                   join s in _context.OneStopinSurancePurchaseTypes
                                                   on x.Id equals s.OneStopinSuranceId
                                                   where !x.IsDeleted && x.RecordedState != "退回" && belongingBusinessIdArray.Contains(x.BelongsPersonId) && x.PurchaseDate >= startDate && x.PurchaseDate <= endDate && !s.IsDeleted
                                                   select new OneStopDto
                                                   {
                                                       EntryMoney = s.CommissionOneMoney,
                                                       BelongsPerson = x.BelongsPerson,
                                                       BelongsPersonId = x.BelongsPersonId
                                                   }).ToListAsync();

            //获取用户信息
            var queryUsersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();
            
            foreach (var item in belongingBusinessIdArray)
            {
                //行业入账
                var industryCustomerMessageList = queryIndustryCustomerMessageList.Where(x => x.EntryBusinessId == item && x.CarType == "行业车").ToList();
                var recordEntryFoundationList = queryRecordEntryFoundationList.Where(x => x.EntryBusinessId == item && x.CarType == "行业车").ToList();

                //个人入账
                var personalIndustryCustomerMessageList = queryIndustryCustomerMessageList.Where(x => x.EntryBusinessId == item && x.CarType == "个人车辆");
                var personalRecordEntryFoundationList = queryRecordEntryFoundationList.Where(x => x.EntryBusinessId == item && x.CarType == "个人车辆").ToList();

                //一站式入账(年审+年检+从业资格证+工商营业执照+过户)
                var oneStopAnnualAuditList = queryOneStopAnnualAuditList.Where(x => x.BelongsPersonId == item).ToList();
                var oneStopAnnualDetectionList = queryOneStopAnnualDetectionList.Where(x => x.BelongsPersonId == item).ToList();
                var oneStopQualificationList = queryOneStopQualificationList.Where(x => x.BelongsPersonId == item).ToList();
                var oneStopTransferList = queryOneStopTransferList.Where(x => x.BelongsPersonId == item).ToList();
                var oneStopBusinessLicenseList = queryOneStopBusinessLicenseList.Where(x => x.BelongsPersonId == item).ToList();

                //保险入账
                var oneStopInSuranceList = queryOneStopInSuranceList.Where(x => x.BelongsPersonId == item).ToList();

                RecordEntryFoundationDto recordEntryFoundationDto = new();
                recordEntryFoundationDto.BelongingBusinessId = item;
                recordEntryFoundationDto.BelongingBusinessName = queryUsersList.Where(x => x.Id == item).FirstOrDefault().RealName;
                recordEntryFoundationDto.EntryAmount = industryCustomerMessageList.Sum(x=>x.Money) + recordEntryFoundationList.Sum(x=>x.EntryAmount) ;
                recordEntryFoundationDto.PersonalEntryAmount = personalIndustryCustomerMessageList.Sum(x => x.Money) + personalRecordEntryFoundationList.Sum(x => x.EntryAmount);
                recordEntryFoundationDto.OneStopEntryAmount = oneStopAnnualAuditList.Sum(x=>x.AnnualAuditFees) + oneStopAnnualDetectionList.Sum(x=>x.DetectionFees) + oneStopQualificationList.Sum(x=>x.Amount) + oneStopTransferList.Sum(x=>x.TransferFees)+ oneStopBusinessLicenseList.Sum(x=>x.BusinessLicenseFees);
                recordEntryFoundationDto.InSuranceEntryAmount = oneStopInSuranceList.Sum(x=>x.EntryMoney);

                queryList.Add(recordEntryFoundationDto);

            }

            return queryList;
        }

        /// <summary>
        /// 获取用户该月的行业入账客户列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="searchValue">查询条件</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetbelongingBusinessIdRecordedCustomerListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            //查询入账记录查询基础数据
            var queryRecordEntryFoundation = _context.RecordEntryFoundation.Where(it =>it.EntryBusinessId == belongingBusinessId && it.CarType == "行业车" && it.EntryDate >= startDate && it.EntryDate <= endDate);
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(it =>!it.IsDeleted && it.EntryAuditState == "已入账,未审核" && it.EntryBusinessId == belongingBusinessId && it.CarType == "行业车" && it.EntryTime >= startDate && it.EntryTime <= endDate);
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryRecordEntryFoundation = queryRecordEntryFoundation.Where(x => x.CostomerUnit.Contains(searchValue));
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(searchValue));
            }

            var queryRecordEntryIndustryList = await (from f in _context.RecordEntryIndustry
                                                      join e in queryRecordEntryFoundation
                                                      on f.IndustryCustomerAccountId equals e.IndustryCustomerAccountId
                                                      where f.CostomerUnit == e.CostomerUnit && f.BelongingBusinessId == belongingBusinessId && f.CostType == e.CostType
                                                      select new RecordEntryIndustryDto
                                                      {
                                                          CostomerUnit = f.CostomerUnit,
                                                          CarSum = f.CarSum,
                                                          IndustryCustomerAccountId = f.IndustryCustomerAccountId,
                                                          CostType = f.CostType,
                                                          EntryAmounts = e.EntryAmount,
                                                          EntryDate = f.EntryDate,
                                                          EntryDateStr = e.EntryDate == null ? "" : e.EntryDate.Value.ToString("yyyy-MM-dd"),
                                                          EntryBusiness = e.EntryBusiness,
                                                          EntryType = e.EntryType,
                                                          EntryAuditState = "已审核"
                                                      }).ToListAsync();
            var queryRecordEntryFoundationGroupBy = queryRecordEntryIndustryList.GroupBy(x => new { x.CostomerUnit, x.CostType, x.IndustryCustomerAccountId }).Select(x => x.First()).ToList();

            var queryIndustryCustomerMessageList = await (from i in queryIndustryCustomerMessage
                                                          select new RecordEntryIndustryDto
                                                          {
                                                              CostomerUnit = i.CostomerUnit,
                                                              IndustryCustomerAccountId = i.IndustryCustomerAccountId,
                                                              CostType = i.FeeType,
                                                              EntryAmounts = i.Money,
                                                              EntryDate = i.EntryTime,
                                                              EntryDateStr = i.EntryTime == null ? "" : i.EntryTime.Value.ToString("yyyy-MM-dd"),
                                                              EntryBusiness = i.EntryBusiness,
                                                              EntryType = i.EntryType,
                                                              EntryAuditState = "未审核",
                                                              BasicinformationId = i.BasicinformationId
                                                          }).ToListAsync();
            var queryIndustryCustomerMessageListGroupBy = queryIndustryCustomerMessageList.GroupBy(x => new { x.IndustryCustomerAccountId }).Select(x => x.First()).ToList();

            var query = queryRecordEntryFoundationGroupBy.Concat(queryIndustryCustomerMessageListGroupBy).ToList();

            //按入账时间倒序排序
            query = query.OrderByDescending(x => x.EntryDate).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            //分页
            var queryList = query.Skip(skip).Take(pageSize).ToList();

            //未审核的车辆数据从基础资料取
            var queryCostomerUnitArray = queryList.Where(x => x.EntryAuditState == "未审核").Select(x => x.CostomerUnit).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => queryCostomerUnitArray.Contains(x.CostomerUnit)).ToListAsync();
            var queryIndustryCustomerAccountIdArray = queryList.Where(x => x.EntryAuditState == "未审核").Select(x => x.IndustryCustomerAccountId).ToArray();
            var industryCustomerMessageList = queryIndustryCustomerMessageList.Where(x => queryIndustryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId)).ToList();

            //已审核的车辆数据从入账记录查询基础表取
            var industryCustomerAccountIdArray = queryList.Where(x => x.EntryAuditState == "已审核").Select(x => x.IndustryCustomerAccountId).ToArray();
            var recordEntryFoundationList = queryRecordEntryIndustryList.Where(x => industryCustomerAccountIdArray.Contains(x.IndustryCustomerAccountId)).ToList();

            foreach (var item in queryList)
            {
                if (item.EntryAuditState == "已审核")
                {
                    var entryCarNumList = recordEntryFoundationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.IndustryCustomerAccountId == item.IndustryCustomerAccountId && x.CostType == item.CostType).ToList();
                    item.EntryCarNum = entryCarNumList.Count.ToString();
                    item.EntryAmounts = entryCarNumList.Sum(a => a.EntryAmounts);
                }
                else if(item.EntryAuditState == "未审核")
                {
                    var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit).ToList();
                    item.CarSum = basicInformationList.GroupBy(x => x.CarNum).Select(x => x.First()).ToList().Count.ToString();

                    var entryCarNumList = industryCustomerMessageList.Where(x => x.IndustryCustomerAccountId == item.IndustryCustomerAccountId).ToList();
                    item.EntryCarNum = entryCarNumList.Count.ToString();
                    item.EntryAmounts = entryCarNumList.Sum(x=>x.EntryAmounts);
                }
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = query.Count,
                page = pageIndex,
                pagesize = pageSize
            };

        }

        /// <summary>
        /// 获取用户该月的个人货车入账客户列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetbelongingBusinessIdPersonalRecordedCustomerListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            //已审核的车辆数据从入账记录查询基础表取
            var queryPersonalRecordEntryFoundation = _context.RecordEntryFoundation.Where(item => belongingBusinessId==item.EntryBusinessId && item.CarType == "个人车辆" && item.EntryDate >= startDate && item.EntryDate <= endDate);
            //未审核的数据从行业入账审核表取
            var queryIndustryCustomerMessage = _context.IndustryCustomerMessage.Where(item =>!item.IsDeleted && item.CarType == "个人车辆" && belongingBusinessId==item.EntryBusinessId && item.EntryAuditState == "已入账,未审核" && item.EntryTime >= startDate && item.EntryTime <= endDate);
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryPersonalRecordEntryFoundation = queryPersonalRecordEntryFoundation.Where(x => x.CostomerUnit.Contains(searchValue));
                queryIndustryCustomerMessage = queryIndustryCustomerMessage.Where(x => x.CostomerUnit.Contains(searchValue));
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            //已审核的数据
            var queryPersonalRecordEntryFoundationList = await queryPersonalRecordEntryFoundation.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryAmounts = x.EntryAmount,
                CarNum = x.CarNum,
                CostType = x.CostType,
                EntryDate = x.EntryDate,
                EntryDateStr = x.EntryDate == null ? "" : x.EntryDate.Value.ToString("yyyy-MM-dd"),
                NextTimePayDateStr = x.NextTimePayDate == null ? "" : x.NextTimePayDate.Value.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = "已审核"
            }).ToListAsync();

            //未审核的数据
            var queryIndustryCustomerMessageList = await queryIndustryCustomerMessage.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                EntryAmounts = x.Money,
                CarNum = x.CarNum,
                CostType = x.FeeType,
                EntryDate = x.EntryTime,
                EntryDateStr = x.EntryTime == null ? "" : x.EntryTime.Value.ToString("yyyy-MM-dd"),
                NextTimePayDateStr = x.ServiceEndTime == null ? "" : x.ServiceEndTime.Value.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = "未审核"
            }).ToListAsync();

            var query = queryPersonalRecordEntryFoundationList.Concat(queryIndustryCustomerMessageList).ToList();

            //按入账时间倒序排序
            query = query.OrderByDescending(x => x.EntryDate).ToList();

            var queryList =query.Skip(skip).Take(pageSize).ToList();

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = query.Count,
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取用户该月的一站式入账车辆列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetBelongingBusinessIdOneStopCarListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            //查询出一站式五个类型的表数据
            var queryOneStopAnnualAudit = _context.OneStopAnnualAudit.Where(item =>!item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            var queryOneStopAnnualDetection = _context.OneStopAnnualDetection.Where(item => !item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            var queryOneStopBusinessLicense = _context.OneStopBusinessLicense.Where(item => !item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            var queryOneStopQualification = _context.OneStopQualification.Where(item => !item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            var queryOneStopTransfer = _context.OneStopTransfer.Where(item => !item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryOneStopAnnualAudit = queryOneStopAnnualAudit.Where(x => x.CarNum.Contains(searchValue));
                queryOneStopAnnualDetection = queryOneStopAnnualDetection.Where(x => x.CarNum.Contains(searchValue));
                queryOneStopBusinessLicense = queryOneStopBusinessLicense.Where(x => x.CarNum.Contains(searchValue));
                queryOneStopQualification = queryOneStopQualification.Where(x => x.Name.Contains(searchValue));
                queryOneStopTransfer = queryOneStopTransfer.Where(x => x.CarNum.Contains(searchValue));
            }

            var queryOneStopAnnualAuditList = await queryOneStopAnnualAudit.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                EntryAmounts = x.AnnualAuditFees,
                CarNum = x.CarNum,
                CostType = "年审",
                EntryDate = x.PurchaseDate,
                EntryDateStr = x.PurchaseDate.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = x.RecordedState == "已审核" ? x.RecordedState : "未审核",
            }).ToListAsync();

            var queryOneStopAnnualDetectionList = await queryOneStopAnnualDetection.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                EntryAmounts = x.DetectionFees,
                CarNum = x.CarNum,
                CostType = "年检",
                EntryDate = x.PurchaseDate,
                EntryDateStr = x.PurchaseDate.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = x.RecordedState == "已审核" ? x.RecordedState : "未审核",
            }).ToListAsync();

            var queryOneStopBusinessLicenseList = await queryOneStopBusinessLicense.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                EntryAmounts = x.BusinessLicenseFees,
                CarNum = x.CarNum,
                CostType = "工商营业执照",
                EntryDate = x.PurchaseDate,
                EntryDateStr = x.PurchaseDate.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = x.RecordedState == "已审核" ? x.RecordedState : "未审核",
            }).ToListAsync();

            var queryOneStopQualificationList = await queryOneStopQualification.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                EntryAmounts = x.Amount,
                CarNum = x.Name,
                CostType = "从业资格证",
                EntryDate = x.PurchaseDate,
                EntryDateStr = x.PurchaseDate.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = x.RecordedState == "已审核" ? x.RecordedState : "未审核",
            }).ToListAsync();

            var queryOneStopTransferList = await queryOneStopTransfer.Select(x => new RecordEntryIndustryDto
            {
                Id = x.Id,
                EntryAmounts = x.TransferFees,
                CarNum = x.CarNum,
                CostType = "过户",
                EntryDate = x.PurchaseDate,
                EntryDateStr = x.PurchaseDate.ToString("yyyy-MM-dd"),
                EntryType = x.EntryType,
                EntryAuditState = x.RecordedState == "已审核" ? x.RecordedState : "未审核",
            }).ToListAsync();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            //将五个类型的数据进行拼接
            var query = queryOneStopAnnualAuditList.Concat(queryOneStopAnnualDetectionList).ToList();
            query = query.Concat(queryOneStopBusinessLicenseList).ToList();
            query = query.Concat(queryOneStopQualificationList).ToList();
            query = query.Concat(queryOneStopTransferList).ToList();

            var queryList = query.OrderByDescending(x => x.EntryDate).Skip(skip).Take(pageSize).ToList();

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = query.Count,
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取用户该月的保险入账车辆列表
        /// </summary>
        /// <param name="startDateStr">开始日期字符串</param>
        /// <param name="endDateStr">结束日期字符串</param>
        /// <param name="belongingBusinessId">业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryIndustryDto>> GetBelongingBusinessIdInSuranceCarListAsync(string startDateStr, string endDateStr, string belongingBusinessId, string searchValue, int pageIndex, int pageSize)
        {
            var startDate = DateTime.Parse(startDateStr);
            var endDate = DateTime.Parse(endDateStr);

            //保险入账
            var queryOneStopAnnualAudit = _context.OneStopInSurance.Where(item => !item.IsDeleted && item.RecordedState != "退回" && belongingBusinessId == item.BelongsPersonId && item.PurchaseDate >= startDate && item.PurchaseDate <= endDate);
            var queryOneStopinSurancePurchaseTypes = _context.OneStopinSurancePurchaseTypes.Where(item => !item.IsDeleted);
          
            if (!string.IsNullOrEmpty(searchValue))
            {
                queryOneStopinSurancePurchaseTypes = queryOneStopinSurancePurchaseTypes.Where(x => x.CarNum.Contains(searchValue));
            }

            var query = await (from s in queryOneStopAnnualAudit
                               join o in queryOneStopinSurancePurchaseTypes
                               on s.Id equals o.OneStopinSuranceId
                               select new RecordEntryIndustryDto
                               {
                                   Id = o.Id,
                                   OneStopinSuranceId = s.Id,
                                   CarNum = o.CarNum,
                                   CostomerUnit = s.CustomerUnit,
                                   EntryDate = s.PurchaseDate,
                                   EntryDateStr = s.PurchaseDate.ToString("yyyy-MM-dd"),
                                   EntryType = s.EntryType,
                                   InSuranceType = o.InSuranceTypes,
                                   EntryAmounts = o.CommissionOneMoney,
                                   EntryAuditState = s.RecordedState == "已审核" ? s.RecordedState : "未审核",
                               }).ToListAsync();

            //根据保险主表id跟车牌分组，一辆车购买多个险种只展示一辆车，如果一辆车入过多次保险，也展示多次
            var queryGroup = query.GroupBy(x => new { x.OneStopinSuranceId, x.CarNum }).Select(x => x.First()).ToList();

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);
            var queryList = queryGroup.OrderByDescending(x => x.EntryDate).Skip(skip).Take(pageSize).ToList();

            //只查询分页后对应主表id的保险种类数据
            var queryOneStopinSuranceIdArray = queryList.Select(x => x.OneStopinSuranceId).ToArray();
            var oneStopinSurancePurchaseTypesList = query.Where(x => queryOneStopinSuranceIdArray.Contains(x.OneStopinSuranceId)).ToList();
            foreach (var item in queryList)
            {
                var list = oneStopinSurancePurchaseTypesList.Where(x => x.OneStopinSuranceId == item.OneStopinSuranceId && x.CarNum == item.CarNum).ToList();
                item.InSuranceType = list.Select(x => x.InSuranceType).Join(","); //拼接该辆车购买的险种
                item.EntryAmounts = list.Sum(x => x.EntryAmounts);//计算出该辆车的入账费用==该辆车所有购买险种的提成1之和
            }

            return new PagedResult<RecordEntryIndustryDto>
            {
                rows = queryList,
                records = query.Count,
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取客户该批次的车辆明细列表
        /// </summary>
        /// <param name="entryAuditState">入账状态</param>
        /// <param name="industryCustomerAccountId">入账id</param>
        /// <param name="costomerUnit">客户名称</param>
        /// <param name="costType">费用类型</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<RecordEntryDetailedDto>> GetRecordedCustomerDetailedListAsync(string entryAuditState, string industryCustomerAccountId, string costomerUnit, string costType, int pageIndex, int pageSize)
        {

            industryCustomerAccountId = ( industryCustomerAccountId == "null" ? null : industryCustomerAccountId);

            List<RecordEntryDetailedDto> queryList = new();
            int records = 0;
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            if (entryAuditState == "已审核")
            {
                var queryRecordEntryFoundationList = _context.RecordEntryFoundation.Where(item => item.CostomerUnit == costomerUnit && item.IndustryCustomerAccountId == industryCustomerAccountId && item.CostType == costType && item.CarType == "行业车");

                queryList = await queryRecordEntryFoundationList.Select(x => new RecordEntryDetailedDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    NextTimePayDateStr = x.NextTimePayDate.Value.ToString("yyyy-MM-dd"),
                    EntryDateStr = x.EntryDate.Value.ToString("yyyy-MM-dd"),
                    EntryBusiness = x.EntryBusiness,
                    EntryAmount = x.EntryAmount,
                }).Skip(skip).Take(pageSize).ToListAsync();

                records = queryRecordEntryFoundationList.Count();
            }
            else if(entryAuditState == "未审核")
            {
                var queryRecordEntryFoundationList = _context.IndustryCustomerMessage.Where(item =>!item.IsDeleted && item.IndustryCustomerAccountId == industryCustomerAccountId && item.EntryAuditState == "已入账,未审核");

                queryList = await queryRecordEntryFoundationList.Select(x => new RecordEntryDetailedDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    NextTimePayDateStr = x.ServiceEndTime == null ? "" : x.ServiceEndTime.Value.ToString("yyyy-MM-dd"),
                    EntryDateStr = x.EntryTime == null ? "" : x.EntryTime.Value.ToString("yyyy-MM-dd"),
                    EntryBusiness = x.EntryBusiness,
                    EntryAmount = x.Money,
                }).Skip(skip).Take(pageSize).ToListAsync();

                records = queryRecordEntryFoundationList.Count();
            }

            return new PagedResult<RecordEntryDetailedDto>
            {
                rows = queryList,
                records = records,
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期客户数和安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var queryBasicInformationList = await _context.BasicInformation
                .Where(b => !b.IsDeleted
                            && b.ServiceFee > 0
                            && b.UseState == "在网"
                            && b.BelongingBusinessId != null
                            && belongingBusinessIdArray.Contains(b.BelongingBusinessId)
                            && b.NextTimePayDate < currentDate)
                .Select(b => new BasicInformationEntity
                {
                    Id = b.Id,
                    NextTimePayDate = b.NextTimePayDate,
                    ServiceFee = b.ServiceFee,
                    BelongingBusinessId = b.BelongingBusinessId,
                    CostomerUnit = b.CostomerUnit
                })
                .ToListAsync();

            var basicInformationIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();

            var queryInstallAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted
                            && basicInformationIdArray.Contains(x.BasicInformationId)
                            && x.PaymentState != "已回款")
                .Select(x => new AppInstallAccountDto
                {
                    BasicInformationId = x.BasicInformationId,
                    PaymentMode = x.PaymentMode,
                    InstallDate = x.InstallDate,
                    BelongingBusinessId = x.BelongingBusinessId,
                    NotReceivedAmount = x.NotReceivedAmount
                })
                .ToListAsync();

            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var installAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款"
                            && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId))
                .ToListAsync();

            var usersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            var startDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var endDate = startDate.AddMonths(1);

            var queryCustomerFollowRecordList = await _context.CustomerFollowRecord
                .Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进"
                            && belongingBusinessIdArray.Contains(x.FollowUpPersonId)
                            && x.LastFollowUpDate >= startDate && x.LastFollowUpDate < endDate)
                .ToListAsync();

            var queryUserList = await _context.Users
                .Where(x => !x.IsDeleted && belongingBusinessIdArray.Contains(x.Id))
                .ToListAsync();

            var loginNameList = queryUserList.Select(x => x.LoginName).ToList();
            var queryPrivateTruckChangeContentList = await _context.PrivateTruckChangeContent
                .Where(x => loginNameList.Contains(x.Creator)
                            && x.CreateDateTime >= startDate && x.CreateDateTime < endDate)
                .ToListAsync();

            List<AppCarCostInformationDto> appCarCostInformationList = new();

            foreach (var belongingBusinessId in belongingBusinessIdArray)
            {
                var basicInformationList = queryBasicInformationList
                    .Where(x => x.BelongingBusinessId == belongingBusinessId).ToList();

                var costomerUnitCount = basicInformationList
                    .GroupBy(x => x.CostomerUnit)
                    .Select(x => x.First())
                    .Count()
                    .ToString();

                var installCount = installAccountList
                    .Where(x => x.BelongingBusinessId == belongingBusinessId)
                    .Count()
                    .ToString();

                var serviceFeeAmount = CalcServiceFee(basicInformationList, installAccountDict, currentDate).ToString();

                var installFeeAmount = installAccountList
                    .Where(x => x.BelongingBusinessId == belongingBusinessId)
                    .Sum(x => x.NotReceivedAmount)
                    .ToString();

                var belongingBusiness = usersList.FirstOrDefault(x => x.Id == belongingBusinessId)?.RealName;

                var followCount = queryCustomerFollowRecordList
                    .Where(x => x.FollowUpPersonId == belongingBusinessId)
                    .GroupBy(x => x.CustomerName)
                    .Select(x => x.First())
                    .Count();

                var loginName = queryUserList.FirstOrDefault(x => x.Id == belongingBusinessId)?.LoginName;
                var privateCarFollowCount = queryPrivateTruckChangeContentList
                    .Where(x => x.Creator == loginName)
                    .GroupBy(x => x.BasicInformationId)
                    .Select(x => x.First())
                    .Count();

                AppCarCostInformationDto appCarCostInformationDto = new()
                {
                    ServiceFeeExpireCostomerUnitCount = costomerUnitCount,
                    InstallFeeExpireCarCount = installCount,
                    ServiceFeeExpireAmount = serviceFeeAmount,
                    InstallFeeExpireAmount = installFeeAmount,
                    FollowCount = followCount.ToString(),
                    PrivateCarFollowCount = privateCarFollowCount.ToString(),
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

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && x.UseState == "在网" && x.CarType == "行业车" && belongingBusinessId.Equals(x.BelongingBusinessId) && x.NextTimePayDate < currentDate).OrderBy(x => x.CostomerUnit);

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

            var installAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && belongingBusinessId.Equals(x.BelongingBusinessId));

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

            var startDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

            var endDate = startDate.AddMonths(1);

            if (costType == "服务费")
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState == "在网" && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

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

                var basicInformationList = await queryBasicInformation.ToListAsync();

                // 获取基础信息的ID数组
                var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

                // 获取不挂账且未回款的安装账户列表
                var queryInstallAccountList = await _context.InstallAccount
                    .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                    .ToListAsync();

                // 使用字典来加快查找速度
                var installAccountDict = queryInstallAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                if (basicInformationList.Count > 0)
                {
                    basicInformationList = basicInformationList
                            .Where(item => !installAccountDict.ContainsKey(item.Id))
                            .ToList();
                }

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                var filteredBasicInformationList = basicInformationList.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CarNum = x.CarNum,
                    CostomerUnit = x.CostomerUnit,
                    CostType = "服务费",
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                }).Skip(skip).Take(pageSize).ToList();

                appCarCostInformationSelect= new PagedResult<AppCarCostInformationDto>
                {
                    rows = filteredBasicInformationList,
                    records = filteredBasicInformationList.Count,
                    page = pageIndex,
                    pagesize = pageSize
                };
            }
            else if (costType == "安装费")
            {
                var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (dateType == "近三月")
                {
                    endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                    startDate = endDate.AddMonths(-3);
                    queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate >= startDate && x.InstallDate < endDate);
                }
                else if (dateType == "超三月")
                {
                    var dateTime = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(-3);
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
        /// 获取该业务员所属小组成员的个人车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateType">时间类型（近三月、超三月、本月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetPrivateCarInformationListAsync(string dateStr, string[] belongingBusinessIdArray, string belongingBusinessId, string costType, string dateType, string searchValue, int pageIndex, int pageSize)
        {
            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            if (costType == "服务费")
            {
                var appCarCostInformationList = await GetPrivateCarServiceFeeInformation(dateStr, belongingBusinessIdArray, belongingBusinessId, costType, dateType, searchValue);

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                var filteredPrivateInstallAccountList = appCarCostInformationList.Skip(skip).Take(pageSize).ToList();

                appCarCostInformationSelect = new PagedResult<AppCarCostInformationDto>
                {
                    rows = filteredPrivateInstallAccountList,
                    records = appCarCostInformationList.Count,
                    page = pageIndex,
                    pagesize = pageSize
                };
            }
            else if (costType == "安装费")
            {
                var queryPrivateList =await GetPrivateCarInstallFeeInformation(dateStr, belongingBusinessIdArray, belongingBusinessId, costType, dateType, searchValue);
                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                var filteredPrivateInstallAccountList = queryPrivateList.Skip(skip).Take(pageSize).ToList();

                appCarCostInformationSelect = new PagedResult<AppCarCostInformationDto>
                {
                    rows = filteredPrivateInstallAccountList,
                    records = queryPrivateList.Count,
                    page = pageIndex,
                    pagesize = pageSize
                };
            }

            return appCarCostInformationSelect;
        }

        /// <summary>
        /// 导出该业务员所属小组成员的个人车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="costType">费用类型</param>
        /// <param name="dateType">时间类型（近三月、超三月、本月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportPrivateCarInformationListAsync(string dateStr, string[] belongingBusinessIdArray, string belongingBusinessId, string costType, string dateType, string searchValue)
        {
            StatusDto dto = new();
            List<AppCarCostInformationDto> appCarCostInformationDtos = new();
            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("业务员", typeof(string));

            if (costType == "服务费")
            {
                dt.Columns.Add("服务费", typeof(string));
                dt.Columns.Add("累计欠款", typeof(string));
                dt.Columns.Add("客户名称", typeof(string));
                dt.Columns.Add("下次缴费时间", typeof(string));
                dt.Columns.Add("最近跟进时间", typeof(string));

                appCarCostInformationDtos = await GetPrivateCarServiceFeeInformation(dateStr, belongingBusinessIdArray, belongingBusinessId, costType, dateType, searchValue);

            }
            else if (costType == "安装费")
            {
                dt.Columns.Add("未收金额", typeof(string));
                dt.Columns.Add("客户名称", typeof(string));
                dt.Columns.Add("安装时间", typeof(string));
                dt.Columns.Add("最近跟进时间", typeof(string));

                appCarCostInformationDtos = await GetPrivateCarInstallFeeInformation(dateStr, belongingBusinessIdArray, belongingBusinessId, costType, dateType, searchValue);
            }

            try
            {
                if (appCarCostInformationDtos.Count > 0)
                {
                    foreach (AppCarCostInformationDto ve in appCarCostInformationDtos)
                    {
                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["车牌号"] = ve.CarNum;
                        row["车载号"] = ve.TerminalID;
                        row["业务员"] = ve.BelongingBusiness;
                        if (costType == "服务费")
                        {
                            row["服务费"] = ve.ServiceFee;
                            row["累计欠款"] = ve.AccumulatedServiceFee;
                            row["客户名称"] = ve.CostomerUnit;
                            row["下次缴费时间"] = ve.NextTimePayDate?? "";

                        }
                        else if (costType == "安装费")
                        {
                            row["未收金额"] = ve.NotReceivedAmount;
                            row["客户名称"] = ve.CostomerUnit;
                            row["安装时间"] = ve.InstallDate?? "";

                        }
                        row["最近跟进时间"] = ve.LastFollowUpDateStr?? "";

                        dt.Rows.Add(row);
                    }
                    var fileName = "PrivateCarDebt";

                    var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                    var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                    dto.Success = flag;
                    dto.Url = getpath;
                    dto.Message = flag ? "导出成功" : "导出失败";

                    return dto;
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "导出失败";
                    return dto;
                }

            }
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = "导出失败" + ex.ToString();
                return dto;
            }
        }

        private async Task<List<AppCarCostInformationDto>> GetPrivateCarServiceFeeInformation(string dateStr, string[] belongingBusinessIdArray, string belongingBusinessId, string costType, string dateType, string searchValue)
        {
            var currentDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

            // ===== 基础信息查询 =====
            var queryBasicInformation = _context.BasicInformation
                .Where(x => !x.IsDeleted
                            && x.ServiceFee > 0
                            && x.UseState == "在网"
                            && x.CarType == "个人车辆"
                            && x.NextTimePayDate < currentDate);

            if (belongingBusinessId.IsNotBlank())
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
                queryBasicInformation = queryBasicInformation.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            if (!string.IsNullOrEmpty(searchValue))
                queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));

            // ===== 时间类型过滤 =====
            var firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var threeMonthsAgo = currentDate.AddMonths(-3);
            var halfYearAgo = currentDate.AddMonths(-6);

            if (dateType == "本月")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= firstDayOfMonth && x.NextTimePayDate <= lastDayOfMonth);
            else if (dateType == "超三月")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= halfYearAgo && x.NextTimePayDate < threeMonthsAgo);
            else if (dateType == "超半年")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < halfYearAgo);
            else if (dateType == "已到期" || dateType == "服务费到期车辆" || dateType == "超三月未跟进")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);

            var basicInformationList = await queryBasicInformation.ToListAsync();
            var basicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

            // ===== 安装账户列表 =====
            var installAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                .Select(x => new AppInstallAccountDto
                {
                    BasicInformationId = x.BasicInformationId,
                    InstallDate = x.InstallDate,
                    PaymentMode = x.PaymentMode
                }).ToListAsync();

            var installAccountDict = installAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var threeMonthsDateTime = currentDate.AddMonths(-3);

            var appCarCostInformationList = basicInformationList.Select(b =>
            {
                // 计算该客户下所有车辆服务费总和
                var customerVehicles = basicInformationList.Where(a => a.Id == b.Id);
                var totalServiceFee = CalcServiceFee(customerVehicles, installAccountDict, currentDate);

                return new AppCarCostInformationDto
                {
                    Id = b.Id,
                    CarNum = b.CarNum,
                    CostomerUnit = b.CostomerUnit,
                    ServiceFeeDecimal = b.ServiceFee,
                    ServiceFee = b.ServiceFee.ToString(),
                    TerminalID = b.TerminalID,
                    BelongingBusiness = b.BelongingBusiness,
                    CostType = "服务费",
                    NextTimePayDateTime = b.NextTimePayDate,
                    NextTimePayDate = b.NextTimePayDate?.ToString("yyyy-MM-dd"),
                    AccumulatedServiceFee = totalServiceFee.ToString()
                };
            })
            .Where(x => dateType == "超三月未跟进"
            ? (x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime)
            : x.AccumulatedServiceFee != "0")
            .ToList();

            return appCarCostInformationList;
        }

        private async Task<List<AppCarCostInformationDto>> GetPrivateCarInstallFeeInformation(string dateStr, string[] belongingBusinessIdArray, string belongingBusinessId, string costType, string dateType, string searchValue)
        {
            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.CarType == "个人车辆" && x.PaymentState != "已回款");

            if (belongingBusinessId.IsNotBlank())
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
            {
                queryInstallAccount = queryInstallAccount.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (dateType == "超一月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var startDate = endDate.AddMonths(-3);
                var oneMonthAgo = endDate.AddMonths(-1);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= startDate && x.InstallDate < oneMonthAgo);
            }
            else if (dateType == "超三月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);
                var threeMonthsAgo = endDate.AddMonths(-3);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= halfYearAgo && x.InstallDate < threeMonthsAgo);
            }
            else if (dateType == "超半年")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate < halfYearAgo);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));
            }

            var queryPrivateInstallAccount = await queryInstallAccount.ToListAsync();
            var basicInformationIdList = queryPrivateInstallAccount.Select(x => x.BasicInformationId).ToList();
            var privateTruckChangeContentList = await _context.PrivateTruckChangeContent.Where(x => basicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
            var privateTruckChangeContentGroupByList = privateTruckChangeContentList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BasicInformationId).Select(g => g.First()).ToList();

            var threeMonthsDateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

            var queryPrivateList = (from i in queryPrivateInstallAccount
                                    join a in privateTruckChangeContentGroupByList on i.BasicInformationId equals a.BasicInformationId into gj
                                    from x in gj.DefaultIfEmpty()
                                    select new AppCarCostInformationDto()
                                    {
                                        Id = i.Id,
                                        BasicInformationId = i.BasicInformationId,
                                        CarNum = i.CarNum,
                                        CostomerUnit = i.CostomerUnit,
                                        NotReceivedAmount = i?.NotReceivedAmount.ToString(),
                                        TerminalID = i.TerminalID,
                                        BelongingBusiness = i.BelongingBusiness,
                                        CostType = "安装费",
                                        InstallDate = Convert.ToDateTime(i.InstallDate).ToString("yyyy-MM-dd"),
                                        LastFollowUpDate = x?.CreateDateTime
                                    }).Where(x => dateType != "超三月未跟进" || (x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime)).ToList();

            return queryPrivateList;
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

            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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

            var appCarCostInformationList = await queryServiceFeeBasicInformationByCustomerUnit(dateStr, belongingBusinessId, belongingBusinessIdArray, dateType, searchValue);
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);
            var pagedList = appCarCostInformationList.Skip(skip).Take(pageSize).ToList();

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = pagedList,
                records = appCarCostInformationList.Count,
                page = pageIndex,
                pagesize = pageSize
            };
        }

        /// <summary>
        /// 导出该业务员小组的服务费车辆信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="searchValue">前端传过来的搜索值</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportServiceFeeBasicInformationByCustomerUnitAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string searchValue)
        {
            var appCarCostInformationList = await queryServiceFeeBasicInformationByCustomerUnit(dateStr, belongingBusinessId, belongingBusinessIdArray, dateType, searchValue);
            StatusDto dto = new();
            try
            {
                if (appCarCostInformationList.Count > 0)
                {
                    var costomerUnitList = appCarCostInformationList.Select(x => x.CostomerUnit).ToList();
                    var paymentSingleExportRecords = await _context.PaymentSingleExportRecord.Where(x => costomerUnitList.Contains(x.CostomerUnit)).ToListAsync();
                    var paymentSingleExportRecordGroupBys = paymentSingleExportRecords.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

                    //添加Excel列头
                    DataTable dt = new();
                    dt.Columns.Add("客户名称", typeof(string));
                    dt.Columns.Add("到期数量", typeof(string));
                    dt.Columns.Add("服务费总欠款", typeof(string));
                    dt.Columns.Add("业务员", typeof(string));
                    dt.Columns.Add("最近跟进时间", typeof(string));
                    dt.Columns.Add("最近导出对账时间", typeof(string));

                    foreach (AppCarCostInformationDto ve in appCarCostInformationList)
                    {
                        var paymentSingleExportRecord = paymentSingleExportRecordGroupBys.FirstOrDefault(x => x.CostomerUnit == ve.CostomerUnit);

                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["客户名称"] = ve.CostomerUnit;
                        row["到期数量"] = ve.CarCount;
                        row["服务费总欠款"] = ve.ServiceExpirationFee;
                        row["业务员"] = ve.BelongingBusiness;
                        row["最近跟进时间"] = ve.LastFollowUpDateStr??"";
                        row["最近导出对账时间"] = paymentSingleExportRecord?.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                        dt.Rows.Add(row);
                    }
                    var fileName = "IndustryServiceDebt";

                    var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                    var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                    dto.Success = flag;
                    dto.Url = getpath;
                    dto.Message = flag ? "导出成功" : "导出失败";

                    return dto;
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "导出失败";
                    return dto;
                }

            }
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = "导出失败" + ex.ToString();
                return dto;
            }
        }

        private async Task<List<AppCarCostInformationDto>> queryServiceFeeBasicInformationByCustomerUnit(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string searchValue)
        {
            var currentDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

            // ===== 基础信息查询 =====
            var queryBasicInformation = _context.BasicInformation
                .Where(x => !x.IsDeleted
                            && x.ServiceFee > 0
                            && x.UseState == "在网"
                            && x.NextTimePayDate < currentDate
                            && x.CarType == "行业车");

            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            else if (belongingBusinessIdArray != null && belongingBusinessIdArray.Any(x => !string.IsNullOrEmpty(x)))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.CarNum.Contains(searchValue) || x.CostomerUnit.Contains(searchValue));
            }

            // ===== 时间类型过滤 =====
            var firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var threeMonthsAgo = currentDate.AddMonths(-3);
            var halfYearAgo = currentDate.AddMonths(-6);

            if (dateType == "本月")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= firstDayOfMonth && x.NextTimePayDate <= lastDayOfMonth);
            else if (dateType == "超三月")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= halfYearAgo && x.NextTimePayDate < threeMonthsAgo);
            else if (dateType == "超半年")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < halfYearAgo);
            else if (dateType == "已到期" || dateType == "服务费到期车辆" || dateType == "超三月未跟进")
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);

            var basicInformationList = await queryBasicInformation
                .Select(b => new BasicInformationEntity
                {
                    Id = b.Id,
                    CostomerUnit = b.CostomerUnit,
                    NextTimePayDate = b.NextTimePayDate,
                    ServiceFee = b.ServiceFee,
                    BelongingBusinessId = b.BelongingBusinessId,
                    BelongingBusiness = b.BelongingBusiness,
                    CarType = b.CarType
                })
                .ToListAsync();

            var basicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

            // ===== 安装账户列表 =====
            var installAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                .Select(x => new AppInstallAccountDto
                {
                    BasicInformationId = x.BasicInformationId,
                    PaymentMode = x.PaymentMode,
                    InstallDate = x.InstallDate
                })
                .ToListAsync();

            var installAccountDict = installAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // ===== 按客户单位分组 =====
            var groupedBasicInfo = basicInformationList
                .GroupBy(x => x.CostomerUnit)
                .Select(g => g.First())
                .ToList();

            // ===== CustomerFollowRecord 与 CustomerArchives =====
            var customerUnitList = groupedBasicInfo.Select(x => x.CostomerUnit).ToList();

            var customerFollowRecordList = await _context.CustomerFollowRecord
                .Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && customerUnitList.Contains(x.CustomerName))
                .OrderByDescending(x => x.LastFollowUpDate)
                .ToListAsync();

            var customerArchivesDict = await _context.CustomerArchives
                .Where(x => !x.IsDeleted && customerUnitList.Contains(x.CustomerUnit))
                .ToDictionaryAsync(x => x.CustomerUnit, x => x.Id);

            var threeMonthsDateTime = currentDate.AddMonths(-3);

            // ===== 构造结果 =====
            var appCarCostInformationList = groupedBasicInfo.Select(b =>
            {
                var customerCars = basicInformationList.Where(a => a.CostomerUnit == b.CostomerUnit).ToList();

                // 计算该客户下所有车辆的服务费总和
                var serviceFee = CalcServiceFee(customerCars, installAccountDict, currentDate);

                var carCount = customerCars.Count(car =>
                {
                    var fee = CalcServiceFee(new List<BasicInformationEntity> { car }, installAccountDict, currentDate);
                    return fee > 0;
                });

                var lastFollowUp = customerFollowRecordList
                    .Where(x => x.CustomerName == b.CostomerUnit)
                    .Select(x => x.LastFollowUpDate)
                    .FirstOrDefault();

                return new AppCarCostInformationDto
                {
                    Id = b.Id,
                    CostomerUnit = b.CostomerUnit,
                    BelongingBusinessId = b.BelongingBusinessId,
                    BelongingBusiness = b.BelongingBusiness,
                    LastFollowUpDate = lastFollowUp,
                    LastFollowUpDateStr = lastFollowUp?.ToString("yyyy-MM-dd"),
                    CustomerArchivesId = customerArchivesDict.GetValueOrDefault(b.CostomerUnit, ""),
                    NextTimePayDate = b.NextTimePayDate?.ToString("yyyy-MM-dd"),
                    CarCount = carCount.ToString(),
                    ServiceExpirationFee = serviceFee.ToString()
                };
            })
            .Where(x => dateType == "超三月未跟进"
            ? (x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime)
            : x.ServiceExpirationFee != "0")
            .ToList();

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（本月、近三月、已到期）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationByCustomerUnitAsync(string dateStr, string costomerUnit, string[] belongingBusinessIdArray, string belongingBusinessId, string dateType, int pageIndex, int pageSize)
        {
            var date = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var endDate = date.AddMonths(1);

            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            var queryBasicInformation = _context.BasicInformation
                                        .Where(x => !x.IsDeleted
                                                    && x.ServiceFee > 0
                                                    && x.UseState == "在网"
                                                    && x.CarType == "行业车"
                                                    && x.NextTimePayDate < currentDate
                                                    && x.CostomerUnit == costomerUnit
                                        );

            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
            {
                queryBasicInformation = queryBasicInformation.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }

            if (dateType == "本月")
            {
                var firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= firstDayOfMonth && x.NextTimePayDate < lastDayOfMonth);
            }
            else if (dateType == "超三月")
            {
                var threeMonthsAgo = currentDate.AddMonths(-3);
                var halfYearAgo = currentDate.AddMonths(-6);
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= halfYearAgo && x.NextTimePayDate < threeMonthsAgo);
            }
            else if (dateType == "超半年")
            {
                var halfYearAgo = currentDate.AddMonths(-6);
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < halfYearAgo);
            }
            else if (dateType == "已到期")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }
            else
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }

            var basicInformationList = await queryBasicInformation.ToListAsync();

            // 获取基础信息的ID数组
            var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

            // 3. 获取挂账且未回款的安装账户
            var queryInstallAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted
                            && queryBasicInformationIdArray.Contains(x.BasicInformationId)
                            && x.PaymentState != "已回款")
                .Select(x => new { x.BasicInformationId, x.PaymentMode, x.InstallDate })
                .ToListAsync();

            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            List<BasicInformationEntity> selectList = new();
            foreach (var item in basicInformationList)
            {
                DateTime? startDate = null;

                if (installAccountDict.ContainsKey(item.Id))
                {
                    var acc = installAccountDict[item.Id]
                        .OrderByDescending(x => x.InstallDate)
                        .FirstOrDefault();

                    if (acc != null && acc.InstallDate.HasValue && acc.PaymentMode.IsNotBlank())
                    {
                        var tmpStartDate = StartServiceFee.GetStartServiceFeeDate(acc.InstallDate.Value, acc.PaymentMode);
                        if (startDate == null || tmpStartDate > startDate.Value)
                            startDate = tmpStartDate;
                    }
                }

                if (item.NextTimePayDate.HasValue)
                {
                    if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                        startDate = item.NextTimePayDate.Value;
                }

                if (startDate == null || startDate > currentDate)
                    continue;

                selectList.Add(item);
            }

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            basicInformationList = basicInformationList.OrderBy(x => x.NextTimePayDate).ToList();

            var filteredBasicInformationList = basicInformationList.Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                ServiceFee = x.ServiceFee.ToString(),
                NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
            }).Skip(skip).Take(pageSize).ToList();

            appCarCostInformationSelect = new PagedResult<AppCarCostInformationDto>
            {
                rows = filteredBasicInformationList,
                records = basicInformationList.Count,
                page = pageIndex,
                pagesize = pageSize
            };

            return appCarCostInformationSelect;
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="belongingBusinessId">所属业务员id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationByCustomerUnitAsync(string costomerUnit, string belongingBusinessId, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && (x.UseState == "在网" || x.UseState == "暂停") && x.CostomerUnit == costomerUnit);
            if (belongingBusinessId.IsNotBlank())
            {
                basicInformation = basicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }

            count = basicInformation.Count();

            appCarCostInformationSelect = await basicInformation.OrderBy(x => x.NextTimePayDate).Select(x => new AppCarCostInformationDto
            {
                Id = x.Id,
                UseState = x.UseState,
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
            var appCarCostInformationList =await queryInstallFeeInstallAccountByCustomerUnit(dateStr, belongingBusinessId, belongingBusinessIdArray, dateType, costomerUnit);

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);
            var appCarCostInformationSelect = appCarCostInformationList.Skip(skip).Take(pageSize).ToList();

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect,
                records = appCarCostInformationList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 导出该业务员小组的安装费车辆挂账信息，按客户分类显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="costomerUnit">客户单位</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportInstallFeeInstallAccountByCustomerUnitAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string costomerUnit)
        {
            var appCarCostInformationList = await queryInstallFeeInstallAccountByCustomerUnit(dateStr, belongingBusinessId, belongingBusinessIdArray, dateType, costomerUnit);

            StatusDto dto = new();
            try
            {
                if (appCarCostInformationList.Count > 0)
                {
                    var costomerUnitList = appCarCostInformationList.Select(x => x.CostomerUnit).ToList();
                    var paymentSingleExportRecords = await _context.PaymentSingleExportRecord.Where(x => costomerUnitList.Contains(x.CostomerUnit)).ToListAsync();
                    var paymentSingleExportRecordGroupBys = paymentSingleExportRecords.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.CostomerUnit).Select(x=>x.First()).ToList();

                    //添加Excel列头
                    DataTable dt = new();
                    dt.Columns.Add("客户名称", typeof(string));
                    dt.Columns.Add("到期数量", typeof(string));
                    dt.Columns.Add("安装总欠款", typeof(string));
                    dt.Columns.Add("业务员", typeof(string));
                    dt.Columns.Add("最近跟进时间", typeof(string));
                    dt.Columns.Add("最近导出对账时间", typeof(string));

                    foreach (AppCarCostInformationDto ve in appCarCostInformationList)
                    {
                        var paymentSingleExportRecord = paymentSingleExportRecordGroupBys.FirstOrDefault(x => x.CostomerUnit == ve.CostomerUnit);

                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["客户名称"] = ve.CostomerUnit;
                        row["到期数量"] = ve.CarCount;
                        row["安装总欠款"] = ve.InstallExpirationFee;
                        row["业务员"] = ve.BelongingBusiness;
                        row["最近跟进时间"] = ve.LastFollowUpDateStr??"";
                        row["最近导出对账时间"] = paymentSingleExportRecord?.CreateDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                        dt.Rows.Add(row);
                    }
                    var fileName = "IndustryInstallDebt";

                    var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                    var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);
                    dto.Success = flag;
                    dto.Url = getpath;
                    dto.Message = flag ? "导出成功" : "导出失败";

                    return dto;
                }
                else
                {
                    dto.Success = false;
                    dto.Message = "导出失败";
                    return dto;
                }

            }
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = "导出失败" + ex.ToString();
                return dto;
            }
        }

        private async Task<List<AppCarCostInformationDto>> queryInstallFeeInstallAccountByCustomerUnit(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType, string costomerUnit)
        {
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.NotReceivedAmount > 0 && x.CarType == "行业车");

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

            if (dateType == "超一月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var startDate = endDate.AddMonths(-3);
                var oneMonthAgo = endDate.AddMonths(-1);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= startDate && x.InstallDate < oneMonthAgo);
            }
            else if (dateType == "超三月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);
                var threeMonthsAgo = endDate.AddMonths(-3);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= halfYearAgo && x.InstallDate < threeMonthsAgo);
            }
            else if (dateType == "超半年")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate < halfYearAgo);
            }

            var installAccountList = await queryInstallAccount.ToListAsync();

            var installAccount = installAccountList.OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();

            var costomerUnitList = installAccount.Select(x => x.CostomerUnit).ToList();
            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && costomerUnitList.Contains(x.CustomerName));
            var customerFollowRecordList = await queryCustomerFollowRecord.ToListAsync();

            var customerArchivesDict = await _context.CustomerArchives
                            .Where(x => !x.IsDeleted && costomerUnitList.Contains(x.CustomerUnit))
                            .ToDictionaryAsync(x => x.CustomerUnit, x => x.Id);

            var threeMonthsDateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

            var appCarCostInformationList = (from i in installAccount
                                             select new AppCarCostInformationDto()
                                             {
                                                 Id = i.Id,
                                                 CostomerUnit = i.CostomerUnit,
                                                 BelongingBusinessId = i.BelongingBusinessId,
                                                 BelongingBusiness = i.BelongingBusiness,
                                                 InstallDate = i.InstallDate?.ToString("yyyy-MM-dd"),
                                                 CustomerArchivesId = customerArchivesDict.GetValueOrDefault(i.CostomerUnit, ""),
                                                 CarCount = installAccountList.Count(a => a.CostomerUnit == i.CostomerUnit).ToString(),
                                                 InstallExpirationFee = installAccountList.Where(a => a.CostomerUnit == i.CostomerUnit).Sum(x => x.NotReceivedAmount).ToString(),
                                                 LastFollowUpDate = customerFollowRecordList
                                                                    .Where(x => x.CustomerName == i.CostomerUnit)
                                                                    .Select(x => x.LastFollowUpDate)
                                                                    .FirstOrDefault(),
                                                 LastFollowUpDateStr = (customerFollowRecordList
                                                                    .Where(x => x.CustomerName == i.CostomerUnit)
                                                                    .Select(x => x.LastFollowUpDate)
                                                                    .FirstOrDefault())?.ToString("yyyy-MM-dd"),
                                             }).Where(x => dateType != "超三月未跟进" || (x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime)).ToList();

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取安装费车辆挂账信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetInstallAccountFeeDataAsync(string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType)
        {
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && x.NotReceivedAmount > 0);

            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            else if (null != belongingBusinessIdArray && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                queryInstallAccount = queryInstallAccount.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (dateType == "超一月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var startDate = endDate.AddMonths(-3);
                var oneMonthAgo = endDate.AddMonths(-1);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= startDate && x.InstallDate < oneMonthAgo);
            }
            else if (dateType == "超三月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);
                var threeMonthsAgo = endDate.AddMonths(-3);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate >= halfYearAgo && x.InstallDate < threeMonthsAgo);
            }
            else if (dateType == "超半年")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var halfYearAgo = endDate.AddMonths(-6);

                queryInstallAccount = queryInstallAccount
                    .Where(x => x.InstallDate < halfYearAgo);
            }

            AppCarCostInformationDto appCarCostInformationDto = new();
            if (dateType == "超三月未跟进")
            {
                var queryIndustryInstallAccount = queryInstallAccount.Where(x => x.CarType == "行业车").ToList();
                var installAccountGroupByList = queryIndustryInstallAccount.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
                var costomerUnitList = installAccountGroupByList.Select(x => x.CostomerUnit).ToList();
                var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && costomerUnitList.Contains(x.CustomerName));
                var customerFollowRecordList = await queryCustomerFollowRecord.ToListAsync();
                var threeMonthsDateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

                var queryIndustryList = (from i in installAccountGroupByList
                                         join a in customerFollowRecordList on i.CostomerUnit equals a.CustomerName into gj
                                         from x in gj.DefaultIfEmpty()
                                         select new AppCarCostInformationDto()
                                         {
                                             Id = i.Id,
                                             NotReceivedAmountDecimal = i.NotReceivedAmount,
                                             LastFollowUpDate = x?.LastFollowUpDate
                                         }).Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < threeMonthsDateTime).ToList();

                var queryPrivateInstallAccount = queryInstallAccount.Where(x => x.CarType == "个人车辆").ToList();
                var basicInformationIdList = queryPrivateInstallAccount.Select(x => x.BasicInformationId).ToList();
                var privateTruckChangeContentList = await _context.PrivateTruckChangeContent.Where(x => basicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
                var privateTruckChangeContentGroupByList = privateTruckChangeContentList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BasicInformationId).Select(g => g.First()).ToList();

                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3);

                var queryPrivateList = (from i in queryPrivateInstallAccount
                                 join a in privateTruckChangeContentGroupByList on i.BasicInformationId equals a.BasicInformationId into gj
                                 from x in gj.DefaultIfEmpty()
                                 select new AppCarCostInformationDto()
                                 {
                                     Id = i.Id,
                                     NotReceivedAmountDecimal = i.NotReceivedAmount,
                                     LastFollowUpDate = x?.CreateDateTime
                                 }).Where(x => x.LastFollowUpDate == null || x.LastFollowUpDate < dateTime).ToList();

                appCarCostInformationDto.IndustryInstallExpirationFee = queryIndustryList.Sum(x => x.NotReceivedAmountDecimal)?.ToString();
                appCarCostInformationDto.PrivateInstallExpirationFee = queryPrivateList.Sum(x => x.NotReceivedAmountDecimal)?.ToString();
                appCarCostInformationDto.IndustryInstallExpirationCarNumBer = queryIndustryList.Count().ToString();
                appCarCostInformationDto.PrivateInstallExpirationCarNumBer = queryPrivateList.Count().ToString();
            }
            else
            {
                var installAccountList = await queryInstallAccount.ToListAsync();
                appCarCostInformationDto.IndustryInstallExpirationFee = installAccountList.Where(x => x.CarType == "行业车").Sum(x => x.NotReceivedAmount)?.ToString();
                appCarCostInformationDto.PrivateInstallExpirationFee = installAccountList.Where(x => x.CarType == "个人车辆").Sum(x => x.NotReceivedAmount)?.ToString();
                appCarCostInformationDto.IndustryInstallExpirationCarNumBer = installAccountList.Where(x => x.CarType == "行业车").Count().ToString();
                appCarCostInformationDto.PrivateInstallExpirationCarNumBer = installAccountList.Where(x => x.CarType == "个人车辆").Count().ToString();
            }

            return appCarCostInformationDto;
        }

        /// <summary>
        /// 获取服务费车辆挂账信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetServiceFeeExpirationDataAsync( string dateStr, string belongingBusinessId, string[] belongingBusinessIdArray, string dateType)
        {
            var currentDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var firstDayOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            var threeMonthsAgo = currentDate.AddMonths(-3);
            var halfYearAgo = currentDate.AddMonths(-6);

            // ===== 基础信息查询 =====
            var queryBasicInformation = _context.BasicInformation
                .Where(x => !x.IsDeleted
                            && x.ServiceFee > 0
                            && x.UseState == "在网"
                            && x.NextTimePayDate < currentDate);

            if (!string.IsNullOrEmpty(belongingBusinessId))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId == belongingBusinessId);
            }
            else if (belongingBusinessIdArray != null && belongingBusinessIdArray.Any(x => !string.IsNullOrEmpty(x)))
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }

            // ===== 时间范围过滤 =====
            if (dateType == "本月")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= firstDayOfMonth && x.NextTimePayDate <= lastDayOfMonth);
            }
            else if (dateType == "超三月")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate >= halfYearAgo && x.NextTimePayDate < threeMonthsAgo);
            }
            else if (dateType == "超半年")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < halfYearAgo);
            }
            else if (dateType == "已到期" || dateType == "服务费到期车辆" || dateType == "超三月未跟进")
            {
                queryBasicInformation = queryBasicInformation.Where(x => x.NextTimePayDate < currentDate);
            }

            var basicInformationList = await queryBasicInformation
                .Select(b => new BasicInformationEntity
                {
                    Id = b.Id,
                    NextTimePayDate = b.NextTimePayDate,
                    ServiceFee = b.ServiceFee,
                    CostomerUnit = b.CostomerUnit,
                    CarType = b.CarType
                })
                .ToListAsync();

            var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

            // ===== 安装账户（未回款） =====
            var queryInstallAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                .Select(x => new AppInstallAccountDto
                {
                    BasicInformationId = x.BasicInformationId,
                    PaymentMode = x.PaymentMode,
                    InstallDate = x.InstallDate
                })
                .ToListAsync();

            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // ===== 按行业车 / 个人车分类统计 =====
            var industryList = basicInformationList.Where(x => x.CarType == "行业车").ToList();
            var privateList = basicInformationList.Where(x => x.CarType == "个人车辆").ToList();

            // ===== 计算行业车欠款总额 + 欠款车辆数 =====
            var industryFee = CalcServiceFee(industryList, installAccountDict, currentDate);
            var industryCarCount = industryList.Count(b =>
            {
                var fee = CalcServiceFee(new List<BasicInformationEntity> { b }, installAccountDict, currentDate);
                return fee > 0;
            });

            // ===== 计算个人车欠款总额 + 欠款车辆数 =====
            var privateFee = CalcServiceFee(privateList, installAccountDict, currentDate);
            var privateCarCount = privateList.Count(b =>
            {
                var fee = CalcServiceFee(new List<BasicInformationEntity> { b }, installAccountDict, currentDate);
                return fee > 0;
            });

            var dto = new AppCarCostInformationDto
            {
                IndustryServiceExpirationFee = industryFee.ToString(),
                PrivateServiceExpirationFee = privateFee.ToString(),
                IndustryServiceExpirationCarNumBer = industryCarCount.ToString(),
                PrivateServiceExpirationCarNumBer = privateCarCount.ToString()
            };

            // ===== 特殊处理：超三月未跟进 =====
            if (dateType == "超三月未跟进")
            {
                // 行业车（看 CustomerFollowRecord）
                var basicInformationGroupByList = industryList.GroupBy(x => x.CostomerUnit).Select(x => x.First()).ToList();
                var costomerUnitList = basicInformationGroupByList.Select(x => x.CostomerUnit).ToList();

                var customerFollowRecordList = await _context.CustomerFollowRecord
                    .Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && costomerUnitList.Contains(x.CustomerName))
                    .ToListAsync();

                var threeMonthsDateTime = currentDate.AddMonths(-3);

                var queryIndustryList = (from b in basicInformationGroupByList
                                         join a in customerFollowRecordList on b.CostomerUnit equals a.CustomerName into gj
                                         from x in gj.DefaultIfEmpty()
                                         where x == null || x.LastFollowUpDate < threeMonthsDateTime
                                         select b).ToList();

                // 个人车（看 PrivateTruckChangeContent）
                var basicInformationIdList = privateList.Select(x => x.Id).ToList();
                var privateTruckChangeContentList = await _context.PrivateTruckChangeContent
                    .Where(x => basicInformationIdList.Contains(x.BasicInformationId))
                    .ToListAsync();

                var privateTruckChangeContentGroupByList = privateTruckChangeContentList
                    .OrderByDescending(x => x.CreateDateTime)
                    .GroupBy(x => x.BasicInformationId)
                    .Select(g => g.First())
                    .ToList();

                var queryPrivateList = (from b in privateList
                                        join a in privateTruckChangeContentGroupByList on b.Id equals a.BasicInformationId into gj
                                        from x in gj.DefaultIfEmpty()
                                        where x == null || x.CreateDateTime < threeMonthsDateTime
                                        select b).ToList();

                dto.IndustryServiceExpirationFee = CalcServiceFee(queryIndustryList, installAccountDict, currentDate).ToString();
                dto.PrivateServiceExpirationFee = CalcServiceFee(queryPrivateList, installAccountDict, currentDate).ToString();
                dto.IndustryServiceExpirationCarNumBer = queryIndustryList.Count.ToString();
                dto.PrivateServiceExpirationCarNumBer = queryPrivateList.Count.ToString();
            }

            return dto;
        }

        /// <summary>
        /// 获取该业务员费用已跟进的客户列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetFeeFollowListByCustomerUnitAsync(string dateStr, string belongingBusinessId, string costomerUnit, int pageIndex, int pageSize)
        {
            var startDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var endDate = startDate.AddMonths(1);
            var belongingBusinessName = (await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == belongingBusinessId))?.RealName;

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.FollowUpMode == "费用跟进" && belongingBusinessId == x.FollowUpPersonId && x.LastFollowUpDate >= startDate && x.LastFollowUpDate < endDate);
            if (costomerUnit.IsNotBlank())
            {
                queryCustomerFollowRecord = queryCustomerFollowRecord.Where(x => x.CustomerName.Contains(costomerUnit));
            }
            var queryCustomerFollowRecordList = await queryCustomerFollowRecord.ToListAsync();
            var queryCustomerFollowRecordGroupByList = queryCustomerFollowRecordList.OrderByDescending(x=>x.LastFollowUpDate).GroupBy(x => x.CustomerName).Select(x => x.First()).ToList();
            var queryCustomerNameList = queryCustomerFollowRecordGroupByList.Select(x => x.CustomerName).ToList();

            //获取新装未回款数据
            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState != "已回款" && belongingBusinessId == x.BelongingBusinessId && queryCustomerNameList.Contains(x.CostomerUnit)).ToListAsync();

            //获取服务已到期未回款数据（不含已挂账数据）
            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && x.UseState == "在网" && belongingBusinessId == x.BelongingBusinessId && x.CarType == "行业车" && queryCustomerNameList.Contains(x.CostomerUnit) && x.NextTimePayDate < currentDate).ToListAsync();
            var queryBasicInformationIdArray = queryBasicInformationList.Select(x => x.Id).ToArray();
            var installAccountList = await _context.InstallAccount
                .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                .ToListAsync();
            var installAccountDict = queryInstallAccountList
                .GroupBy(x => x.BasicInformationId)
                .ToDictionary(g => g.Key, g => g.ToList());
            if (queryBasicInformationList.Count > 0)
            {
                queryBasicInformationList = queryBasicInformationList
                        .Where(item => !installAccountDict.ContainsKey(item.Id))
                        .ToList();
            }

            var customerArchivesDict = await _context.CustomerArchives
                            .Where(x => !x.IsDeleted && queryCustomerNameList.Contains(x.CustomerUnit))
                            .ToDictionaryAsync(x => x.CustomerUnit, x => x.Id);

            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            List<AppCarCostInformationDto> appCarCostInformationList = new();
            foreach (var item in queryCustomerNameList)
            {
                var installAccountCount = queryInstallAccountList.Count(x => x.CostomerUnit == item);
                var basicInformationCount = queryBasicInformationList.Count(x => x.CostomerUnit == item);
                var customerFollowRecord = queryCustomerFollowRecordGroupByList.FirstOrDefault(x => x.CustomerName == item);

                AppCarCostInformationDto appCarCostInformationDto = new()
                {
                    CostomerUnit = item,
                    BelongingBusinessId = belongingBusinessId,
                    BelongingBusiness = belongingBusinessName,
                    LastFollowUpDateStr = customerFollowRecord?.LastFollowUpDate?.ToString("yyyy-MM-dd"),
                    LastFollowUpDate = customerFollowRecord?.LastFollowUpDate,
                    CustomerArchivesId = customerArchivesDict.GetValueOrDefault(item, ""),
                    InstallFeeCarCount = installAccountCount.ToString(),
                    ServiceFeeCarCount = basicInformationCount.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            var appCarCostInformationSelect = appCarCostInformationList.Skip(skip).Take(pageSize).ToList();

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect,
                records = appCarCostInformationList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该业务员已跟进个人车辆列表
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetPrivateCarFollowListAsync(string dateStr, string belongingBusinessId, int pageIndex, int pageSize)
        {
            var startDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
            var endDate = startDate.AddMonths(1);
            var queryUser = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == belongingBusinessId);
            var loginName = queryUser?.LoginName;
            var realName = queryUser?.RealName;

            var queryPrivateTruckChangeContentList = await _context.PrivateTruckChangeContent.Where(x => loginName == x.Creator && x.CreateDateTime >= startDate && x.CreateDateTime < endDate).ToListAsync();

            var queryPrivateTruckChangeContentGroupByList = queryPrivateTruckChangeContentList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.BasicInformationId).Select(x => x.First()).ToList();
            var queryBasicInformationIdList = queryPrivateTruckChangeContentGroupByList.Select(x => x.BasicInformationId).ToList();

            var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && queryBasicInformationIdList.Contains(x.BasicInformationId)).ToListAsync();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdList.Contains(x.Id)).ToListAsync();

            var currentDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
            var skip = Math.Max((pageIndex - 1) * pageSize, 0);

            List<AppCarCostInformationDto> appCarCostInformationList = new();
            foreach (var item in queryBasicInformationList)
            {
                var privateTruckChangeContent = queryPrivateTruckChangeContentGroupByList.FirstOrDefault(x => x.BasicInformationId == item.Id);
                var installAccount = queryInstallAccountList.FirstOrDefault(x => x.BasicInformationId == item.Id);

                AppCarCostInformationDto appCarCostInformationDto = new()
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    TerminalID = item.TerminalID,
                    BelongingBusinessId = belongingBusinessId,
                    ServiceFee = item.ServiceFee.ToString(),
                    BelongingBusiness = realName,
                    NextTimePayDate = privateTruckChangeContent?.CreateDateTime.ToString("yyyy-MM-dd"),
                    LastFollowUpDateStr = privateTruckChangeContent?.CreateDateTime.ToString("yyyy-MM-dd"),
                    LastFollowUpDate = privateTruckChangeContent?.CreateDateTime,
                    InstallExpirationFee = installAccount?.NotReceivedAmount.ToString(),
                    ServiceExpirationFee = installAccount == null ? ((item.UseState == "在网" && item.NextTimePayDate < currentDate && item.ServiceFee > 0) ? item.ServiceFee.ToString() : "0" ) : "0",
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            var appCarCostInformationSelect = appCarCostInformationList.Skip(skip).Take(pageSize).ToList();

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect,
                records = appCarCostInformationList.Count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下未回款挂账明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id集合</param>
        /// <param name="belongingBusinessId">所属业务员Id</param>
        /// <param name="dateType">时间类型（近三月、超三月）</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInstallAccountByCustomerUnitAsync(string dateStr, string costomerUnit, string[] belongingBusinessIdArray, string belongingBusinessId, string dateType, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var queryInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit && x.CarType == "行业车");

            if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
            {
                queryInstallAccount = queryInstallAccount.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            if (belongingBusinessId.IsNotBlank())
            {
                queryInstallAccount = queryInstallAccount.Where(x =>x.BelongingBusinessId == belongingBusinessId);
            }
            if (dateType == "近三月")
            {
                var endDate = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;
                var startDate = endDate.AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate >= startDate && x.InstallDate < endDate);
            }
            else if (dateType == "超三月")
            {
                var dateTime = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(-3);
                queryInstallAccount = queryInstallAccount.Where(x => x.InstallDate < dateTime);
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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(-3);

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(1);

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(-3);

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(1);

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(-3);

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
            var selectTimes = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date;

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
            var nextMonth = DateTime.ParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture).Date.AddMonths(1);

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
