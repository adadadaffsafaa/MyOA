using JC.Core.Models;
using JC.Core.Models.DingTalkConfiguration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色授权接口
    /// </summary>
    public interface IDingTalkRolesMenusService
    {
        /// <summary>
        /// 获取角色树
        /// </summary>
        /// <returns></returns>
        Task<List<TreeDto>> GetDingTalkRolesAsync();

        /// <summary>
        /// 获取菜单树
        /// </summary>
        /// <returns></returns>
        Task<List<TreeDto>> GetDingTalkMenusAsync();

        /// <summary>
        /// 通过角色ID获取拥有的菜单权限
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <returns></returns>
        Task<List<DingTalkConfigurationDto>> GetMenusByRoleIdAsync(string roleId);

        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <param name="datas">授权的菜单跟角色id集合</param>
        /// <param name="userName">操作人姓名</param>
        /// <returns></returns>
        Task<bool> SetRoleMenusAsync(List<RoleMenuDto> datas, string userName);

        /// <summary>
        /// 清空该角色下的所有权限
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> ClearRoleMenusAsync(string roleId, string userName);
    }
}
