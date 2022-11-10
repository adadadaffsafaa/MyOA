using JC.Core.Data;
using JC.Core.Data.Entity;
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
        public async Task<List<AppCarCostInformationDto>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && !x.IsDeleted && x.CarType == "行业车").ToListAsync();

            var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

            var usersList = await _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id)).ToListAsync();

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            foreach (var item in belongingBusinessIdArray)
            {
                var serviceCount = basicInformationList.Where(x => x.BelongingBusinessId == item).ToList().GroupBy(x => x.CostomerUnit).Count().ToString();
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

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costType">费用类型</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationInThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string carNum)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            if (costType == "服务费")
            {
                var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if(!string.IsNullOrEmpty(carNum))
                {
                    basicInformationEntities = basicInformationEntities.Where(x => x.CarNum == carNum);
                }

                var basicInformationList = await basicInformationEntities.ToListAsync();
                
                foreach (var item in basicInformationList)
                {
                    var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CarNum = item.CarNum,
                        CostomerUnit = item.CostomerUnit,
                        NextTimePayDate = nextTimePayDate,
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            else if (costType == "安装费")
            {
                var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(carNum))
                {
                    installAccountEntities = installAccountEntities.Where(x => x.CarNum == carNum);
                }

                var installAccountList = await installAccountEntities.ToListAsync();

                foreach (var item in installAccountList)
                {
                    var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CarNum = item.CarNum,
                        CostomerUnit = item.CostomerUnit,
                        InstallDate = installDate,
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }

            return appCarCostInformationList;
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
        public async Task<List<AppCarCostInformationDto>> GetCarInformationWithinThisMonthByCustomerUnitAsync(string dateStr, string[] belongingBusinessIdArray, string costType, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            if (costType == "服务费")
            {
                var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

                if (!string.IsNullOrEmpty(costomerUnit))
                {
                    basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
                }

                var basicInformationList = await basicInformationEntities.ToListAsync();

                var basicInformation = basicInformationList.OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                foreach (var item in basicInformation)
                {
                    if (item.NextTimePayDate == null)
                    {
                        var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                        item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                    }

                    var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                    var carCount = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CarNum = item.CarNum,
                        CostomerUnit = item.CostomerUnit,
                        NextTimePayDate = nextTimePayDate,
                        CarCount = carCount,
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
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

                    var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                    var carCount = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CarNum = item.CarNum,
                        CostomerUnit = item.CostomerUnit,
                        InstallDate = installDate,
                        CarCount = carCount,
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该客户名下所有车辆明细
        /// </summary>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationWithinThisCustomerUnitAsync(string costType, string costomerUnit)
        {
            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            if (costType == "服务费")
            {
                var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

                foreach (var item in basicInformationList)
                {
                    var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CostomerUnit = item.CostomerUnit,
                        CarNum = item.CarNum,
                        NextTimePayDate = nextTimePayDate,
                        ServiceFee = item.ServiceFee.ToString(),
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            else if (costType == "安装费")
            {
                var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.CostomerUnit == costomerUnit).ToListAsync();

                foreach (var item in installAccountList)
                {
                    var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CostomerUnit = item.CostomerUnit,
                        CarNum = item.CarNum,
                        InstallDate = installDate,
                        InstallFee = item.InstallFee.ToString(),
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该客户名下超期车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costType">费用类型</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCarInformationWithinThisCustomerAsync(string dateStr, string costType, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            if (costType == "服务费")
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

                foreach (var item in basicInformationList)
                {
                    var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CostomerUnit = item.CostomerUnit,
                        CarNum = item.CarNum,
                        NextTimePayDate = nextTimePayDate,
                        ServiceFee = item.ServiceFee.ToString(),
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            else if (costType == "安装费")
            {
                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < nextMonth && selectTimes <= x.InstallDate && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit).ToListAsync();

                foreach (var item in installAccountList)
                {
                    var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                    AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                    {
                        Id = item.Id,
                        CostomerUnit = item.CostomerUnit,
                        CarNum = item.CarNum,
                        InstallDate = installDate,
                        InstallFee = item.InstallFee.ToString(),
                    };

                    appCarCostInformationList.Add(appCarCostInformationDto);
                }
            }
            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取近三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate >= startTime && x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                installAccountEntities = installAccountEntities.Where(x => x.CarNum == carNum);
            }

            var installAccountList = await installAccountEntities.ToListAsync();

            foreach (var item in installAccountList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取超三月安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                installAccountEntities = installAccountEntities.Where(x => x.CarNum == carNum);
            }

            var installAccountList = await installAccountEntities.ToListAsync();

            foreach (var item in installAccountList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取本月服务费超期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string carNum)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && x.NextTimePayDate >= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CarNum == carNum);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            foreach (var item in basicInformationList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsAsync(string dateStr, string[] belongingBusinessIdArray, string carNum)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = selectTimes.AddMonths(3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CarNum == carNum);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            foreach (var item in basicInformationList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="carNum">车牌号</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCarInformationAsync(string[] belongingBusinessIdArray, string carNum)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM"));

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(carNum))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CarNum == carNum);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            foreach (var item in basicInformationList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取选定日期安装未回款近三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationWithinThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate >= startTime && x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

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

                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                var carCount = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                    CarCount = carCount,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取选定日期安装未回款超三个月的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetCarInformationMoreThanThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountEntities = _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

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

                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                var carCount = installAccountList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                    CarCount = carCount,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取选定日期该月服务费到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThisMonthByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var endTime = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }

                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                var carCount = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                    CarCount = carCount,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarInformationThreeMonthsByCustomerAsync(string dateStr, string[] belongingBusinessIdArray, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = selectTimes.AddMonths(3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }

                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                var carCount = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                    CarCount = carCount,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取当前时间服务费已超期的车辆信息，根据客户显示
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCarInformationByCustomerAsync(string[] belongingBusinessIdArray, string costomerUnit)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM"));

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationEntities = _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            if (!string.IsNullOrEmpty(costomerUnit))
            {
                basicInformationEntities = basicInformationEntities.Where(x => x.CostomerUnit == costomerUnit);
            }

            var basicInformationList = await basicInformationEntities.ToListAsync();

            var basicInformation = basicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            foreach (var item in basicInformation)
            {
                if (item.NextTimePayDate == null)
                {
                    var FirstExpireTime = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit && x.NextTimePayDate != null).OrderBy(x => x.NextTimePayDate).GroupBy(x => x.CostomerUnit).Select(x => x.First());

                    item.NextTimePayDate = FirstExpireTime.Select(x => x.NextTimePayDate).FirstOrDefault();
                }

                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                var carCount = basicInformationList.Where(x => x.CostomerUnit == item.CostomerUnit).Count().ToString();

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CarNum = item.CarNum,
                    CostomerUnit = item.CostomerUnit,
                    InstallDate = installDate,
                    CarCount = carCount,
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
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
        public async Task<List<AppCarCostInformationDto>> GetExpireInstallFeeCarDetailWithinThisCustomerAsync(string costomerUnit)
        {
            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in installAccountList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    InstallDate = installDate,
                    InstallFee = item.InstallFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该客户名下服务费入账所有车辆明细
        /// </summary>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireServiceFeeCarDetailWithinThisCustomerAsync(string costomerUnit)
        {
            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in basicInformationList)
            {
                var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    NextTimePayDate = nextTimePayDate,
                    ServiceFee = item.ServiceFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取客户名下近三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCarNumberWithinThreeMonthsByCustomerAsync(string dateStr, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var startTime = selectTimes.AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < selectTimes && startTime <= x.InstallDate && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in installAccountList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    InstallDate = installDate,
                    InstallFee = item.InstallFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取客户名下超三月安装费未回款的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCarNumberThreeMonthsAgoByCustomerAsync(string dateStr, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr).AddMonths(-3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < selectTimes && !x.IsDeleted && x.PaymentState != "已回款" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in installAccountList)
            {
                var installDate = Convert.ToDateTime(item.InstallDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    InstallDate = installDate,
                    InstallFee = item.InstallFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取客户名下该月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireTotalServiceFreeCurrentMothsByCustomerAsync(string dateStr, string costomerUnit)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate >= selectTimes && x.NextTimePayDate < nextMonth && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in basicInformationList)
            {
                var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    NextTimePayDate = nextTimePayDate,
                    ServiceFee = item.ServiceFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取该客户名下近三月服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCustomerNumberAfterThreeMonthsByCustomerAsync(string dateStr, string costomerUnit)
        {
            var nextMonth = DateTime.Parse(dateStr).AddMonths(1);

            var endTime = nextMonth.AddMonths(3);

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate >= nextMonth && x.NextTimePayDate < endTime && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in basicInformationList)
            {
                var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    NextTimePayDate = nextTimePayDate,
                    ServiceFee = item.ServiceFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }

        /// <summary>
        /// 获取客户名下截止当前时间，服务费到期的车辆明细
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="costomerUnit">单位名称</param>
        /// <returns></returns>
        public async Task<List<AppCarCostInformationDto>> GetExpireCustomerNumberByCustomerAsync(string dateStr, string costomerUnit)
        {
            var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM"));

            List<AppCarCostInformationDto> appCarCostInformationList = new List<AppCarCostInformationDto>();

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.CostomerUnit == costomerUnit).ToListAsync();

            foreach (var item in basicInformationList)
            {
                var nextTimePayDate = Convert.ToDateTime(item.NextTimePayDate).ToString("yyyy-MM-dd");

                AppCarCostInformationDto appCarCostInformationDto = new AppCarCostInformationDto
                {
                    Id = item.Id,
                    CostomerUnit = item.CostomerUnit,
                    CarNum = item.CarNum,
                    NextTimePayDate = nextTimePayDate,
                    ServiceFee = item.ServiceFee.ToString(),
                };

                appCarCostInformationList.Add(appCarCostInformationDto);
            }

            return appCarCostInformationList;
        }
    }
}
