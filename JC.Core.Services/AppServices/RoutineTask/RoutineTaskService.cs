using AutoMapper;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Interfaces.RoutineTask;
using JC.Core.Models.RoutineTask;
using JC.Core.Models.Filters.RoutineTask;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Interfaces.Notifications;

namespace JC.Core.Services.AppServices.RoutineTask
{
    public class RoutineTaskService : IRoutineTaskService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly INotificationConfigService _notificationConfigService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public RoutineTaskService(MySQLContext context, IMapper mapper, INotificationConfigService notificationConfigService)
        {
            _mapper = mapper;
            _context = context;
            _notificationConfigService = notificationConfigService;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="RoutineTask"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(RoutineTaskAddDto routinetask)
        {
            var entity = _mapper.Map<RoutineTaskAddDto, RoutineTaskEntity>(routinetask);
            entity.Init();
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == routinetask.Bussiness);
            if (User != null)
            {
                entity.Bussiness = User.RealName;//业务负责人
                entity.BusinessId = User.Id;//业务负责人
            }
            var SelectType = _context.Type.FirstOrDefault(u => u.Id == routinetask.TaskType);
            if (SelectType != null)
            {
                entity.TaskType = SelectType.TypeName;
            }
            entity.CustomerHandleState = "未处理";
            entity.FinanceHandleState = "未处理";
            _context.RoutineTask.Add(entity);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
            {
                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("RoutineTaskAdd");
                if (config == null || !config.IsEnabled)
                {
                    await _notificationConfigService.SendNotificationError(config, "RoutineTaskAdd");
                }
                else
                {
                    var message = config.MessageTemplate?
                                .Replace("{Bussiness}", entity.Bussiness ?? "")
                                .Replace("{TaskType}", entity.TaskType ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("RoutineTaskAdd", "RoutineTask", entity.TaskType ?? "", message ?? "");
                }
            }
            return boolFlag ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(RoutineTaskUpdateDto dto)
        {
            var entity = _context.RoutineTask.FirstOrDefault(u => u.Id == dto.Id);

            var SelectType = _context.Type.FirstOrDefault(u => u.Id == dto.TaskType);
            if (SelectType != null)
            {
                entity.TaskType = SelectType.TypeName;
            }
            //entity.FinanceHandleState=dto.FinanceHandleState;
            //entity.CustomerHandleState=dto.CustomerHandleState;
            entity.CostomerUnit = dto.CostomerUnit;
            entity.CostomerName = dto.CostomerName;
            entity.ContactTel = dto.ContactTel;
            entity.CostomerType = dto.CostomerType;
            //entity.OaOperator=dto.OaOperator;
            //entity.Ordertime=dto.Ordertime;
            var SelectUser = _context.Users.FirstOrDefault(u => u.Id == dto.Bussiness);
            var SelectUserID = _context.Users.FirstOrDefault(u => u.Id == entity.BusinessId);
            if (SelectUser != null)
            {
                entity.Bussiness = SelectUser.RealName;
                entity.BusinessId = SelectUser.Id;
            }
            if (SelectUserID != null)
            {
                entity.Bussiness = SelectUserID.RealName;
                entity.BusinessId = SelectUserID.Id;
            }
            //entity.BusinessId=dto.BusinessId;
            //entity.Bussiness=dto.Bussiness;
            entity.TaskDescribe = dto.TaskDescribe;
            //if (dto.FinanceFollowSituation!=null)
            //{

            //    if (entity.FinanceFollowSituation!=null)
            //    {
            //        entity.FinanceFollowSituation = entity.FinanceFollowSituation + "\r\n"+dto.FinanceFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
            //    }
            //    else
            //    {
            //        entity.FinanceFollowSituation = dto.FinanceFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
            //    }

            //}
            //if (dto.CostomerFollowSituation != null)
            //{
            //    if (entity.CostomerFollowSituation != null)
            //    {
            //        entity.CostomerFollowSituation = entity.CostomerFollowSituation + "\r\n" + dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
            //    }
            //    else
            //    {
            //        entity.CostomerFollowSituation = dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
            //    }

            //}

            entity.Enclosure = dto.Enclosure;
            //entity.CreateDateTime=dto.CreateDateTime;
            //entity.Creator=dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            //entity.IsDeleted=dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<RoutineTaskDto> FindAsync(string id)
        {
            var entity = await _context.RoutineTask.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<RoutineTaskEntity, RoutineTaskDto>(entity);
            return dto;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> ProcessAsync(RoutineTaskUpdateDto dto, string department)
        {
            var entity = _context.RoutineTask.FirstOrDefault(u => u.Id == dto.Id);

            if (department == "总经办-财务部")
            {
                entity.FinanceHandleState = dto.FinanceHandleState;
                if (dto.FinanceFollowSituation != null)
                {

                    if (entity.FinanceFollowSituation != null)
                    {
                        entity.FinanceFollowSituation = entity.FinanceFollowSituation + "\r\n" + dto.FinanceFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                    }
                    else
                    {
                        entity.FinanceFollowSituation = dto.FinanceFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                    }

                }
            }
            else
            {
                entity.CustomerHandleState = dto.CustomerHandleState;
                if (dto.CustomerHandleState == "流转")
                {
                    //dto.CostomerFollowSituation = dto.Updater + "-" + dto.UpdateTime + "-" + "流转给" + dto.TransferOperator;
                    if (dto.CostomerFollowSituation != null)
                    {
                        if (entity.CostomerFollowSituation != null)
                        {

                            entity.CostomerFollowSituation = entity.CostomerFollowSituation + "\r\n" + dto.Updater + "-" + dto.UpdateTime + "-" + "流转给" + dto.TransferOperator + "\r\n" + dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                        }
                        else
                        {
                            entity.CostomerFollowSituation = dto.Updater + "-" + dto.UpdateTime + "-" + "流转给" + dto.TransferOperator + "\r\n" + dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                        }

                    }
                    else
                    {
                        if (entity.CostomerFollowSituation != null)
                        {

                            entity.CostomerFollowSituation = entity.CostomerFollowSituation + "\r\n" + dto.Updater + "-" + dto.UpdateTime + "-" + "流转给" + dto.TransferOperator;
                        }
                        else
                        {
                            entity.CostomerFollowSituation = dto.Updater + "-" + dto.UpdateTime + "-" + "流转给" + dto.TransferOperator;
                        }
                    }
                    entity.TransferOperator = dto.TransferOperator;
                }
                else
                {
                    if (dto.CostomerFollowSituation != null)
                    {
                        if (entity.CostomerFollowSituation != null)
                        {

                            entity.CostomerFollowSituation = entity.CostomerFollowSituation + "\r\n" + dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                        }
                        else
                        {
                            entity.CostomerFollowSituation = dto.CostomerFollowSituation + "-" + dto.Updater + "-" + dto.UpdateTime;
                        }

                    }
                    entity.TransferOperator = dto.Updater;
                }
            }
            //var SelectUser = _context.Users.FirstOrDefault(u => u.Id == dto.Bussiness);
            //var SelectUserID = _context.Users.FirstOrDefault(u => u.Id == entity.BusinessId);
            //if (SelectUser != null)
            //{
            //    entity.Bussiness = SelectUser.RealName;
            //    entity.BusinessId = SelectUser.Id;
            //}
            //if (SelectUserID != null)
            //{
            //    entity.Bussiness = SelectUserID.RealName;
            //    entity.BusinessId = SelectUserID.Id;
            //}
            //entity.BusinessId=dto.BusinessId;
            //entity.Bussiness=dto.Bussiness;
            //entity.TaskDescribe=dto.TaskDescribe;



            //entity.Enclosure = dto.Enclosure;
            //entity.CreateDateTime=dto.CreateDateTime;
            //entity.Creator=dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            //entity.IsDeleted=dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.RoutineTask.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<RoutineTaskDto>> SearchAsync(RoutineTaskFilters filters)
        {
            if (filters == null)
                return new PagedResult<RoutineTaskDto>(1, 0);

            var query = _context.RoutineTask.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.transferOperator.IsNotBlank())
            {
                query = query.Where(x => x.TransferOperator.Contains(filters.transferOperator));
            }
            if (filters.creator.IsNotBlank())
            {
                query = query.Where(x => x.Creator.Contains(filters.creator));
            }
            if (filters.bussiness.IsNotBlank())
            {
                query = query.Where(x => x.Bussiness.Contains(filters.bussiness));
            }
            if (filters.costomerunit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.costomerunit));
            }
            if (filters.costomerName.IsNotBlank())
            {
                query = query.Where(x => x.CostomerName.Contains(filters.costomerName));
            }
            if (filters.costomerType.IsNotBlank())
            {
                var type_costomerType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.costomerType);
                query = query.Where(x => x.CostomerType.Contains(type_costomerType.TypeName));
            }
            if (filters.taskType.IsNotBlank())
            {
                var type_taskType = await _context.Type.FirstOrDefaultAsync(m => m.Id == filters.taskType);
                query = query.Where(x => x.TaskType.Contains(type_taskType.TypeName));
            }
            if (filters.customerHandleState.IsNotBlank() && filters.customerHandleState != "全部")
            {
                query = query.Where(x => x.CustomerHandleState.Contains(filters.customerHandleState));
                if (filters.customerHandleState != "已处理")
                {
                    query = query.Where(x => !x.CustomerHandleState.Contains("已处理"));
                }
            }else if(!filters.customerHandleState.IsNotBlank())
            {
                query = query.Where(x => !x.CustomerHandleState.Contains("已处理"));
            }

            if (filters.financeHandleState.IsNotBlank())
            {
                query = query.Where(x => x.FinanceHandleState.Contains(filters.financeHandleState));
            }
            if (filters.ordertime_start != null)
            {
                query = query.Where(x => x.Ordertime >= filters.ordertime_start);
            }
            if (filters.ordertime_end != null)
            {
                DateTime aa = new DateTime();
                aa = DateTime.Parse(filters.ordertime_end.ToString());
                aa = aa.AddHours(23);
                aa = aa.AddMinutes(59);
                aa = aa.AddSeconds(59);

                query = query.Where(x => x.Ordertime <= aa);
            }
            if (filters.taskDescribe.IsNotBlank())
            {
                query = query.Where(x => x.TaskDescribe.Contains(filters.taskDescribe));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new RoutineTaskDto
                {
                    TaskType = x.TaskType,
                    FinanceHandleState = x.FinanceHandleState,
                    CustomerHandleState = x.CustomerHandleState,
                    CostomerUnit = x.CostomerUnit,
                    CostomerName = x.CostomerName,
                    ContactTel = x.ContactTel,
                    CostomerType = x.CostomerType,
                    OaOperator = x.OaOperator,
                    Ordertime = x.Ordertime,
                    BusinessId = x.BusinessId,
                    Bussiness = x.Bussiness,
                    TransferOperator = x.TransferOperator,
                    TaskDescribe = x.TaskDescribe,
                    FinanceFollowSituation = x.FinanceFollowSituation,
                    CostomerFollowSituation = x.CostomerFollowSituation,
                    Enclosure = x.Enclosure,
                    Id = x.Id,
                    CreateDateTime = x.CreateDateTime,
                    Creator = x.Creator,
                    Updater = x.Updater,
                    UpdateTime = x.UpdateTime,
                    IsDeleted = x.IsDeleted


                }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    return await query.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new RoutineTaskDto
                    {
                        TaskType = x.TaskType,
                        FinanceHandleState = x.FinanceHandleState,
                        CustomerHandleState = x.CustomerHandleState,
                        CostomerUnit = x.CostomerUnit,
                        CostomerName = x.CostomerName,
                        ContactTel = x.ContactTel,
                        CostomerType = x.CostomerType,
                        OaOperator = x.OaOperator,
                        Ordertime = x.Ordertime,
                        BusinessId = x.BusinessId,
                        Bussiness = x.Bussiness,
                        TransferOperator = x.TransferOperator,
                        TaskDescribe = x.TaskDescribe,
                        FinanceFollowSituation = x.FinanceFollowSituation,
                        CostomerFollowSituation = x.CostomerFollowSituation,
                        Enclosure = x.Enclosure,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
                else
                {
                    return await query.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1)))
                    .Select(x => new RoutineTaskDto
                    {
                        TaskType = x.TaskType,
                        FinanceHandleState = x.FinanceHandleState,
                        CustomerHandleState = x.CustomerHandleState,
                        CostomerUnit = x.CostomerUnit,
                        CostomerName = x.CostomerName,
                        ContactTel = x.ContactTel,
                        CostomerType = x.CostomerType,
                        OaOperator = x.OaOperator,
                        Ordertime = x.Ordertime,
                        BusinessId = x.BusinessId,
                        Bussiness = x.Bussiness,
                        TransferOperator = x.TransferOperator,
                        TaskDescribe = x.TaskDescribe,
                        FinanceFollowSituation = x.FinanceFollowSituation,
                        CostomerFollowSituation = x.CostomerFollowSituation,
                        Enclosure = x.Enclosure,
                        Id = x.Id,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }

            }
        }
    }
}
