using DingTalk.Api.Response;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.Api.DingTalk;
using JC.Core.Models.Finance;
using log4net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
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

        /// <summary>
        /// 获取当前入账业务员未回的所有款
        /// </summary>
        /// <param name="belongingBusinessId"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<string> GetEntryBusinessArrears(string belongingBusinessId, string[] belongingBusinessIdArray)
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

            decimal paymentCollectedThreeMonths = 0; //当月已回款金额

            //从新装挂账表找中获取入账业务员为本人或本组且未回款的数据。
            var query = await _context.InstallAccount.Where(x => !x.IsDeleted && x.PaymentState == "未回款").ToListAsync();

            //获取基础资料内的行业车
            var queryIndustry = await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "行业车").ToListAsync();

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToList();
                queryIndustry = queryIndustry.Where(x => x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToList();
            }
            else if (belongingBusinessId != null)
            {
                query = query.Where(x => x.BelongingBusinessId == belongingBusinessId).ToList();
                queryIndustry = queryIndustry.Where(x => x.BelongingBusinessId == belongingBusinessId).ToList();
            }
            else
            {
                query = null;
                queryIndustry = null;
                JObject objec = new JObject();
                objec["carNumberWithinThreeMonths"] = Convert.ToInt32(carNumberWithinThreeMonths);
                objec["carNumberThreeMonthsAgo"] = Convert.ToInt32(carNumberThreeMonthsAgo);
                objec["customerNumberThisMonth"] = Convert.ToInt32(customerNumberThisMonth);
                objec["customerNumberAfterThreeMonths"] = Convert.ToInt32(customerNumberAfterThreeMonths);
                objec["expireCustomerNumber"] = Convert.ToInt32(expireCustomerNumber);
                objec["totalInsatllFeeWithinThreeMonths"] = Convert.ToString(totalInsatllFeeWithinThreeMonths);
                objec["totalInsatllFeeThreeMonthsAgo"] = Convert.ToString(totalInsatllFeeThreeMonthsAgo);
                objec["totalServiceFreeCurrentMoths"] = Convert.ToString(totalServiceFreeCurrentMoths);
                objec["totalServiceFreeAfterThreeMonths"] = Convert.ToString(totalServiceFreeAfterThreeMonths);
                objec["totalServiceFreeExpire"] = Convert.ToString(totalServiceFreeExpire);
                objec["totalExpireCost"] = Convert.ToString(totalExpireCost);
                objec["paymentCollectedThreeMonths"] = Convert.ToString(paymentCollectedThreeMonths);

                return objec.ToString();
            }

            //获取需要的时间，从上到下分别是，当前时间，当前时间减少三个月，当前时间当前月份的第一天，当前月份的最后一填，当前时间的后第三个月
            var startDate = DateTime.Now.ToString("yyyy-MM-dd");
            var endDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(-3).ToShortDateString();
            var currentMonthStartDate = DateTime.Now.ToString("yyyy-MM-01");
            var currentMonthEndDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01")).AddMonths(1).AddDays(-1).ToShortDateString();
            var afterThreeMonthsDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")).AddMonths(3).ToShortDateString();

            //安装时间小于当前时间，且大于当前时间减少三个月并且未回款的车。
            carNumberWithinThreeMonths = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.InstallDate) >= Convert.ToDateTime(endDate)).Count();
            carNumberThreeMonthsAgo = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(endDate)).Count();
            totalInsatllFeeWithinThreeMonths = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.InstallDate) >= Convert.ToDateTime(endDate)).Sum(x => x.InstallFee);
            totalInsatllFeeThreeMonthsAgo = query.Where(x => Convert.ToDateTime(x.InstallDate) <= Convert.ToDateTime(endDate)).Sum(x => x.InstallFee);

            customerNumberThisMonth = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(currentMonthEndDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(currentMonthStartDate)).GroupBy(x => x.CostomerUnit).Count();
            customerNumberAfterThreeMonths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(afterThreeMonthsDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate)).GroupBy(x => x.CostomerUnit).Count();
            expireCustomerNumber = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(startDate)).GroupBy(x => x.CostomerUnit).Count();

            totalServiceFreeCurrentMoths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(currentMonthEndDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(currentMonthStartDate)).Sum(x => x.ServiceFee);
            totalServiceFreeAfterThreeMonths = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(afterThreeMonthsDate) && Convert.ToDateTime(x.NextTimePayDate) >= Convert.ToDateTime(startDate)).Sum(x => x.ServiceFee);
            totalServiceFreeExpire = queryIndustry.Where(x => Convert.ToDateTime(x.NextTimePayDate) <= Convert.ToDateTime(startDate)).Sum(x => x.ServiceFee);

            totalExpireCost = totalInsatllFeeWithinThreeMonths + totalInsatllFeeThreeMonthsAgo + totalServiceFreeExpire;
            paymentCollectedThreeMonths = await GetPaymentCollected(belongingBusinessId, currentMonthStartDate, currentMonthEndDate);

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
            obj["paymentCollectedThreeMonths"] = Convert.ToString(paymentCollectedThreeMonths);

            return obj.ToString();
        }

        /// <summary>
        /// 获取名下当月客户回款金额
        /// </summary>
        /// <param name="entryBusinessId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        private async Task<decimal> GetPaymentCollected(string belongingBusinessId, string startDate , string endDate) {

            var query_InstallPayment = from i in _context.InstallPayment
                                       join b in _context.InstallAccount on i.InstallAccountId equals b.Id
                                       where !i.IsDeleted && !b.IsDeleted
                                       select i;

            var query_ServiceFeeRecords = from s in _context.ServiceFeeRecords
                                          join b in _context.BasicInformation on s.BasicInformationId equals b.Id
                                          where !s.IsDeleted && !b.IsDeleted
                                          select s;

            var query_InstallPaymentList = await query_InstallPayment.ToListAsync();
            var query_ServiceFeeRecordsList = await query_ServiceFeeRecords.ToListAsync();

            var commissionList = await _context.Commission.Where(x => !x.IsDeleted).ToListAsync();

            //先按创建时间降序排序，然后根据外键分组，相同的组，只取第一条数据，这样就起到了，按外键去重的效果
            var commission = commissionList.OrderByDescending(x => x.CreateDateTime).GroupBy(x => x.ForeignKeysId).Select(g => g.First());

            var query_A = from i in query_InstallPaymentList
                          join c in commission on i.Id equals c.ForeignKeysId into gj
                          from x in gj.DefaultIfEmpty()
                          select new SelectEntryDto()
                          {
                              BelongingBusiness = i.
                              BasicInformationId = i.BasicInformationId,
                              InstallId = i.InstallId,
                              BatchId = i.BatchId,
                              CostomerUnit = i.CostomerUnit,
                              MotorCade = i.MotorCade,
                              CarNum = i.CarNum,
                              SelfMadeNumber = i.SelfMadeNumber,
                              TerminalID = i.TerminalID,
                              EquipmentName = i.EquipmentName,
                              DepartmentId = i.DepartmentId,
                              DepartmentName = i.DepartmentName,
                              BusinessId = i.BusinessId,
                              Business = i.Business,
                              EntryBusinessId = i.EntryBusinessId,
                              EntryBusiness = i.EntryBusiness,
                              FirstSignerId = i.FirstSignerId,
                              FirstSigner = i.FirstSigner,
                              FirstSigningTime = i.FirstSigningTime,
                              InstallDate = i.InstallDate,
                              InstallFee = i.InstallFee,
                              Remarks = i.Remarks,
                              EntryDate = i.EntryDate,
                              MarketFee = i.MarketFee,
                              Id = i.Id,
                              CreateDateTime = i.CreateDateTime,
                              Creator = i.Creator,
                              Updater = i.Updater,
                              UpdateTime = i.UpdateTime,
                              IsDeleted = i.IsDeleted,
                              NextTimePayDate = i.NextTimePayDate,
                              EntryAmount = i.EntryAmount,
                              EntryType = i.EntryType,
                              CostType = i.CostType,
                              CheckStatus = i.CheckStatus,
                              ReceivablesTime = x?.ReceivablesTime,
                              CollectionDate = x?.CollectionDate,
                              CommissionAmount = x?.CommissionAmount,
                              DeductionAmount = x?.DeductionAmount,
                              DepartmentFee = x?.DepartmentFee,
                              CommissionPoint = x?.CommissionPoint,
                              SurplusCommissionAmount = x?.SurplusCommissionAmount
                          };

            var query_B = from s in query_ServiceFeeRecordsList
                          join c in commission on s.Id equals c.ForeignKeysId into gj
                          from x in gj.DefaultIfEmpty()
                          select new SelectEntryDto()
                          {
                              BasicInformationId = s.BasicInformationId,
                              InstallId = s.InstallId,
                              BatchId = s.BatchId,
                              CostomerUnit = s.CostomerUnit,
                              MotorCade = s.MotorCade,
                              CarNum = s.CarNum,
                              SelfMadeNumber = s.SelfMadeNumber,
                              TerminalID = s.TerminalID,
                              EquipmentName = s.EquipmentName,
                              DepartmentId = s.DepartmentId,
                              DepartmentName = s.DepartmentName,
                              BusinessId = s.BusinessId,
                              Business = s.Business,
                              EntryDate = s.EntryDate,
                              EntryBusinessId = s.EntryBusinessId,
                              EntryBusiness = s.EntryBusiness,
                              FirstSignerId = s.FirstSignerId,
                              FirstSigner = s.FirstSigner,
                              FirstSigningTime = s.FirstSigningTime,
                              InstallDate = s.InstallDate,
                              Remarks = s.Remarks,
                              MarketFee = s.MarketFee,
                              Id = s.Id,
                              CreateDateTime = s.CreateDateTime,
                              Creator = s.Creator,
                              Updater = s.Updater,
                              UpdateTime = s.UpdateTime,
                              IsDeleted = s.IsDeleted,
                              NextTimePayDate = s.NextTimePayDate,
                              EntryAmount = s.EntryAmount,
                              EntryType = s.EntryType,
                              CostType = s.CostType,
                              CheckStatus = s.CheckStatus,
                              ReceivablesTime = x?.ReceivablesTime,
                              CollectionDate = x?.CollectionDate,
                              CommissionAmount = x?.CommissionAmount,
                              DeductionAmount = x?.DeductionAmount,
                              DepartmentFee = x?.DepartmentFee,
                              CommissionPoint = x?.CommissionPoint,
                              SurplusCommissionAmount = x?.SurplusCommissionAmount
                          };

            var basicInformation = _context.BasicInformation.Where(x => x.IsDeleted);

            //将俩变数据整合到一起
            var query = query_A.Concat(query_B);
            foreach(var s in query)
            {
                if (s.BasicInformationId != null)
                {
                    s.BelongingBusinessId = basicInformation.FirstOrDefault(a => a.Id == s.BasicInformationId).BelongingBusinessId;
                }
            }

            decimal? PaymentCollectedThreeMonths = 0;
            PaymentCollectedThreeMonths = query.Where(x => x.BelongingBusinessId == belongingBusinessId && Convert.ToDateTime(x.EntryDate) >= Convert.ToDateTime(startDate) && Convert.ToDateTime(x.EntryDate) <= Convert.ToDateTime(endDate)).Sum(x => x.EntryAmount);

            return (decimal)PaymentCollectedThreeMonths;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<decimal?> GetLastThreeMonthsInstallUnCollectedAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? totalInsatllFeeWithinThreeMonths = 0;//近三月未安装未回款总金额

            var selectTimes = DateTime.Parse(selectTime);

            var endDate = selectTimes.AddMonths(-3);

            List<InstallAccountEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.InstallAccount.Where(x => x.InstallDate <= selectTimes && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeWithinThreeMonths = query.Sum(x => x.InstallFee);
            }

            return totalInsatllFeeWithinThreeMonths;
        }

        /// <summary>
        /// 获取选定月份近三月的安装未回款车辆数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<int> GetCarNumberWithinThreeMonthsAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            int carNumberWithinThreeMonths = 0; //近三月未回安装费的车辆数

            var selectTimes = DateTime.Parse(selectTime);

            var endDate = selectTimes.AddMonths(-3);

            List<InstallAccountEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.InstallAccount.Where(x => x.InstallDate <= selectTimes && x.InstallDate >= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberWithinThreeMonths = query.Count;
            }

            return carNumberWithinThreeMonths;
        }

        /// <summary>
        /// 选定月份超过三月的安装未回款总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<decimal?> GetMoreThanThreeMonthsInstallUnCollectedAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? totalInsatllFeeThreeMonthsAgo = 0;//超过三月的安装未回款总额

            var selectTimes = DateTime.Parse(selectTime);

            var endDate = selectTimes.AddMonths(-3);

            List<InstallAccountEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.InstallAccount.Where(x => x.InstallDate <= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalInsatllFeeThreeMonthsAgo = query.Sum(x => x.InstallFee);
            }

            return totalInsatllFeeThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<int> GetCarNumberThreeMonthsAgoAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            int carNumberThreeMonthsAgo = 0; //超三月未回安转费的车辆数

            var selectTimes = DateTime.Parse(selectTime);

            var endDate = selectTimes.AddMonths(-3);

            List<InstallAccountEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.InstallAccount.Where(x => x.InstallDate <= endDate && !x.IsDeleted && x.PaymentState == "未回款" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberThreeMonthsAgo = query.Count;
            }

            return carNumberThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份该月到期服务费的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<decimal?> GetTotalServiceFreeCurrentMothsAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFreeCurrentMoths = 0; //本月到期服务费总金额

            var selectTimes = DateTime.Parse(selectTime);

            var nextMonth = selectTimes.AddMonths(1);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFreeCurrentMoths = query.Sum(x => x.InstallFee);
            }

            return totalServiceFreeCurrentMoths;
        }

        /// <summary>
        /// 获取选定月份该月到期的客户总数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<int> GetCustomerNumberThisMonthAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            int customerNumberThisMonth = 0; //该月到期的客户数

            var selectTimes = DateTime.Parse(selectTime);

            var nextMonth = selectTimes.AddMonths(1);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= nextMonth && selectTimes <= x.NextTimePayDate && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                customerNumberThisMonth = query.GroupBy(x => x.CostomerUnit).Count();
            }

            return customerNumberThisMonth;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<decimal?> GetTotalServiceFeeAfterThreeMonthsAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFreeAfterThreeMonths = 0; //三月内到期的应收服务费总数

            var selectTimes = DateTime.Parse(selectTime);

            var afterThreeMonthsDate = selectTimes.AddMonths(3);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= afterThreeMonthsDate && x.NextTimePayDate >= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();
                
                totalServiceFreeAfterThreeMonths = query.Sum(x => x.InstallFee);
            }

            return totalServiceFreeAfterThreeMonths;
        }

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总客户数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<int> GetCustomerNumberAfterThreeMonthsAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            int carNumberThreeMonthsAgo = 0; //拥有差三月服务费到期车辆的客户数

            var selectTimes = DateTime.Parse(selectTime);

            var afterThreeMonthsDate = selectTimes.AddMonths(3);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= afterThreeMonthsDate && x.NextTimePayDate >= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                carNumberThreeMonthsAgo = query.GroupBy(x => x.CostomerUnit).Count();
            }

            return carNumberThreeMonthsAgo;
        }

        /// <summary>
        /// 获取选定月份服务费超期未缴费的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<decimal?> GetTotalServiceFeeExpireAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? totalServiceFeeExpire = 0; //服务费超期总金额

            var selectTimes = DateTime.Parse(selectTime);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                totalServiceFeeExpire = query.Sum(x => x.InstallFee);
            }

            return totalServiceFeeExpire;
        }

        /// <summary>
        /// 获取选定月份服务费超期未缴费的客户数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        public async Task<int> GetExpireCustomerNumberAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            int expireCustomerNumber = 0; //服务费超期总客户数

            var selectTimes = DateTime.Parse(selectTime);

            List<BasicInformationEntity> query = null;

            if (belongingBusinessIdArray != null && !belongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = await _context.BasicInformation.Where(x => x.NextTimePayDate <= selectTimes && !x.IsDeleted && x.CarType == "行业车" && x.BelongingBusinessId != null && belongingBusinessIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

                expireCustomerNumber = query.GroupBy(x => x.CostomerUnit).Count();
            }

            return expireCustomerNumber;
        }

        /// <summary>
        /// 获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="entryBusinessId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<decimal> GetPaymentCollectedAsync(string selectTime, string[] belongingBusinessIdArray)
        {
            decimal? paymentCollectedThisMonths = 0;

            var selectTimes = DateTime.Parse(selectTime);

            var nextMonth = selectTimes.AddMonths(1);

            paymentCollectedThisMonths = _context.Collection.Where(x => x.EntryDate >= selectTimes && x.EntryDate <= nextMonth && belongingBusinessIdArray.Contains(x.BelongingBusinessId) && !x.IsDeleted).Sum(x => x.EntryAmount);

            return (decimal)paymentCollectedThisMonths;
        }
    }
}
