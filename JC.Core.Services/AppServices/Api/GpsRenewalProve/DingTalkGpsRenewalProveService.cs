using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.Api.GpsRenewalProve;
using JC.Core.Models;
using JC.Core.Models.Filters.Api;
using JC.Core.Models.Prove;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Api.GpsRenewalProve
{
    public class DingTalkGpsRenewalProveService : IDingTalkGpsRenewalProveService
    {
        private readonly MySQLContext _context;

        public DingTalkGpsRenewalProveService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 获取申请作废任务数量
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<string> GetInvalidatedTaskCountAsync(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.InvalidatedState == apiFilters.InvalidatedState);

            if (apiFilters.InvalidatedState == "待处理")
            {
                query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
            }
            else if (apiFilters.InvalidatedState == "已处理")
            {
                query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
            }

            var queryList = await query.ToListAsync();

            var groupByList = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.First()).ToList();

            return groupByList.Count.ToString();
        }

        /// <summary>
        /// 获取申请作废任务集合
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<PagedResult<GpsRenewalProveDto>> GetInvalidatedTaskListAsync(ApiFilters apiFilters)
        {
            var query = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.InvalidatedState == apiFilters.InvalidatedState);
            
            if (apiFilters.SearchValue.IsNotBlank())
            {
                query = query.Where(x => x.CarNum.Contains(apiFilters.SearchValue) || x.CarOwner.Contains(apiFilters.SearchValue) || x.BelongingBusiness.Contains(apiFilters.SearchValue));
            }
            if (apiFilters.InvalidatedState == "待处理")
            {
                query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
            }
            else if (apiFilters.InvalidatedState == "已处理")
            {
                query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
            }

            var queryList = await query.OrderByDescending(x => x.CreateDateTime).ToListAsync();

            var groupList = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.First()).ToList();

            var skip = Math.Max((apiFilters.page - 1) * apiFilters.rows, 0);

            var gpsRenewalProveDtoSelect = groupList.Select(x => new GpsRenewalProveDto
            {
                Id = x.Id,
                BatchInvalidatedId = x.BatchInvalidatedId,
                BelongingBusiness = x.BelongingBusiness,
                CarOwner = x.CarOwner,
                Creator = x.Creator,
            }).Skip(skip).Take(apiFilters.rows).ToList();

            foreach (var item in gpsRenewalProveDtoSelect)
            {
                var list = queryList.Where(x => x.BatchInvalidatedId == item.BatchInvalidatedId).Select(x => x.CarNum).ToList();
                item.CarSum = list.Count;
                item.CarNumString = list.Join(",");
            }

            return new PagedResult<GpsRenewalProveDto>
            {
                rows = gpsRenewalProveDtoSelect,
                records = groupList.Count,
                page = apiFilters.page,
                pagesize = apiFilters.rows,
            };
        }

        /// <summary>
        /// 获取申请作废任务详情
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<GpsRenewalProveDto> GetInvalidatedTaskDetailedAsync(ApiFilters apiFilters)
        {
            var queryList = await _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId).ToListAsync();

            var invalidatedTask = queryList.GroupBy(x => x.BatchInvalidatedId).Select(x => x.FirstOrDefault()).ToList();

            var query = (from e in invalidatedTask
                         select new GpsRenewalProveDto
                         {
                             Id = e.Id,
                             BelongingBusiness = e.BelongingBusiness,
                             Creator = e.Creator,
                             InvalidatedRemarks = e.InvalidatedRemarks
                         }).FirstOrDefault();

            var carMessageShowStr = string.Join("\n", queryList.Select((item, index) =>
            {
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n金额:{item.Money}\n服务有效期始止时间:{item.ServeValidStartDate?.ToString("yyyy-MM-dd")}—{item.ServeValidLastDate?.ToString("yyyy-MM-dd")}";
                return $"{carMessage}\n";
            }));

            query.CarMessageStr = carMessageShowStr;

            return query;
        }

        /// <summary>
        /// 同意申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> AgreeInvalidatedProveAsync(ApiFilters apiFilters)
        {
            var queryGpsRenewalProveList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId).ToList();

            var currentInvalidatedAuditId = queryGpsRenewalProveList.FirstOrDefault().CurrentInvalidatedAuditId;

            //获取父组
            var tGroupDto = (from u in _context.Users
                             join r in _context.UsersGroupRelation on u.Id equals r.UsersId
                             join t in _context.TGroup on r.GroupId equals t.Id
                             where !u.IsDeleted && !r.IsDeleted && !t.IsDeleted && u.Id == currentInvalidatedAuditId
                             select new TGroupDto
                             {
                                 Id = t.Id,
                                 ParentGroupId = t.ParentGroupId
                             }).FirstOrDefault();

            //父组不为空并且父组不是超级管理员就将流程流转到父组组长
            if(tGroupDto != null && tGroupDto.ParentGroupId.IsNotBlank() && tGroupDto.ParentGroupId != "0425f36c2758498786300e4b9fe59443")
            {
                var tGroup = _context.TGroup.FirstOrDefault(x => !x.IsDeleted && x.Id == tGroupDto.ParentGroupId);
                if (tGroup != null)
                {
                    foreach (var item in queryGpsRenewalProveList)
                    {
                        item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks; ;
                        item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                        item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                        item.CurrentInvalidatedAuditId = tGroup.TeamLeaderId;
                        item.CurrentInvalidatedAuditName = tGroup.TeamLeader;

                    }
                }
            }
            else //父组为空结束流程
            {
                foreach (var item in queryGpsRenewalProveList)
                {
                    item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks;
                    item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                    item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                    item.CurrentInvalidatedAuditId = "";
                    item.CurrentInvalidatedAuditName = "";
                    item.IsInvalidated = true;
                    item.InvalidatedState = "已处理";

                    //原本证明需要处理货运，并且财务已处理，需要还原货运时间
                    if (item.IsFreight && item.FreightHandleState == "已处理")
                    {
                        item.RevertFreightHandleState = "待处理";
                    }
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 拒绝申请作废任务
        /// </summary>
        /// <param name="apiFilters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> RefuseInvalidatedProveAsync(ApiFilters apiFilters)
        {
            var queryList = _context.GpsRenewalProve.Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId).ToList();

            foreach (var item in queryList)
            {
                item.InvalidatedState = "不同意";
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "不同意作废，原因:" + apiFilters.InvalidatedAuditRemarks + "\n" + item.InvalidatedAuditRemarks;
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
