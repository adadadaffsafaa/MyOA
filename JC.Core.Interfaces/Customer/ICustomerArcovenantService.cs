using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Customer;
using JC.Core.Models.Filters.Customer;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Customer
{
    /// <summary>
    /// 客户合同服务接口
    /// </summary>
    public interface ICustomerArcovenantService
    {
        /// <summary>
        /// 分页查询客户合同
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        Task<PagedResult<CustomerArcovenantDto>> SearchAsync(CustomerArcovenantFilters filters);

        /// <summary>
        /// 根据ID获取合同详情
        /// </summary>
        /// <param name="id">合同ID</param>
        /// <returns></returns>
        Task<CustomerArcovenantDto> FindAsync(string id);

        /// <summary>
        /// 添加合同
        /// </summary>
        /// <param name="dto">合同信息</param>
        /// <returns></returns>
        Task<string> AddAsync(CustomerArcovenantAddDto dto);

        /// <summary>
        /// 删除合同
        /// </summary>
        /// <param name="ids">合同ID列表</param>
        /// <param name="userName">操作用户</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(List<string> ids, string userName);

        /// <summary>
        /// 根据客户档案ID获取合同列表
        /// </summary>
        /// <param name="customerArchivesId">客户档案ID</param>
        /// <returns></returns>
        Task<List<CustomerArcovenantDto>> GetByCustomerArchivesIdAsync(string customerArchivesId);
    }
}
