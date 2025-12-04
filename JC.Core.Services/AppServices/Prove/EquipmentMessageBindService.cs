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

    public class EquipmentMessageBindService : IEquipmentMessageBindService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public EquipmentMessageBindService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 设备信息绑定分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<EquipmentMessageBindDto>> SearchAsync(EquipmentMessageBindFilters filters)
        {
            var query = from bind in _context.EquipmentMessageBind
                       join equipment in _context.NetworkAccessProveEquipmentMessage on bind.EquipmentMessageId equals equipment.Id into equipmentGroup
                       from eq in equipmentGroup.DefaultIfEmpty()
                       where !bind.IsDeleted
                       select new { bind, eq };

            if (filters.EquipmentName.IsNotBlank())
            {
                query = query.Where(x => x.bind.EquipmentName != null && x.bind.EquipmentName.Contains(filters.EquipmentName));
            }

            if (filters.EquipmentMessageId.IsNotBlank())
            {
                query = query.Where(x => x.bind.EquipmentMessageId == filters.EquipmentMessageId);
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await query.Select(x => new EquipmentMessageBindDto
            {
                Id = x.bind.Id,
                EquipmentName = x.bind.EquipmentName,
                EquipmentMessageId = x.bind.EquipmentMessageId,
                EquipmentModel = x.eq != null ? x.eq.EquipmentModel : null,
                Manufacturer = x.eq != null ? x.eq.Manufacturer : null,
                Batch = x.eq != null ? x.eq.Batch : null,
                GpsDeviceType = x.eq != null ? x.eq.GpsDeviceType : null,
                GpsDeviceMode = x.eq != null ? x.eq.GpsDeviceMode : null,
                Creator = x.bind.Creator,
                CreateDateTime = x.bind.CreateDateTime,
                Updater = x.bind.Updater
            }).OrderByDescending(x => x.CreateDateTime).Skip(skip).Take(filters.rows).ToListAsync();

            var totalCount = await query.CountAsync();

            return new PagedResult<EquipmentMessageBindDto>
            {
                rows = queryList.ToList(),
                records = totalCount,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 添加设备信息绑定
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> AddEquipmentMessageBind(EquipmentMessageBindFilters filters)
        {
            // 校验设备名称是否已存在
            var isAvailable = await IsEquipmentNameAvailable(filters.EquipmentName, null);
            if (!isAvailable)
            {
                return false;
            }

            EquipmentMessageBindEntity entity = new();
            entity.Init();
            entity.Creator = filters.UserName;
            entity.EquipmentName = filters.EquipmentName;
            entity.EquipmentMessageId = filters.EquipmentMessageId;

            await _context.EquipmentMessageBind.AddAsync(entity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除设备信息绑定
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteEquipmentMessageBind(string id, string userName)
        {
            var query = await _context.EquipmentMessageBind.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回设备信息绑定
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<EquipmentMessageBindDto> GetEquipmentMessageBindData(string id)
        {
            EquipmentMessageBindDto dto = new();

            var query = await (from bind in _context.EquipmentMessageBind
                              join equipment in _context.NetworkAccessProveEquipmentMessage on bind.EquipmentMessageId equals equipment.Id into equipmentGroup
                              from eq in equipmentGroup.DefaultIfEmpty()
                              where !bind.IsDeleted && bind.Id == id
                              select new { bind, eq }).FirstOrDefaultAsync();

            if(query != null)
            {
                dto.Id = query.bind.Id;
                dto.EquipmentName = query.bind.EquipmentName;
                dto.EquipmentMessageId = query.bind.EquipmentMessageId;
                dto.EquipmentModel = query.eq != null ? query.eq.EquipmentModel : null;
                dto.Manufacturer = query.eq != null ? query.eq.Manufacturer : null;
                dto.Batch = query.eq != null ? query.eq.Batch : null;
                dto.GpsDeviceType = query.eq != null ? query.eq.GpsDeviceType : null;
                dto.GpsDeviceMode = query.eq != null ? query.eq.GpsDeviceMode : null;
                dto.Creator = query.bind.Creator;
                dto.CreateDateTime = query.bind.CreateDateTime;
                dto.Updater = query.bind.Updater;
            }

            return dto;
        }

        /// <summary>
        /// 编辑设备信息绑定
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> EditEquipmentMessageBind(EquipmentMessageBindFilters filters)
        {
            var query = await _context.EquipmentMessageBind.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == filters.Id);

            if(query != null)
            {
                // 如果设备名称发生变化，需要校验新名称是否已存在
                if (query.EquipmentName != filters.EquipmentName)
                {
                    var isAvailable = await IsEquipmentNameAvailable(filters.EquipmentName, filters.Id);
                    if (!isAvailable)
                    {
                        return false;
                    }
                }

                query.EquipmentName = filters.EquipmentName;
                query.EquipmentMessageId = filters.EquipmentMessageId;
                query.Updater = filters.UserName;
                query.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 判断设备名称是否存在
        /// </summary>
        /// <param name="equipmentName">设备名称</param>
        /// <param name="excludeId">排除的ID（用于编辑时排除当前记录）</param>
        /// <returns>true表示不存在（可以使用），false表示已存在（不能使用）</returns>
        public async Task<bool> IsEquipmentNameAvailable(string equipmentName, string excludeId = null)
        {
            if (string.IsNullOrEmpty(equipmentName))
            {
                return false;
            }

            var query = _context.EquipmentMessageBind.Where(x => !x.IsDeleted && x.EquipmentName == equipmentName);

            if (!string.IsNullOrEmpty(excludeId))
            {
                query = query.Where(x => x.Id != excludeId);
            }

            var exists = await query.AnyAsync();
            return !exists;
        }
    }
}

