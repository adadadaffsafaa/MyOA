using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Notifications;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;
using JC.Core.Interfaces.OtherTasks;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using log4net;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 通知提醒配置服务实现
    /// </summary>
    public class NotificationConfigService : INotificationConfigService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly INotificationLogService _notificationLogService;
        private readonly INotificationService _notificationService;
        private readonly ITaskTypeRoleConfigService _taskTypeRoleConfigService;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public NotificationConfigService(MySQLContext context, IMapper mapper, INotificationLogService notificationLogService, INotificationService notificationService, ITaskTypeRoleConfigService taskTypeRoleConfigService)
        {
            _context = context;
            _mapper = mapper;
            _notificationLogService = notificationLogService;
            _notificationService = notificationService;
            _taskTypeRoleConfigService = taskTypeRoleConfigService;
        }

        /// <summary>
        /// 添加通知配置
        /// </summary>
        public async Task<string> AddAsync(NotificationConfigAddDto dto, string creator)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // 检查通知类型是否已存在
            var exists = await _context.NotificationConfig
                .AnyAsync(x => !x.IsDeleted && x.NotificationType == dto.NotificationType);
            if (exists)
                throw new InvalidOperationException($"通知类型 {dto.NotificationType} 已存在");

            var entity = new NotificationConfigEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                NotificationType = dto.NotificationType,
                Title = dto.Title,
                MessageTemplate = dto.MessageTemplate,
                Type = dto.Type ?? "info",
                PlaySound = dto.PlaySound,
                ShowNotification = dto.ShowNotification,
                IsEnabled = dto.IsEnabled,
                Remark = dto.Remark,
                Creator = creator,
                CreateDateTime = DateTime.Now,
                IsDeleted = false
            };

            // 添加关联用户
            if (dto.UserIds != null && dto.UserIds.Any())
            {
                var users = await _context.Users
                    .Where(x => !x.IsDeleted && x.UserState == "在职" && dto.UserIds.Contains(x.Id))
                    .ToListAsync();

                entity.Users = users.Select(u => new NotificationConfigUserEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    NotificationConfigId = entity.Id,
                    UserId = u.Id,
                    UserRealName = u.RealName,
                    Creator = creator,
                    CreateDateTime = DateTime.Now,
                    IsDeleted = false
                }).ToList();
            }

            await _context.NotificationConfig.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        /// <summary>
        /// 更新通知配置
        /// </summary>
        public async Task<bool> UpdateAsync(NotificationConfigUpdateDto dto, string updater)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Id))
                return false;

            var entity = await _context.NotificationConfig
                .Include(x => x.Users)
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == dto.Id);

            if (entity == null)
                return false;

            // 检查通知类型是否与其他配置冲突
            if (entity.NotificationType != dto.NotificationType)
            {
                var exists = await _context.NotificationConfig
                    .AnyAsync(x => !x.IsDeleted && x.Id != dto.Id && x.NotificationType == dto.NotificationType);
                if (exists)
                    throw new InvalidOperationException($"通知类型 {dto.NotificationType} 已存在");
            }

            entity.NotificationType = dto.NotificationType;
            entity.Title = dto.Title;
            entity.MessageTemplate = dto.MessageTemplate;
            entity.Type = dto.Type ?? "info";
            entity.PlaySound = dto.PlaySound;
            entity.ShowNotification = dto.ShowNotification;
            entity.IsEnabled = dto.IsEnabled;
            entity.Remark = dto.Remark;
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;

            // 更新关联用户
            if (dto.UserIds != null)
            {
                // 真实删除旧的关联
                var oldUsers = entity.Users.Where(x => !x.IsDeleted).ToList();
                if (oldUsers.Any())
                {
                    _context.NotificationConfigUser.RemoveRange(oldUsers);
                }

                // 添加新的关联
                if (dto.UserIds.Any())
                {
                    var users = await _context.Users
                        .Where(x => !x.IsDeleted && x.UserState == "在职" && dto.UserIds.Contains(x.Id))
                        .ToListAsync();

                    var newUsers = users.Select(u => new NotificationConfigUserEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        NotificationConfigId = entity.Id,
                        UserId = u.Id,
                        UserRealName = u.RealName,
                        Creator = updater,
                        CreateDateTime = DateTime.Now,
                        IsDeleted = false
                    }).ToList();

                    await _context.NotificationConfigUser.AddRangeAsync(newUsers);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除通知配置
        /// </summary>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            if (ids == null || !ids.Any())
                return false;

            var entities = await _context.NotificationConfig
                .Include(x => x.Users)
                .Where(x => !x.IsDeleted && ids.Contains(x.Id))
                .ToListAsync();

            // 真实删除用户关联数据
            var userIds = entities.SelectMany(x => x.Users).ToList();
            if (userIds.Any())
            {
                _context.NotificationConfigUser.RemoveRange(userIds);
            }

            // 真实删除配置数据
            _context.NotificationConfig.RemoveRange(entities);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询通知配置
        /// </summary>
        public async Task<NotificationConfigDto> FindAsync(string id)
        {
            var entity = await _context.NotificationConfig
                .Include(x => x.Users.Where(u => !u.IsDeleted))
                .ThenInclude(u => u.NotificationConfig)
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if (entity == null)
                return null;

            var dto = _mapper.Map<NotificationConfigDto>(entity);

            // 加载用户详细信息
            if (entity.Users != null && entity.Users.Any())
            {
                var userIds = entity.Users.Where(u => !u.IsDeleted).Select(u => u.UserId).ToList();
                var users = await _context.Users
                    .Where(x => userIds.Contains(x.Id))
                    .Select(x => new { x.Id, x.LoginName, x.Department })
                    .ToListAsync();

                foreach (var userDto in dto.Users)
                {
                    var user = users.FirstOrDefault(u => u.Id == userDto.UserId);
                    if (user != null)
                    {
                        userDto.LoginName = user.LoginName;
                        userDto.DepartmentName = user.Department?.FullName;
                    }
                }
            }

            return dto;
        }

        /// <summary>
        /// 分页搜索通知配置
        /// </summary>
        public async Task<PagedResult<NotificationConfigDto>> SearchAsync(NotificationConfigFilters filters)
        {
            if (filters == null)
                return new PagedResult<NotificationConfigDto>(1, 0);

            var query = _context.NotificationConfig.Where(x => !x.IsDeleted);

            if (filters.NotificationType.IsNotBlank())
            {
                query = query.Where(x => x.NotificationType.Contains(filters.NotificationType));
            }

            if (filters.IsEnabled.HasValue)
            {
                query = query.Where(x => x.IsEnabled == filters.IsEnabled.Value);
            }

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Title.Contains(filters.keywords) ||
                                        x.NotificationType.Contains(filters.keywords) ||
                                        (x.Remark != null && x.Remark.Contains(filters.keywords)));
            }

            var total = await query.CountAsync();

            var entities = await query
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((filters.page - 1) * filters.rows)
                .Take(filters.rows)
                .ToListAsync();

            var dtos = entities.Select(x => new NotificationConfigDto
            {
                Id = x.Id,
                NotificationType = x.NotificationType,
                Title = x.Title,
                MessageTemplate = x.MessageTemplate,
                Type = x.Type,
                PlaySound = x.PlaySound,
                ShowNotification = x.ShowNotification,
                IsEnabled = x.IsEnabled,
                Remark = x.Remark,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                Users = new List<NotificationConfigUserDto>()
            }).ToList();

            return new PagedResult<NotificationConfigDto>
            {
                rows = dtos,
                records = total,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        public async Task SendNotificationByMessageAsync(NotificationConfigDto config, string message)
        {
            foreach (var user in config.Users)
            {
                await SendToSingleUserAsync(
                    config,
                    message,
                    user.UserId,
                    user.UserRealName);
            }
        }

        public async Task SendNotificationByEntityAsync<T>(NotificationConfigDto config, T entity)
        {
            var message = ReplaceTemplatePlaceholders(entity, config.MessageTemplate);

            foreach (var user in config.Users)
            {
                await SendToSingleUserAsync(
                    config,
                    message,
                    user.UserId,
                    user.UserRealName);
            }
        }

        private string ReplaceTemplatePlaceholders<T>(T source, string template)
        {
            if (string.IsNullOrWhiteSpace(template) || source == null)
                return template ?? string.Empty;

            return Regex.Replace(template, "{(.*?)}", match =>
            {
                var propertyName = match.Groups[1].Value;
                var property = typeof(T).GetProperty(propertyName);
                var value = property?.GetValue(source);

                return value switch
                {
                    null => string.Empty,
                    DateTime dt => dt.ToString("yyyy-MM-dd"),
                    _ => Convert.ToString(value)
                };
            });
        }

        public async Task SendNotificationToUserAsync( NotificationConfigDto config, string message, string userName, string userId)
        {
            await SendToSingleUserAsync(config, message, userId, userName);
        }

        public async Task SendNotificationByEntityToUserAsync<T>(NotificationConfigDto config, T entity, string userName, string userId)
        {
            var message = ReplaceTemplatePlaceholders(entity, config.MessageTemplate);

            await SendToSingleUserAsync(config, message, userId, userName);
        }

        private async Task SendToSingleUserAsync(NotificationConfigDto config, string message, string userId, string userRealName)
        {
            var logId = Guid.NewGuid().ToString("N");

            var logEntity = new JC.Core.Data.Entity.logging.NotificationLogEntity
            {
                Id = logId,
                UserId = userId,
                UserRealName = userRealName,
                NotificationType = config.NotificationType,
                Title = config.Title,
                Content = message,
                PlaySound = config.PlaySound,
                ShowNotification = config.ShowNotification,
                Status = "Queued",
                IsRead = false,
                CreatedTime = DateTime.Now
            };

            try
            {
                var result = await _notificationService.SendNotificationToUserAsync(
                    userId: userId,
                    title: config.Title,
                    message: message,
                    type: config.Type ?? "warning",
                    playSound: config.PlaySound,
                    showNotification: config.ShowNotification,
                    logId: logId
                );

                logEntity.Status = result.Success
                    ? (result.UserConnected ? "Success" : "Queued")
                    : "Failed";

                if (logEntity.Status == "Failed")
                {
                    logEntity.IsRead = null;
                }

                logEntity.ErrorMessage = result.ErrorMessage;
            }
            catch (Exception ex)
            {
                logEntity.Status = "Failed";
                logEntity.IsRead = null;
                logEntity.ErrorMessage = ex.Message;

                log.Error(
                    $"向用户 {userId} 发送通知异常: {ex.Message}",
                    ex);
            }
            finally
            {
                await _notificationLogService.AddAsync(logEntity);
            }
        }

        public async Task SendNotificationError(NotificationConfigDto config, string notificationType)
        {
            var logEntity = new JC.Core.Data.Entity.logging.NotificationLogEntity
            {
                Id = Guid.NewGuid().ToString("N"),
                UserId = "",
                UserRealName = "",
                NotificationType = notificationType,
                Title = "",
                Content = "",
                PlaySound = config != null ? config.PlaySound : false,
                ShowNotification = config != null ? config.ShowNotification : false,
                Status = "Failed",
                ErrorMessage = $"{notificationType}通知配置不存在或未启用，跳过通知",
                IsRead = null, // 异常状态
                CreatedTime = DateTime.Now
            };

            await _notificationLogService.AddAsync(logEntity);
        }

        /// <summary>
        /// 根据通知类型获取配置
        /// </summary>
        public async Task<NotificationConfigDto> GetByNotificationTypeAsync(string notificationType)
        {
            if (string.IsNullOrWhiteSpace(notificationType))
                return null;

            var entity = await _context.NotificationConfig
                .Include(x => x.Users.Where(u => !u.IsDeleted))
                .FirstOrDefaultAsync(x => !x.IsDeleted && 
                                         x.IsEnabled && 
                                         x.NotificationType == notificationType);

            if (entity == null)
                return null;

            var dto = _mapper.Map<NotificationConfigDto>(entity);
            
            // 加载用户详细信息
            if (entity.Users != null && entity.Users.Any())
            {
                var userIds = entity.Users.Where(u => !u.IsDeleted).Select(u => u.UserId).ToList();
                var users = await _context.Users
                    .Where(x => userIds.Contains(x.Id))
                    .Select(x => new { x.Id, x.LoginName, x.Department })
                    .ToListAsync();

                foreach (var userDto in dto.Users)
                {
                    var user = users.FirstOrDefault(u => u.Id == userDto.UserId);
                    if (user != null)
                    {
                        userDto.LoginName = user.LoginName;
                        userDto.DepartmentName = user.Department?.FullName;
                    }
                }
            }

            return dto;
        }

        /// <summary>
        /// 搜索在职用户（用于配置中选择用户）
        /// </summary>
        public async Task<PagedResult<NotificationConfigUserDto>> SearchActiveUsersAsync(UserSearchFilters filters)
        {
            if (filters == null)
                return new PagedResult<NotificationConfigUserDto>(1, 0);

            var query = _context.Users
                .Where(x => !x.IsDeleted && x.UserState == "在职");

            if (filters.UserName.IsNotBlank())
            {
                query = query.Where(x => x.RealName.Contains(filters.UserName) || 
                                        x.LoginName.Contains(filters.UserName));
            }

            var total = await query.CountAsync();

            var users = await query
                .OrderBy(x => x.RealName)
                .Skip((filters.page - 1) * filters.rows)
                .Take(filters.rows)
                .Select(x => new NotificationConfigUserDto
                {
                    UserId = x.Id,
                    UserRealName = x.RealName,
                    LoginName = x.LoginName,
                    DepartmentName = x.Department != null ? x.Department.FullName : null
                })
                .ToListAsync();

            return new PagedResult<NotificationConfigUserDto>
            {
                rows = users,
                records = total,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 根据任务类型配置的角色发送通知
        /// </summary>
        public async Task SendNotificationByTaskTypeAsync(string notificationType, string taskCategory, string taskType, string message)
        {
            // 从配置中获取通知设置
            var config = await GetByNotificationTypeAsync(notificationType);
            if (config == null || !config.IsEnabled)
            {
                await SendNotificationError(config, notificationType);
                return;
            }

            // 根据任务类别和任务类型获取配置的角色ID列表
            var roleIds = await _taskTypeRoleConfigService.GetRoleIdsByTaskTypeAsync(taskCategory, taskType);
            
            if (roleIds == null || !roleIds.Any())
            {
                log.Warn($"任务类别 {taskCategory}、任务类型 {taskType} 未配置角色，跳过通知");
                await SendNotificationError(config, notificationType);
                return;
            }

            // 根据角色ID查找拥有这些角色的用户
            var userIds = await _context.UserRoles
                .Where(x => !x.IsDeleted && roleIds.Contains(x.RoleId))
                .Select(x => x.UserId)
                .Distinct()
                .ToListAsync();

            if (userIds == null || !userIds.Any())
            {
                log.Warn($"任务类别 {taskCategory}、任务类型 {taskType} 配置的角色下没有用户，跳过通知");
                await SendNotificationError(config, notificationType);
                return;
            }

            // 获取用户详细信息（仅在职用户）
            var users = await _context.Users
                .Where(x => !x.IsDeleted && x.UserState == "在职" && userIds.Contains(x.Id))
                .Select(x => new { x.Id, x.RealName })
                .ToListAsync();

            if (users == null || !users.Any())
            {
                log.Warn($"任务类别 {taskCategory}、任务类型 {taskType} 配置的角色下没有在职用户，跳过通知");
                await SendNotificationError(config, notificationType);
                return;
            }

            // 向所有符合条件的用户发送通知
            foreach (var user in users)
            {
                await SendToSingleUserAsync(
                    config,
                    message,
                    user.Id,
                    user.RealName);
            }
        }
    }
}

