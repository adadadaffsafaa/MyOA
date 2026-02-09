using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models;
using JC.Core.Models.Filters.OtherTasks;
using JC.Core.Models.OtherTasks;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.OtherTasks
{
    /// <summary>
    /// 任务类型角色配置服务实现
    /// </summary>
    public class TaskTypeRoleConfigService : ITaskTypeRoleConfigService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        public TaskTypeRoleConfigService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 添加任务类型角色配置
        /// </summary>
        public async Task<string> AddAsync(TaskTypeRoleConfigAddDto dto, string creator)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // 检查是否已存在相同的配置
            var exists = await _context.TaskTypeRoleConfig
                .AnyAsync(x => !x.IsDeleted && 
                               x.TaskCategory == dto.TaskCategory && 
                               x.TaskType == dto.TaskType && 
                               x.RoleId == dto.RoleId);
            if (exists)
                throw new InvalidOperationException($"任务类别 {dto.TaskCategory}、任务类型 {dto.TaskType}、角色 {dto.RoleId} 的配置已存在");

            // 获取角色名称
            var role = await _context.Roles
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RoleId);
            if (role == null)
                throw new InvalidOperationException($"角色 {dto.RoleId} 不存在");

            var entity = new TaskTypeRoleConfigEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                TaskCategory = dto.TaskCategory,
                TaskType = dto.TaskType,
                RoleId = dto.RoleId,
                RoleName = role.Name,
                Remark = dto.Remark,
                Creator = creator,
                CreateDateTime = DateTime.Now,
                IsDeleted = false
            };

            await _context.TaskTypeRoleConfig.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        /// <summary>
        /// 更新任务类型角色配置
        /// </summary>
        public async Task<bool> UpdateAsync(TaskTypeRoleConfigUpdateDto dto, string updater)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Id))
                return false;

            var entity = await _context.TaskTypeRoleConfig
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);

            if (entity == null)
                return false;

            // 检查是否与其他配置冲突
            if (entity.TaskCategory != dto.TaskCategory || 
                entity.TaskType != dto.TaskType || 
                entity.RoleId != dto.RoleId)
            {
                var exists = await _context.TaskTypeRoleConfig
                    .AnyAsync(x => !x.IsDeleted && 
                                   x.Id != dto.Id &&
                                   x.TaskCategory == dto.TaskCategory && 
                                   x.TaskType == dto.TaskType && 
                                   x.RoleId == dto.RoleId);
                if (exists)
                    throw new InvalidOperationException($"任务类别 {dto.TaskCategory}、任务类型 {dto.TaskType}、角色 {dto.RoleId} 的配置已存在");
            }

            // 获取角色名称
            var role = await _context.Roles
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.RoleId);
            if (role == null)
                throw new InvalidOperationException($"角色 {dto.RoleId} 不存在");

            entity.TaskCategory = dto.TaskCategory;
            entity.TaskType = dto.TaskType;
            entity.RoleId = dto.RoleId;
            entity.RoleName = role.Name;
            entity.Remark = dto.Remark;
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除任务类型角色配置
        /// </summary>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            if (ids == null || !ids.Any())
                return false;

            var entities = await _context.TaskTypeRoleConfig
                .Where(x => !x.IsDeleted && ids.Contains(x.Id))
                .ToListAsync();

            foreach (var entity in entities)
            {
                entity.IsDeleted = true;
                entity.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询任务类型角色配置
        /// </summary>
        public async Task<TaskTypeRoleConfigDto> FindAsync(string id)
        {
            var entity = await _context.TaskTypeRoleConfig
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (entity == null)
                return null;

            return _mapper.Map<TaskTypeRoleConfigDto>(entity);
        }

        /// <summary>
        /// 分页搜索任务类型角色配置
        /// </summary>
        public async Task<PagedResult<TaskTypeRoleConfigDto>> SearchAsync(TaskTypeRoleConfigFilters filters)
        {
            if (filters == null)
                return new PagedResult<TaskTypeRoleConfigDto>(1, 0);

            var query = _context.TaskTypeRoleConfig.Where(x => !x.IsDeleted);

            if (filters.TaskCategory.IsNotBlank())
            {
                query = query.Where(x => x.TaskCategory == filters.TaskCategory);
            }

            if (filters.TaskType.IsNotBlank())
            {
                query = query.Where(x => x.TaskType.Contains(filters.TaskType));
            }

            if (filters.RoleId.IsNotBlank())
            {
                query = query.Where(x => x.RoleId == filters.RoleId);
            }

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.TaskType.Contains(filters.keywords) ||
                                        x.RoleName.Contains(filters.keywords) ||
                                        (x.Remark != null && x.Remark.Contains(filters.keywords)));
            }

            var total = await query.CountAsync();

            var entities = await query
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((filters.page - 1) * filters.rows)
                .Take(filters.rows)
                .ToListAsync();

            var dtos = entities.Select(x => new TaskTypeRoleConfigDto
            {
                Id = x.Id,
                TaskCategory = x.TaskCategory,
                TaskType = x.TaskType,
                RoleId = x.RoleId,
                RoleName = x.RoleName,
                Remark = x.Remark,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime
            }).ToList();

            return new PagedResult<TaskTypeRoleConfigDto>
            {
                rows = dtos,
                records = total,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 根据任务类别和任务类型获取配置的角色ID列表
        /// </summary>
        public async Task<List<string>> GetRoleIdsByTaskTypeAsync(string taskCategory, string taskType)
        {
            if (string.IsNullOrWhiteSpace(taskCategory) || string.IsNullOrWhiteSpace(taskType))
                return new List<string>();

            var roleIds = await _context.TaskTypeRoleConfig
                .Where(x => !x.IsDeleted && 
                           x.TaskCategory == taskCategory && 
                           x.TaskType == taskType)
                .Select(x => x.RoleId)
                .Distinct()
                .ToListAsync();

            return roleIds;
        }
    }
}

