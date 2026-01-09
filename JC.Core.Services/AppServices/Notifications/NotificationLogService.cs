using JC.Core.Data;
using JC.Core.Data.Entity.logging;
using JC.Core.Interfaces.Notifications;
using System;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Notifications
{
    /// <summary>
    /// 通知推送记录服务实现
    /// </summary>
    public class NotificationLogService : INotificationLogService
    {
        private readonly MySQLContext _context;

        public NotificationLogService(MySQLContext context)
        {
            _context = context;
        }

        public async Task AddAsync(NotificationLogEntity entity)
        {
            if (entity == null)
                return;

            if (string.IsNullOrWhiteSpace(entity.Id))
            {
                entity.Id = Guid.NewGuid().ToString("N");
            }

            if (entity.CreatedTime == default)
            {
                entity.CreatedTime = DateTime.Now;
            }

            await _context.Set<NotificationLogEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
    }
}


