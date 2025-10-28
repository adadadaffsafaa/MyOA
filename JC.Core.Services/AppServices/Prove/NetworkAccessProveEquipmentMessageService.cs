using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Prove;
using JC.Core.Models.Filters.Prove;
using JC.Core.Models.Prove;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Prove
{

    public class NetworkAccessProveEquipmentMessageService : INetworkAccessProveEquipmentMessageService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public NetworkAccessProveEquipmentMessageService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 入网证明设备信息
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<NetworkAccessProveEquipmentMessageDto>> SearchAsync(NetworkAccessProveEquipmentMessageFiters filters)
        {
            var query = _context.NetworkAccessProveEquipmentMessage.Where(x => !x.IsDeleted);

            if(filters.EquipmentModel.IsNotBlank())
            {
                query = query.Where(x => x.EquipmentModel.Contains(filters.EquipmentModel));
            }

            if (filters.Manufacturer.IsNotBlank())
            {
                query = query.Where(x => x.Manufacturer.Contains(filters.Manufacturer));
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await (from q in query
                                   select new NetworkAccessProveEquipmentMessageDto
                                   {
                                       Creator = q.Creator,
                                       CreateDateTime = q.CreateDateTime,
                                       Updater = q.Updater,
                                       EquipmentModel = q.EquipmentModel,
                                       Manufacturer = q.Manufacturer,
                                       Batch = q.Batch,
                                       GpsDeviceType = q.GpsDeviceType,
                                       GpsDeviceMode = q.GpsDeviceMode,
                                       Id = q.Id
                                   }).OrderByDescending(x=>x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            return new PagedResult<NetworkAccessProveEquipmentMessageDto>
            {
                rows = queryList.ToList(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 判断设备型号是否存在
        /// </summary>
        /// <param name="equipmentModel">设备型号</param>
        /// <param name="manufacturer">生产厂家</param>
        /// <param name="batch">批次</param>
        /// <returns></returns>
        public async Task<bool> IsExistEquipmentModel(string equipmentModel, string manufacturer, string batch)
        {
            var query = await _context.NetworkAccessProveEquipmentMessage.FirstOrDefaultAsync(x => !x.IsDeleted && x.EquipmentModel == equipmentModel && x.Manufacturer == manufacturer && x.Batch == batch);
            if (query != null)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 添加设备
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> AddEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters)
        {
            NetworkAccessProveEquipmentMessageEntity entity = new();
            entity.Init();
            entity.Creator = filters.UserName;
            entity.EquipmentModel = filters.EquipmentModel;
            entity.Manufacturer = filters.Manufacturer;
            entity.Batch = filters.Batch;
            entity.GpsDeviceType = filters.GpsDeviceType;
            entity.GpsDeviceMode = filters.GpsDeviceMode;

            await _context.NetworkAccessProveEquipmentMessage.AddAsync(entity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 设备删除操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteEquipment(string id, string userName)
        {
            var query = await _context.NetworkAccessProveEquipmentMessage.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回设备信息
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<NetworkAccessProveEquipmentMessageDto> GetEquipmentData(string id)
        {
            NetworkAccessProveEquipmentMessageDto dto = new();

            var query = await _context.NetworkAccessProveEquipmentMessage.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                dto.Id = query.Id;
                dto.EquipmentModel = query.EquipmentModel;
                dto.Manufacturer = query.Manufacturer;
                dto.Batch = query.Batch;
                dto.GpsDeviceType = query.GpsDeviceType;
                dto.GpsDeviceMode = query.GpsDeviceMode;
            }

            return dto;
        }

        /// <summary>
        /// 编辑设备
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> EditEquipmentDate(NetworkAccessProveEquipmentMessageFiters filters)
        {
            var query = await _context.NetworkAccessProveEquipmentMessage.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);

            if(query != null)
            {
                query.EquipmentModel = filters.EquipmentModel;
                query.Manufacturer = filters.Manufacturer;
                query.Batch = filters.Batch;
                query.GpsDeviceType = filters.GpsDeviceType;
                query.GpsDeviceMode = filters.GpsDeviceMode;
                query.Updater = filters.UserName;
                query.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
