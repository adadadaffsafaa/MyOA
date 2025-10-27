using JC.Core.Infrastructure;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// 入网证明处理接口
    /// </summary>
    public interface INetworkAccessProveHandleService
    {
        /// <summary>
        /// 入网证明分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveDto>> SearchAsync(NetworkAccessProveFiters filters);

        /// <summary>
        /// 处理GPS入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="ids">主键id数组</param>
        /// <param name="batchPlaceAnOrderId">要删除数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> UnlockGPSNetworkAccessProveAsync(string id, string[] ids, string batchPlaceAnOrderId, string userName);

        /// <summary>
        /// 处理智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="ids">主键id数组</param>
        /// <param name="batchPlaceAnOrderId">要删除数据的批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> UnlockIntelligentVideoNetworkAccessProveAsync(string id, string[] ids, string batchPlaceAnOrderId, string userName);

        /// <summary>
        /// 打印GPS入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> PrintGPSNetworkAccessProveAsync(string id, string proveNumber, string userName);

        /// <summary>
        /// 打印智能视频入网证明的数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> PrintIntelligentVideoNetworkAccessProveAsync(string id, string proveNumber, string userName);

        /// <summary>
        /// 编辑GPS证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> EditGPSProveNumberModelAsync(string id, string proveNumber, string userName);

        /// <summary>
        /// 编辑智能视频证明编号
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="proveNumber">证明编号</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<string> EditIntelligentVideoProveNumberModelAsync(string id, string proveNumber, string userName);
    }
}
