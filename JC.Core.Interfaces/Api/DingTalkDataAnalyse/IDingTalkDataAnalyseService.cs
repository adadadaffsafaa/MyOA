using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.DingTalkDataAnalyse
{
    public interface IDingTalkDataAnalyseService
    {
        /// <summary>
        /// 获取公司指定年份每个月回款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearPaymentAmountArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月服务费欠款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearServiceDefaultersAmountArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月安装费欠款的金额数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearInstallDefaultersAmountArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司历史服务费总欠款
        /// </summary>
        /// <returns></returns>
        Task<string> GetAllCompanyHistoryServiceFeeDefaultersAsync();

        /// <summary>
        /// 获取公司历史安装费总欠款
        /// </summary>
        /// <returns></returns>
        Task<string> GetAllCompanyHistoryInstallFeeDefaultersAsync();

        /// <summary>
        /// 获取公司指定年份服务费总欠款
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string> GetAllCompanyDateYearServiceFeeDefaultersAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份安装费总欠款
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string> GetAllCompanyDateYearInstallFeeDefaultersAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份回款金额
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string> GetAllCompanyDateYearPaymentAmountAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月新增已合作客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearIndustryCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月新增意向客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearIntentionCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月新增渠道客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearChannelCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月新增代办客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearAgentCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月行业转意向客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearShiftIntentionCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月意向转行业客户数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearShiftIndustryCustomerArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月新装车辆数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearInstallCarSumArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月退网车辆数量数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearExitWebCarSumArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月回款同比比例数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearPaymentSameRatioArrayAsync(int dateYear);

        /// <summary>
        /// 获取公司指定年份每个月回款环比比例数组
        /// </summary>
        /// <param name="dateYear">年份</param>
        /// <returns></returns>
        Task<string[]> GetAllCompanyDateYearPaymentAnnulusArrayAsync(int dateYear);
    }
}
