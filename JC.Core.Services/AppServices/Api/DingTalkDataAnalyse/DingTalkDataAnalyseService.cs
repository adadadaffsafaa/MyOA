using JC.Core.Data;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.DingTalkDataAnalyse;
using JC.Core.Models;
using JC.Core.Models.AppDto;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.DingTalkDataAnalyse
{
    public class DingTalkDataAnalyseService : IDingTalkDataAnalyseService
    {
        private readonly MySQLContext _context;

        public DingTalkDataAnalyseService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取指定年份每个月回款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearPaymentAmountArrayAsync(ApiFilters apiFilters)
        {
            string[] paymentAmountArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryPaymentDataAnalyse = _context.PaymentDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryPaymentDataAnalyseList = await queryPaymentDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var paymentDataAnalyseList = queryPaymentDataAnalyseList.Where(x => x.StartTime >= startTime && x.EndTime <= endTime).ToList();

                var gpsServicePaymentSum = paymentDataAnalyseList.Sum(x => x.GpsServicePayment);
                var gpsInstallPaymentSum = paymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
                var oneStopPaymentSum = paymentDataAnalyseList.Sum(x => x.OneStopPayment);
                var inSurancePaymentSum = paymentDataAnalyseList.Sum(x => x.InSurancePayment);

                //总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
                var paymentSum = gpsServicePaymentSum + gpsInstallPaymentSum + oneStopPaymentSum + inSurancePaymentSum;

                //返回的回款展示需要进行格式处理只展示万为单位的一位小数
                var getPaymentSum = Math.Round(paymentSum / 10000, 1);

                paymentAmountArray[i] = getPaymentSum.ToString();
            }

            return paymentAmountArray;
        }

        /// <summary>
        /// 获取指定年份服务费每个月欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearServiceDefaultersAmountArrayAsync(ApiFilters apiFilters)
        {
            string[] serviceDefaultersArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryDefaultersDataAnalyseList = await queryDefaultersDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var gpsServiceDefaultersSum = queryDefaultersDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x=>x.GpsServiceDefaulters);

                //返回的服务费欠款展示需要进行格式处理只展示万为单位的一位小数
                var getGpsServiceDefaultersSum = Math.Round(gpsServiceDefaultersSum / 10000, 1);

                serviceDefaultersArray[i] = getGpsServiceDefaultersSum.ToString();
            }

            return serviceDefaultersArray;
        }

        /// <summary>
        /// 获取指定年份安装费每个月欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearInstallDefaultersAmountArrayAsync(ApiFilters apiFilters)
        {
            string[] installDefaultersArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryDefaultersDataAnalyseList = await queryDefaultersDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var gpsInstallDefaultersSum = queryDefaultersDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x=>x.GpsInstallDefaulters);

                //返回的安装费欠款展示需要进行格式处理只展示万为单位的一位小数
                var getGpsInstallDefaultersSum = Math.Round(gpsInstallDefaultersSum / 10000, 1);

                installDefaultersArray[i] = getGpsInstallDefaultersSum.ToString();
            }

            return installDefaultersArray;
        }

        /// <summary>
        /// 获取历史服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetCompanyHistoryServiceFeeDefaultersAsync(ApiFilters apiFilters)
        {
            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var gpsServiceDefaultersSum = await queryDefaultersDataAnalyse.SumAsync(x => x.GpsServiceDefaulters);

            return gpsServiceDefaultersSum.ToString();
        }

        /// <summary>
        /// 获取历史安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetCompanyHistoryInstallFeeDefaultersAsync(ApiFilters apiFilters)
        {
            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var gpsInstallDefaultersSum = await queryDefaultersDataAnalyse.SumAsync(x => x.GpsInstallDefaulters);

            return gpsInstallDefaultersSum.ToString();
        }

        /// <summary>
        /// 获取指定年份服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetCompanyDateYearServiceFeeDefaultersAsync(ApiFilters apiFilters)
        {
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var gpsServiceDefaultersSum = await queryDefaultersDataAnalyse.SumAsync(x => x.GpsServiceDefaulters);

            return gpsServiceDefaultersSum.ToString();
        }

        /// <summary>
        /// 获取指定年份安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetCompanyDateYearInstallFeeDefaultersAsync(ApiFilters apiFilters)
        {
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var gpsInstallDefaultersSum = await queryDefaultersDataAnalyse.SumAsync(x => x.GpsInstallDefaulters);

            return gpsInstallDefaultersSum.ToString();
        }

        /// <summary>
        /// 获取指定年份回款金额
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetCompanyDateYearPaymentAmountAsync(ApiFilters apiFilters)
        {
            var queryPaymentDataAnalyse = _context.PaymentDataAnalyse.Where(x => !x.IsDeleted);

            if(apiFilters.DateYear != 0)
            {
                var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
                var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x =>x.StartTime >= minDate && x.EndTime <= maxDate);
            }
            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var queryPaymentDataAnalyseList = await queryPaymentDataAnalyse.ToListAsync();

            var gpsServicePaymentSum = queryPaymentDataAnalyseList.Sum(x => x.GpsServicePayment);
            var gpsInstallPaymentSum = queryPaymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
            var oneStopPaymentSum = queryPaymentDataAnalyseList.Sum(x => x.OneStopPayment);
            var inSurancePaymentSum = queryPaymentDataAnalyseList.Sum(x => x.InSurancePayment);

            //总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
            var paymentSum = gpsServicePaymentSum + gpsInstallPaymentSum + oneStopPaymentSum + inSurancePaymentSum;

            return paymentSum.ToString();
        }

        /// <summary>
        /// 获取指定年份每个月新增已合作客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearIndustryCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] industryCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var industryCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.IndustryCustomerSum);

                industryCustomerArray[i] = industryCustomerSum.ToString();
            }

            return industryCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月新增意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearIntentionCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] intentionCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var intentionCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.IntentionCustomerSum);

                intentionCustomerArray[i] = intentionCustomerSum.ToString();
            }

            return intentionCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月新增渠道客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearChannelCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] channelCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                 .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var channelCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.ChannelCustomerSum);

                channelCustomerArray[i] = channelCustomerSum.ToString();
            }

            return channelCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月新增代办客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearAgentCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] agentCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                 .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var agentCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.AgentCustomerSum);

                agentCustomerArray[i] = agentCustomerSum.ToString();
            }

            return agentCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月行业转意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearShiftIntentionCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] shiftIntentionCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var shiftIntentionCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.ShiftIntentionCustomerSum);

                shiftIntentionCustomerArray[i] = shiftIntentionCustomerSum.ToString();
            }

            return shiftIntentionCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月意向转行业客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearShiftIndustryCustomerArrayAsync(ApiFilters apiFilters)
        {
            string[] shiftIndustryCustomerArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var shiftIndustryCustomerSum = queryCustomerDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.ShiftIndustryCustomerSum);

                shiftIndustryCustomerArray[i] = shiftIndustryCustomerSum.ToString();
            }

            return shiftIndustryCustomerArray;
        }

        /// <summary>
        /// 获取指定年份每个月新装车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearInstallCarSumArrayAsync(ApiFilters apiFilters)
        {
            string[] installCarSumArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryQuantifyDataAnalyse = _context.QuantifyDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryQuantifyDataAnalyseList = await queryQuantifyDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var installCarSum = queryQuantifyDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.InstallCarSum);

                installCarSumArray[i] = installCarSum.ToString();
            }

            return installCarSumArray;
        }

        /// <summary>
        /// 获取指定年份每个月退网车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearExitWebCarSumArrayAsync(ApiFilters apiFilters)
        {
            string[] exitWebCarSumArray = new string[12];
            var minDate = GetCurMonthFirstDay(apiFilters.DateYear, 1);
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryQuantifyDataAnalyse = _context.QuantifyDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryQuantifyDataAnalyseList = await queryQuantifyDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                var startTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var endTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var exitWebCarSum = queryQuantifyDataAnalyseList
                    .Where(x => x.StartTime >= startTime && x.EndTime <= endTime)
                    .Sum(x => x.ExitWebCarSum);

                exitWebCarSumArray[i] = exitWebCarSum.ToString();
            }

            return exitWebCarSumArray;
        }

        /// <summary>
        /// 获取指定年份每个月回款同比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearPaymentSameRatioArrayAsync(ApiFilters apiFilters)
        {
            string[] sameRatioArray = new string[12];

            var minDate = GetCurMonthFirstDay(apiFilters.DateYear - 1, 1); //初始数据查询从去年第一天到今年的最后一天
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryPaymentDataAnalyse = _context.PaymentDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryPaymentDataAnalyseList = await queryPaymentDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                //当查询的是当前年份的数据时，并且月份大于本月，那比例就为0，因为后面都还没开始入账自然没有数据
                if (apiFilters.DateYear == DateTime.Now.Year && i+1 > DateTime.Now.Month) 
                {
                    sameRatioArray[i] = "0";
                    continue;
                }
                //今年的回款金额
                var thisYearStartTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var thisYearEndTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var thisYearPaymentDataAnalyseList = queryPaymentDataAnalyseList
                    .Where(x => x.StartTime >= thisYearStartTime && x.EndTime <= thisYearEndTime)
                    .ToList();
                var thisYearGpsServicePaymentSum = thisYearPaymentDataAnalyseList.Sum(x => x.GpsServicePayment);
                var thisYearGpsInstallPaymentSum = thisYearPaymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
                var thisYearOneStopPaymentSum = thisYearPaymentDataAnalyseList.Sum(x => x.OneStopPayment);
                var thisYearInSurancePaymentSum = thisYearPaymentDataAnalyseList.Sum(x => x.InSurancePayment);

                //今年总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
                var thisYearPaymentSum = thisYearGpsServicePaymentSum + thisYearGpsInstallPaymentSum + thisYearOneStopPaymentSum + thisYearInSurancePaymentSum;

                //去年的回款金额
                var lastYearStartTime = GetCurMonthFirstDay(apiFilters.DateYear - 1, i + 1);
                var lastYearEndTime = GetCurMonthLastDay(apiFilters.DateYear - 1, i + 1);

                var lastYearPaymentDataAnalyseList = queryPaymentDataAnalyseList
                    .Where(x => x.StartTime >= lastYearStartTime && x.EndTime <= lastYearEndTime)
                    .ToList();
                var lastYearGpsServicePaymentSum = lastYearPaymentDataAnalyseList.Sum(x => x.GpsServicePayment);
                var lastYearGpsInstallPaymentSum = lastYearPaymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
                var lastYearOneStopPaymentSum = lastYearPaymentDataAnalyseList.Sum(x => x.OneStopPayment);
                var lastYearInSurancePaymentSum = lastYearPaymentDataAnalyseList.Sum(x => x.InSurancePayment);

                //去年总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
                var lastYearPaymentSum = lastYearGpsServicePaymentSum + lastYearGpsInstallPaymentSum + lastYearOneStopPaymentSum + lastYearInSurancePaymentSum;

                //同比公式为（（今年该月份的金额减去年该月份的金额）除去年该月份的金额）乘100得到百分比
                var sameRatio = lastYearPaymentSum == 0 ? 0 : ((thisYearPaymentSum - lastYearPaymentSum) / lastYearPaymentSum) * 100;

                //返回的同比比例展示需要进行格式处理只展示一位小数
                var getSameRatio = Math.Round(sameRatio, 1);

                sameRatioArray[i] =getSameRatio.ToString();
            }

            return sameRatioArray;
        }

        /// <summary>
        /// 获取指定年份每个月回款环比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string[]> GetCompanyDateYearPaymentAnnulusArrayAsync(ApiFilters apiFilters)
        {
            string[] annulusArray = new string[12];

            var minDate = GetCurMonthFirstDay(apiFilters.DateYear - 1, 1); //初始数据查询从去年第一天到今年的最后一天
            var maxDate = GetCurMonthLastDay(apiFilters.DateYear, 12);

            var queryPaymentDataAnalyse = _context.PaymentDataAnalyse
                .Where(x => !x.IsDeleted && x.StartTime >= minDate && x.EndTime <= maxDate);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }

            var queryPaymentDataAnalyseList = await queryPaymentDataAnalyse.ToListAsync();

            for (var i = 0; i < 12; i++)
            {
                //当查询的是当前年份的数据时，并且月份大于本月，那比例就为0，因为后面都还没开始入账自然没有数据
                if (apiFilters.DateYear == DateTime.Now.Year && i + 1 > DateTime.Now.Month)
                {
                    annulusArray[i] = "0";
                    continue;
                }
                //本月的回款金额
                var thisMonthStartTime = GetCurMonthFirstDay(apiFilters.DateYear, i + 1);
                var thisMonthEndTime = GetCurMonthLastDay(apiFilters.DateYear, i + 1);

                var thisMonthPaymentDataAnalyseList = queryPaymentDataAnalyseList
                    .Where(x => x.StartTime >= thisMonthStartTime && x.EndTime <= thisMonthEndTime)
                    .ToList();
                var thisMonthGpsServicePaymentSum = thisMonthPaymentDataAnalyseList.Sum(x => x.GpsServicePayment);
                var thisMonthGpsInstallPaymentSum = thisMonthPaymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
                var thisMonthOneStopPaymentSum = thisMonthPaymentDataAnalyseList.Sum(x => x.OneStopPayment);
                var thisMonthInSurancePaymentSum = thisMonthPaymentDataAnalyseList.Sum(x => x.InSurancePayment);

                //本月总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
                var thisMonthPaymentSum = thisMonthGpsServicePaymentSum + thisMonthGpsInstallPaymentSum + thisMonthOneStopPaymentSum + thisMonthInSurancePaymentSum;

                //上个月的回款金额,今年1月份应该比较的是去年12月份的数据
                var lastMonthStartTime = i == 0 ? GetCurMonthFirstDay(apiFilters.DateYear - 1, 12) : GetCurMonthFirstDay(apiFilters.DateYear, i);
                var lastMonthEndTime = i == 0 ? GetCurMonthLastDay(apiFilters.DateYear - 1, 12) : GetCurMonthLastDay(apiFilters.DateYear, i);

                var lastMonthPaymentDataAnalyseList = queryPaymentDataAnalyseList
                    .Where(x => x.StartTime >= lastMonthStartTime && x.EndTime <= lastMonthEndTime)
                    .ToList();
                var lastMonthGpsServicePaymentSum = lastMonthPaymentDataAnalyseList.Sum(x => x.GpsServicePayment);
                var lastMonthGpsInstallPaymentSum = lastMonthPaymentDataAnalyseList.Sum(x => x.GpsInstallPayment);
                var lastMonthOneStopPaymentSum = lastMonthPaymentDataAnalyseList.Sum(x => x.OneStopPayment);
                var lastMonthInSurancePaymentSum = lastMonthPaymentDataAnalyseList.Sum(x => x.InSurancePayment);

                //上个月总回款数等于GPS安装费+GPS服务费+一站式回款数+保险回款数
                var lastMonthPaymentSum = lastMonthGpsServicePaymentSum + lastMonthGpsInstallPaymentSum + lastMonthOneStopPaymentSum + lastMonthInSurancePaymentSum;

                //环比公式为（（本月的金额减上个月的金额）除上个月的金额）乘100得到百分比
                var annulus = lastMonthPaymentSum == 0 ? 0 : ((thisMonthPaymentSum - lastMonthPaymentSum) / lastMonthPaymentSum) * 100;

                //返回的环比比例展示需要进行格式处理只展示一位小数
                var getAnnulus = Math.Round(annulus, 1);

                annulusArray[i] = getAnnulus.ToString();
            }

            return annulusArray;
        }

        /// <summary>
        /// 获取指定时间新装车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeInstallCarSumAsync(ApiFilters apiFilters)
        {
            var queryQuantifyDataAnalyse = _context.QuantifyDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var installCarSum = (await queryQuantifyDataAnalyse.SumAsync(x => x.InstallCarSum)).ToString();

            return installCarSum;
        }

        /// <summary>
        /// 获取指定时间退网车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeExitWebCarSumAsync(ApiFilters apiFilters)
        {
            var queryQuantifyDataAnalyse = _context.QuantifyDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var exitWebCarSum = (await queryQuantifyDataAnalyse.SumAsync(x => x.ExitWebCarSum)).ToString();

            return exitWebCarSum;
        }

        /// <summary>
        /// 获取行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetIndustryCustomerSumAsync(ApiFilters apiFilters)
        {
            List<string> userIdList = new();

            if (apiFilters.GroupId.IsNotBlank())
            {
                userIdList = await _context.UsersGroupRelation.Where(x => !x.IsDeleted && x.GroupId == apiFilters.GroupId).Select(x=>x.UsersId).ToListAsync(); 
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                userIdList = await _context.Users.Where(x => !x.IsDeleted && x.UserState != "离职" && x.IsParticipateStats && x.DepartmentId == apiFilters.DepartmentId).Select(x => x.Id).ToListAsync();
            }

            var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户" && userIdList.Contains(x.BelongingBusinessId)).ToListAsync();

            return queryCustomerArchivesList.Count.ToString();
        }

        /// <summary>
        /// 获取意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetIntentionCustomerSumAsync(ApiFilters apiFilters)
        {
            List<string> userIdList = new();

            if (apiFilters.GroupId.IsNotBlank())
            {
                userIdList = await _context.UsersGroupRelation.Where(x => !x.IsDeleted && x.GroupId == apiFilters.GroupId).Select(x => x.UsersId).ToListAsync();
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                userIdList = await _context.Users.Where(x => !x.IsDeleted && x.UserState != "离职" && x.IsParticipateStats && x.DepartmentId == apiFilters.DepartmentId).Select(x => x.Id).ToListAsync();
            }

            var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户" && userIdList.Contains(x.BelongingBusinessId)).ToListAsync();

            return queryCustomerArchivesList.Count.ToString();
        }

        /// <summary>
        /// 获取渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetChannelCustomerSumAsync(ApiFilters apiFilters)
        {
            List<string> userIdList = new();

            if (apiFilters.GroupId.IsNotBlank())
            {
                userIdList = await _context.UsersGroupRelation.Where(x => !x.IsDeleted && x.GroupId == apiFilters.GroupId).Select(x => x.UsersId).ToListAsync();
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                userIdList = await _context.Users.Where(x => !x.IsDeleted && x.UserState != "离职" && x.IsParticipateStats && x.DepartmentId == apiFilters.DepartmentId).Select(x => x.Id).ToListAsync();
            }

            var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerType == "渠道客户" && userIdList.Contains(x.BelongingBusinessId)).ToListAsync();

            return queryCustomerArchivesList.Count.ToString();
        }

        /// <summary>
        /// 获取代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetAgentCustomerSumAsync(ApiFilters apiFilters)
        {
            List<string> userIdList = new();

            if (apiFilters.GroupId.IsNotBlank())
            {
                userIdList = await _context.UsersGroupRelation.Where(x => !x.IsDeleted && x.GroupId == apiFilters.GroupId).Select(x => x.UsersId).ToListAsync();
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                userIdList = await _context.Users.Where(x => !x.IsDeleted && x.UserState != "离职" && x.IsParticipateStats && x.DepartmentId == apiFilters.DepartmentId).Select(x => x.Id).ToListAsync();
            }

            var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerType == "代办客户" && userIdList.Contains(x.BelongingBusinessId)).ToListAsync();

            return queryCustomerArchivesList.Count.ToString();
        }

        /// <summary>
        /// 获取指定时间新增已合作客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeAddIndustryCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var addIndustryCustomerSum = await queryCustomerDataAnalyse.SumAsync(x=>x.IndustryCustomerSum);

            return addIndustryCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间新增意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeAddIntentionCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var addIntentionCustomerSum = await queryCustomerDataAnalyse.SumAsync(x => x.IntentionCustomerSum);

            return addIntentionCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间新增渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeAddChannelCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var addChannelCustomerSum = await queryCustomerDataAnalyse.SumAsync(x => x.ChannelCustomerSum);

            return addChannelCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间新增代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeAddAgentCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var addAgentCustomerSum = await queryCustomerDataAnalyse.SumAsync(x => x.AgentCustomerSum);

            return addAgentCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间行业转意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeShiftIndustryCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var shiftIndustryCustomerSum = await queryCustomerDataAnalyse.SumAsync(x => x.ShiftIndustryCustomerSum);

            return shiftIndustryCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间意向转行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeShiftIntentionCustomerSumAsync(ApiFilters apiFilters)
        {
            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted);

            if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }
            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            if (apiFilters.StartDateStr.IsNotBlank() && apiFilters.EndDateStr.IsNotBlank())
            {
                var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
                var endDateArray = apiFilters.EndDateStr.Split("/");
                var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.StartTime >= startDate && x.EndTime <= endDate);
            }

            var shiftIntentionCustomerSum = await queryCustomerDataAnalyse.SumAsync(x => x.ShiftIntentionCustomerSum);

            return shiftIntentionCustomerSum.ToString();
        }

        /// <summary>
        /// 获取指定时间已合作客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeIndustryCustomerFollowUpSumAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var apiStartDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var apiEndDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryUserChangeContent = _context.UserChangeContent
                .Where(x => !x.IsDeleted && x.StartTime <= apiStartDate && (x.EndTime == null || x.EndTime >= apiEndDate));

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryUserChangeContentList = await queryUserChangeContent.ToListAsync();
            var userIdList = queryUserChangeContentList.Select(x => x.UserId).ToArray();

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && userIdList.Contains(x.FollowUpPersonId));
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted);

            var queryList = await (from f in queryCustomerFollowRecord
                                   join c in queryCustomerArchives
                                   on f.CustomerArchivesId equals c.Id
                                   where !c.IsIntention
                                   select new CustomerArchivesDto
                                   {
                                       BelongingBusinessId = f.FollowUpPersonId,
                                       BelongingBusiness = f.FollowUpPerson,
                                       FollowUpDate = f.LastFollowUpDate.Value,
                                       CustomerUnit = c.CustomerUnit,
                                   }).ToListAsync();

            var industryCustomerFollowUpSum = 0;
            //循环查询该时间段内部门的新增客户数
            foreach (var item in queryUserChangeContentList)
            {
                //开始时间：变更记录开始时间与前端返回的开始时间比较，取最大的
                //结束时间：变更记录结束时间与前端返回的结束时间比较，取最小的
                //因为变更记录时间为2023-02-04前端返回开始时间为2023-01-01，那么2023-01-01到2023-02-03时间段的数据是无效的，结束时间同理
                var startDateTime = item.StartTime > apiStartDate ? item.StartTime : apiStartDate;
                var endDateTime = item.EndTime < apiEndDate ? item.EndTime : apiEndDate;

                var list = queryList.Where(x => x.BelongingBusinessId == item.UserId && x.FollowUpDate >= startDateTime && x.FollowUpDate <= endDateTime).ToList();

                var groupByList = list.GroupBy(x => x.CustomerUnit).Select(x => x.FirstOrDefault()).ToList();

                industryCustomerFollowUpSum += groupByList.Count;
            }

            return industryCustomerFollowUpSum.ToString();
        }

        /// <summary>
        /// 获取指定时间意向客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetDateTimeIntentionCustomerFollowUpSumAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var apiStartDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var apiEndDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryUserChangeContent = _context.UserChangeContent
                .Where(x => !x.IsDeleted && x.StartTime <= apiStartDate && (x.EndTime == null || x.EndTime >= apiEndDate));

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryUserChangeContentList = await queryUserChangeContent.ToListAsync();
            var userIdList = queryUserChangeContentList.Select(x => x.UserId).ToArray();

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && userIdList.Contains(x.FollowUpPersonId));
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted);

            var queryList = await (from f in queryCustomerFollowRecord
                                   join c in queryCustomerArchives
                                   on f.CustomerArchivesId equals c.Id
                                   where c.IsIntention
                                   select new CustomerArchivesDto
                                   {
                                       BelongingBusinessId = f.FollowUpPersonId,
                                       BelongingBusiness = f.FollowUpPerson,
                                       FollowUpDate = f.LastFollowUpDate.Value,
                                       CustomerUnit = c.CustomerUnit,
                                   }).ToListAsync();

            var industryCustomerFollowUpSum = 0;
            //循环查询该时间段内部门的新增客户数
            foreach (var item in queryUserChangeContentList)
            {
                //开始时间：变更记录开始时间与前端返回的开始时间比较，取最大的
                //结束时间：变更记录结束时间与前端返回的结束时间比较，取最小的
                //因为变更记录时间为2023-02-04前端返回开始时间为2023-01-01，那么2023-01-01到2023-02-03时间段的数据是无效的，结束时间同理
                var startDateTime = item.StartTime > apiStartDate ? item.StartTime : apiStartDate;
                var endDateTime = item.EndTime < apiEndDate ? item.EndTime : apiEndDate;

                var list = queryList.Where(x => x.BelongingBusinessId == item.UserId && x.FollowUpDate >= startDateTime && x.FollowUpDate <= endDateTime).ToList();

                var groupByList = list.GroupBy(x => x.CustomerUnit).Select(x => x.FirstOrDefault()).ToList();

                industryCustomerFollowUpSum += groupByList.Count;
            }

            return industryCustomerFollowUpSum.ToString();
        }

        /// <summary>
        /// 获取指定时间用户费用欠款集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessFeeDefaultersListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryDefaultersDataAnalyse = _context.DefaultersDataAnalyse.Where(x => !x.IsDeleted && x.StartTime >= startDate && x.EndTime <= endDate);

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryDefaultersDataAnalyse = queryDefaultersDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryDefaultersDataAnalyseList = await queryDefaultersDataAnalyse.ToListAsync();
            var queryGroupByList = queryDefaultersDataAnalyseList.GroupBy(x => x.UserId).Select(x => x.First()).ToList();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in queryGroupByList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                var installFeeDefaulters = queryDefaultersDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.GpsInstallDefaulters);
                dto.InstallFeeDefaulters = installFeeDefaulters.ToString("#,##0.00"); //对金额进行千分位处理
                
                var srviceFeeDefaulters = queryDefaultersDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.GpsServiceDefaulters);
                dto.SrviceFeeDefaulters = srviceFeeDefaulters.ToString("#,##0.00");//对金额进行千分位处理

                var allFeeDefaulters = installFeeDefaulters + srviceFeeDefaulters;
                dto.AllFeeDefaulters = allFeeDefaulters.ToString("#,##0.00");//对金额进行千分位处理

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户入账费用集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessPaymentAmountListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryPaymentDataAnalyse = _context.PaymentDataAnalyse.Where(x => !x.IsDeleted && x.StartTime >= startDate && x.EndTime <= endDate);

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryPaymentDataAnalyse = queryPaymentDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryPaymentDataAnalyseList = await queryPaymentDataAnalyse.ToListAsync();
            var queryGroupByList = queryPaymentDataAnalyseList.GroupBy(x => x.UserId).Select(x => x.First()).ToList();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in queryGroupByList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                var installPaymentAmount = queryPaymentDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.GpsInstallPayment);
                dto.InstallPaymentAmount = installPaymentAmount.ToString("#,##0.00"); //对金额进行千分位处理

                var srvicePaymentAmount = queryPaymentDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.GpsServicePayment);
                dto.SrvicePaymentAmount = srvicePaymentAmount.ToString("#,##0.00");//对金额进行千分位处理

                var oneStopPaymentAmount = queryPaymentDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.OneStopPayment);
                dto.OneStopPaymentAmount = oneStopPaymentAmount.ToString("#,##0.00");//对金额进行千分位处理

                var inSurancePaymentAmount = queryPaymentDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.InSurancePayment);
                dto.InSurancePaymentAmount = inSurancePaymentAmount.ToString("#,##0.00");//对金额进行千分位处理

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户车辆统计集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCarSumStatsListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryQuantifyDataAnalyse = _context.QuantifyDataAnalyse.Where(x => !x.IsDeleted && x.StartTime >= startDate && x.EndTime <= endDate);

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryQuantifyDataAnalyse = queryQuantifyDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryQuantifyDataAnalyseList = await queryQuantifyDataAnalyse.ToListAsync();
            var queryGroupByList = queryQuantifyDataAnalyseList.GroupBy(x => x.UserId).Select(x => x.First()).ToList();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in queryGroupByList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                dto.InstallCarSum = queryQuantifyDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.InstallCarSum).ToString();

                dto.ExitWebCarSum = queryQuantifyDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.ExitWebCarSum).ToString();

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户客户总量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerSumListAsync(ApiFilters apiFilters)
        {
            List<UserDto> userDtoList = new();

            if (apiFilters.GroupId.IsNotBlank())
            {
                userDtoList = await (from r in _context.UsersGroupRelation
                                     join u in _context.Users 
                                     on r.UsersId equals u.Id
                                     where !r.IsDeleted && r.GroupId == apiFilters.GroupId
                                     select new UserDto
                                     {
                                         Id = u.Id,
                                         RealName = u.RealName
                                     }).ToListAsync();
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                userDtoList = await (from u in _context.Users
                                     where !u.IsDeleted && u.UserState != "离职" && u.IsParticipateStats && u.DepartmentId == apiFilters.DepartmentId 
                                     select new UserDto
                                     {
                                         Id = u.Id,
                                         RealName = u.RealName
                                     }).ToListAsync();
            }
            var userIdArray = userDtoList.Select(x => x.Id).ToArray();

            var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && userIdArray.Contains(x.BelongingBusinessId)).ToListAsync();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in userDtoList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.RealName;
                dto.BussinessId = item.Id;

                dto.IndustryCustomerSum = queryCustomerArchivesList
                    .Where(x => x.BelongingBusinessId == item.Id && !x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户")
                    .ToList().Count.ToString();

                dto.IntentionCustomerSum = queryCustomerArchivesList
                    .Where(x => x.BelongingBusinessId == item.Id && x.IsIntention && x.CustomerType != "渠道客户" && x.CustomerType != "代办客户")
                    .ToList().Count.ToString();

                dto.ChannelCustomerSum = queryCustomerArchivesList
                    .Where(x => x.BelongingBusinessId == item.Id && x.CustomerType == "渠道客户")
                    .ToList().Count.ToString();

                dto.AgentCustomerSum = queryCustomerArchivesList
                    .Where(x => x.BelongingBusinessId == item.Id && x.CustomerType == "代办客户")
                    .ToList().Count.ToString();

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户客户增量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerIncrementListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted && x.StartTime >= startDate && x.EndTime <= endDate);

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();
            var queryGroupByList = queryCustomerDataAnalyseList.GroupBy(x => x.UserId).Select(x => x.First()).ToList();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in queryGroupByList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                dto.AddIndustryCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.IndustryCustomerSum).ToString();

                dto.AddIntentionCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.IntentionCustomerSum).ToString();

                dto.AddChannelCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.ChannelCustomerSum).ToString();

                dto.AddAgentCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.AgentCustomerSum).ToString();

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户客户转移集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerShiftListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryCustomerDataAnalyse = _context.CustomerDataAnalyse.Where(x => !x.IsDeleted && x.StartTime >= startDate && x.EndTime <= endDate);

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryCustomerDataAnalyse = queryCustomerDataAnalyse.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryCustomerDataAnalyseList = await queryCustomerDataAnalyse.ToListAsync();
            var queryGroupByList = queryCustomerDataAnalyseList.GroupBy(x => x.UserId).Select(x => x.First()).ToList();

            List<AppDataAnalyseDto> list = new();

            foreach (var item in queryGroupByList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                dto.ShiftIndustryCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.ShiftIndustryCustomerSum).ToString();

                dto.ShiftIntentionCustomerSum = queryCustomerDataAnalyseList.Where(x => x.UserId == item.UserId).Sum(x => x.ShiftIntentionCustomerSum).ToString();

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 获取指定时间用户客户跟进集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerFollowUpListAsync(ApiFilters apiFilters)
        {
            //前端返回的开始结束时间
            var startDate = DateTime.Parse(apiFilters.StartDateStr + "/1");
            var endDateArray = apiFilters.EndDateStr.Split("/");
            var endDate = GetCurMonthLastDay(Convert.ToInt32(endDateArray[0]), Convert.ToInt32(endDateArray[1]));

            var queryUserChangeContent = _context.UserChangeContent
                .Where(x => !x.IsDeleted && x.StartTime <= endDate && (x.EndTime == null || x.EndTime >= startDate));

            if (apiFilters.GroupId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.GroupId == apiFilters.GroupId);
            }
            else if (apiFilters.DepartmentId.IsNotBlank())
            {
                queryUserChangeContent = queryUserChangeContent.Where(x => x.DepartmentId == apiFilters.DepartmentId);
            }

            var queryUserChangeContentList = await queryUserChangeContent.ToListAsync();
            var userIdList = queryUserChangeContentList.Select(x => x.UserId).ToArray();

            var queryCustomerFollowRecord = _context.CustomerFollowRecord.Where(x => !x.IsDeleted && userIdList.Contains(x.FollowUpPersonId) && x.LastFollowUpDate >= startDate && x.LastFollowUpDate <= endDate);
            var queryCustomerArchives = _context.CustomerArchives.Where(x => !x.IsDeleted);

            var queryCustomerArchivesDtoList = await (from f in queryCustomerFollowRecord
                                                      join c in queryCustomerArchives
                                                      on f.CustomerArchivesId equals c.Id
                                                      select new CustomerArchivesDto
                                                      {
                                                          BelongingBusinessId = f.FollowUpPersonId,
                                                          BelongingBusiness = f.FollowUpPerson,
                                                          FollowUpDate = f.LastFollowUpDate.Value,
                                                          IsIntention = c.IsIntention,
                                                          CustomerUnit = c.CustomerUnit,
                                                      }).ToListAsync();

            List<AppDataAnalyseDto> list = new();

            //循环查询该时间段内部门的新增客户数
            foreach (var item in queryUserChangeContentList)
            {
                AppDataAnalyseDto dto = new();
                dto.Bussiness = item.UserName;
                dto.BussinessId = item.UserId;

                var customerArchivesDtoList = queryCustomerArchivesDtoList.Where(x => x.BelongingBusinessId == item.UserId).ToList();

                var groupByList = customerArchivesDtoList.GroupBy(x => x.CustomerUnit).Select(x => x.FirstOrDefault()).ToList();

                dto.IndustryCustomerFollowUpSum = groupByList.Where(x => !x.IsIntention).ToList().Count.ToString();
                dto.IntentionCustomerFollowUpSum = groupByList.Where(x => x.IsIntention).ToList().Count.ToString();

                list.Add(dto);
            }

            return list;
        }

        /// <summary>
        /// 返回指定年月的第一天
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="mon">月份</param>
        /// <returns></returns>
        public static DateTime GetCurMonthFirstDay(int year, int mon)
        {
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day);  // 返回指定当前月份的第一天
        }

        /// <summary>
        /// 返回指定年月的最后一天
        /// </summary>
        /// <param name="year">年份</param>
        /// <param name="mon">月份</param>
        /// <returns></returns>
        public static DateTime GetCurMonthLastDay(int year, int mon)
        {
            DateTime AssemblDate = Convert.ToDateTime(year + "-" + mon + "-" + "01");  // 组装当前指定月份
            return AssemblDate.AddDays(1 - AssemblDate.Day).AddMonths(1).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);  // 返回指定当前月份的最后一天
        }
    }
}
