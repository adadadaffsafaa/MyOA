using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Customer;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Api.CustomerArchives;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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

        /// <summary>
        /// 根据id获取行业客户档案信息
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        public async Task<CustomerArchivesEntity> GetCustomerArchivesDataByIdAsync(string customerArchivesId)
        {
            CustomerArchivesEntity customerArchives = new();
            if (customerArchivesId.IsBlank())
                return customerArchives;

            customerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => x.Id == customerArchivesId);
            return customerArchives;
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
                dto.IndustryCarNumBer = querBasicInformationList.Where(x => x.CarType == "行业车").Count().ToString();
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

        /// <summary>
        /// 导出客户所有车辆付款申请
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportCustomerArchivesAllCarMessageListAsync(string customerUnit, string userId, string[] belongingBusinessIdArray)
        {
            StatusDto dto = new();
            if (customerUnit == null || customerUnit.IsBlank())
            {
                dto.Success = false;
                dto.Message = "导出失败, 请输入客户名称";
                return dto;
            }

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("车队", typeof(string));
            dt.Columns.Add("服务起始时间", typeof(string));
            dt.Columns.Add("服务截止时间", typeof(string));
            dt.Columns.Add("服务费/年", typeof(string));
            dt.Columns.Add("续费金额", typeof(string));
            dt.Columns.Add("备注", typeof(string));

            try
            {
                var queryBasicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && (x.UseState == "在网" || x.UseState == "暂停") && x.ServiceFee > 0 && x.CostomerUnit == customerUnit);
                if (belongingBusinessIdArray != null && belongingBusinessIdArray.Length > 0)
                {
                    queryBasicInformation = queryBasicInformation.Where(x => belongingBusinessIdArray.Contains(x.BelongingBusinessId));
                }

                queryBasicInformation = queryBasicInformation.OrderBy(x => x.NextTimePayDate);

                var selectList = await queryBasicInformation.ToListAsync();

                var currentDate = DateTime.Now;
                var queryList = (selectList.Select(x => new BasicInformationDto
                {
                    CostomerUnit = x.CostomerUnit,
                    Id = x.Id,
                    CarNum = x.CarNum,
                    TerminalID = x.TerminalID,
                    InstallDate = x.InstallDate,
                    ServiceFee = x.ServiceFee,
                    InstallFee = x.InstallFee,
                    ThisTimePayDate = x.NextTimePayDate,
                    NextTimePayDate =
                       x.NextTimePayDate != null
                            ? x.NextTimePayDate.Value < currentDate
                                // 如果小于当前时间，计算间隔年数 + 月份判断
                                ? x.NextTimePayDate.Value.AddYears(
                                    (currentDate.Year - x.NextTimePayDate.Value.Year) +
                                    (x.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                                )
                                // 如果大于等于当前时间，也至少延一年
                                : x.NextTimePayDate.Value.AddYears(1)
                            : (DateTime?)null,
                    BelongingBusiness = x.BelongingBusiness,
                    SelfMadeNumber = x.SelfMadeNumber,
                    MotorCade = x.MotorCade,
                })).ToList();

                queryList.ForEach(x =>
                {
                    if (x.ServiceFee.HasValue && x.ThisTimePayDate.HasValue && x.NextTimePayDate.HasValue)
                    {
                        x.AccumulatedArrears =
                            (x.NextTimePayDate.Value.Year - x.ThisTimePayDate.Value.Year) * x.ServiceFee.Value;
                    }
                });

                if (queryList.Count > 0)
                {
                    int num = 1;
                    foreach (var ve in queryList)
                    {
                        DataRow row = dt.NewRow();
                        row["序号"] = num;
                        row["车队"] = ve.MotorCade;
                        row["车牌号"] = ve.CarNum;
                        row["车载号"] = ve.TerminalID;
                        row["服务起始时间"] = ve.ThisTimePayDate?.ToString("yyyy-MM-dd") ?? "";
                        row["服务截止时间"] = ve.NextTimePayDate?.ToString("yyyy-MM-dd") ?? "";
                        row["服务费/年"] = ve.ServiceFee?.ToString("N2");
                        row["续费金额"] = ve.AccumulatedArrears?.ToString("N2");
                        row["备注"] = "";

                        dt.Rows.Add(row);
                        num += 1;
                    }

                    var fileName = "CustomerAllCarMessage";

                    var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                    var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                    var smallMoney = queryList.Sum(x => x.AccumulatedArrears).Value;
                    var bigMoney = ConvertToChinese(smallMoney);
                    var businessContacts = queryList.Select(x => x.BelongingBusiness).FirstOrDefault();

                    var sheetName = "";

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportPaymentRequestExcel(dt, file, customerUnit, "服务费", smallMoney, bigMoney, businessContacts, "", sheetName, false, null);
                    if (flag)
                    {
                        var uesr = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                        PaymentSingleExportRecordEntity entity = new PaymentSingleExportRecordEntity()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            CreateDateTime = DateTime.Now,
                            Creator = uesr?.RealName,
                            CostomerUnit = customerUnit
                        };
                        await _context.PaymentSingleExportRecord.AddAsync(entity);
                        await _context.SaveChangesAsync();
                    }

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
                foreach (var item in appCustomerArchivesDtoList)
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

        public async Task<StatusDto> ExportCustomerArchivesInstallExpirationCarMessageListAsync(string customerUnit, string carType, string userId, string[] belongingBusinessIdArray)
        {

            StatusDto dto = new();
            if (customerUnit == null || customerUnit.IsBlank())
            {
                dto.Success = false;
                dto.Message = "导出失败, 请输入客户名称";
                return dto;
            }

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车队", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("安装时间", typeof(string));
            dt.Columns.Add("服务截止时间", typeof(string));
            dt.Columns.Add("设备费/年", typeof(string));
            dt.Columns.Add("备注", typeof(string));
            try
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

                var queryList = await querInstallAccount.ToListAsync();

                int num = 1;
                foreach (var ve in queryList)
                {
                    DataRow row = dt.NewRow();
                    row["序号"] = num;
                    row["车队"] = ve.MotorCade;
                    row["车牌号"] = ve.CarNum;
                    row["车载号"] = ve.TerminalID;
                    row["安装时间"] = ve.InstallDate?.ToString("yyyy-MM-dd") ?? "";
                    row["服务截止时间"] = StartServiceFee.GetStartServiceFeeDate(ve.InstallDate.Value, ve.PaymentMode);
                    row["设备费/年"] = ve.InstallFee?.ToString("N2");
                    row["备注"] = "";

                    dt.Rows.Add(row);
                    num += 1;
                }

                var fileName = "CustomerInstallExpirationCarMessage";

                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                var smallMoney = queryList.Sum(x => x.InstallFee).Value;
                var bigMoney = ConvertToChinese(smallMoney);
                var businessContacts = queryList.Select(x => x.BelongingBusiness).FirstOrDefault();

                var sheetName = "";

                FileInfo file = new(path);
                if (file.Exists)
                {
                    file.Delete();
                    file = new FileInfo(path);
                }

                var flag = EPPlusExcelExportHelper.ExportPaymentRequestExcel(dt, file, customerUnit, "安装费", smallMoney, bigMoney, businessContacts, "", sheetName, false, null);
                if (flag)
                {
                    var uesr = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                    PaymentSingleExportRecordEntity entity = new PaymentSingleExportRecordEntity()
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = uesr?.RealName,
                        CostomerUnit = customerUnit
                    };
                    await _context.PaymentSingleExportRecord.AddAsync(entity);
                    await _context.SaveChangesAsync();
                }

                dto.Success = flag;
                dto.Url = getpath;
                dto.Message = flag ? "导出成功" : "导出失败";

                return dto;
            }
            catch (Exception ex)
            {
                dto.Success = false;
                dto.Message = "导出失败" + ex.ToString();
                return dto;
            }
        }

        public async Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesServiceExpirationCarMessageListAsync(string customerUnit, string carType, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            List<AppCustomerArchivesDto> appCustomerArchivesDtoList = new();
            int records = 0;

            if (customerUnit != null)
            {
                var selectList = await GetCustomerArchivesServiceExpirationCarMessageList(customerUnit, carType, belongingBusinessIdArray);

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

        /// <summary>
        /// 导出客户服务欠款车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<StatusDto> ExportCustomerArchivesServiceExpirationCarMessageListAsync(string customerUnit, string carType, string userId, string[] belongingBusinessIdArray)
        {
            StatusDto dto = new();
            if(customerUnit == null || customerUnit.IsBlank())
            {
                dto.Success = false;
                dto.Message = "导出失败, 请输入客户名称";
                return dto;
            }

            //添加Excel列头
            DataTable dt = new();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("车牌号", typeof(string));
            dt.Columns.Add("车载号", typeof(string));
            dt.Columns.Add("车队", typeof(string));
            dt.Columns.Add("服务起始时间", typeof(string));
            dt.Columns.Add("服务截止时间", typeof(string));
            dt.Columns.Add("服务费/年", typeof(string));
            dt.Columns.Add("续费金额", typeof(string));
            dt.Columns.Add("备注", typeof(string));

            try
            {
                var selectList = await GetCustomerArchivesServiceExpirationCarMessageList(customerUnit, carType, belongingBusinessIdArray);
                var currentDate = DateTime.Now;
                var queryList = (selectList.Select(x => new BasicInformationDto
                {
                    CostomerUnit = x.CostomerUnit,
                    Id = x.Id,
                    CarNum = x.CarNum,
                    TerminalID = x.TerminalID,
                    InstallDate = x.InstallDate,
                    ServiceFee = x.ServiceFee,
                    InstallFee = x.InstallFee,
                    ThisTimePayDate = x.NextTimePayDate,
                    NextTimePayDate =
                       x.NextTimePayDate != null
                            ? x.NextTimePayDate.Value < currentDate
                                // 如果小于当前时间，计算间隔年数 + 月份判断
                                ? x.NextTimePayDate.Value.AddYears(
                                    (currentDate.Year - x.NextTimePayDate.Value.Year) +
                                    (x.NextTimePayDate.Value.Month <= currentDate.Month ? 1 : 0)
                                )
                                // 如果大于等于当前时间，也至少延一年
                                : x.NextTimePayDate.Value.AddYears(1)
                            : (DateTime?)null,
                    BelongingBusiness = x.BelongingBusiness,
                    SelfMadeNumber = x.SelfMadeNumber,
                    MotorCade = x.MotorCade,
                })).ToList();

                queryList.ForEach(x =>
                {
                    if (x.ServiceFee.HasValue && x.ThisTimePayDate.HasValue && x.NextTimePayDate.HasValue)
                    {
                        x.AccumulatedArrears =
                            (x.NextTimePayDate.Value.Year - x.ThisTimePayDate.Value.Year) * x.ServiceFee.Value;
                    }
                });

                if (queryList.Count > 0)
                {
                    int num = 1;
                    foreach (var ve in queryList)
                    {
                        DataRow row = dt.NewRow();
                        row["序号"] = num;
                        row["车队"] = ve.MotorCade;
                        row["车牌号"] = ve.CarNum;
                        row["车载号"] = ve.TerminalID;
                        row["服务起始时间"] = ve.ThisTimePayDate?.ToString("yyyy-MM-dd") ?? "";
                        row["服务截止时间"] = ve.NextTimePayDate?.ToString("yyyy-MM-dd") ?? "";
                        row["服务费/年"] = ve.ServiceFee?.ToString("N2");
                        row["续费金额"] = ve.AccumulatedArrears?.ToString("N2");
                        row["备注"] = "";

                        dt.Rows.Add(row);
                        num += 1;
                    }

                    var fileName = "CustomerServiceExpirationCarMessage";

                    var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";
                    var getpath = "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + timestamp + ".xls";

                    var smallMoney = queryList.Sum(x => x.AccumulatedArrears).Value;
                    var bigMoney = ConvertToChinese(smallMoney);
                    var businessContacts = queryList.Select(x => x.BelongingBusiness).FirstOrDefault();

                    var sheetName = "";

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportPaymentRequestExcel(dt, file, customerUnit, "服务费", smallMoney, bigMoney, businessContacts, "", sheetName, false, null);
                    if (flag)
                    {
                        var uesr = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
                        PaymentSingleExportRecordEntity entity = new PaymentSingleExportRecordEntity()
                        {
                            Id = Guid.NewGuid().ToString("N"),
                            CreateDateTime = DateTime.Now,
                            Creator = uesr?.RealName,
                            CostomerUnit = customerUnit
                        };
                        await _context.PaymentSingleExportRecord.AddAsync(entity);
                        await _context.SaveChangesAsync();
                    }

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

        public async Task<List<BasicInformationEntity>> GetCustomerArchivesServiceExpirationCarMessageList(string customerUnit, string carType, string[] belongingBusinessIdArray)
        {
            List<BasicInformationEntity> selectList = new();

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

                var basicInformationList = await querBasicInformation.ToListAsync();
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
            }

            return selectList;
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
