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
                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM"));

                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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
                var dateTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM"));
                
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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
        public async Task<List<string>> GetTotalExpireQuantityCurrentMonthAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && !x.IsDeleted && x.CarType == "行业车").ToListAsync();

            var installAccountList = _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId));

            var usersEntity = _context.Users.Where(x => belongingBusinessIdArray.Contains(x.Id));

            var totalExpireQuantityCurrentMonthList = new List<string>();

            foreach (var item in belongingBusinessIdArray)
            {
                var serviceCount = basicInformationList.Where(x => x.BelongingBusinessId == item).ToList().GroupBy(x => x.CostomerUnit).Count();
                var belongingBusiness = usersEntity.Where(x => x.Id == item).FirstOrDefault().RealName;
                var installCount = installAccountList.Where(x => x.BelongingBusinessId == item).Count();
                var query = item + "-" + belongingBusiness + "-" + serviceCount.ToString() + "-" + installCount.ToString();

                totalExpireQuantityCurrentMonthList.Add(query);
            }

            return totalExpireQuantityCurrentMonthList;
        }

        /// <summary>
        /// 获取该业务员名下该月的服务费超期或安装未回款车辆信息
        /// </summary>
        /// <param name="dateStr"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <param name="costType"></param>
        /// <returns></returns>
        public async Task<List<string>> GetCarInformationWithinThisMonthAsync(string dateStr, string[] belongingBusinessIdArray, string costType)
        {
            List<BasicInformationEntity> basicInformationList = null;
            List<InstallAccountEntity> installAccountList = null;

            var selectTimes = DateTime.Parse(dateStr);

            var nextMonth = selectTimes.AddMonths(1);

            var belongingBusinessId = belongingBusinessIdArray[0];
            var CarInformationList = new List<string>();

            if (costType == "服务费")
            {
                basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate < nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                foreach (var item in basicInformationList)
                {
                    var carNum = item.CarNum;
                    var costomerUnit = item.CostomerUnit;
                    var nextTimePayDate = item.NextTimePayDate;
                    var id = item.Id;
                    var query = carNum + "-" + costomerUnit + "-" + nextTimePayDate + "-" + id;
                    CarInformationList.Add(query);
                }
            }
            else if (costType == "安装费")
            {
                installAccountList = await _context.InstallAccount.Where(x => x.InstallDate < nextMonth && x.InstallDate >= selectTimes && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                foreach (var item in installAccountList)
                {
                    var carNum = item.CarNum;
                    var costomerUnit = item.CostomerUnit;
                    var installDate = item.InstallDate;
                    var id = item.Id;
                    var query = carNum + "-" + costomerUnit + "-" + installDate + "-" + id;
                    CarInformationList.Add(query);
                }
            }

            return CarInformationList;
        }
    }
}
