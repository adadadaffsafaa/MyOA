using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.CustomerArchives;
using JC.Core.Models.AppDto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.CustomerArchives
{
    public class DingCustomerArchivesService : IDingCustomerArchivesService
    {
        private readonly MySQLContext _context;

        public DingCustomerArchivesService(MySQLContext context)
        {
            _context = context;
        }

        public async Task<AppCustomerArchivesDto> GetCustomerArchivesMessageAsync(string[] belongingBusinessIdArray, string customerArchivesId)
        {
            AppCustomerArchivesDto dto = new();
            if (customerArchivesId.IsNotBlank())
            {
                //客户档案信息
                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == customerArchivesId);
                dto.ContractDateStr = queryCustomerArchives?.ContractStartDate?.ToString("yyyy-MM-dd") + "-" + queryCustomerArchives?.ContractExpireDate?.ToString("yyyy-MM-dd");
                dto.BelongingBusiness = queryCustomerArchives.BelongingBusiness;
                dto.CustomerUnit = queryCustomerArchives.CustomerUnit;
                dto.CustomerLevelStr = queryCustomerArchives.CustomerLevel == 0 ? "普通客户" : "VIP客户";
                dto.IsIntentionStr = queryCustomerArchives.IsIntention ? "意向客户" : "已合作客户";
                dto.CustomerType = queryCustomerArchives.CustomerType;
                dto.Principal = queryCustomerArchives.Principal;
                dto.PrincipalPhone = queryCustomerArchives.PrincipalPhone;
                dto.PrincipalDuty = queryCustomerArchives.PrincipalDuty;
                dto.FirstSigner = queryCustomerArchives.FirstSigner;
                dto.FirstSigningTimeStr = queryCustomerArchives.FirstSigningTime?.ToString("yyyy-MM-dd");
                dto.ContractStartDateStr = queryCustomerArchives.ContractStartDate?.ToString("yyyy-MM-dd");
                dto.ContractExpireDateStr = queryCustomerArchives.ContractExpireDate?.ToString("yyyy-MM-dd");
                dto.Address = queryCustomerArchives.Address;
                dto.Creator = queryCustomerArchives.Creator;

                //跟进情况信息
                var querCustomerFollowRecordList = await _context.CustomerFollowRecord.Where(x => !x.IsDeleted && x.CustomerArchivesId == customerArchivesId).ToListAsync();
                var customerFollowRecord = querCustomerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault(x => x.FollowUpMode == "客户跟进");
                dto.LastFollowUpDateStr = customerFollowRecord?.LastFollowUpDate?.ToString("yyyy-MM-dd");
                var customerFeeFollowRecord = querCustomerFollowRecordList.OrderByDescending(x => x.LastFollowUpDate).FirstOrDefault(x => x.FollowUpMode == "费用跟进");
                dto.LastFeeFollowUpDateStr = customerFeeFollowRecord?.LastFollowUpDate?.ToString("yyyy-MM-dd");

                //新装未回款信息
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.CostomerUnit == queryCustomerArchives.CustomerUnit).ToListAsync();
                dto.InstallExpirationCarNumBer = queryInstallAccountList.Where(x => x.CarType == "行业车").Count().ToString();
                dto.PrivateInstallExpirationCarNumBer = queryInstallAccountList.Where(x => x.CarType == "个人车辆").Count().ToString();
                var installExpirationFee = queryInstallAccountList.Where(x => x.CarType == "行业车").Sum(x => x.NotReceivedAmount);
                dto.InstallExpirationFee = installExpirationFee.ToString();
                var privateInstallExpirationFee = queryInstallAccountList.Where(x => x.CarType == "个人车辆").Sum(x => x.NotReceivedAmount);
                dto.PrivateInstallExpirationFee = privateInstallExpirationFee.ToString();

                var querBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && (x.UseState == "在网" || x.UseState == "暂停") && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.CostomerUnit == queryCustomerArchives.CustomerUnit).ToListAsync();
                dto.AllCarNumBer = querBasicInformationList.Count().ToString();
                dto.IndustryCarNumBer = querBasicInformationList.Where(x=> x.CarType == "行业车").Count().ToString();
                dto.PrivateCarNumBer = querBasicInformationList.Where(x => x.CarType == "个人车辆").Count().ToString();

                //服务到期信息（不含已挂账）
                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                var basicInformationList = querBasicInformationList.Where(x => x.UseState == "在网" && x.NextTimePayDate < dateTime).ToList();
                var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();
                var installAccountList = queryInstallAccountList
                                         .Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款")
                                         .Select(x => new AppInstallAccountDto
                                         {
                                             BasicInformationId = x.BasicInformationId,
                                             PaymentMode = x.PaymentMode,
                                             InstallDate = x.InstallDate
                                         })
                                         .ToList();

                var installAccountDict = installAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // ===== 按行业车 / 个人车分类统计 =====
                var industryList = basicInformationList.Where(x => x.CarType == "行业车").ToList();
                var privateList = basicInformationList.Where(x => x.CarType == "个人车辆").ToList();

                // ===== 计算行业车欠款总额 + 欠款车辆数 =====
                var industryFee = CalcServiceFee(industryList, installAccountDict, dateTime);
                var industryCarCount = industryList.Count(b =>
                {
                    var fee = CalcServiceFee(new List<BasicInformationEntity> { b }, installAccountDict, dateTime);
                    return fee > 0;
                });

                // ===== 计算个人车欠款总额 + 欠款车辆数 =====
                var privateFee = CalcServiceFee(privateList, installAccountDict, dateTime);
                var privateCarCount = privateList.Count(b =>
                {
                    var fee = CalcServiceFee(new List<BasicInformationEntity> { b }, installAccountDict, dateTime);
                    return fee > 0;
                });

                dto.ServiceExpirationCarNumBer = industryCarCount.ToString();
                dto.PrivateServiceExpirationCarNumBer = privateCarCount.ToString();
                var serviceExpirationFee = industryFee;
                dto.ServiceExpirationFee = serviceExpirationFee.ToString();
                var privateServiceExpirationFee = privateFee;
                dto.PrivateServiceExpirationFee = privateServiceExpirationFee.ToString();

                dto.AllExpiratFee = (installExpirationFee + serviceExpirationFee + privateInstallExpirationFee + privateServiceExpirationFee).ToString();

                //总回款信息
                var installPayment = await _context.InstallPayment.Where(x => !x.IsDeleted && x.CostomerUnit == queryCustomerArchives.CustomerUnit).SumAsync(x => x.EntryAmount);
                var serviceFeeRecords = await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.CostomerUnit == queryCustomerArchives.CustomerUnit).SumAsync(x => x.EntryAmount);
                dto.AllPaymentFee = (installPayment + serviceFeeRecords).ToString();

            }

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

        public async Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesAllCarMessageListAsync(string customerUnit, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<AppCustomerArchivesDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (customerUnit != null)
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && (x.UseState == "在网" || x.UseState == "暂停") && x.ServiceFee > 0 && x.CostomerUnit == customerUnit);
                if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
                {
                    queryBasicInformation = queryBasicInformation.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }

                queryBasicInformation = queryBasicInformation.OrderBy(x => x.NextTimePayDate);


                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                records = queryBasicInformation.Count();

                var queryResult = await queryBasicInformation
                                        .Skip(skip)
                                        .Take(pageSize)
                                        .ToListAsync();

                appCustomerArchivesDtoList = queryResult.Select(b => new AppCustomerArchivesDto
                {
                    CarNum = b.CarNum,
                    NextTimePayDateStr = b.NextTimePayDate?.ToString("yyyy-MM-dd"),
                    ServiceFee = b.ServiceFee.ToString(),
                    InstallFee = b.InstallFee.ToString(),
                    CarType = b.CarType,
                    UseState = b.UseState,
                }).ToList();
            }

            return new PagedResult<AppCustomerArchivesDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesInstallExpirationCarMessageListAsync(string customerUnit, string carType, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<AppCustomerArchivesDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (customerUnit != null)
            {
                var querInstallAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && x.CostomerUnit == customerUnit);

                if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
                {
                    querInstallAccount = querInstallAccount.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }
                if (carType.IsNotBlank())
                {
                    querInstallAccount = querInstallAccount.Where(x => x.CarType == carType);
                }

                querInstallAccount = querInstallAccount.OrderBy(x => x.InstallDate);


                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                records = querInstallAccount.Count();

                var queryResult = await querInstallAccount
                                        .Skip(skip)
                                        .Take(pageSize)
                                        .ToListAsync();

                appCustomerArchivesDtoList = queryResult.Select(b => new AppCustomerArchivesDto
                {
                    Id = b.Id,
                    BasicInformationId = b.BasicInformationId,
                    CarNum = b.CarNum,
                    InstallDateStr = b.InstallDate?.ToString("yyyy-MM-dd"),
                    Money = b.InstallFee.ToString()
                }).ToList();

                var basicInformationIdList = appCustomerArchivesDtoList.Select(x => x.BasicInformationId).ToList();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdList.Contains(x.Id)).ToListAsync();
                foreach(var item in appCustomerArchivesDtoList)
                {
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                    item.UseState = queryBasicInformation?.UseState;
                }
            }

            return new PagedResult<AppCustomerArchivesDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesServiceExpirationCarMessageListAsync(string customerUnit, string carType, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<AppCustomerArchivesDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (customerUnit != null)
            {

                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

                var querBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.ServiceFee > 0 && x.UseState == "在网" && x.NextTimePayDate < dateTime && x.CostomerUnit == customerUnit);
               
                if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
                {
                    querBasicInformation = querBasicInformation.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }
                if (carType.IsNotBlank())
                {
                    querBasicInformation = querBasicInformation.Where(x => x.CarType == carType);
                }

                var basicInformationList =await querBasicInformation.ToListAsync();
                var queryBasicInformationIdArray = basicInformationList.Select(x => x.Id).ToArray();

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

                // 3. 计算每辆车的服务费起收时间 startDate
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
                            {
                                startDate = tmpStartDate;
                            }
                        }
                    }

                    if (item.NextTimePayDate.HasValue)
                    {
                        if (startDate == null || item.NextTimePayDate.Value > startDate.Value)
                        {
                            startDate = item.NextTimePayDate.Value;
                        }
                    }

                    if (startDate == null) continue;
                    if (startDate > dateTime) continue;

                    selectList.Add(item);
                }

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                records = selectList.Count();

                var queryResult = selectList
                    .OrderBy(x => x.InstallDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                // 5. 转换为 DTO
                appCustomerArchivesDtoList = queryResult.Select(b => new AppCustomerArchivesDto
                {
                    CarNum = b.CarNum,
                    NextTimePayDateStr = b.NextTimePayDate?.ToString("yyyy-MM-dd"),
                    Money = b.ServiceFee.ToString(),
                    UseState = b.UseState,
                }).ToList();
            }

            return new PagedResult<AppCustomerArchivesDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        public async Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesPaymentListAsync(string customerUnit, int pageIndex, int pageSize)
        {
            List<AppCustomerArchivesDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (customerUnit != null)
            {
                var queryInstallPaymentList =await _context.InstallPayment
                    .Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit)
                    .ToListAsync();

                var queryServiceFeeRecordsList =await _context.ServiceFeeRecords
                    .Where(x => !x.IsDeleted && x.CostomerUnit == customerUnit)
                    .ToListAsync();

                var queryInstallPaymentGroupList = queryInstallPaymentList
                    .GroupBy(r => new { r.EntryBusiness, r.EntryDate, r.EntryType, r.IndustryCustomerAccountId })
                    .Select(grp => new
                    {
                        grp.Key.IndustryCustomerAccountId,
                        grp.Key.EntryDate,
                        grp.Key.EntryType,
                        grp.Key.EntryBusiness,
                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                        PaymentType = "安装费"
                    });

                var queryServiceFeeRecordsGroupList = queryServiceFeeRecordsList
                    .GroupBy(r => new { r.EntryBusiness, r.EntryDate, r.EntryType, r.IndustryCustomerAccountId })
                    .Select(grp => new
                    {
                        grp.Key.IndustryCustomerAccountId,
                        grp.Key.EntryDate,
                        grp.Key.EntryType,
                        grp.Key.EntryBusiness,
                        EntryAmounts = grp.Sum(t => t.EntryAmount),
                        PaymentType = "服务费"
                    });

                var allList = queryInstallPaymentGroupList.Concat(queryServiceFeeRecordsGroupList).ToList();

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);
                records = allList.Count();

                var queryResult = allList
                    .OrderByDescending(x => x.EntryDate)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                appCustomerArchivesDtoList = queryResult.Select(b => new AppCustomerArchivesDto
                {
                    EntryBusiness = b.EntryBusiness,
                    EntryDateStr = b.EntryDate?.ToString("yyyy-MM-dd"),
                    EntryAmounts = b.EntryAmounts.ToString(),
                    PaymentType = b.PaymentType
                }).ToList();
            }

            return new PagedResult<AppCustomerArchivesDto>
            {
                rows = appCustomerArchivesDtoList,
                records = records,
                page = pageIndex,
                pagesize = pageSize,
            };
        }
    }
}
