using JC.Core.Data;
using JC.Core.Interfaces.Api.Cost;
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

            var dateTime = DateTime.Parse(dateStr);

            var endDate = dateTime.AddMonths(-3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate <= dateTime && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeWithinThreeMonths = installAccountList.Sum(x => x.InstallFee);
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

            var dateTime = DateTime.Parse(dateStr);

            var endDate = dateTime.AddMonths(-3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate <= dateTime && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            var dateTime = DateTime.Parse(dateStr);

            var endDate = dateTime.AddMonths(-3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate <= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeThreeMonthsAgo = installAccountList.Sum(x => x.InstallFee);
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

            var dateTime = DateTime.Parse(dateStr);

            var endDate = dateTime.AddMonths(-3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var installAccountList = await _context.InstallAccount.Where(x => x.InstallDate <= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            var dateTime = DateTime.Parse(dateStr);

            var nextMonth = dateTime.AddMonths(1);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= nextMonth && dateTime <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            var dateTime = DateTime.Parse(dateStr);

            var nextMonth = dateTime.AddMonths(1);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= nextMonth && dateTime <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            var dateTime = DateTime.Parse(dateStr);

            var afterThreeMonthsDate = dateTime.AddMonths(3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= afterThreeMonthsDate && x.NextTimePayDate >= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            var dateTime = DateTime.Parse(dateStr);

            var afterThreeMonthsDate = dateTime.AddMonths(3);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= afterThreeMonthsDate && x.NextTimePayDate >= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberThreeMonthsAgo = basicInformationList.GroupBy(x => x.CostomerUnit).Count();
            }

            return carNumberThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份服务费超期未缴费的总金额
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<decimal> GetTotalServiceFeeExpireAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFeeExpire = 0; //服务费超期总金额

            var dateTime = DateTime.Parse(dateStr);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFeeExpire = basicInformationList.Sum(x => x.InstallFee);
            }

            return totalServiceFeeExpire == null ? 0 : (decimal)totalServiceFeeExpire;
        }

        /// <summary>
        /// 获取选定月份服务费超期未缴费的客户数
        /// </summary>
        /// <param name="dateStr">日期字符串</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        public async Task<int> GetExpireCustomerNumberAsync(string dateStr, string[] belongingBusinessIdArray)
        {
            int expireCustomerNumber = 0; //服务费超期总客户数

            var dateTime = DateTime.Parse(dateStr);

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                var basicInformationList = await _context.BasicInformation.Where(x => x.NextTimePayDate <= dateTime && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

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

            decimal? paymentCollectedThisMonths = await _context.Collection.Where(x => x.EntryDate >= dateTime && x.EntryDate <= nextMonth && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && !x.IsDeleted).SumAsync(x => x.EntryAmount);

            return paymentCollectedThisMonths == null ? 0 : (decimal)paymentCollectedThisMonths;
        }
    }
}
