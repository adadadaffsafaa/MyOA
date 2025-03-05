using JC.Core.Infrastructure;
using JC.Core.Models.AppDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.SelectCarNumMessage
{
    public interface ISelectCarNumMessageService
    {
        /// <summary>
        /// 获取车辆列表
        /// </summary>
        /// <param name="carType">车类型</param>
        /// <param name="searchValue">前端查询值</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<List<AppCarNumMessageDto>> GetCarNumListAsync(string carType, string searchValue, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆信息
        /// </summary>
        /// <param name="basicinformationId">基础资料id</param>>
        /// <returns></returns>
        Task<AppCarNumMessageDto> GetCarNumMessageAsync(string basicinformationId);

        /// <summary>
        /// 获取车辆跟进记录列表
        /// </summary>
        /// <param name="basicinformationId">基础资料id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarNumMessageDto>> GetFollowupListAsync(string basicinformationId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆回款记录列表
        /// </summary>
        /// <param name="basicinformationId">基础资料id</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCarNumMessageDto>> GetCarNumPaymentListAsync(string basicinformationId, int pageIndex, int pageSize);
    }
}
