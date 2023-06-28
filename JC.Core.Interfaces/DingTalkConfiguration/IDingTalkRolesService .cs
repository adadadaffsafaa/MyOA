using JC.Core.Infrastructure;
using JC.Core.Models.DingTalkConfiguration;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.DingTalkConfiguration;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色接口
    /// </summary>
    public interface IDingTalkRoleService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public Task<PagedResult<DingTalkConfigurationDto>> SearchAsync(DingTalkConfigurationFilters filters);

        /// <summary>
        /// 用户授权角色分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<DingTalkConfigurationDto>> UserRoleSearchAsync(RoleFilters filters);

        /// <summary>
        /// 判断该角色是否已经存在数据库了
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <returns></returns>
        public Task<bool> IsExistNameAsync(string name);

        /// <summary>
        /// 添加角色操作
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="description">描述</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> AddAsync(string name, string description, string userName);

        /// <summary>
        /// 删除角色操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> Delete(string id, string userName);

        /// <summary>
        /// 修改角色名称页面数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public Task<DingTalkConfigurationDto> EditAsync(string id);

        /// <summary>
        /// 修改角色名称操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="name">角色名称</param>
        /// <param name="description">描述</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> EditDateAsync(string id, string name, string description, string userName);
    }
}
