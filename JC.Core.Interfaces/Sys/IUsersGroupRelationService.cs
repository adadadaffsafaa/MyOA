using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Models;
using JC.Core.Models.Filters;

namespace JC.Core.Interfaces
{
    public interface IUsersGroupRelationService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(UsersGroupRelationAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UsersGroupRelationUpdateDto dto);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<UsersGroupRelationDto> FindAsync(string id);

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
        Task<PagedResult<UsersGroupRelationDto>> SearchAsync(UsersGroupRelationFilters filters);

        /// <summary>
        /// 用户分组
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="userName">用户名称</param>
        /// <param name="groupIds">组Id</param>
        /// <param name="groupNames">组名称</param>
        /// <param name="groupAlterTimeStr">小组变更时间字符串</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        /// <returns></returns>
        Task<bool> EditUserGroup(string userId, string userName, string groupIds, string groupNames, string groupAlterTimeStr, string creator);

        /// <summary>
        /// 获取组ID
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        Task<string[]> FindGroupIdByUserId(string userId);

        /// <summary>
        /// 获取用户ID
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        Task<string[]> FindUserIdByGroupId(string[] groupId);

        /// <summary>
        /// 获取用户真实姓名
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        Task<string[]> FindUsersNameByUserId(string[] groupId);
    }
}