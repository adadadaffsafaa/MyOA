using JC.Core.Infrastructure;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// 查询入网证明接口
    /// </summary>
    public interface ISelectNetworkAccessProveService
    {
        /// <summary>
        /// 入网证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveDto>> SearchAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<string> ExportAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// GPS证明报废
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="remarks">报废理由</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> ScrapGPSNetworkAccessProveAsync(string id, string remarks, string userName);

        /// <summary>
        /// 智能视频证明报废
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="remarks">报废理由</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> ScrapIntelligentVideoNetworkAccessProveAsync(string id, string remarks, string userName);

        /// <summary>
        /// 返回GPS证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<NetworkAccessProveDto> GetGPSNetworkAccessProve(string id);

        /// <summary>
        /// 返回智能视频证明数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<NetworkAccessProveDto> GetIntelligentVideoNetworkAccessProve(string id);

        /// <summary>
        /// 编辑GPS入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> EditGPSNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName);

        /// <summary>
        /// 编辑智能入网证明数据
        /// </summary>
        /// <param name="data">更新的数据</param>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> EditIntelligentNetworkAccessProveDataAsync(NetworkAccessProveDto data, string id, string userName);

        /// <summary>
        /// 证明编号作废下单
        /// </summary>
        /// <param name="field">类型</param>
        /// <param name="separator">分隔符</param>
        /// <param name="content">内容</param>
        /// <returns></returns>
        Task<string> ProveNumberScrapOrderAsync(string field, string separator, string content, string userName);

        /// <summary>
        /// 返回基础资料车辆信息
        /// </summary>
        /// <param name="q">查询关键字</param>
        /// <returns></returns>
        Task<List<NetworkAccessProveDto>> GetCarNumData(string q);
    }
}
