using DingTalk.Api.Response;
using JC.Core.Data;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Api.DingTalk;
using log4net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.DingTalk
{
    public class CostService : ICostService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly MySQLContext _context;
        private readonly IServiceFeeBatchPaymentService _serviceFeeBatchPaymentService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public CostService(IMemoryCache memoryCache, MySQLContext context, IServiceFeeBatchPaymentService serviceFeeBatchPaymentService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _serviceFeeBatchPaymentService = serviceFeeBatchPaymentService;
        }

        public async Task<string> GetEntryBusinessArrears(string entryBusinessId)
        {
            decimal? totalExpireCost = 0; //总欠款
            int carNumberWithinThreeMonths = 0; //近三月未回安装费的车辆数
            int carNumberThreeMonthsAgo = 0; //三月前（超三月）未回安转费的车辆数

            int customerNumberThisMonth = 0; //本月服务费到期的客户数
            int customerNumberAfterThreeMonths = 0; //未来三月内服务费到期的客户数
            int expireCustomerNumber = 0; //服务费过期的客户数

            decimal? totalInsatllFeeWithinThreeMonths = 0; //近三月未回的安装费总数
            decimal? totalInsatllFeeThreeMonthsAgo = 0; //超三月未回的安装费总数

            decimal? totalServiceFreeCurrentMoths = 0; //本月到期应收的服务费总数
            decimal? totalServiceFreeAfterThreeMonths = 0; //未来三月到期应收的服务费总数
            decimal? totalServiceFreeExpire = 0; //到期未收的服务费总数

            var query = await _context.InstallAccount.Where(x => !x.IsDeleted && x.EntryBusinessId == entryBusinessId && x.PaymentState == "未回款").ToListAsync();

            var startDate = DateTime.Now.ToString("yyyy-MM-dd");
            var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3).ToShortDateString();
            var currentMonthStartDate = DateTime.Now.ToString("yyyy-MM-01");
            var currentMonthEndDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).AddDays(-1).ToShortDateString();
            var afterThreeMonthsDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(3).ToShortDateString();

            carNumberWithinThreeMonths = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.InstallDate) >= Convert.ToDateTime(endDate)).Count();
            carNumberThreeMonthsAgo = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(endDate)).Count();
            totalInsatllFeeWithinThreeMonths = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.InstallDate) >= Convert.ToDateTime(endDate)).Sum(x => x.InstallFee);
            totalInsatllFeeThreeMonthsAgo = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(endDate)).Sum(x => x.InstallFee);

            var queryIndustry = await _context.BasicInformation.Where(x => !x.IsDeleted && x.EntryBusinessId == entryBusinessId && x.CarType == "行业车").ToListAsync();

            customerNumberThisMonth = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(currentMonthEndDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(currentMonthStartDate)).GroupBy(x => x.CostomerUnit).Count();
            customerNumberAfterThreeMonths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(afterThreeMonthsDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate)).GroupBy(x => x.CostomerUnit).Count();
            expireCustomerNumber = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(startDate)).GroupBy(x => x.CostomerUnit).Count();

            totalServiceFreeCurrentMoths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(currentMonthEndDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(currentMonthStartDate)).Sum(x => x.ServiceFee);
            totalServiceFreeAfterThreeMonths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(afterThreeMonthsDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate)).Sum(x => x.ServiceFee);
            totalServiceFreeExpire = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(startDate)).Sum(x => x.ServiceFee);

            totalExpireCost = totalInsatllFeeWithinThreeMonths + totalInsatllFeeThreeMonthsAgo + totalServiceFreeExpire;

            JObject obj = new JObject();
            obj["carNumberWithinThreeMonths"] = Convert.ToInt32(carNumberWithinThreeMonths);
            obj["carNumberThreeMonthsAgo"] = Convert.ToInt32(carNumberThreeMonthsAgo);
            obj["customerNumberThisMonth"] = Convert.ToInt32(customerNumberThisMonth);
            obj["customerNumberAfterThreeMonths"] = Convert.ToInt32(customerNumberAfterThreeMonths);
            obj["expireCustomerNumber"] = Convert.ToInt32(expireCustomerNumber);
            obj["totalInsatllFeeWithinThreeMonths"] = Convert.ToString(totalInsatllFeeWithinThreeMonths);
            obj["totalInsatllFeeThreeMonthsAgo"] = Convert.ToString(totalInsatllFeeThreeMonthsAgo);
            obj["totalServiceFreeCurrentMoths"] = Convert.ToString(totalServiceFreeCurrentMoths);
            obj["totalServiceFreeAfterThreeMonths"] = Convert.ToString(totalServiceFreeAfterThreeMonths);
            obj["totalServiceFreeExpire"] = Convert.ToString(totalServiceFreeExpire);
            obj["totalExpireCost"] = Convert.ToString(totalExpireCost);

            return obj.ToString();
        }
    }
}
