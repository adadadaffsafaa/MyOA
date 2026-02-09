using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.ChangeTask;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.Api;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.ChangeTask
{
    public class ChangeTaskService : IChangeTaskService
    {
        private readonly MySQLContext _context;
        private readonly INotificationConfigService _notificationConfigService;

        public ChangeTaskService(MySQLContext context, INotificationConfigService notificationConfigService)
        {
            _context = context;
            _notificationConfigService = notificationConfigService;
        }

        /// <summary>
        /// 获取变更任务的数量
        /// </summary>
        /// <param name="apiFilters"></param>
        /// <returns></returns>
        public async Task<string> GetChangeTaskCountAsync(ApiFilters apiFilters)
        {
            var taskWaitDisposeCount = "";

            var query = _context.ExitWebTask.Where(x => !x.IsDeleted);

            if (apiFilters.TaskType.IsNotBlank())
            {
                query = query.Where(x => x.TaskType == apiFilters.TaskType);
            }

            var queryList = await query.ToListAsync();

            // 使用 LINQ 查询进行任务统计，按状态降序排序
            var groupedTasksList = queryList
                .OrderByDescending(task => task.HandleState)
                .GroupBy(task => task.BatchPlaceOrderId)
                .Select(x => x.FirstOrDefault()).ToList();

            if (apiFilters.DisposeState.IsNotBlank())
            {
                taskWaitDisposeCount = groupedTasksList.Where(x => x.HandleState == apiFilters.DisposeState).ToList().Count.ToString();
            }

            return taskWaitDisposeCount;
        }

        /// <summary>
        /// 获取变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> GetChangeTaskListAsync(ApiFilters apiFilters)
        {
            var query = _context.ExitWebTask.Where(x => !x.IsDeleted );
            if (apiFilters.TaskType.IsNotBlank())
            {
                query = query.Where(x => x.TaskType == apiFilters.TaskType);
            }
            var queryList = await query.OrderByDescending(x=>x.CreateDateTime).ToListAsync();

            var groupList = queryList.OrderByDescending(x=>x.HandleState).GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            if (apiFilters.DisposeState.IsNotBlank())
            {
                groupList = groupList.Where(x => x.HandleState == apiFilters.DisposeState).ToList();
            }
            if (apiFilters.SearchValue.IsNotBlank())
            {
                groupList = groupList.Where(x => x.CarNum.Contains(apiFilters.SearchValue) || x.CostomerUnit.Contains(apiFilters.SearchValue) || x.BelongingBusiness.Contains(apiFilters.SearchValue)).ToList();
            }   

            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var exitWebTaskDtoSelect = groupList.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                BatchPlaceOrderId = x.BatchPlaceOrderId,
                BelongingBusiness = x.BelongingBusiness,
                CostomerUnit = x.CostomerUnit,
                Creator = x.Creator,
            }).Skip(skip).Take(apiFilters.rows).ToList();

            foreach(var item in exitWebTaskDtoSelect)
            {
                var list = queryList.Where(x => x.BatchPlaceOrderId == item.BatchPlaceOrderId).Select(x=>x.CarNum).ToList();
                item.CarSum = list.Count;
                item.CarNumString = list.Join(",");
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = exitWebTaskDtoSelect,
                records = groupList.Count,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }

        /// <summary>
        /// 获取退回的变更任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> GetAbnormalExitwebtaskListAsync(ApiFilters apiFilters)
        {
            var query = _context.ExitWebTask.Where(x => !x.IsDeleted && x.HandleState == "退回");
            if (apiFilters.UserId.IsNotBlank())
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.UserId);
                query = query.Where(x => x.Creator == user.RealName);
            }
            var queryList = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();
            var groupList = queryList.OrderByDescending(x => x.HandleState).GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var exitWebTaskDtoSelect = groupList.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                BatchPlaceOrderId = x.BatchPlaceOrderId,
                BelongingBusiness = x.BelongingBusiness,
                CostomerUnit = x.CostomerUnit,
                HandleState = x.HandleState,
                TaskType = x.TaskType,
                Creator = x.Creator,
                HandleRemarks = x.HandleRemarks,
            }).Skip(skip).Take(apiFilters.rows).ToList();

            foreach (var item in exitWebTaskDtoSelect)
            {
                var list = queryList.Where(x => x.BatchPlaceOrderId == item.BatchPlaceOrderId).Select(x => x.CarNum).ToList();
                item.CarSum = list.Count;
                item.CarNumString = list.Join(",");
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = exitWebTaskDtoSelect,
                records = groupList.Count,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }

        /// <summary>
        /// 删除变更任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> DeleteChangeTaskAsync(ApiFilters apiFilters)
        {
            var userName = "";
            var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.Id == apiFilters.UserId);
            if(user != null)
            {
                userName = user.RealName;
            }

            var queryList = _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.HandleState != "已处理" && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToList();
            foreach(var item in queryList)
            {
                item.IsDeleted = true;
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储变更车牌任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddChangCarNumTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList =await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储变更客户名称任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddChangeCustomerTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储个人车转行业车任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddPrivateShiftIndustryTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储行业车转个人车任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddIndustryShiftPrivateTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储退网任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddExitWebTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储转卖任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddCarNumSoldTaskAsync(ApiFilters apiFilters)
        {
            var boolFlag = false;
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    var addList = await GetExitWebTaskEntityList(apiFilters);

                    if (addList.Count > 0)
                    {
                        await _context.ExitWebTask.AddRangeAsync(addList);
                    }
                    boolFlag = await _context.SaveChangesAsync() > 0;
                    transaction.Commit();
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储报停任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddTimeOutTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 存储恢复使用任务
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<bool> AddRecoverUseTaskAsync(ApiFilters apiFilters)
        {
            if (apiFilters != null && apiFilters.CarMessageList.Count > 0)
            {
                var addList = await GetExitWebTaskEntityList(apiFilters);

                if (addList.Count > 0)
                {
                    await _context.ExitWebTask.AddRangeAsync(addList);
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取变更车牌任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetChangeCarNumTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             ChangeBelongingBusiness = e.ChangeBelongingBusiness,
                             ChangeCostomerUnit = e.ChangeCostomerUnit,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n变更后的车牌号:{item.ChangeCarNum}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取变更客户名称任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetChangeCustomerTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             ChangeBelongingBusiness = e.ChangeBelongingBusiness,
                             ChangeCostomerUnit = e.ChangeCostomerUnit,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取个人车转行业车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetPrivateShiftIndustryTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             ChangeBelongingBusiness = e.ChangeBelongingBusiness,
                             ChangeCostomerUnit = e.ChangeCostomerUnit,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取行业车转个人车任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetIndustryShiftPrivateTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             ChangeBelongingBusiness = e.ChangeBelongingBusiness,
                             ChangeCostomerUnit = e.ChangeCostomerUnit,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取退网任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetExitWebTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取报停任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetTimeOutTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取转卖任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetCarNumSoldTaskDetailed(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             Remarks = e.Remarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 获取恢复使用任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> GetRecoverUseTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == apiFilters.TaskType && x.BatchPlaceOrderId == apiFilters.BatchPlaceOrderId).ToListAsync();

            var exitWebTask = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in exitWebTask
                         select new ExitWebTaskDto
                         {
                             Id = e.Id,
                             ChangeBelongingBusiness = e.ChangeBelongingBusiness,
                             ChangeCostomerUnit = e.ChangeCostomerUnit,
                             ChangeCarType = e.ChangeCarType,
                             Remarks = e.Remarks,
                             Owners = e.Owners,
                             OwnersContact = e.OwnersContact
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n客户名称:{item.CostomerUnit}";
                return $"{carMessage}\n";
            }));

            query.CarMessageShowStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 返回退网任务表实体集合
        /// </summary>
        /// <param name="apiFilters">存储参数</param>
        /// <returns></returns>
        public async Task<List<ExitWebTaskEntity>> GetExitWebTaskEntityList(ApiFilters apiFilters)
        {
            var idArray = apiFilters.CarMessageList.Select(x => x.Id).ToArray();

            var queryBasicInformationList =await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            var userName = "";
            var user =await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == apiFilters.UserId);
            if (user != null)
            {
                userName = user.RealName;
            }

            List<ExitWebTaskEntity> list = new();
            var batchPlaceOrderId = Guid.NewGuid().ToString("N");
            var updateTime = DateTime.Now;
            var batchId = Guid.NewGuid().ToString("N");

            foreach (var item in apiFilters.CarMessageList)
            {
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.Id);
                if (queryBasicInformation != null)
                {
                    var entity = GetExitWebTaskEntity(queryBasicInformation, batchPlaceOrderId, apiFilters.Remarks, apiFilters.ChangeBelongingBusiness, apiFilters.ChangeBelongingBusinessId, apiFilters.ChangeCustomerUnit, item.ChangeCarNum, apiFilters.ChangeCarType, item.Owners, item.OwnersContact, userName, apiFilters.TaskType);
                   
                    if (apiFilters.TaskType == "转卖")
                    {
                        queryBasicInformation.Updater = userName;
                        queryBasicInformation.UpdateTime = updateTime;
                        queryBasicInformation.Remarks = "【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + userName + "下单了" + apiFilters.TaskType + "任务，系统自动更新了数据，将使用状态由" + item.UseState + "更改为" + apiFilters.TaskType + "】" + "\n" + item.Remarks;
                        queryBasicInformation.UseState = apiFilters.TaskType;

                        //转卖车辆任务不需要客服处理
                        entity.HandleState = "已处理";
                    }
                    list.Add(entity);
                }
            }

            if (apiFilters.TaskType != "转卖")
            {
                // 从配置中获取通知设置
                var config = await _notificationConfigService.GetByNotificationTypeAsync("ExitWebTaskAdd");
                if (config == null || !config.IsEnabled)
                {
                    await _notificationConfigService.SendNotificationError(config, "ExitWebTaskAdd");
                }
                else
                {
                    var message = config.MessageTemplate?
                                .Replace("{TaskType}", apiFilters.TaskType)
                                .Replace("{Bussiness}", userName)
                                .Replace("{CarSum}", apiFilters.CarMessageList.Count.ToString());
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", apiFilters.TaskType, message ?? "");
                }
            }

            return list;
        }

        /// <summary>
        /// 返回退网任务表实体
        /// </summary>
        /// <param name="item">基础资料</param>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarNum">变更后的车牌号</param>
        /// <param name="changeCarType">变更后的车类型</param>
        /// <param name="owners">车主</param>
        /// <param name="ownersContact">车主联系方式</param>
        /// <param name="userName">操作人</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        private static ExitWebTaskEntity GetExitWebTaskEntity(BasicInformationEntity item, string batchPlaceOrderId, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarNum, string changeCarType, string owners, string ownersContact, string userName, string taskType)
        {
            ExitWebTaskEntity exitWebTaskEntity = new();
            exitWebTaskEntity.Init();
            exitWebTaskEntity.Creator = userName;
            exitWebTaskEntity.BasicInformationId = item.Id;
            exitWebTaskEntity.CostomerUnit = item.CostomerUnit;
            exitWebTaskEntity.CostomerType = item.CostomerType;
            exitWebTaskEntity.CarNum = item.CarNum;
            exitWebTaskEntity.TerminalID = item.TerminalID;
            exitWebTaskEntity.CarType = item.CarType;
            exitWebTaskEntity.BelongingBusiness = item.BelongingBusiness;
            exitWebTaskEntity.BelongingBusinessId = item.BelongingBusinessId;
            exitWebTaskEntity.ChangeBelongingBusiness = changeBelongingBusiness;
            exitWebTaskEntity.ChangeBelongingBusinessId = changeBelongingBusinessId;
            exitWebTaskEntity.ChangeCostomerUnit = changeCostomerUnit;
            exitWebTaskEntity.ChangeCarNum = changeCarNum;
            exitWebTaskEntity.ChangeCarType = changeCarType;
            exitWebTaskEntity.Remarks = remarks;
            exitWebTaskEntity.BatchPlaceOrderId = batchPlaceOrderId;
            exitWebTaskEntity.TaskType = taskType;
            exitWebTaskEntity.Owners = owners;
            exitWebTaskEntity.OwnersContact = ownersContact;
            exitWebTaskEntity.HandleState = "待处理";
            exitWebTaskEntity.ExitWebUpdateMoneyState = "无需处理";
            exitWebTaskEntity.DataSource = DataSourceType.DingTalk;

            return exitWebTaskEntity;
        }

        /// <summary>
        /// 获取业务员集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<ExitWebTaskDto>> GetBusinessListAsync()
        {
            var queryList = await (from q in _context.Users
                                   join ur in _context.UserRoles on q.Id equals ur.UserId
                                   where !q.IsDeleted && q.UserState == "在职" && !q.IsDeleted && ur.RoleId == "9227273b32a7456b8449ad7f14c3859e" //市场的角色
                                   select new ExitWebTaskDto
                                   {
                                       BelongingBusiness = q.RealName,
                                       BelongingBusinessId = q.Id,

                                   }).OrderByDescending(x=>x.BelongingBusiness).ToListAsync();

            return queryList;
        }

        /// <summary>
        /// 获取车牌集合
        /// </summary>
        /// <param name="apiFilters"></param>
        /// <returns></returns>
        public async Task<List<ExitWebTaskDto>> GetCarNumListAsync(ApiFilters apiFilters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted);

            //除了管理员外，其余人只能查看自己的车辆数据(拥有查看个人车辆所有的角色时可以查看所有个人跟退网车辆数据)
            if (apiFilters.UserId.IsNotBlank() && !apiFilters.IsSuperAdminFlag)
            {
                List<string> userIdList = new();
                userIdList.Add(apiFilters.UserId);
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == apiFilters.UserId);
                if (user.BelongsKeyCustomersMangerId.IsNotBlank())
                {
                    userIdList.Add(user.BelongsKeyCustomersMangerId);
                }

                query = query.Where(x => (apiFilters.IsPrivateCarFlag && (x.CarType == "个人车辆" || x.UseState == "退网")) || userIdList.Contains(x.BelongingBusinessId));
            }

            //根据不同的任务返回不同类型的车辆
            if (apiFilters.TaskType.IsNotBlank())
            {
                if (apiFilters.TaskType == "退网" || apiFilters.TaskType == "变更车牌" || apiFilters.TaskType == "变更客户名称")
                {
                    query = query.Where(x => x.UseState != "退网");
                }
                else if(apiFilters.TaskType == "行业车转个人车")
                {
                    query = query.Where(x => x.CarType != "个人车辆" && x.UseState != "退网");
                }
                else if (apiFilters.TaskType == "个人车转行业车")
                {
                    query = query.Where(x => x.CarType != "行业车" && x.UseState != "退网");
                }
                else if(apiFilters.TaskType == "恢复使用")
                {
                    query = query.Where(x => x.UseState == "退网" || x.UseState == "暂停" || x.UseState == "转卖");
                }
                else if (apiFilters.TaskType == "报停")
                {
                    query = query.Where(x => x.UseState != "退网" && x.UseState != "暂停");
                }
                else if (apiFilters.TaskType == "转卖")
                {
                    query = query.Where(x => x.UseState != "退网" && x.UseState != "转卖");
                }
            }
            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(apiFilters.SearchValue));
            }

            var skip = Math.Max((1 - 1) * 15, 0);

            var queryList = await (from q in query
                                   select new ExitWebTaskDto
                                   {
                                       Id = q.Id,
                                       CarNum = q.CarNum + "(" + q.TerminalID + q.UseState + ")", //拼接车载号跟状态是为了方便业务员识别入账的车辆
                                       TerminalID = q.TerminalID,
                                       CarType = q.CarType,
                                       CostomerUnit = q.CostomerUnit,
                                       UseState = q.UseState,
                                   }).Skip(skip).Take(15).ToListAsync();

            return queryList;
        }

        /// <summary>
        /// 获取客户名称集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public List<ExitWebTaskDto> GetCustomerUnitList(ApiFilters apiFilters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted);

            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(apiFilters.SearchValue));
            }

            var queryGroupByList = query.AsEnumerable().GroupBy(x => x.CostomerUnit).Select(group => group.FirstOrDefault()).ToList();

            var skip = Math.Max((1 - 1) * 15, 0);

            var queryList = queryGroupByList
                .Select(q => new ExitWebTaskDto
                {
                    Id = q.Id,
                    CostomerUnit = q.CostomerUnit,
                })
                .Skip(skip)
                .Take(15)
                .ToList();

            return queryList;
        }

        /// <summary>
        /// 验证该车辆是否存在待处理的任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> VerifyCarNumIsExistTaskAsync(ApiFilters apiFilters)
        {
            var result = "不存在";
            if (apiFilters != null && apiFilters.CarMessageList.Count>0)
            {
                var idArray = apiFilters.CarMessageList.Select(x => x.Id).ToArray();

                var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.HandleState == "待处理" && x.TaskType == apiFilters.TaskType && idArray.Contains(x.BasicInformationId)).ToListAsync();

                if (queryList.Count > 0)
                {
                    var carNumArray = queryList.GroupBy(x=>x.CarNum).Select(x => x.Key).ToArray();

                    var carNumArrayString = carNumArray.Join(",");

                    result = carNumArrayString + "存在待处理的" + apiFilters.TaskType + "任务";
                }
            }

            return result;
        }

        /// <summary>
        /// 返回业务员变更任务异常单量
        /// </summary>
        /// <param name="userId">用户id</param>
        /// <returns></returns>
        public async Task<int> GetAbnormalExitwebtaskCountAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userId);
            var count = 0;
            if (user != null)
            {
                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.Creator == user.RealName && x.HandleState == "退回").ToListAsync();

                var query = queryExitWebTaskList.GroupBy(x => x.BatchPlaceOrderId).ToList();

                count = query.Count;
            }

            return count;
        }
    }
}
