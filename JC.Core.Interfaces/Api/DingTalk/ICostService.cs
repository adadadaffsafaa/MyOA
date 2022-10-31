using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.DingTalk
{
    public interface ICostService
    {
        Task<string> GetEntryBusinessArrears(string entryBusinessId, string[] entryBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月的安装未回款
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="BelongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal?> GetLastThreeMonthsInstallUnCollectedAsync(string selectTime, string[] BelongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份近三月的安装未回款
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="BelongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<int> GetCarNumberWithinThreeMonthsAsync(string selectTime, string[] BelongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="BelongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal?> GetMoreThanThreeMonthsInstallUnCollectedAsync(string selectTime, string[] BelongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份超三月的安装未回款车辆总数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="BelongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<int> GetCarNumberThreeMonthsAgoAsync(string selectTime, string[] BelongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份该月到期服务费的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal?> GetTotalServiceFreeCurrentMothsAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份该月服务费到期的客户总数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<int> GetCustomerNumberThisMonthAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal?> GetTotalServiceFeeAfterThreeMonthsAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定日期服务费差三个月到期的总客户数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<int> GetCustomerNumberAfterThreeMonthsAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费超期未缴费的总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal?> GetTotalServiceFeeExpireAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取选定月份服务费超期未缴费的客户数
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<int> GetExpireCustomerNumberAsync(string selectTime, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取登录用户所属小组名下该月的回款总金额
        /// </summary>
        /// <param name="selectTime"></param>
        /// <param name="belongingBusinessIdArray"></param>
        /// <returns></returns>
        Task<decimal> GetPaymentCollectedAsync(string selectTime, string[] belongingBusinessIdArray);
    }
}
