using JC.Core.Models.AppDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.Rrcorded
{
    public interface IRecordedService
    {
        /// <summary>
        /// 获取客户名称列表
        /// </summary>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetCustomerUnitListAsync();

        /// <summary>
        /// 获取客户车牌号跟车载号列表
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetCustomerUnitCarNumAndTerminalIDListAsync(string customerUnit);

        /// <summary>
        /// 获取入账业务员列表
        /// </summary>
        /// <param name="belongingBusinessIdArray">业务员数组</param>
        /// <returns></returns>
        Task<List<AddRecordedDto>> GetEntryBusinessListAsync(string[] belongingBusinessIdArray);
    }
}
