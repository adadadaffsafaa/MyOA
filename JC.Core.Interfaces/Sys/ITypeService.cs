using System.Collections.Generic;
using System.Threading.Tasks;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using JC.Core.Data.Entity;

namespace JC.CoreInterfaces
{
    /// <summary>
    /// 数据字典
    /// </summary>
    public interface ITypeService
    {

        /// <summary>
        /// 添加字典
        /// </summary>
        /// <param name="dto">客户模型</param>
        /// <returns></returns>
        Task<string> AddAsync(TypeDto dto);

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(TypeDto dto, string updater);

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<TypeDto> FindAsync(string id);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids, string updater);

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<TypeDto>> SearchAsync(TypeFilters filters);

        Task<PagedResult<TypeDto>> ViewSeaechAsync(string id,TypeFilters filters);

        Task<PagedResult<TypeDto>> SearchEntryTypeAsync(TypeFilters filters);

        Task<PagedResult<TypeDto>> Search(BaseFilter filters,string id);

        /// <summary>
        /// 根据字典编码获取单项类型
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        TypeEntity GetTypeFormTypeCode(string typeGroupCode);

        /// <summary>
        /// 检查某字典项是否存在，不存在就新增
        /// </summary>
        /// <param name="typeGrouCode"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        Task HaveType(string typeGroupCode, string typeName);

        /// <summary>
        /// 获取子字典值
        /// </summary>
        /// <param name="typeCode"></param>
        /// <param name="typeGroupCOde"></param>
        /// <returns></returns>
        Task<TypeDto> GetTypeFormCode(string typeCode, string typeGroupCOde);

    }
}
