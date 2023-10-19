using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 数据字典
    /// </summary>
    public interface ITypeGroupService
    {

        /// <summary>
        /// 添加字典
        /// </summary>
        /// <param name="dto">客户模型</param>
        /// <returns></returns>
        Task<string> AddAsync(TypeGroupDto dto);

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(TypeGroupDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TypeGroupDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TypeGroupDto>> SearchAsync(TypeGroupFilters filters);

        Task<PagedResult<TypeDto>> Search(BaseFilter filters,string name);

        /// <summary>
        /// 引用字典
        /// </summary>
        /// <param name="filters">过滤</param>
        /// <param name="name">字典名</param>
        /// <param name="search">查询</param>
        /// <returns></returns>
        Task<PagedResult<TypeDto>> Search_Customer(BaseFilter filters, string name,string search);

        Task<PagedResult<DistributionAreaDto>> SearchDistributionArea(BaseFilter filters);

        Task<List<TreeDto>> Search_User(BaseFilter filters, string name);

        Task<List<CustomerArchivesDto>> Search_CustomerUnit(string name);

        Task<List<CustomerArchivesDto>> Search_IndustryCustomerUnit(string name);

        Task<List<CustomerArchivesDto>> Search_PersonalCustomerUnit(string name);

        Task<List<TreeDto>> Search_UserExt(BaseFilter filters, bool flag, string[] businessIdArray, string name);

        //获取岗位为技服的用户
        Task<PagedResult<UserDto>> SearchAsync_UserJF(UserFilters filters);

        //获取岗位为技服的用户CX
        Task<List<UserDto>> SearchAsync_UserJFCX(BaseFilter filters, string name);
       
    }
}
