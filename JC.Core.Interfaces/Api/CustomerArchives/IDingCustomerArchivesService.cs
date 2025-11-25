using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Models.AppDto;
using JC.Core.Models.Enum;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Api.CustomerArchives
{
    public interface IDingCustomerArchivesService
    {
        /// <summary>
        /// 根据id获取行业客户档案信息
        /// </summary>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        Task<CustomerArchivesEntity> GetCustomerArchivesDataByIdAsync(string customerArchivesId);

        /// <summary>
        /// 获取行业客户数量
        /// </summary>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="customerArchivesId">客户档案id</param>
        /// <returns></returns>
        Task<AppCustomerArchivesDto> GetCustomerArchivesMessageAsync(string[] belongingBusinessIdArray, string customerArchivesId);

        /// <summary>
        /// 获取客户所有车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesAllCarMessageListAsync(string customerUnit, string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 导出客户所有车辆付款申请
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="userId">操作人</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<StatusDto> ExportCustomerArchivesAllCarMessageListAsync(string customerUnit, string userId, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取客户新装欠款车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesInstallExpirationCarMessageListAsync(string customerUnit, string carType, string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 导出客户新装欠款车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="userId">操作人</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<StatusDto> ExportCustomerArchivesInstallExpirationCarMessageListAsync(string customerUnit, string carType, string userId, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取客户服务欠款车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesServiceExpirationCarMessageListAsync(string customerUnit, string carType, string[] belongingBusinessIdArray, int pageIndex, int pageSize);

        /// <summary>
        /// 导出客户服务欠款车辆信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="carType">车类型</param>
        /// <param name="userId">操作人</param>
        /// <param name="belongingBusinessIdArray">所属业务员Id数组</param>
        /// <returns></returns>
        Task<StatusDto> ExportCustomerArchivesServiceExpirationCarMessageListAsync(string customerUnit, string carType, string userId, string[] belongingBusinessIdArray);

        /// <summary>
        /// 获取客户回款信息
        /// </summary>
        /// <param name="customerUnit">客户名称</param>
        /// <param name="pageIndex">当前页数</param>
        /// <param name="pageSize">每页显示数据量</param>
        /// <returns></returns>
        Task<PagedResult<AppCustomerArchivesDto>> GetCustomerArchivesPaymentListAsync(string customerUnit, int pageIndex, int pageSize);
    }
}
