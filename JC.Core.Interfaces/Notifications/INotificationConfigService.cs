using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Models;
using JC.Core.Models.Filters.Notifications;
using JC.Core.Models.Notifications;
using NPOI.SS.Formula.Functions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JC.Core.Interfaces.Notifications
{
    /// <summary>
    /// 通知提醒配置服务接口
    /// </summary>
    public interface INotificationConfigService
    {
        /// <summary>
        /// 添加通知配置
        /// </summary>
        /// <param name="dto">通知配置添加DTO</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        Task<string> AddAsync(NotificationConfigAddDto dto, string creator);

        /// <summary>
        /// 更新通知配置
        /// </summary>
        /// <param name="dto">通知配置更新DTO</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(NotificationConfigUpdateDto dto, string updater);

        /// <summary>
        /// 删除通知配置
        /// </summary>
        /// <param name="ids">配置ID列表</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(IEnumerable<string> ids);

        /// <summary>
        /// 根据主键查询通知配置
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        Task<NotificationConfigDto> FindAsync(string id);

        /// <summary>
        /// 分页搜索通知配置
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        Task<PagedResult<NotificationConfigDto>> SearchAsync(NotificationConfigFilters filters);

        /// <summary>
        /// 发送通知（直接消息）
        /// </summary>
        /// <param name="config">配置类</param>
        /// <param name="message">通知内容</param>
        /// <returns></returns>
        Task SendNotificationByMessageAsync(NotificationConfigDto config, string message);

        /// <summary>
        /// 发送通知（基于实体模板）
        /// </summary>
        /// <param name="config">配置类</param>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        Task SendNotificationByEntityAsync<T>(NotificationConfigDto config, T entity);

        /// <summary>
        /// 发送通知
        /// </summary>
        /// <param name="config">配置类</param>
        /// <param name="message">通知内容</param>
        /// <returns></returns>
        Task SendNotificationToUserAsync(NotificationConfigDto config, string message, string userName, string userId);

        /// <summary>
        /// 发送通知
        /// </summary>
        /// <param name="config">配置类</param>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        Task SendNotificationByEntityToUserAsync<T>(NotificationConfigDto config, T entity, string userName, string userId);

        /// <summary>
        /// 发送通知异常
        /// </summary>
        /// <param name="config">配置类</param>
        /// <param name="notificationType">类型</param>
        /// <returns></returns>
        Task SendNotificationError(NotificationConfigDto config, string notificationType);

        /// <summary>
        /// 根据通知类型获取配置
        /// </summary>
        /// <param name="notificationType">通知类型</param>
        /// <returns></returns>
        Task<NotificationConfigDto> GetByNotificationTypeAsync(string notificationType);

        /// <summary>
        /// 搜索在职用户（用于配置中选择用户）
        /// </summary>
        /// <param name="filters">搜索过滤器</param>
        /// <returns></returns>
        Task<PagedResult<NotificationConfigUserDto>> SearchActiveUsersAsync(UserSearchFilters filters);

        /// <summary>
        /// 根据任务类型配置的角色发送通知
        /// </summary>
        /// <param name="notificationType">通知类型</param>
        /// <param name="taskCategory">任务类别（RoutineTask-常规任务, ChangeTask-变更任务）</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="message">通知内容</param>
        /// <returns></returns>
        Task SendNotificationByTaskTypeAsync(string notificationType, string taskCategory, string taskType, string message);
    }
}

