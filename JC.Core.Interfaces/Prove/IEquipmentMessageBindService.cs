using JC.Core.Infrastructure;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Prove
{
    /// <summary>
    /// 设备信息绑定接口
    /// </summary>
    public interface IEquipmentMessageBindService
    {
        /// <summary>
        /// 设备信息绑定分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<EquipmentMessageBindDto>> SearchAsync(EquipmentMessageBindFilters filters);

        /// <summary>
        /// 添加设备信息绑定
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddEquipmentMessageBind(EquipmentMessageBindFilters filters);

        /// <summary>
        /// 删除设备信息绑定
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteEquipmentMessageBind(string id, string userName);

        /// <summary>
        /// 返回设备信息绑定
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<EquipmentMessageBindDto> GetEquipmentMessageBindData(string id);

        /// <summary>
        /// 编辑设备信息绑定
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> EditEquipmentMessageBind(EquipmentMessageBindFilters filters);

        /// <summary>
        /// 判断设备名称是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <param name="excludeId">排除的ID（用于编辑时排除当前记录）</param>
        /// <returns>true表示不存在（可以使用），false表示已存在（不能使用）</returns>
        Task<bool> IsEquipmentNameAvailable(string equipmentName, string excludeId = null);
    }
}

