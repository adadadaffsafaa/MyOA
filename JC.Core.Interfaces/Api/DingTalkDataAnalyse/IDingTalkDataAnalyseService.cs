using JC.Core.Models.AppDto;
using JC.Core.Models.Filters.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.DingTalkDataAnalyse
{
    public interface IDingTalkDataAnalyseService
    {
        /// <summary>
        /// 获取指定年份每个月回款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearPaymentAmountArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月服务费欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearServiceDefaultersAmountArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月安装费欠款的金额数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearInstallDefaultersAmountArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取历史服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetCompanyHistoryServiceFeeDefaultersAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取历史安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetCompanyHistoryInstallFeeDefaultersAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份服务费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetCompanyDateYearServiceFeeDefaultersAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份安装费总欠款
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetCompanyDateYearInstallFeeDefaultersAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份回款金额
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetCompanyDateYearPaymentAmountAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月新增已合作客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearIndustryCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月新增意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearIntentionCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月新增渠道客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearChannelCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月新增代办客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearAgentCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月行业转意向客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearShiftIntentionCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月意向转行业客户数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearShiftIndustryCustomerArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月新装车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearInstallCarSumArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月退网车辆数量数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearExitWebCarSumArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月回款同比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearPaymentSameRatioArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定年份每个月回款环比比例数组
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string[]> GetCompanyDateYearPaymentAnnulusArrayAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间新装车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeInstallCarSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间退网车辆数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeExitWebCarSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetIndustryCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetIntentionCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetChannelCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetAgentCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间新增已合作客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeAddIndustryCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间新增意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeAddIntentionCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间新增渠道客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeAddChannelCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间新增代办客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeAddAgentCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间行业转意向客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeShiftIndustryCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间意向转行业客户数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeShiftIntentionCustomerSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间已合作客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeIndustryCustomerFollowUpSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间意向客户跟进数
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<string> GetDateTimeIntentionCustomerFollowUpSumAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户费用欠款集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessFeeDefaultersListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户入账费用集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessPaymentAmountListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户车辆统计集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCarSumStatsListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户客户总量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerSumListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户客户增量集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerIncrementListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户客户转移集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerShiftListAsync(ApiFilters apiFilters);

        /// <summary>
        /// 获取指定时间用户客户跟进集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        Task<List<AppDataAnalyseDto>> GetDateTimeBussinessCustomerFollowUpListAsync(ApiFilters apiFilters);

    }
}
