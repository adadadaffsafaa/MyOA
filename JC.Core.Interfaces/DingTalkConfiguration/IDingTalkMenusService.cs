using JC.Core.Infrastructure;
using JC.Core.Models.DingTalkConfiguration;
using JC.Core.Models.Filters.DingTalkConfiguration;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉菜单接口
    /// </summary>
    public interface IDingTalkMenusService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public Task<PagedResult<DingTalkConfigurationDto>> SearchAsync(DingTalkConfigurationFilters filters);

        /// <summary>
        /// 判断该菜单是否已经存在数据库了
        /// </summary>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <returns></returns>
        public Task<bool> IsExistNameAsync(string name, string url);

        /// <summary>
        /// 添加菜单操作
        /// </summary>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> AddAsync(string name, string url, string userName);

        /// <summary>
        /// 删除菜单操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> Delete(string id, string userName);

        /// <summary>
        /// 修改菜单名称页面数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public Task<DingTalkConfigurationDto> EditAsync(string id);

        /// <summary>
        /// 修改菜单名称操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public Task<bool> EditDateAsync(string id, string name, string url, string userName);
    }
}
