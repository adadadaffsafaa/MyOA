using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces
{
    public interface IUserClassFieldService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<string> AddAsync(UserClassFieldAddDto dto);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(UserClassFieldUpdateDto dto);

        /// <summary>
        /// 用户字段
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="creator">创建人</param>
        /// <param name="className">实体名称</param>
        /// <param name="entityFields">实体字段</param>
        /// <param name="entityFieldDescribes">实体字段描述</param>
        /// <returns></returns>
        Task<bool> EditUserField(string userId, string creator, string className, string entityFields, string entityFieldDescribes);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<UserClassFieldDto> FindAsync(string id);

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
        Task<PagedResult<UserClassFieldDto>> SearchAsync(UserClassFieldFilters filters);
    }
}