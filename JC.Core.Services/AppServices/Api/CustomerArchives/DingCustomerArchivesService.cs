using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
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
                var installAccountList = queryInstallAccountList.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId) && x.PaymentState != "已回款").ToList();
                var installAccountDict = installAccountList
                    .GroupBy(x => x.BasicInformationId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                if (basicInformationList.Count > 0)
                {
                    basicInformationList = basicInformationList
                            .Where(item => !installAccountDict.ContainsKey(item.Id))
                            .ToList();
                }

                var industryServiceExpirationList = basicInformationList.Where(x => x.CarType == "行业车").ToList();
                var privateServiceExpirationList = basicInformationList.Where(x => x.CarType == "个人车辆").ToList();

                dto.ServiceExpirationCarNumBer = industryServiceExpirationList.Count().ToString();
                dto.PrivateServiceExpirationCarNumBer = privateServiceExpirationList.Count().ToString();
                var serviceExpirationFee = CalcServiceFee(industryServiceExpirationList, dateTime);
                dto.ServiceExpirationFee = serviceExpirationFee.ToString();
                var privateServiceExpirationFee = CalcServiceFee(privateServiceExpirationList, dateTime);
                dto.PrivateServiceExpirationFee = privateServiceExpirationFee.ToString();

                dto.AllExpiratFee = (installExpirationFee + serviceExpirationFee + privateInstallExpirationFee + privateServiceExpirationFee).ToString();

                //总回款信息
                var installPayment = await _context.InstallPayment.Where(x => !x.IsDeleted && x.CostomerUnit == queryCustomerArchives.CustomerUnit).SumAsync(x => x.EntryAmount);
                var serviceFeeRecords = await _context.ServiceFeeRecords.Where(x => !x.IsDeleted && x.CostomerUnit == queryCustomerArchives.CustomerUnit).SumAsync(x => x.EntryAmount);
                dto.AllPaymentFee = (installPayment + serviceFeeRecords).ToString();

            }

            return dto;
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

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.NotReceivedAmount > 0 && x.PaymentState != "已回款" && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && x.CostomerUnit == customerUnit && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();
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

                records = basicInformationList.Count();

                var queryResult = basicInformationList
                    .OrderBy(x => x.InstallDate)
                                        .Skip(skip)
                                        .Take(pageSize)
                                        .ToList();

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
