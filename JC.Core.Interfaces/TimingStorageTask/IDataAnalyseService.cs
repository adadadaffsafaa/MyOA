using System.Threading.Tasks;

namespace JC.Core.Interfaces.TimingStorageTask
{
    /// <summary>
    /// 数据分析接口
    /// </summary>
    public interface IDataAnalyseService
    {
        /// <summary>
        /// 定时存储量化数据
        /// </summary>
        /// <returns></returns>
        Task<bool> TimingStorageQuantifyDataAnalyseAsync();

        /// <summary>
        /// 定时存储客户管理数据
        /// </summary>
        /// <returns></returns>
        Task<bool> TimingStorageCustomerDataAnalyseAsync();

        /// <summary>
        /// 定时存储欠款数据
        /// </summary>
        /// <returns></returns>
        Task<bool> TimingStorageDefaultersDataAnalyseAsync();

        /// <summary>
        /// 定时存储回款数据
        /// </summary>
        /// <returns></returns>
        Task<bool> TimingStoragePaymentDataAnalyseAsync();
    }
}
