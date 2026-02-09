using System;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity.AbnormalDaily;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.AbnormalDaily;
using JC.Core.Models;
using JC.Core.Models.AbnormalDaily;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters.AbnormalDaily;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace JC.Core.Services.AppServices.AbnormalDaily
{
    /// <summary>
    /// 预警规则服务实现
    /// </summary>
    public class WarningRuleService : IWarningRuleService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<WarningRuleService> _logger;

        public WarningRuleService(
            MySQLContext context,
            IMapper mapper,
            ILogger<WarningRuleService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// 获取预警规则列表（分页）
        /// </summary>
        public async Task<PagedResult<WarningRuleDto>> GetListAsync(WarningRuleFilters filters)
        {
            var query = _context.WarningRule.AsQueryable();

            // 应用过滤条件
            if (!string.IsNullOrWhiteSpace(filters.BizType))
                query = query.Where(r => r.BizType == filters.BizType);

            if (!string.IsNullOrWhiteSpace(filters.DispatchStatus))
                query = query.Where(r => r.DispatchStatus == filters.DispatchStatus);

            if (filters.WarningLevel.HasValue)
                query = query.Where(r => r.WarningLevel == filters.WarningLevel.Value);

            if (filters.IsEnabled.HasValue)
                query = query.Where(r => r.IsEnabled == filters.IsEnabled.Value);

            // 排序：优先级降序，预警级别升序
            query = query.OrderByDescending(r => r.Priority)
                        .ThenBy(r => r.WarningLevel)
                        .ThenBy(r => r.OverdueHours ?? 0);

            return await query
                .Select(r => _mapper.Map<WarningRuleDto>(r))
                .PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据ID获取预警规则
        /// </summary>
        public async Task<WarningRuleDto> GetByIdAsync(string id)
        {
            var entity = await _context.WarningRule
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                return null;

            return _mapper.Map<WarningRuleDto>(entity);
        }

        /// <summary>
        /// 添加预警规则
        /// </summary>
        public async Task<StatusDto> AddAsync(WarningRuleAddDto dto)
        {
            // 统一清洗客户级别/客户类型：安装只用客户类型，维护只用客户级别
            var normalizedCustomerLevel = string.IsNullOrWhiteSpace(dto.CustomerLevel) ? null : dto.CustomerLevel;
            var normalizedCustomerType = string.IsNullOrWhiteSpace(dto.CustomerType) ? null : dto.CustomerType;

            if (dto.BizType == "Install")
            {
                // 安装单只使用客户类型，强制清空客户级别
                normalizedCustomerLevel = null;
            }
            else if (dto.BizType == "Maintain")
            {
                // 维护单只使用客户级别，强制清空客户类型
                normalizedCustomerType = null;
            }

            try
            {
                // 检查是否已存在相同的规则（业务类型、派单状态、客户级别/客户类型、超期时间相同）
                var exists = await _context.WarningRule
                    .AnyAsync(r => r.BizType == dto.BizType
                        && r.DispatchStatus == dto.DispatchStatus
                        && r.CustomerLevel == normalizedCustomerLevel
                        && r.CustomerType == normalizedCustomerType
                        && r.OverdueHours == dto.OverdueHours);

                if (exists)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "已存在相同的预警规则（业务类型、派单状态、客户级别/客户类型、超期时间相同）"
                    };
                }

                var entity = new WarningRuleEntity
                {
                    Id = Guid.NewGuid().ToString("N"),
                    BizType = dto.BizType,
                    DispatchStatus = dto.DispatchStatus,
                    CustomerLevel = normalizedCustomerLevel,
                    CustomerType = normalizedCustomerType,
                    OverdueHours = dto.OverdueHours,
                    WarningLevel = dto.WarningLevel,
                    Priority = dto.Priority,
                    IsEnabled = dto.IsEnabled,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now
                };

                await _context.WarningRule.AddAsync(entity);
                var result = await _context.SaveChangesAsync() > 0;

                return new StatusDto { Success = result };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "添加预警规则失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 更新预警规则
        /// </summary>
        public async Task<StatusDto> UpdateAsync(WarningRuleUpdateDto dto)
        {
            // 统一清洗客户级别/客户类型：安装只用客户类型，维护只用客户级别
            var normalizedCustomerLevel = string.IsNullOrWhiteSpace(dto.CustomerLevel) ? null : dto.CustomerLevel;
            var normalizedCustomerType = string.IsNullOrWhiteSpace(dto.CustomerType) ? null : dto.CustomerType;

            if (dto.BizType == "Install")
            {
                // 安装单只使用客户类型，强制清空客户级别
                normalizedCustomerLevel = null;
            }
            else if (dto.BizType == "Maintain")
            {
                // 维护单只使用客户级别，强制清空客户类型
                normalizedCustomerType = null;
            }

            try
            {
                var entity = await _context.WarningRule
                    .FirstOrDefaultAsync(r => r.Id == dto.Id);

                if (entity == null)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "预警规则不存在"
                    };
                }

                // 检查是否已存在相同的规则（排除自己）
                var exists = await _context.WarningRule
                    .AnyAsync(r => r.Id != dto.Id
                        && r.BizType == dto.BizType
                        && r.DispatchStatus == dto.DispatchStatus
                        && r.CustomerLevel == normalizedCustomerLevel
                        && r.CustomerType == normalizedCustomerType
                        && r.OverdueHours == dto.OverdueHours);

                if (exists)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "已存在相同的预警规则（业务类型、派单状态、客户级别/客户类型、超期时间相同）"
                    };
                }

                entity.BizType = dto.BizType;
                entity.DispatchStatus = dto.DispatchStatus;
                entity.CustomerLevel = normalizedCustomerLevel;
                entity.CustomerType = normalizedCustomerType;
                entity.OverdueHours = dto.OverdueHours;
                entity.WarningLevel = dto.WarningLevel;
                entity.Priority = dto.Priority;
                entity.IsEnabled = dto.IsEnabled;
                entity.UpdatedTime = DateTime.Now;

                _context.WarningRule.Update(entity);

                var result = await _context.SaveChangesAsync() > 0;

                return new StatusDto { Success = result };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新预警规则失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 删除预警规则
        /// </summary>
        public async Task<StatusDto> DeleteAsync(string id)
        {
            try
            {
                var entity = await _context.WarningRule
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (entity == null)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "预警规则不存在"
                    };
                }

                _context.WarningRule.Remove(entity);
                var result = await _context.SaveChangesAsync() > 0;

                return new StatusDto { Success = result };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除预警规则失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// 批量删除预警规则
        /// </summary>
        public async Task<StatusDto> BatchDeleteAsync(string[] ids)
        {
            try
            {
                if (ids == null || ids.Length == 0)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "请选择要删除的规则"
                    };
                }

                var entities = await _context.WarningRule
                    .Where(r => ids.Contains(r.Id))
                    .ToListAsync();

                if (entities.Count == 0)
                {
                    return new StatusDto
                    {
                        Success = false,
                        Message = "未找到要删除的规则"
                    };
                }

                _context.WarningRule.RemoveRange(entities);
                var result = await _context.SaveChangesAsync() > 0;
                return new StatusDto { Success = result };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "批量删除预警规则失败");
                return new StatusDto { Success = false, Message = ex.Message };
            }
        }
    }
}



