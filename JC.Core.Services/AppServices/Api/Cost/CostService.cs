using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.Cost;
using JC.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        /// 获取选定月份近三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetLastThreeMonthsInstallUnCollectedAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? totalInsatllFeeWithinThreeMonths = 0;//近三月未安装未回款总金额

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr);

                var endDate = dateTime.AddMonths(-3);

                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < dateTime && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeWithinThreeMonths = installAccountList.Sum(x => x.NotReceivedAmount);
            }

            return totalInsatllFeeWithinThreeMonths == null ? 0 : (decimal)totalInsatllFeeWithinThreeMonths;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetCarNumberWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int carNumberWithinThreeMonths = 0; //近三月未回安装费的车辆数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr);

                var endDate = dateTime.AddMonths(-3);

                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < dateTime && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberWithinThreeMonths = installAccountList.Count;
            }

            return carNumberWithinThreeMonths;
        }

        /// <summary>
        /// 选定月份超过三月的安装未回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetMoreThanThreeMonthsInstallUnCollectedAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? totalInsatllFeeThreeMonthsAgo = 0;//超过三月的安装未回款总额

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(-3);

                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < dateTime && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeThreeMonthsAgo = installAccountList.Sum(x => x.NotReceivedAmount);
            }

            return totalInsatllFeeThreeMonthsAgo == null ? 0 : (decimal)totalInsatllFeeThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetCarNumberThreeMonthsAgoAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int carNumberThreeMonthsAgo = 0; //超三月未回安转费的车辆数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(-3);

                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < dateTime && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberThreeMonthsAgo = installAccountList.Count;
            }

            return carNumberThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份该月到期服务费的总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetTotalServiceFreeCurrentMothsAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFreeCurrentMoths = 0; //本月到期服务费总金额

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr);

                var nextMonth = dateTime.AddMonths(1);

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && dateTime <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFreeCurrentMoths = basicInformationList.Sum(x => x.InstallFee);
            }

            return totalServiceFreeCurrentMoths == null ? 0 : (decimal)totalServiceFreeCurrentMoths;
        }

        /// <summary>
        /// 获取选定月份该月到期的客户总数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetCustomerNumberThisMonthAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int customerNumberThisMonth = 0; //该月到期的客户数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr);

                var nextMonth = dateTime.AddMonths(1);

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && dateTime <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                customerNumberThisMonth = basicInformationList.GroupBy(x => x.CostomerUnit).Count();
            }

            return customerNumberThisMonth;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetTotalServiceFeeAfterThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFreeAfterThreeMonths = 0; //三月内到期的应收服务费总数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(1);

                var afterThreeMonthsDate = dateTime.AddMonths(3);

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < afterThreeMonthsDate && x.NextTimePayDate >= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFreeAfterThreeMonths = basicInformationList.Sum(x => x.InstallFee);
            }

            return totalServiceFreeAfterThreeMonths == null ? 0 : (decimal)totalServiceFreeAfterThreeMonths;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetCustomerNumberAfterThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int carNumberThreeMonthsAgo = 0; //拥有差三月服务费到期车辆的客户数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTime = DateTime.Parse(dateStr).AddMonths(1);

                var afterThreeMonthsDate = dateTime.AddMonths(3);

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < afterThreeMonthsDate && x.NextTimePayDate >= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberThreeMonthsAgo = basicInformationList.GroupBy(x => x.CostomerUnit).Count();
            }

            return carNumberThreeMonthsAgo;
        }

        /// <summary>
        /// 获取服务费超期未缴费的总金额
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetTotalServiceFeeExpireAsync(string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFeeExpire = 0; //服务费超期总金额

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTimeStr = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < dateTimeStr && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFeeExpire = basicInformationList.Sum(x => x.InstallFee);
            }

            return totalServiceFeeExpire == null ? 0 : (decimal)totalServiceFeeExpire;
        }

        /// <summary>
        /// 获取服务费超期未缴费的客户数
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetExpireCustomerNumberAsync(string[] belongingBusinessIdArray)
        {
            int expireCustomerNumber = 0; //服务费超期总客户数

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var dateTimeStr = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd"));
                
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < dateTimeStr && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                expireCustomerNumber = basicInformationList.GroupBy(x => x.CostomerUnit).Count();
            }

            return expireCustomerNumber;
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetPaymentCollectedAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var dateTime = DateTime.Parse(dateStr);

            var nextMonth = dateTime.AddMonths(1);

            decimal? paymentCollectedThisMonths = await _context.Collection.Where(x => x.EntryDate >= dateTime && x.EntryDate < nextMonth && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && !x.IsDeleted).SumAsync(x => x.EntryAmount);

            return paymentCollectedThisMonths == null ? 0 : (decimal)paymentCollectedThisMonths;
        }

        /// <summary>
        /// 获取登录用户所属小组，各业务员名下的服务费到期与安装费未回款数量
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var belongingBusinessIdArr = belongingBusinessIdArray.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && belongingBusinessIdArr.Contains(x.BelongingBusinessId) && !x.IsDeleted && x.CarType == "行业车").ToListAsync();

            var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArr.Contains(x.BelongingBusinessId)).ToListAsync();

            var usersList = await _context.Users.Where(x => belongingBusinessIdArr.Contains(x.Id)).ToListAsync();

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            foreach (var item in belongingBusinessIdArr)
            {
                var serviceCount = basicInformationList.Where(x => x.BelongingBusinessId == item).ToList().GroupBy(x => x.CostomerUnit).Select(x => x.First()).Count().ToString();
                var belongingBusiness = usersList.FirstOrDefault(x => x.Id == item).RealName;
                var installCount = installAccountList.Where(x => x.BelongingBusinessId == item).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    ExpireServiceFeeCarCount = serviceCount,
                    ExpireInstallFeeCarCount = installCount,
                    BelongingBusiness = belongingBusiness,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationList,
                records = belongingBusinessIdArray.Length,
                page = pageIndex,
                pagesize = pageSize,
            };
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
        /// 根据传入ID和费用类型获取车辆信息
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<AppCarCostInformationDto> GetCarInformationAsync(string costType, string id)
        {
            var appCarCostInformationDto = new AppCarCostInformationDto();

            if (costType == "服务费")
            {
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
            }
            else if (costType == "安装费")
            {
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
            }

            return appCarCostInformationDto;
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThisMonthByCustomerUnitAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string costomerUnit, int pageIndex, int pageSize)
        {
            var count = 0;

            IEnumerable<AppCarCostInformationDto> appCarCostInformationSelect = null;

            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            if (costType == "服务费")
            {
                var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(costomerUnit))
                {
                    basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
                }

                var basicInformationList = await basicInformationEntities.ToListAsync();

                var basicInformation = basicInformationList.OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                foreach (var item in basicInformation)
                {
                    if (item.NextTimePayDate == null)
                    {
                        var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                        item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                    }
                }

                count = basicInformation.Count();

                appCarCostInformationSelect = basicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                    CarCount = basicInformationList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
                }).Skip(skip).Take(pageSize);
            }
            else if (costType == "安装费")
            {
                var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(costomerUnit))
                {
                    installAccountEntities = installAccountEntities.Where(x => x.CostomerUnit == costomerUnit);
                }

                var installAccountList = await installAccountEntities.ToListAsync();

                var installAccount = installAccountList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

                foreach (var item in installAccount)
                {
                    if (item.InstallDate == null)
                    {
                        var FirstExpireTime = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.InstallDate != null).OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                        item.InstallDate = FirstExpireTime.Select(x => x.InstallDate).FirstOrDefault();
                    }
                }

                var skip = Math.Max((pageIndex - 1) * pageSize, 0);

                foreach (var item in installAccount)
                {
                    if (item.InstallDate == null)
                    {
                        var FirstExpireTime = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit && x.InstallDate != null).OrderBy(x => x.InstallDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                        item.InstallDate = FirstExpireTime.Select(x => x.InstallDate).FirstOrDefault();
                    }
                }

                appCarCostInformationSelect = installAccount.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                    CarCount = installAccountList.Where(a => a.CostomerUnit == x.CostomerUnit).Count().ToString(),
                }).Skip(skip).Take(pageSize);
            }

            return new PagedResult<AppCarCostInformationDto>
            {
                rows = appCarCostInformationSelect.ToList(),
                records = count,
                page = pageIndex,
                pagesize = pageSize,
            };
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetCarInformationWithinThisCustomerUnitAsync(string costType, string costomerUnit, int pageIndex, int pageSize)
        {
            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            if (costType == "服务费")
            {
                var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

                count = basicInformation.Count();

                appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                    ServiceFee = x.ServiceFee.ToString(),
                }).PagingAsync(pageIndex, pageSize);
            }
            else if (costType == "安装费")
            {
                var installAccount = _context.InstallAccount.Where(x => !x.IsDeleted && x.CostomerUnit == costomerUnit);

                count = installAccount.Count();

                appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                    InstallFee = x.InstallFee.ToString(),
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
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<PagedResult<AppCarCostInformationDto>> GetExpireCarInformationWithinThisCustomerAsync(string dateStr, string costType, string costomerUnit, int pageIndex, int pageSize)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var count = 0;

            PagedResult<AppCarCostInformationDto> appCarCostInformationSelect = null;

            if (costType == "服务费")
            {
                var basicInformation = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit);

                count = basicInformation.Count();

                appCarCostInformationSelect = await basicInformation.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    NextTimePayDate = Convert.ToDateTime(x.NextTimePayDate).ToString("yyyy-MM-dd"),
                    ServiceFee = x.ServiceFee.ToString(),
                }).PagingAsync(pageIndex, pageSize);
            }
            else if (costType == "安装费")
            {
                var installAccount = _context.InstallAccount.Where(x => x.InstallDate < nextMonth && selectTimes <= x.InstallDate && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit);

                count = installAccount.Count();

                appCarCostInformationSelect = await installAccount.Select(x => new AppCarCostInformationDto
                {
                    Id = x.Id,
                    CostomerUnit = x.CostomerUnit,
                    CarNum = x.CarNum,
                    InstallDate = Convert.ToDateTime(x.InstallDate).ToString("yyyy-MM-dd"),
                    InstallFee = x.InstallFee.ToString(),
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
