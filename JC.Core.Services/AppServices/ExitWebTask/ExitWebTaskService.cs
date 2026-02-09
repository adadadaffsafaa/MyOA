using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.OtherTasks;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Enums;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces;
using JC.Core.Interfaces.ExitWebTask;
using JC.Core.Interfaces.Notifications;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.ExitWebTask;
using JC.Core.Models.Filters.ExitWebTask;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.ExitWebTask
{
    public class ExitWebTaskService : IExitWebTaskService
    {
        private readonly MySQLContext _context;
        private readonly IDataCacheService _dataCacheService;
        private readonly INotificationConfigService _notificationConfigService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public ExitWebTaskService(MySQLContext context, IDataCacheService dataCacheService, INotificationConfigService notificationConfigService)
        {
            _context = context;
            _dataCacheService = dataCacheService;
            _notificationConfigService = notificationConfigService;
        }

        /// <summary>
        /// 退网任务分页搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> SearchAsync(ExitWebTaskFiters filters)
        {
            var queryExitWebTaskList = await QueryFilterData(filters);

            var queryList = queryExitWebTaskList.ToList();

            if (filters.CostomerUnit.IsNotBlank())
            {
                queryList = queryList.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit)).ToList();
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryList = queryList.Where(x => x.CarNum.Contains(filters.CarNum) || (x.ChangeCarNum != null && x.ChangeCarNum.Contains(filters.CarNum))).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryExitWebTaskGroupBy = queryList.GroupBy(x => x.BatchPlaceOrderId).Select(x => x.First()).ToList();

            if (filters.sidx.IsNotBlank() && filters.sidx != "carSum")
            {
                if (filters.sord.Equals("asc"))
                {
                    queryExitWebTaskGroupBy = queryExitWebTaskGroupBy.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryExitWebTaskGroupBy = queryExitWebTaskGroupBy.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            else
            {
                queryExitWebTaskGroupBy = queryExitWebTaskGroupBy.OrderByDescending(x => x.CreateDateTime).ToList();
            }

            var querySelectList = queryExitWebTaskGroupBy.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                BatchPlaceOrderId = x.BatchPlaceOrderId,
                Remarks = x.Remarks,
                HandleRemarks = x.HandleRemarks,
                TaskType = x.TaskType,
                HandleState = x.HandleState,
            }).Skip(skip).Take(filters.rows).ToList();

            //查询出分页后的数据id，这样查询退网任务数据就会跟分页数量一致，在查询所需数据时只需要在少量数据中寻找，达到提升加载速度的作用
            var idArray = querySelectList.Select(x => x.BatchPlaceOrderId).ToArray();

            //查询未对车牌进行过滤的集合，这样子才能统计正确的下单车辆数
            var exitWebTaskList = queryExitWebTaskList.Where(x => idArray.Contains(x.BatchPlaceOrderId)).ToList();

            foreach (var item in querySelectList)
            {
                var list = exitWebTaskList.Where(x => x.BatchPlaceOrderId == item.BatchPlaceOrderId).ToList();
                var handleStateCount = list.Where(x => x.HandleState == "已处理").ToList().Count;
                var handleStateBouncedCount = list.Where(x => x.HandleState == "退回").ToList().Count;
                var awaitHandleStateCount = list.Where(x => x.HandleState == "待处理").ToList().Count;

                item.CarSum = list.Count;
                if(handleStateBouncedCount > 0)
                {
                    item.HandleState = "退回";
                }else if(awaitHandleStateCount > 0)
                {
                    item.HandleState = "待处理";
                }
                else
                {
                    item.HandleState = "已处理";
                }
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = querySelectList.ToList(),
                records = queryExitWebTaskGroupBy.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 退网任务数量搜索
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<ExitWebTaskDto> SearchExitWebTaskCountAsync(ExitWebTaskFiters filters)
        {
            var queryExitWebTaskList = await QueryFilterData(filters);

            var queryList = queryExitWebTaskList.ToList();

            if (filters.CostomerUnit.IsNotBlank())
            {
                queryList = queryList.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit)).ToList();
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryList = queryList.Where(x => x.CarNum.Contains(filters.CarNum) || (x.ChangeCarNum != null && x.ChangeCarNum.Contains(filters.CarNum))).ToList();
            }

            ExitWebTaskDto dto = new();
            dto.AllHandleStateCount = queryList.Where(x => x.HandleState == "已处理").GroupBy(x => x.BatchPlaceOrderId).Select(x => x.First()).ToList().Count;
            dto.AllHandleStateBouncedCount = queryList.Where(x => x.HandleState == "退回").GroupBy(x => x.BatchPlaceOrderId).Select(x => x.First()).ToList().Count;
            dto.AllAwaitHandleStateCount = queryList.Where(x => x.HandleState == "待处理").GroupBy(x => x.BatchPlaceOrderId).Select(x => x.First()).ToList().Count;

            return dto;
        }

        /// <summary>
        /// 退完任务添加页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> AddDataAsync(ExitWebTaskFiters filters)
        {
            List<string> userIdList = new();
            userIdList.Add(filters.UserId);
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == filters.UserId);
            if (user.BelongsKeyCustomersMangerId.IsNotBlank())
            {
                userIdList.Add(user.BelongsKeyCustomersMangerId);
            }
            filters.UserIdList = userIdList;

            var queryBasicInformationEntity = QueryFilterAddData(filters);

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryBasicInformationEntity = queryBasicInformationEntity.OrderByDescending(x => x.CreateDateTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryBasicInformationEntity = QueryableExtensions.ApplySorting(queryBasicInformationEntity, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    queryBasicInformationEntity = QueryableExtensions.ApplySorting(queryBasicInformationEntity, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var queryList = await queryBasicInformationEntity.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                CarType = x.CarType,
                UseState = x.UseState,
                NextTimePayDate = x.NextTimePayDate,
                BelongingBusiness = x.BelongingBusiness,
            }).Skip(skip).Take(filters.rows).ToListAsync();

            //查询出分页后的数据id，这样查询退网任务数据就会跟分页数量一致，在查询是否下过单的时候只需要在少量数据中寻找所需数据，达到提升加载速度的作用
            var basicInformationIdArray = queryList.Select(x => x.Id).ToArray();
            var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.HandleState != "已处理" && basicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

            //查询车辆是否已经下过单，增加识别，避免重复下单
            foreach (var item in queryList)
            {
                var taskTypeList = queryExitWebTaskList.Where(x => x.BasicInformationId == item.Id).Select(x => x.TaskType).ToList();
                if (taskTypeList.Count > 0)
                {
                    item.PlaceOrderState = taskTypeList.Join(",");
                }
                else
                {
                    item.PlaceOrderState = "不存在待处理的任务单";
                }
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = queryList.ToList(),
                records = queryBasicInformationEntity.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 退完任务查看页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> SelectDataAsync(ExitWebTaskFiters filters)
        {
            var queryExitWebTaskEntityList = _context.ExitWebTask.Where(x => !x.IsDeleted && x.BatchPlaceOrderId == filters.BatchPlaceOrderId);

            if (String.IsNullOrEmpty(filters.sidx))
            {
                queryExitWebTaskEntityList = queryExitWebTaskEntityList.OrderByDescending(x => x.CarNum);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    queryExitWebTaskEntityList = QueryableExtensions.ApplySorting(queryExitWebTaskEntityList, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    queryExitWebTaskEntityList = QueryableExtensions.ApplySorting(queryExitWebTaskEntityList, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = await queryExitWebTaskEntityList.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                BelongingBusiness = x.BelongingBusiness,
                ChangeBelongingBusiness = x.ChangeBelongingBusiness,
                ChangeCarNum = x.ChangeCarNum,
                ChangeCostomerUnit = x.ChangeCostomerUnit,
                CarType = x.CarType,
                ChangeCarType = x.ChangeCarType,
                HandleState = x.HandleState,
                TaskType = x.TaskType,
                BasicInformationId = x.BasicInformationId,
                OwnersContact = x.OwnersContact,
                Owners = x.Owners,
            }).Skip(skip).Take(filters.rows).ToListAsync();

            //查询出分页后的数据id，这样查询退网任务数据就会跟分页数量一致，在查询所需数据时只需要在少量数据中寻找，达到提升加载速度的作用
            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => basicInformationIdArray.Contains(x.Id)).ToListAsync();

            foreach (var item in queryList)
            {
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);

                item.UseState = queryBasicInformation.UseState;
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = queryList.ToList(),
                records = queryExitWebTaskEntityList.Count(),
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 添加页面数据查询过滤（对基础资料数据进行过滤查询）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryFilterAddData(ExitWebTaskFiters filters)
        {
            var query = _context.BasicInformation.Where(x => !x.IsDeleted);

            //除了管理员外，其余人只能对自己的车辆数据下单(拥有查看个人车辆所有的角色时可以对所有个人跟退网车辆数据进行下单)
            if (filters.UserId.IsNotBlank() && !filters.IsSuperAdminFlag)
            {
                query = query.Where(x => (filters.IsPrivateCarFlag && (x.CarType == "个人车辆" || x.UseState == "退网")) || filters.UserIdList.Contains(x.BelongingBusinessId));
            }
            if (filters.CostomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit));
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType.Contains(filters.CostomerType));
            }
            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.CarType.IsNotBlank() && filters.CarType != "全部")
            {
                query = query.Where(x => x.CarType.Contains(filters.CarType));
            }
            if (null != filters.CarNumArray && !filters.CarNumArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => filters.CarNumArray.Contains(x.CarNum_query) || (x.CarNum != null && filters.CarNumArray.Contains(x.CarNum)));
                CacheNoExistCarNum(filters, query);
            }
            if (null != filters.TerminalIDArray && !filters.TerminalIDArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.TerminalID != null && filters.TerminalIDArray.Contains(x.TerminalID));
            }
            if (filters.StartNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate >= filters.StartNextTimePayDate);
            }
            if (filters.EndNextTimePayDate != null)
            {
                query = query.Where(x => x.NextTimePayDate <= filters.EndNextTimePayDate);
            }
            if (filters.UseState.IsNotBlank())
            {
                query = query.Where(x => x.UseState == filters.UseState);
            }

            return query;
        }

        /// <summary>
        /// 缓存不存在的车牌号
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="queryList"></param>
        private void CacheNoExistCarNum(ExitWebTaskFiters filters, IQueryable<BasicInformationEntity> query)
        {
            string[] queryCarNumArray = query.Select(a => a.CarNum.Trim()).ToArray();
            string[] queryCarNum_queryArray = query.Select(a => a.CarNum_query.Trim()).ToArray();
            string[] carNumArray = queryCarNumArray.Union(queryCarNum_queryArray).ToArray<string>(); //剔除重复项
            string[] differenceCarNumArray = filters.CarNumArray.Except(carNumArray).ToArray();//filters.CarNumArray中有carNumArray中没有的
            var differenceCarNumArrayString = differenceCarNumArray.Join(",");
            if (string.IsNullOrEmpty(differenceCarNumArrayString))
                differenceCarNumArrayString = "空值";
            MemoryCacheEntryOptions options = new()
            {
                AbsoluteExpiration = DateTime.Now.AddSeconds(120)
            };
            _dataCacheService.AddDataCache(filters.BatchQueryId, differenceCarNumArrayString, options);
        }


        /// <summary>
        /// 查询过滤（对退网任务数据进行查询过滤）
        /// </summary>
        /// <param name="filters">查询条件</param>
        /// <returns></returns>
        private async Task<List<ExitWebTaskEntity>> QueryFilterData(ExitWebTaskFiters filters)
        {
            var query = _context.ExitWebTask.Where(x => !x.IsDeleted);

            if (filters.IsHandlePage)
            {
                //处理页面过滤掉退回数据
                query = query.Where(x => x.HandleState != "退回");
            }
            if (filters.CostomerType.IsNotBlank())
            {
                query = query.Where(x => x.CostomerType.Contains(filters.CostomerType));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID.Contains(filters.TerminalID));
            }
            if (filters.HandleState.IsNotBlank() && filters.HandleState != "全部")
            {
                query = query.Where(x => x.HandleState.Contains(filters.HandleState));
            }else if (filters.HandleState != "全部"){
                query = query.Where(x => x.HandleState == "待处理");
            }
            if (filters.StartCreateDateTime != null)
            {
                query = query.Where(x => x.CreateDateTime >= filters.StartCreateDateTime);
            }
            if (filters.EndCreateDateTime != null)
            {
                query = query.Where(x => x.CreateDateTime <= filters.EndCreateDateTime);
            }
            if (filters.BatchPlaceOrderId.IsNotBlank())
            {
                query = query.Where(x => x.BatchPlaceOrderId == filters.BatchPlaceOrderId);
            }
            if (filters.TaskType.IsNotBlank())
            {
                query = query.Where(x => x.TaskType == filters.TaskType);
            }
            if (filters.BelongingBusinessId.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusinessId == filters.BelongingBusinessId);
            }
            if (filters.CreatorId.IsNotBlank())
            {
                var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.Id == filters.CreatorId);
                if (user != null)
                {
                    query = query.Where(x => x.Creator == user.RealName);
                }
            }

            var queryList = await query.ToListAsync();

            return queryList;
        }

        /// <summary>
        /// 返回选中车牌数据
        /// </summary>
        /// <param name="idArray">id数组</param>
        /// <param name="selectTaskType">选中的任务类型</param>
        /// <returns></returns>
        public async Task<string> GetCarNumDateAsync(string[] idArray, string selectTaskType)
        {
            //判断车辆是否已经下过退网单了，如已经下过则不允许重复下单
            var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.HandleState != "已处理" && x.TaskType == selectTaskType && idArray.Contains(x.BasicInformationId)).ToListAsync();
            if (queryExitWebTaskList.Count > 0)
            {
                var carNum = queryExitWebTaskList.Select(x => x.CarNum).ToArray().Join(",");
                return carNum + "错误已经存在待处理的" + selectTaskType + "单，请不要重复下单";
            }

            //没下过单就正常返回
            var basicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

            //根据不同的任务判断不同的车类型状态是否符合下单标准
            var errorList = CheckTaskTypeConditions(selectTaskType, basicInformationList);

            if (errorList.Count > 0)
            {
                return "错误" + errorList.Select(x => x.CarNum).ToArray().Join(",") + errorList[0].ErrorMessage;
            }

            var carNumArray = basicInformationList.Select(x => x.CarNum).ToArray();

            var carNumString = carNumArray.Join(",");

            return carNumString;
        }

        /// <summary>
        /// 根据不同的任务判断不同的车类型状态是否符合下单标准
        /// </summary>
        /// <param name="selectTaskType">任务类型</param>
        /// <param name="basicInformationList">基础资料</param>
        /// <returns></returns>
        private static List<(string CarNum, string ErrorMessage)> CheckTaskTypeConditions(string selectTaskType, List<BasicInformationEntity> basicInformationList)
        {
            var errorList = new List<(string CarNum, string ErrorMessage)>();

            switch (selectTaskType)
            {
                case "退网":
                case "变更车牌":
                case "变更客户名称":
                    errorList.AddRange(CheckCondition(selectTaskType, "是退网", x => x.UseState == "退网", basicInformationList));
                    break;

                case "行业车转个人车":
                    errorList.AddRange(CheckCondition(selectTaskType, "是个人车辆或者退网", x => x.CarType == "个人车辆" || x.UseState == "退网", basicInformationList));
                    break;

                case "个人车转行业车":
                    errorList.AddRange(CheckCondition(selectTaskType, "是行业车或者退网", x => x.CarType == "行业车" || x.UseState == "退网", basicInformationList));
                    break;

                case "恢复使用":
                    errorList.AddRange(CheckCondition(selectTaskType, "不是退网或者暂停或者转卖", x => x.UseState != "退网" && x.UseState != "暂停" && x.UseState != "转卖", basicInformationList));
                    break;

                case "转卖":
                    errorList.AddRange(CheckCondition(selectTaskType, "是退网或者转卖", x => x.UseState == "退网" || x.UseState == "转卖", basicInformationList));
                    break;

                case "报停":
                    errorList.AddRange(CheckCondition(selectTaskType, "是退网或者暂停", x => x.UseState == "退网" || x.UseState == "暂停", basicInformationList));
                    break;
               
                default:
                    break;
            }

            return errorList;
        }

        /// <summary>
        /// 返回不符合任务类型的车辆
        /// </summary>
        /// <param name="taskType">任务类型</param>
        /// <param name="state">车辆状态</param>
        /// <param name="condition">筛选条件</param>
        /// <param name="basicInformationList">基础资料</param>
        /// <returns></returns>
        private static List<(string CarNum, string ErrorMessage)> CheckCondition(string taskType,string state, Func<BasicInformationEntity, bool> condition, List<BasicInformationEntity> basicInformationList)
        {
            var errorList = new List<(string CarNum, string ErrorMessage)>();
            var list = basicInformationList.Where(condition).ToList();

            if (list.Count > 0)
            {
                errorList.Add(($"错误{list.Select(x => x.CarNum).ToArray().Join(",")}{state}车辆，不能下“{taskType}”任务单，请重新检查", ""));
            }

            return errorList;
        }

        /// <summary>
        /// 返回任务中如果多辆车是否存在转卖车
        /// </summary>
        /// <param name="taskType">任务类型</param>
        /// <param name="basicInformationList">基础资料</param>
        /// <returns></returns>
        private static List<(string CarNum, string ErrorMessage)> CheckConditionIsCarNumSold(string taskType, List<BasicInformationEntity> basicInformationList)
        {
            var errorList = new List<(string CarNum, string ErrorMessage)>();
            var list = basicInformationList.Where(x=>x.UseState == "转卖").ToList();

            if (list.Count > 0 && basicInformationList.Count > 1)
            {
                errorList.Add(($"错误{list.Select(x => x.CarNum).ToArray().Join(",")}是转网车辆，不能批量下“{taskType}”任务单，请重新选择单台转网车进行下单", ""));
            }

            return errorList;
        }

        /// <summary>
        /// 返回基础资料数据集合
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        public async Task<List<ExitWebTaskDto>> GetBasicInformationDataListAsync(string[] ids)
        {
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            var queryList = queryBasicInformationList.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                CarNum = x.CarNum,
                CarType = x.CarType,
                UseState = x.UseState,
                TerminalID = x.TerminalID,
                ChangeCarNum = "",
                Owners = "",
                OwnersContact = "",
            }).ToList();

            return queryList;
        }

        /// <summary>
        /// 校验基础资料是否存在行业车
        /// </summary>
        /// <param name="idArrayString">主键id数组字符串</param>
        /// <returns></returns>
        public async Task<bool> IsVerifyExistIndustryAsync(string idArrayString)
        {
            var idArray = idArrayString.Split(",");
            var qeuryList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id) && x.CarType == "行业车").ToListAsync();

            return qeuryList.Any();
        }

        /// <summary>
        /// 校验基础资料是否存在转网车
        /// </summary>
        /// <param name="idArrayString">主键id数组字符串</param>
        /// <returns></returns>
        public async Task<bool> IsVerifyExistIsSoldAsync(string idArrayString)
        {
            var idArray = idArrayString.Split(",");
            var qeuryList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id) && x.UseState == "转卖").ToListAsync();

            return qeuryList.Any();
        }

        /// <summary>
        /// 存储退网，报停，转卖任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddExitTaskAsync(string[] ids, string remarks, string selectTaskType, string userName)
        {
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            var batchPlaceOrderId = Guid.NewGuid().ToString("N");
            var updateTime = DateTime.Now;
            var batchId = Guid.NewGuid().ToString("N");

            foreach (var item in query)
            {
                if(selectTaskType == "转卖")
                {
                    item.Updater = userName;
                    item.UpdateTime = updateTime;
                    item.Remarks = "【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + userName + "下单了" + selectTaskType + "任务，系统自动更新了数据，将使用状态由" + item.UseState + "更改为" + selectTaskType + "】" + "\n" + item.Remarks;
                    item.UseState = selectTaskType;
                }
                var exitWebTaskEntity = GetExitWebTaskEntity(item, batchPlaceOrderId, remarks, null, null, null, null, null, userName, selectTaskType);

                exitWebTaskEntityList.Add(exitWebTaskEntity);
            }

            await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag && selectTaskType != "转卖")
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
                                .Replace("{TaskType}", selectTaskType)
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", query.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", selectTaskType, message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储转卖任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="selectTaskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddCarNumSoldTaskAsync(string[] ids, string remarks, string selectTaskType, string userName)
        {
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            var batchPlaceOrderId = Guid.NewGuid().ToString("N");

            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {

                foreach (var item in query)
                {
                    var exitWebTaskEntity = GetExitWebTaskEntity(item, batchPlaceOrderId, remarks, null, null, null, null, null, userName, selectTaskType);

                    exitWebTaskEntityList.Add(exitWebTaskEntity);
                }

                await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            if (boolFlag)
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
                                .Replace("{TaskType}", selectTaskType)
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", query.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", selectTaskType, message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储恢复使用任务数据
        /// </summary>
        /// <param name="exitWebTaskDtoList">变更的车辆数据</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddRecoverUseConfirmAsync(List<ExitWebTaskDto> exitWebTaskDtoList, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string userName)
        {
            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            if (exitWebTaskDtoList.Count > 0)
            {
                var idArray = exitWebTaskDtoList.Select(x => x.Id).ToArray();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();
                var batchPlaceOrderId = Guid.NewGuid().ToString("N");

                foreach (var item in exitWebTaskDtoList)
                {
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.Id);
                    if (queryBasicInformation != null)
                    {
                        var exitWebTaskEntity = GetExitWebTaskEntity(queryBasicInformation, batchPlaceOrderId, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, item.ChangeCarNum, changeCarType, userName, "恢复使用");
                        exitWebTaskEntity.Owners = item.Owners;
                        exitWebTaskEntity.OwnersContact = item.OwnersContact;
                        exitWebTaskEntityList.Add(exitWebTaskEntity);
                    }
                }
            }
            if (exitWebTaskEntityList.Count > 0)
                await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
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
                                .Replace("{TaskType}", "恢复使用")
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", exitWebTaskDtoList.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", "恢复使用", message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储变更车牌任务数据
        /// </summary>
        /// <param name="exitWebTaskDtoList">变更的车辆数据</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddChangeCarNumTaskAsync(List<ExitWebTaskDto> exitWebTaskDtoList, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string userName)
        {
            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            if (exitWebTaskDtoList.Count > 0)
            {
                var idArray = exitWebTaskDtoList.Select(x => x.Id).ToArray();
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && idArray.Contains(x.Id)).ToListAsync();

                var batchPlaceOrderId = Guid.NewGuid().ToString("N");

                foreach (var item in exitWebTaskDtoList)
                {
                    var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == item.Id);

                    if (queryBasicInformation != null)
                    {
                        var exitWebTaskEntity = GetExitWebTaskEntity(queryBasicInformation, batchPlaceOrderId, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, item.ChangeCarNum, changeCarType, userName, "变更车牌");

                        exitWebTaskEntityList.Add(exitWebTaskEntity);
                    }
                }
            }

            if (exitWebTaskEntityList.Count > 0)
                await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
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
                                .Replace("{TaskType}", "变更车牌")
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", exitWebTaskDtoList.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", "变更车牌", message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储变更客户名称任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarType">变更后的车辆类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddChangeCustomerTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarType, string userName)
        {
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            var batchPlaceOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in query)
            {
                var exitWebTaskEntity = GetExitWebTaskEntity(item, batchPlaceOrderId, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, null, changeCarType, userName, "变更客户名称");

                exitWebTaskEntityList.Add(exitWebTaskEntity);
            }

            await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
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
                                .Replace("{TaskType}", "变更客户名称")
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", query.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", "变更客户名称", message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储个人转行业任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddPrivateShiftIndustryTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string userName)
        {
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            var batchPlaceOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in query)
            {
                var exitWebTaskEntity = GetExitWebTaskEntity(item, batchPlaceOrderId, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, null, "行业车", userName, "个人车转行业车");

                exitWebTaskEntityList.Add(exitWebTaskEntity);
            }

            await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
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
                                .Replace("{TaskType}", "个人车转行业车")
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", query.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", "个人车转行业车", message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 存储行业车转个人车任务数据
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> AddIndustryShiftPrivateTaskAsync(string[] ids, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string userName)
        {
            var query = await _context.BasicInformation.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            List<ExitWebTaskEntity> exitWebTaskEntityList = new();

            var batchPlaceOrderId = Guid.NewGuid().ToString("N");

            foreach (var item in query)
            {
                var exitWebTaskEntity = GetExitWebTaskEntity(item, batchPlaceOrderId, remarks, changeBelongingBusiness, changeBelongingBusinessId, changeCostomerUnit, null, "个人车辆", userName, "行业车转个人车");

                exitWebTaskEntityList.Add(exitWebTaskEntity);
            }

            await _context.ExitWebTask.AddRangeAsync(exitWebTaskEntityList);

            var boolFlag = await _context.SaveChangesAsync() > 0;

            if (boolFlag)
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
                                .Replace("{TaskType}", "行业车转个人车")
                                .Replace("{Bussiness}", userName ?? "")
                                .Replace("{CarSum}", query.Count.ToString() ?? "");
                    // 根据任务类型配置的角色发送通知
                    await _notificationConfigService.SendNotificationByTaskTypeAsync("ExitWebTaskAdd", "ChangeTask", "行业车转个人车", message ?? "");
                }
            }

            return boolFlag;
        }

        /// <summary>
        /// 返回ExitWebTaskEntity实体
        /// </summary>
        /// <param name="item">基础资料</param>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <param name="remarks">备注</param>
        /// <param name="changeBelongingBusiness">变更后的所属业务员</param>
        /// <param name="changeBelongingBusinessId">变更后的所属业务员id</param>
        /// <param name="changeCostomerUnit">变更后的客户名称</param>
        /// <param name="changeCarNum">变更后的车牌号</param>
        /// <param name="changeCarType">变更后的车类型</param>
        /// <param name="userName">操作人</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        private static ExitWebTaskEntity GetExitWebTaskEntity(BasicInformationEntity item, string batchPlaceOrderId, string remarks, string changeBelongingBusiness, string changeBelongingBusinessId, string changeCostomerUnit, string changeCarNum, string changeCarType, string userName, string taskType)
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
            exitWebTaskEntity.HandleState = "待处理";
            exitWebTaskEntity.ExitWebUpdateMoneyState = "无需处理";
            exitWebTaskEntity.DataSource = DataSourceType.PC;

            //转卖车辆任务不需要客服处理
            if(taskType == "转卖")
            {
                exitWebTaskEntity.HandleState = "已处理";
            }

            return exitWebTaskEntity;
        }

        /// <summary>
        /// 删除退网任务数据
        /// </summary>
        /// <param name="batchPlaceOrderId">批量下单id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteExitTaskAsync(string batchPlaceOrderId, string userName)
        {
            var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.BatchPlaceOrderId == batchPlaceOrderId).ToListAsync();

            var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.HandleState == "已处理");
            if (queryExitWebTask != null)
            {
                return false;
            }

            foreach (var item in queryExitWebTaskList)
            {
                item.Updater = userName;
                item.IsDeleted = true;
                item.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="filter">查询条件</param>
        public async Task<string> ImportExcelAsync(ExitWebTaskFiters filter)
        {
            try
            {
                var queryExitWebTaskList = await QueryFilterData(filter);

                if (filter.CostomerUnit.IsNotBlank())
                {
                    var batchPlaceOrderIdList = queryExitWebTaskList.Where(x => x.CostomerUnit.Contains(filter.CostomerUnit)).Select(x=>x.BatchPlaceOrderId).ToList();
                    queryExitWebTaskList = queryExitWebTaskList.Where(x => batchPlaceOrderIdList.Contains(x.BatchPlaceOrderId)).ToList();
                }

                var exitWebTaskEntityList = queryExitWebTaskList.OrderByDescending(x => x.CreateDateTime).OrderBy(x=>x.BatchPlaceOrderId).ToList();
                var basicInformationIdList = exitWebTaskEntityList.Select(x => x.BasicInformationId).ToList();
                var basicInformationList = await _context.BasicInformation.Where(x => basicInformationIdList.Contains(x.Id)).ToListAsync();

                if (exitWebTaskEntityList.Count > 0)
                {
                    //添加Excel列头
                    DataTable dt = new();
                    dt.Columns.Add("处理状态", typeof(string));
                    dt.Columns.Add("任务类型", typeof(string));
                    dt.Columns.Add("备注", typeof(string));
                    dt.Columns.Add("原客户名称", typeof(string));
                    dt.Columns.Add("变更后的客户名称", typeof(string));
                    dt.Columns.Add("原车牌号", typeof(string));
                    dt.Columns.Add("变更后的车牌号", typeof(string));
                    dt.Columns.Add("车载号", typeof(string));
                    dt.Columns.Add("原车类型", typeof(string));
                    dt.Columns.Add("变更后车类型", typeof(string));
                    dt.Columns.Add("原所属业务员", typeof(string));
                    dt.Columns.Add("变更后的所属业务员", typeof(string));
                    dt.Columns.Add("下单人", typeof(string));
                    dt.Columns.Add("下单时间", typeof(string));
                    dt.Columns.Add("下次缴费时间", typeof(string));
                    dt.Columns.Add("使用状态", typeof(string));
                    foreach (var ve in exitWebTaskEntityList)
                    {
                        var basicInformation = basicInformationList.FirstOrDefault(x => x.Id == ve.BasicInformationId);

                        //添加Excel值
                        DataRow row = dt.NewRow();
                        row["处理状态"] = ve.HandleState;
                        row["任务类型"] = ve.TaskType;
                        row["备注"] = ve.Remarks;
                        row["原客户名称"] = ve.CostomerUnit;
                        row["变更后的客户名称"] = ve.ChangeCostomerUnit;
                        row["原车牌号"] = ve.CarNum;
                        row["变更后的车牌号"] = ve.ChangeCarNum;
                        row["车载号"] = ve.TerminalID;
                        row["原车类型"] = ve.CarType;
                        row["变更后车类型"] = ve.ChangeCarType;
                        row["原所属业务员"] = ve.BelongingBusiness;
                        row["变更后的所属业务员"] = ve.ChangeBelongingBusiness;
                        row["下单人"] = ve.Creator;
                        row["下单时间"] = ve.CreateDateTime.ToString("yyyy-MM-dd");
                        row["下次缴费时间"] = basicInformation.NextTimePayDate?.ToString("yyyy-MM-dd");
                        row["使用状态"] = basicInformation.UseState;
                        dt.Rows.Add(row);
                    }
                    var fileName = "变更任务";

                    var guid = Guid.NewGuid().ToString("N");
                    var path = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + "wwwroot" + Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";
                    var getpath = Path.DirectorySeparatorChar + "UploadFile" + Path.DirectorySeparatorChar + fileName + "-" + guid + ".xls";

                    var sheetName = fileName;

                    FileInfo file = new(path);
                    if (file.Exists)
                    {
                        file.Delete();
                        file = new FileInfo(path);
                    }

                    var flag = EPPlusExcelExportHelper.ExportExcel(dt, file, "", sheetName, false, null);

                    if (flag)
                    {
                        return "导出成功" + getpath;
                    }
                    else
                    {
                        return "导出失败";
                    }
                }
                else
                {
                    return "要导的数据为空";
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("UploadFiles Exception: " + ex.Message);
                return "导出失败" + ex.ToString();
            }
        }

        /// <summary>
        /// 校验续费证明数据
        /// </summary>
        /// <param name="batchPlaceOrderId">任务批量id</param>
        /// <param name="taskType">任务类型</param>
        /// <returns></returns>
        public async Task<StatusDto> IsVerifyExitWebTaskAsync(string batchPlaceOrderId, string taskType)
        {
            StatusDto dto = new();
            var queryList = await _context.ExitWebTask.Where(x =>!x.IsDeleted && x.HandleState == "已处理" && x.TaskType == taskType && x.BatchPlaceOrderId == batchPlaceOrderId).ToListAsync();

            if(queryList.Count > 0)
            {
                var carNumStr = queryList.Select(x => x.CarNum).ToArray().Join(",");
                dto.Success = false;
                dto.Message = carNumStr + "已处理，不能再退回任务";
            }
            else
            {
                dto.Success = true;
            }

            return dto;
        }

        /// <summary>
        /// 退回操作说明
        /// </summary>
        /// <param name="batchPlaceOrderId">任务批量id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="handleRemarks">退回说明</param>
        /// <param name="updater">操作人</param>
        /// <param name="updaterId">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BouncedExplainAsync(string batchPlaceOrderId, string taskType, string handleRemarks, string updater, string updaterId)
        {
            var queryList = await _context.ExitWebTask.Where(x => !x.IsDeleted && x.BatchPlaceOrderId == batchPlaceOrderId && x.TaskType == taskType).ToListAsync();

            foreach(var item in queryList)
            {
                item.HandleName = updater;
                item.HandleNameId = updaterId;
                item.HandleTime = DateTime.Now;
                item.HandleState = "退回";
                item.HandleRemarks = updater + DateTime.Now + "操作退回\n退回原因:" + handleRemarks;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 任务处理操作页面数据
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ExitWebTaskDto>> ExitWebTaskDetailsHandleDataAsync(ExitWebTaskFiters filters)
        {
            var queryExitWebTaskEntityList = await QueryFilterData(filters);

            if (filters.CostomerUnit.IsNotBlank())
            {
                queryExitWebTaskEntityList = queryExitWebTaskEntityList.Where(x => x.CostomerUnit.Contains(filters.CostomerUnit)).ToList();
            }
            if (filters.CarNum.IsNotBlank())
            {
                queryExitWebTaskEntityList = queryExitWebTaskEntityList.Where(x => x.CarNum.Contains(filters.CarNum) || (x.ChangeCarNum != null && x.ChangeCarNum.Contains(filters.CarNum))).ToList();
            }

            if (filters.sidx.IsNotBlank() && filters.sidx != "carSum")
            {
                if (filters.sord.Equals("asc"))
                {
                    queryExitWebTaskEntityList = queryExitWebTaskEntityList.OrderBy(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
                else
                {
                    queryExitWebTaskEntityList = queryExitWebTaskEntityList.OrderByDescending(x => ToolUtil.GetPropertyValue(x, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx.Substring(1))).ToList();
                }
            }
            else
            {
                queryExitWebTaskEntityList = queryExitWebTaskEntityList.OrderByDescending(x => x.CarNum).ToList();
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryExitWebTaskEntityList.Select(x => new ExitWebTaskDto
            {
                Id = x.Id,
                CostomerUnit = x.CostomerUnit,
                CostomerType = x.CostomerType,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                CarType = x.CarType,
                ChangeCarType = x.ChangeCarType,
                HandleState = x.HandleState,
                TaskType = x.TaskType,
                BasicInformationId = x.BasicInformationId,
                BelongingBusiness = x.BelongingBusiness,
                BelongingBusinessId = x.BelongingBusinessId,
                ChangeBelongingBusiness = x.ChangeBelongingBusiness,
                ChangeBelongingBusinessId = x.ChangeBelongingBusinessId,
                ChangeCarNum = x.ChangeCarNum,
                ChangeCostomerUnit = x.ChangeCostomerUnit,
                OwnersContact = x.OwnersContact,
                Owners = x.Owners,
            }).Skip(skip).Take(filters.rows).ToList();

            //查询出分页后的数据id，这样查询退网任务数据就会跟分页数量一致，在查询所需数据时只需要在少量数据中寻找，达到提升加载速度的作用
            var basicInformationIdArray = queryList.Select(x => x.BasicInformationId).ToArray();
            var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && basicInformationIdArray.Contains(x.Id)).ToListAsync();

            foreach (var item in queryList)
            {
                var queryExitWebTask = queryBasicInformationList.FirstOrDefault(x => x.Id == item.BasicInformationId);
                if (queryExitWebTask != null) {
                    item.UseState = queryExitWebTask.UseState;
                }
            }

            return new PagedResult<ExitWebTaskDto>
            {
                rows = queryList.ToList(),
                records = queryExitWebTaskEntityList.Count,
                page = filters.page,
                pagesize = filters.rows,
            };
        }

        /// <summary>
        /// 查询所选批量处理的车辆中是否有已处理的车
        /// </summary>
        /// <param name="ids">所选主键id</param>
        /// <returns></returns>
        public async Task<bool> IsHandleExitWebTaskAsync(string[] ids)
        {
            var isBool = false;

            var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

            var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.HandleState == "已处理");

            if (queryExitWebTask == null)
            {
                isBool = true;
            }

            return isBool;
        }

        /// <summary>
        /// 批量处理退网任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleExitWebTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    UpdateBasicInformation(null, item, null, true, "退网", batchId, "退网", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    UpdateInstallAccount(null, item, null, true, "退网", batchId, "退网", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理报停任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleTimeOutTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();
                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }
                foreach (var item in queryBasicInformationList)
                {
                    UpdateBasicInformation(null, item, null, true, "暂停", batchId, "暂停", loginName, userName, updateTime);
                }
                foreach (var item in queryInstallAccountList)
                {
                    UpdateInstallAccount(null, item, null, true, "暂停", batchId, "暂停", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理恢复使用任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleRecoverUseTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();
                var queryChangeCostomerUnitArray = queryExitWebTaskList.Select(x => x.ChangeCostomerUnit).ToList();

                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && queryChangeCostomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();
                
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.Id);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateBasicInformation(queryExitWebTask, item, queryCustomerArchives, true, "在网", batchId, "恢复使用", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.BasicInformationId);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateInstallAccount(queryExitWebTask, item, queryCustomerArchives, true, "在网", batchId, "恢复使用", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理变更车牌任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleChangeCarNumTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();
                var queryChangeCostomerUnitArray = queryExitWebTaskList.Select(x => x.ChangeCostomerUnit).ToList();

                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && queryChangeCostomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();
                
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.Id);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateBasicInformation(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, "变更车牌", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.BasicInformationId);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateInstallAccount(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, "变更车牌", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理变更客户名称任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleChangeCustomerTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();
                var queryChangeCostomerUnitArray = queryExitWebTaskList.Select(x => x.ChangeCostomerUnit).ToList();

                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && queryChangeCostomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();
                
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.Id);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateBasicInformation(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, " 变更客户名称", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.BasicInformationId);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateInstallAccount(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, "变更客户名称", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理个人车转行业车任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandlePrivateShiftIndustryTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();
                var queryChangeCostomerUnitArray = queryExitWebTaskList.Select(x => x.ChangeCostomerUnit).ToList();
               
                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && queryChangeCostomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.Id);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateBasicInformation(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.BasicInformationId);
                    var queryCustomerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                    UpdateInstallAccount(queryExitWebTask, item, queryCustomerArchives, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量处理行业车转个人车任务操作
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> BatchHandleIndustryShiftPrivateTaskOperateAsync(string[] ids, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id)).ToListAsync();

                var queryBasicInformationIdArray = queryExitWebTaskList.Select(x => x.BasicInformationId).ToList();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.Id)).ToListAsync();

                var queryInstallAccountList = await _context.InstallAccount.Where(x => !x.IsDeleted && queryBasicInformationIdArray.Contains(x.BasicInformationId)).ToListAsync();

                foreach (var item in queryExitWebTaskList)
                {
                    UpdateExitWebTask(item, loginName, userName, userid, updateTime);
                }

                foreach (var item in queryBasicInformationList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.Id);

                    UpdateBasicInformation(queryExitWebTask, item, null, false, null, batchId, "行业车转个人车", loginName, userName, updateTime);
                }

                foreach (var item in queryInstallAccountList)
                {
                    var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.BasicInformationId == item.BasicInformationId);

                    UpdateInstallAccount(queryExitWebTask, item, null, false, null, batchId, "行业车转个人车", loginName, userName, updateTime);
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量将客户转为意向客户
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> BatchCustomerTransferIntentionAsync(string[] ids, string taskType, string userName)
        {
            var boolFlag = false;
            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntities = new();

            using (var transaction = _context.Database.BeginTransaction())
            {
                var queryExitWebTaskList = await _context.ExitWebTask.Where(x => !x.IsDeleted && ids.Contains(x.Id) && (x.CarType == "行业车" || x.ChangeCarType == "行业车")).ToListAsync();
                var costomerUnitArray = queryExitWebTaskList
                                        .Where(x => x.CostomerUnit != null || x.ChangeCostomerUnit != null)
                                        .SelectMany(x => new[] { x.CostomerUnit, x.ChangeCostomerUnit })
                                        .Where(unit => unit != null)
                                        .Distinct()
                                        .ToArray();

                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && costomerUnitArray.Contains(x.CostomerUnit) && x.CarType == "行业车" && x.CostomerType != "代办客户" && x.CostomerType != "渠道客户" && x.UseState != "退网").ToListAsync();

                var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerType != "代办客户" && x.CustomerType != "渠道客户" && costomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();
                var customerArchivesIdList = queryCustomerArchivesList.Select(x => x.Id).ToList();
                var queryCustomerArchivesChangeContentList =await _context.CustomerArchivesChangeContent.OrderByDescending(x => x.IndustryTransferIntentionTime).Where(x => x.IndustryTransferIntentionTime != null && customerArchivesIdList.Contains(x.CustomerArchivesId)).ToListAsync();

                foreach (var item in costomerUnitArray)
                {
                    var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item).ToList(); //查询该客户在基础资料是否还存在未退网的车

                    if (basicInformationList.Count == 0)
                    {
                        var customerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == item);
                        //该客户底下不存在车辆并且是已合作客户，就将客户档案的客户分类由已合作客户转为意向客户
                        if (customerArchives != null && !customerArchives.IsIntention)
                        {
                            customerArchives.IsIntention = true;
                            customerArchives.Updater = userName;
                            customerArchives.UpdateTime = DateTime.Now;

                            var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，该客户下已无车辆，所以系统自动将该客户由已合作客户转为意向" + Environment.NewLine;
                            customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(customerArchives, userName, modifiedContent, true, false));
                        }
                    }
                    else
                    {
                        var customerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == item);
                        //该客户底下存在车辆并且是意向客户，就将客户档案的客户分类由意向客户转为行业客户
                        if (customerArchives != null && customerArchives.IsIntention)
                        {
                            var queryCustomerArchivesChangeContent = queryCustomerArchivesChangeContentList.FirstOrDefault(x => x.CustomerArchivesId == customerArchives.Id);
                            var queryExitWebTask = queryExitWebTaskList.FirstOrDefault(x => x.CostomerUnit == customerArchives.CustomerUnit || x.ChangeCostomerUnit == customerArchives.CustomerUnit);
                            var createDateTime = queryExitWebTask.CreateDateTime;
                            var creator = queryExitWebTask.Creator;

                            var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，该客户下有车辆恢复使用或者转入，所以系统自动将该客户由意向转为已合作客户" + Environment.NewLine;

                            //客户档案变更记录的行业转意向为空，说明该客户是新建档案并且为意向客户，需要将第一签约人跟第一签约时间填充为变更任务单的创建人跟创建时间
                            //客户档案变更记录的行业转意向不为空并且转移的时间大于六个月，说明该客户是重新签约回来，需要重新归属第一签约人跟第一签约时间
                            if (queryCustomerArchivesChangeContent == null || (queryCustomerArchivesChangeContent != null && queryCustomerArchivesChangeContent.IndustryTransferIntentionTime?.AddMonths(6) < createDateTime))
                            {
                                modifiedContent = modifiedContent + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，所以系统自动将该客户的第一签约人由" + customerArchives.FirstSigner + "更改为" + creator + Environment.NewLine;
                                modifiedContent = modifiedContent + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，所以系统自动将该客户的第一签约时间由" + customerArchives.FirstSigningTime + "更改为" + createDateTime + Environment.NewLine;

                                customerArchives.FirstSigner = creator;
                                if (creator.IsNotBlank())
                                {
                                    var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == creator);
                                    customerArchives.FirstSignerId = user != null ? user.Id : "";
                                }
                                customerArchives.FirstSigningTime = createDateTime;
                            }

                            customerArchives.IsIntention = false;
                            customerArchives.Updater = userName;
                            customerArchives.UpdateTime = DateTime.Now;

                            customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(customerArchives, userName, modifiedContent, false, true));
                        }
                    }
                }

                if (customerArchivesChangeContentEntities.Count > 0)
                {
                    await _context.CustomerArchivesChangeContent.AddRangeAsync(customerArchivesChangeContentEntities);
                }
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 批量更新退网任务修改金额状态
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <returns></returns>
        public async Task<bool> BatchUpdateExitWebUpdateMoneyStateAsync(string[] ids)
        {
            var queryExitWebTaskList = _context.ExitWebTask.Where(x => !x.IsDeleted && x.TaskType == "退网").ToList();

            var exitWebTaskList = queryExitWebTaskList.Where(x => ids.Contains(x.Id)).ToList();

            var carNumArray = exitWebTaskList.Select(x => x.CarNum).ToArray();
            var queryBasicInformationList = _context.BasicInformation.Where(x => !x.IsDeleted && carNumArray.Contains(x.CarNum) ).ToList();//查询该客户在基础资料是否还存在未退网的车

            foreach (var exitWebTask in exitWebTaskList)
            {
                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == exitWebTask.BasicInformationId);

                var queryNotExitWebBasicInformationList = queryBasicInformationList.Where(x => x.CarNum == exitWebTask.CarNum && x.UseState != "退网" && (x.InstallFee == 0 || x.ServiceFee == 0)).ToList();

                //如果基础资料还存在该车牌的其他设备数据，其他设备的金额为零，并且该退网车辆的服务费不为零
                //需要将更改金额状态变更为待处理，需要人工更改其他数据的金额
                if (queryNotExitWebBasicInformationList.Count != 0 && queryBasicInformation != null && queryBasicInformation.ServiceFee != 0)
                {
                    //还需要查询其他设备数据是否下了退网任务单待处理
                    //避免一辆车三个设备同时退网三个设备，然后生成两条更改金额待处理的数据。
                    var basicInformationIdArray = queryNotExitWebBasicInformationList.Select(x => x.Id).ToArray();
                    var list = queryExitWebTaskList.Where(x => x.HandleState == "待处理" && basicInformationIdArray.Contains(x.BasicInformationId)).ToList();
                    if (list.Count != basicInformationIdArray.Length)
                    {
                        exitWebTask.ExitWebUpdateMoneyState = "待处理";
                    }
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 创建客户档案变更记录实体数据
        /// </summary>
        /// <param name="customerArchives"></param>
        /// <param name="creator"></param>
        /// <param name="modifiedContent"></param>
        /// <param name="industryTransferIntention"></param>
        /// <param name="intentionTransferIndustry"></param>
        /// <returns></returns>
        private static CustomerArchivesChangeContentEntity CreateCustomerArchivesChangeContentEntity(CustomerArchivesEntity customerArchives, string creator, string modifiedContent, bool industryTransferIntention, bool intentionTransferIndustry)
        {
            CustomerArchivesChangeContentEntity customerArchivesChangeContentEntity = new()
            {
                Id = Guid.NewGuid().ToString("N"),
                Creator = creator,
                CreateDateTime = DateTime.Now,
                CustomerArchivesId = customerArchives.Id,
                BelongingBusiness = customerArchives.BelongingBusiness,
                BelongingBusinessId = customerArchives.BelongingBusinessId,
                ModifiedContent = modifiedContent,
            };

            if (industryTransferIntention)
            {
                customerArchivesChangeContentEntity.IndustryTransferIntentionTime = DateTime.Now;
            }

            if (intentionTransferIndustry)
            {
                customerArchivesChangeContentEntity.IntentionTransferIndustryTime = DateTime.Now;
            }

            return customerArchivesChangeContentEntity;
        }

        /// <summary>
        /// 处理退网任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleExitWebTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(null, queryBasicInformation, null, true, "退网", batchId, "退网", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(null, queryInstallAccount, null, true, "退网", batchId, "退网", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理报停任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleTimeOutTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(null, queryBasicInformation, null, true, "暂停", batchId, "暂停", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(null, queryInstallAccount, null, true, "暂停", batchId, "暂停", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理恢复使用任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleRecoverUseTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);
                
                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(queryExitWebTask, queryBasicInformation, queryCustomerArchives, true, "在网", batchId, "恢复使用", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(queryExitWebTask, queryInstallAccount, queryCustomerArchives, true, "在网", batchId, "恢复使用", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理变更车牌任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleChangeCarNumTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(queryExitWebTask, queryBasicInformation, queryCustomerArchives, false, null, batchId, "变更车牌", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(queryExitWebTask, queryInstallAccount, queryCustomerArchives, false, null, batchId, "变更车牌", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理变更客户名称任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleChangeCustomerTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(queryExitWebTask, queryBasicInformation, queryCustomerArchives, false, null, batchId, "变更客户名称", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(queryExitWebTask, queryInstallAccount, queryCustomerArchives, false, null, batchId, "变更客户名称", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理个人车转行业车任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandlePrivateShiftIndustryTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryCustomerArchives = await _context.CustomerArchives.FirstOrDefaultAsync(x => !x.IsDeleted && x.CustomerUnit == queryExitWebTask.ChangeCostomerUnit);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(queryExitWebTask, queryBasicInformation, queryCustomerArchives, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(queryExitWebTask, queryInstallAccount, queryCustomerArchives, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 处理行业车转个人车任务操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userid">操作人id</param>
        /// <returns></returns>
        public async Task<bool> HandleIndustryShiftPrivateTaskOperateAsync(string id, string userid)
        {
            var boolFlag = false;

            using (var transaction = _context.Database.BeginTransaction())
            {
                var batchId = Guid.NewGuid().ToString("N");

                var queryUsers = await _context.Users.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == userid);
                var userName = queryUsers.RealName;
                var loginName = queryUsers.LoginName;
                var updateTime = DateTime.Now;

                var queryExitWebTask = await _context.ExitWebTask.FirstOrDefaultAsync(x => !x.IsDeleted && id == x.Id);
                UpdateExitWebTask(queryExitWebTask, loginName, userName, userid, updateTime);

                var queryBasicInformation = await _context.BasicInformation.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.Id);
                UpdateBasicInformation(queryExitWebTask, queryBasicInformation, null, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);

                var queryInstallAccount = await _context.InstallAccount.FirstOrDefaultAsync(x => !x.IsDeleted && queryExitWebTask.BasicInformationId == x.BasicInformationId);
                UpdateInstallAccount(queryExitWebTask, queryInstallAccount, null, false, null, batchId, "个人车转行业车", loginName, userName, updateTime);

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 将客户转为意向客户
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> CustomerTransferIntentionAsync(string id, string taskType, string userName)
        {
            var boolFlag = false;
            List<CustomerArchivesChangeContentEntity> customerArchivesChangeContentEntities = new();

            using (var transaction = _context.Database.BeginTransaction())
            {
                var exitWebTask = _context.ExitWebTask.FirstOrDefault(x => !x.IsDeleted && id == x.Id && (x.CarType == "行业车" || x.ChangeCarType == "行业车"));
                if (exitWebTask != null) {

                    List<string> costomerUnitList = new List<string> { exitWebTask.CostomerUnit };
                    if (exitWebTask.ChangeCostomerUnit.IsNotBlank())
                    {
                        costomerUnitList.Add(exitWebTask.ChangeCostomerUnit);
                    }
                    string[] costomerUnitArray = costomerUnitList.ToArray();

                    var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && costomerUnitArray.Contains(x.CostomerUnit) && x.CarType == "行业车" && x.CostomerType != "代办客户" && x.CostomerType != "渠道客户" && x.UseState != "退网").ToListAsync();//查询该客户在基础资料是否还存在未退网的车
                    var queryCustomerArchivesList = await _context.CustomerArchives.Where(x => !x.IsDeleted && x.CustomerType != "代办客户" && x.CustomerType != "渠道客户" && costomerUnitArray.Contains(x.CustomerUnit)).ToListAsync();
                    var customerArchivesIdList = queryCustomerArchivesList.Select(x => x.Id).ToList();
                    var queryCustomerArchivesChangeContentList = await _context.CustomerArchivesChangeContent.OrderByDescending(x => x.IndustryTransferIntentionTime).Where(x => x.IndustryTransferIntentionTime != null && customerArchivesIdList.Contains(x.CustomerArchivesId)).ToListAsync();

                    foreach (var item in costomerUnitArray)
                    {
                        var basicInformationList = queryBasicInformationList.Where(x => x.CostomerUnit == item).ToList(); //查询该客户在基础资料是否还存在未退网的车

                        if (basicInformationList.Count == 0)
                        {
                            var customerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == item);
                            //该客户底下不存在车辆并且是已合作客户，就将客户档案的客户分类由已合作客户转为意向客户
                            if (customerArchives != null && !customerArchives.IsIntention)
                            {
                                customerArchives.IsIntention = true;
                                customerArchives.Updater = userName;
                                customerArchives.UpdateTime = DateTime.Now;

                                var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，该客户下已无车辆，所以系统自动将该客户由已合作客户转为意向" + Environment.NewLine;
                                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(customerArchives, userName, modifiedContent, true, false));
                            }
                        }
                        else
                        {
                            var customerArchives = queryCustomerArchivesList.FirstOrDefault(x => x.CustomerUnit == item);
                            //该客户底下存在车辆并且是意向客户，就将客户档案的客户分类由意向客户转为行业客户
                            if (customerArchives != null && customerArchives.IsIntention)
                            {
                                var queryCustomerArchivesChangeContent = queryCustomerArchivesChangeContentList.FirstOrDefault(x => x.CustomerArchivesId == customerArchives.Id);
                                var createDateTime = exitWebTask.CreateDateTime;
                                var creator = exitWebTask.Creator;

                                var modifiedContent = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，该客户下有车辆恢复使用或者转入，所以系统自动将该客户由意向转为已合作客户" + Environment.NewLine;
                               
                                //客户档案变更记录的行业转意向为空，说明该客户是新建档案并且为意向客户，需要将第一签约人跟第一签约时间填充为变更任务单的创建人跟创建时间
                                //客户档案变更记录的行业转意向不为空并且转移的时间大于六个月，说明该客户是重新签约回来，需要重新归属第一签约人跟第一签约时间
                                if (queryCustomerArchivesChangeContent == null || (queryCustomerArchivesChangeContent != null && queryCustomerArchivesChangeContent.IndustryTransferIntentionTime?.AddMonths(6) < createDateTime))
                                {
                                    modifiedContent = modifiedContent + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，所以系统自动将该客户的第一签约人由" + customerArchives.FirstSigner + "更改为" + creator + Environment.NewLine;
                                    modifiedContent = modifiedContent + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " 处理" + taskType + "任务，所以系统自动将该客户的第一签约时间由" + customerArchives.FirstSigningTime + "更改为" + createDateTime + Environment.NewLine;

                                    customerArchives.FirstSigner = creator;
                                    if (creator.IsNotBlank())
                                    {
                                        var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.RealName == creator);
                                        customerArchives.FirstSignerId = user != null ? user.Id : "";
                                    }
                                    customerArchives.FirstSigningTime = createDateTime;
                                }

                                customerArchives.IsIntention = false;
                                customerArchives.Updater = userName;
                                customerArchives.UpdateTime = DateTime.Now;

                                customerArchivesChangeContentEntities.Add(CreateCustomerArchivesChangeContentEntity(customerArchives, userName, modifiedContent, false, true));
                            }
                        }
                    }

                    if (customerArchivesChangeContentEntities.Count > 0)
                    {
                        await _context.CustomerArchivesChangeContent.AddRangeAsync(customerArchivesChangeContentEntities);
                    }
                }

                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }

            return boolFlag;
        }

        /// <summary>
        /// 更新退网任务修改金额状态
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<bool> UpdateExitWebUpdateMoneyStateAsync(string id)
        {
            var exitWebTask = _context.ExitWebTask.FirstOrDefault(x => !x.IsDeleted && id == x.Id);
            if (exitWebTask != null)
            {
                var queryBasicInformationList = await _context.BasicInformation.Where(x => !x.IsDeleted && exitWebTask.CarNum == x.CarNum).ToListAsync();//查询该客户在基础资料是否还存在未退网的车

                var queryBasicInformation = queryBasicInformationList.FirstOrDefault(x => x.Id == exitWebTask.BasicInformationId);

                var queryNotExitWebBasicInformationList = queryBasicInformationList.Where(x => x.UseState != "退网" && (x.InstallFee == 0 || x.ServiceFee == 0)).ToList();

                //如果基础资料还存在该车牌的其他设备数据，并且该退网车辆的服务费不为零
                //需要将更改金额状态变更为待处理，需要人工更改其他数据的金额
                if (queryNotExitWebBasicInformationList.Count != 0 && queryBasicInformation != null && queryBasicInformation.ServiceFee != 0)
                {
                    //还需要查询其他设备数据是否下了退网任务单待处理
                    //避免一辆车三个设备同时退网三个设备，然后生成两条更改金额待处理的数据。
                    var basicInformationIdArray = queryNotExitWebBasicInformationList.Select(x => x.Id).ToArray();
                    var queryExitWebTaskList = _context.ExitWebTask.Where(x => !x.IsDeleted && x.HandleState == "待处理" && x.TaskType == "退网" && basicInformationIdArray.Contains(x.BasicInformationId)).ToList();
                    if (queryExitWebTaskList.Count != basicInformationIdArray.Length)
                    {
                        exitWebTask.ExitWebUpdateMoneyState = "待处理";
                    }
                }
            }

            return await _context.SaveChangesAsync() > 0; 
        }

        /// <summary>
        /// 更新任务表
        /// </summary>
        /// <param name="queryExitWebTask">任务数据</param>
        /// <param name="loginName">登录账号</param>
        /// <param name="userName">操作人</param>
        /// <param name="userid">操作人id</param>
        /// <param name="updateTime">操作时间</param>
        private static void UpdateExitWebTask(ExitWebTaskEntity queryExitWebTask, string loginName, string userName, string userid, DateTime updateTime)
        {
            if (queryExitWebTask != null)
            {
                queryExitWebTask.Updater = userName;
                queryExitWebTask.UpdateTime = updateTime;
                queryExitWebTask.HandleName = userName;
                queryExitWebTask.HandleNameId = userid;
                queryExitWebTask.HandleTime = updateTime;
                queryExitWebTask.HandleRemarks = "在" + updateTime + "时刻，" + loginName + "对该车辆进行了处理";
                queryExitWebTask.HandleState = "已处理";
            }
        }

        /// <summary>
        /// 更新基础资料
        /// </summary>
        /// <param name="queryExitWebTask">任务数据</param>
        /// <param name="queryBasicInformation">基础资料数据</param>
        /// <param name="queryCustomerArchives">客户档案数据</param>
        /// <param name="isChangeUseState">是否变更使用状态</param>
        /// <param name="changeUseState">变更后的使用状态</param>
        /// <param name="batchId">批量操作id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="loginName">登录账号</param>
        /// <param name="userName">操作人</param>
        /// <param name="updateTime">操作时间</param>
        private static void UpdateBasicInformation(ExitWebTaskEntity queryExitWebTask, BasicInformationEntity queryBasicInformation, CustomerArchivesEntity queryCustomerArchives, bool isChangeUseState, string changeUseState, string batchId, string taskType, string loginName, string userName, DateTime updateTime)
        {
            if (queryBasicInformation != null)
            {
                if (queryExitWebTask != null)
                {
                    //当变更后的所属业务员不为空时，说明业务员填写了需要变更所属业务员
                    if (queryExitWebTask.ChangeBelongingBusiness.IsNotBlank() && queryBasicInformation.BelongingBusiness != queryExitWebTask.ChangeBelongingBusiness)
                    {
                        queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将所属业务员由" + queryBasicInformation.BelongingBusiness + "更改为" + queryExitWebTask.ChangeBelongingBusiness + "】" + "\n" + queryBasicInformation.Remarks;
                        queryBasicInformation.BelongingBusiness = queryExitWebTask.ChangeBelongingBusiness;
                        queryBasicInformation.BelongingBusinessId = queryExitWebTask.ChangeBelongingBusinessId;
                    }

                    //当变更后的车牌不为空时，说明业务员填写了需要变更车牌号
                    if (queryExitWebTask.ChangeCarNum.IsNotBlank() && queryBasicInformation.CarNum != queryExitWebTask.ChangeCarNum)
                    {
                        queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将车牌号由" + queryBasicInformation.CarNum + "更改为" + queryExitWebTask.ChangeCarNum + "】" + "\n" + queryBasicInformation.Remarks;
                        var changeCarNum = queryExitWebTask.ChangeCarNum?.Trim();
                        queryBasicInformation.CarNum = changeCarNum;
                    }

                    //当变更后的客户名称不为空时，说明业务员填写了需要变更客户名称
                    if (queryExitWebTask.ChangeCostomerUnit.IsNotBlank() && queryBasicInformation.CostomerUnit != queryExitWebTask.ChangeCostomerUnit)
                    {
                        queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将客户名称由" + queryBasicInformation.CostomerUnit + "更改为" + queryExitWebTask.ChangeCostomerUnit + "】" + "\n" + queryBasicInformation.Remarks;
                        queryBasicInformation.CostomerUnit = queryExitWebTask.ChangeCostomerUnit;

                        if (queryCustomerArchives != null && (queryExitWebTask.CarType == "行业车" || queryExitWebTask.ChangeCarType == "行业车"))
                        {
                            if(queryCustomerArchives.FirstSigner != queryBasicInformation.FirstSigner)
                            {
                                queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将第一签约人由" + queryBasicInformation.FirstSigner + "更改为" + queryCustomerArchives.FirstSigner + "】" + "\n" + queryBasicInformation.Remarks;
                                queryBasicInformation.FirstSigner = queryCustomerArchives.FirstSigner;
                                queryBasicInformation.FirstSignerId = queryCustomerArchives.FirstSignerId;
                            }
                            if (queryCustomerArchives.FirstSigningTime != queryBasicInformation.FirstSigningTime)
                            {
                                queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将第一签约时间由" + queryBasicInformation.FirstSigningTime + "更改为" + queryCustomerArchives.FirstSigningTime + "】" + "\n" + queryBasicInformation.Remarks;
                                queryBasicInformation.FirstSigningTime = queryCustomerArchives.FirstSigningTime;
                            }
                            if (queryCustomerArchives.CustomerType != queryBasicInformation.CostomerType)
                            {
                                queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将客户类型由" + queryBasicInformation.CostomerType + "更改为" + queryCustomerArchives.CustomerType + "】" + "\n" + queryBasicInformation.Remarks;
                                queryBasicInformation.CostomerType = queryCustomerArchives.CustomerType;
                            }
                        }
                    }

                    //当变更后的车类型不为空时，说明业务员填写了需要变更车类型
                    if (queryExitWebTask.ChangeCarType.IsNotBlank() && queryBasicInformation.CarType != queryExitWebTask.ChangeCarType)
                    {
                        queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将车类型由" + queryBasicInformation.CarType + "更改为" + queryExitWebTask.ChangeCarType + "】" + "\n" + queryBasicInformation.Remarks;
                        queryBasicInformation.CarType = queryExitWebTask.ChangeCarType;
                    }

                    if (queryExitWebTask.Owners.IsNotBlank() && queryExitWebTask.OwnersContact.IsNotBlank())
                    {
                        String contactMode = queryExitWebTask.Owners + " " + queryExitWebTask.OwnersContact;
                        queryBasicInformation.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将车主联系方式由" + queryBasicInformation.ContactMode + "更改为" + contactMode + "】" + "\n" + queryBasicInformation.Remarks;
                        queryBasicInformation.ContactMode = contactMode;
                    }
                }

                queryBasicInformation.Updater = userName;
                queryBasicInformation.UpdateTime = updateTime;

                if(taskType == "退网" || taskType == "暂停")
                {
                    queryBasicInformation.UseStateDate = updateTime;
                }else if(taskType == "恢复使用")
                {
                    queryBasicInformation.UseStateDate = null;
                }

                //需要变更状态时，还需判断变更前后的状态是否不同
                //例（以在网做比喻，其他状态也会有这种情况）：会存在平台是暂停，基础资料是在网的情况，这时候就不需要将基础资料的状态更改为在网
                if (isChangeUseState && queryBasicInformation.UseState != taskType)
                {
                    queryBasicInformation.Remarks = "【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将使用状态由" + queryBasicInformation.UseState + "更改为" + changeUseState + "】" + "\n" + queryBasicInformation.Remarks;
                    queryBasicInformation.UseState = changeUseState;
                }
            }
        }

        /// <summary>
        /// 更新新装未回款数据
        /// </summary>
        /// <param name="queryExitWebTask">任务数据</param>
        /// <param name="queryInstallAccount">新装未回款数据数据</param>
        /// <param name="queryCustomerArchives">客户档案数据</param>
        /// <param name="isChangeUseState">是否变更使用状态</param>
        /// <param name="changeUseState">变更后的使用状态</param>
        /// <param name="batchId">批量操作id</param>
        /// <param name="taskType">任务类型</param>
        /// <param name="loginName">登录账号</param>
        /// <param name="userName">操作人</param>
        /// <param name="updateTime">操作时间</param>
        private static void UpdateInstallAccount(ExitWebTaskEntity queryExitWebTask, InstallAccountEntity queryInstallAccount, CustomerArchivesEntity queryCustomerArchives, bool isChangeUseState, string changeUseState, string batchId, string taskType, string loginName, string userName, DateTime updateTime)
        {
            if (queryInstallAccount != null)
            {
                if (queryExitWebTask != null)
                {
                    //当变更后的所属业务员不为空时，说明业务员填写了需要变更所属业务员
                    if (queryExitWebTask.ChangeBelongingBusiness.IsNotBlank() && queryInstallAccount.BelongingBusiness != queryExitWebTask.ChangeBelongingBusiness)
                    {
                        queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将所属业务员由" + queryInstallAccount.BelongingBusiness + "更改为" + queryExitWebTask.ChangeBelongingBusiness + "】" + "\n" + queryInstallAccount.Remarks;
                        queryInstallAccount.BelongingBusiness = queryExitWebTask.ChangeBelongingBusiness;
                        queryInstallAccount.BelongingBusinessId = queryExitWebTask.ChangeBelongingBusinessId;
                    }

                    //当变更后的车牌不为空时，说明业务员填写了需要变更车牌号
                    if (queryExitWebTask.ChangeCarNum.IsNotBlank() && queryInstallAccount.CarNum != queryExitWebTask.ChangeCarNum)
                    {
                        queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将车牌号由" + queryInstallAccount.CarNum + "更改为" + queryExitWebTask.ChangeCarNum + "】" + "\n" + queryInstallAccount.Remarks;
                        var changeCarNum = queryExitWebTask.ChangeCarNum?.Trim();
                        queryInstallAccount.CarNum = changeCarNum;
                    }

                    //当变更后的客户名称不为空时，说明业务员填写了需要变更客户名称
                    if (queryExitWebTask.ChangeCostomerUnit.IsNotBlank() && queryInstallAccount.CostomerUnit != queryExitWebTask.ChangeCostomerUnit)
                    {
                        queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将客户名称由" + queryInstallAccount.CostomerUnit + "更改为" + queryExitWebTask.ChangeCostomerUnit + "】" + "\n" + queryInstallAccount.Remarks;
                        queryInstallAccount.CostomerUnit = queryExitWebTask.ChangeCostomerUnit;

                        if (queryCustomerArchives != null && (queryExitWebTask.CarType == "行业车" || queryExitWebTask.ChangeCarType == "行业车"))
                        {
                            if (queryCustomerArchives != null && (queryExitWebTask.CarType == "行业车" || queryExitWebTask.ChangeCarType == "行业车"))
                            {
                                if (queryCustomerArchives.FirstSigner != queryInstallAccount.FirstSigner)
                                {
                                    queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将第一签约人由" + queryInstallAccount.FirstSigner + "更改为" + queryCustomerArchives.FirstSigner + "】" + "\n" + queryInstallAccount.Remarks;
                                    queryInstallAccount.FirstSigner = queryCustomerArchives.FirstSigner;
                                    queryInstallAccount.FirstSignerId = queryCustomerArchives.FirstSignerId;
                                }
                                if (queryCustomerArchives.FirstSigningTime != queryInstallAccount.FirstSigningTime)
                                {
                                    queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将第一签约时间由" + queryInstallAccount.FirstSigningTime + "更改为" + queryCustomerArchives.FirstSigningTime + "】" + "\n" + queryInstallAccount.Remarks;
                                    queryInstallAccount.FirstSigningTime = queryCustomerArchives.FirstSigningTime;
                                }
                            }
                        }
                    }

                    //当变更后的车类型不为空时，说明业务员填写了需要变更车类型
                    if (queryExitWebTask.ChangeCarType.IsNotBlank() && queryInstallAccount.CarType != queryExitWebTask.ChangeCarType)
                    {
                        queryInstallAccount.Remarks = " 【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将车类型由" + queryInstallAccount.CarType + "更改为" + queryExitWebTask.ChangeCarType + "】" + "\n" + queryInstallAccount.Remarks;
                        queryInstallAccount.CarType = queryExitWebTask.ChangeCarType;
                    }
                }

                //需要变更状态时，还需判断变更前后的状态是否不同
                //例（以在网做比喻，其他状态也会有这种情况）：会存在平台是暂停，基础资料是在网的情况，这时候就不需要将基础资料的状态更改为在网
                if (isChangeUseState && queryInstallAccount.UseState != taskType)
                {
                    queryInstallAccount.Remarks = "【本次批量操作号为：" + batchId + "；在" + updateTime + "时刻，" + loginName + "处理了" + taskType + "任务，并更新了数据，将使用状态由" + queryInstallAccount.UseState + "更改为" + changeUseState + "】" + "\n" + queryInstallAccount.Remarks;
                    queryInstallAccount.UseState = changeUseState;
                }

                queryInstallAccount.Updater = userName;
                queryInstallAccount.UpdateTime = updateTime;
            }
        }

        /// <summary>
        /// 获取客户名称
        /// </summary>
        /// <param name="typeGroupName">名称</param>
        /// <returns></returns>
        public async Task<List<TypeDto>> GetTypeListWithTypeCode(string typeGroupName)
        {

            var queryTypeGroupCodeList = _context.BasicInformation.Where(x => !x.IsDeleted && x.UseState != "退网");

            if (typeGroupName.IsNotBlank())
            {
                queryTypeGroupCodeList = queryTypeGroupCodeList.Where(x => x.CostomerUnit.Contains(typeGroupName));
            }

            var typeGroupCodeList = await queryTypeGroupCodeList.Skip(0).Take(200).Select(x => x.CostomerUnit).ToListAsync();

            var list = typeGroupCodeList.GroupBy(x => x).Select(x => x.Key).ToList();

            var typeDtoList = list
                .Select((item, index) => new TypeDto
                {
                    TypeCode = index.ToString(),
                    TypeName = item
                }).ToList();

            return typeDtoList;
        }

    }
}
