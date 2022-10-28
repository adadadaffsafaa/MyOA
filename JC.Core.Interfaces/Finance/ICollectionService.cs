using System.Threading.Tasks;

namespace JC.Core.Interfaces.Finance
{
    /// <summary>
    /// 回款模块接口
    /// </summary>
    public interface ICollectionService
    {
        /// <summary>
        /// 同步新装回款表数据到回款表
        /// </summary>
        /// <param name="collectionList">回款数据</param>
        /// <returns></returns>
        Task<bool> SyncInstallPaymentDataToCollection();
    }
}
