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
    /// 入网证明设备信息接口
    /// </summary>
    public interface INetworkAccessProveEquipmentMessageService
    {
        /// <summary>
        /// 入网证明设备信息分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<PagedResult<NetworkAccessProveEquipmentMessageDto>> SearchAsync(NetworkAccessProveEquipmentMessageFiters filters);

        /// <summary>
        /// 判断设备型号是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <param name="equipmentModel">设备型号</param>
        /// <param name="manufacturer">生产厂家</param>
        /// <param name="batch">批次</param>
        /// <param name="id">id</param>
        /// <returns></returns>
        Task<bool> IsExistEquipmentModel(string equipmentName, string equipmentModel, string manufacturer, string batch, string id);

        /// <summary>
        /// 添加设备
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> AddEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters);

        /// <summary>
        /// 删除设备
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        Task<bool> DeleteEquipment(string id, string userName);

        /// <summary>
        /// 返回设备信息
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        Task<NetworkAccessProveEquipmentMessageDto> GetEquipmentData(string id);

        /// <summary>
        /// 编辑设备
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        Task<bool> EditEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters);
    }
}
