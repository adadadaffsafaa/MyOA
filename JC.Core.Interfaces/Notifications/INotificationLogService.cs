using JC.Core.Data.Entity.logging;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 通知推送记录服务接口
    /// </summary>
    public interface INotificationLogService
    {
        /// <summary>
        /// 记录一次通知推送
        /// </summary>
        Task AddAsync(NotificationLogEntity entity);
    }
}


