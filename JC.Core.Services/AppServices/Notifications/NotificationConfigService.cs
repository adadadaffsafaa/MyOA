using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Notifications;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using log4net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        public NotificationConfigService(MySQLContext context, IMapper mapper, INotificationLogService notificationLogService, INotificationService notificationService)
        {
            _context = context;
            _mapper = mapper;
            _notificationLogService = notificationLogService;
            _notificationService = notificationService;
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

        public async Task SendNotification(NotificationConfigDto config, string message)
        {
            var title = config.Title;

            // 向配置中的所有用户发送通知
            foreach (var configUser in config.Users)
            {
                try
                {
                    // 先创建日志记录，获取 LogId
                    var logId = Guid.NewGuid().ToString("N");
                    var logEntity = new JC.Core.Data.Entity.logging.NotificationLogEntity
                    {
                        Id = logId,
                        UserId = configUser.UserId,
                        UserRealName = configUser.UserRealName,
                        NotificationType = config.NotificationType,
                        Title = title,
                        Content = message,
                        PlaySound = config.PlaySound,
                        ShowNotification = config.ShowNotification,
                        Status = "Queued", // 初始状态为队列中
                        IsRead = false, // 未读
                        CreatedTime = DateTime.Now
                    };

                    var result = await _notificationService.SendNotificationToUserAsync(
                        userId: configUser.UserId,
                        title: title,
                        message: message,
                        type: config.Type ?? "warning",
                        playSound: config.PlaySound,
                        showNotification: config.ShowNotification,
                        logId: logId // 传递 LogId
                    );

                    // 更新推送结果状态
                    logEntity.Status = result.Success
                        ? (result.UserConnected ? "Success" : "Queued")
                        : "Failed";
                    
                    // 只有发送成功的才标记已读/未读状态，其余标记为异常（null）
                    if (logEntity.Status == "Failed")
                    {
                        logEntity.IsRead = null; // 异常状态
                    }
                    
                    logEntity.ErrorMessage = result.Success ? result.ErrorMessage : result.ErrorMessage;

                    await _notificationLogService.AddAsync(logEntity);
                }
                catch (Exception ex)
                {
                    log.Error($"向用户 {configUser.UserId} 发送GPS续费证明货运时间通知时发生异常: {ex.Message}", ex);
                }
            }
        }

        public async Task SendNotificationToUser(NotificationConfigDto config, string message, string userName, string userId)
        {
            var title = config.Title;

            try
            {
                // 先创建日志记录，获取 LogId
                var logId = Guid.NewGuid().ToString("N");
                var logEntity = new JC.Core.Data.Entity.logging.NotificationLogEntity
                {
                    Id = logId,
                    UserId = userId,
                    UserRealName = userName,
                    NotificationType = config.NotificationType,
                    Title = title,
                    Content = message,
                    PlaySound = config.PlaySound,
                    ShowNotification = config.ShowNotification,
                    Status = "Queued", // 初始状态为队列中
                    IsRead = false, // 未读
                    CreatedTime = DateTime.Now
                };

                var result = await _notificationService.SendNotificationToUserAsync(
                    userId: userId,
                    title: title,
                    message: message,
                    type: config.Type ?? "warning",
                    playSound: config.PlaySound,
                    showNotification: config.ShowNotification,
                    logId: logId // 传递 LogId
                );

                // 更新推送结果状态
                logEntity.Status = result.Success
                    ? (result.UserConnected ? "Success" : "Queued")
                    : "Failed";

                // 只有发送成功的才标记已读/未读状态，其余标记为异常（null）
                if (logEntity.Status == "Failed")
                {
                    logEntity.IsRead = null; // 异常状态
                }

                logEntity.ErrorMessage = result.Success ? result.ErrorMessage : result.ErrorMessage;

                await _notificationLogService.AddAsync(logEntity);
            }
            catch (Exception ex)
            {
                log.Error($"向用户 {userId} 发送GPS续费证明货运时间通知时发生异常: {ex.Message}", ex);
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
    }
}

