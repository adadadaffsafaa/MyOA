using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Sys;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Sys
{
    /// <summary>
    /// 用户变更记录接口
    /// </summary>
    public interface IUserChangeContentService
    {
        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public Task<PagedResult<UserChangeContentDto>> SearchAsync(UserFilters filters);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public Task<bool> DeleteAsync(string id, string userName);

        /// <summary>
        /// 返回变更记录数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public Task<UserChangeContentDto> GetUserChangeContentAsync(string id);

        /// <summary>
        /// 编辑变更记录
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public Task<bool> EditAsync(UserFilters filters);

        /// <summary>
        /// 获取小组
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TGroupDto>> GetUsersGroupAsync(BaseFilter filters);
    }
}
