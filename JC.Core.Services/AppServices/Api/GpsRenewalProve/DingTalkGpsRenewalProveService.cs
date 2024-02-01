using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Prove;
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
            
            //超级管理员角色可以查看所有数据
            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.InvalidatedState == "待处理")
                {
                    query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
                }
                else if (apiFilters.InvalidatedState == "已处理")
                {
                    query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
                }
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

            //超级管理员角色可以查看所有数据
            if (!apiFilters.IsSuperAdminFlag)
            {
                if (apiFilters.InvalidatedState == "待处理")
                {
                    query = query.Where(x => x.CurrentInvalidatedAuditId != null && x.CurrentInvalidatedAuditId == apiFilters.UserId);
                }
                else if (apiFilters.InvalidatedState == "已处理")
                {
                    query = query.Where(x => x.HistoryInvalidatedAuditId != null && x.HistoryInvalidatedAuditId.Contains(apiFilters.UserId));
                }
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
                var carMessage = $"序号:{index + 1}\n车牌号:{item.CarNum}\n车载号:{item.TerminalID}\n金额:{item.Money}\n服务起止时间:{item.ServeValidStartDate?.ToString("yyyy-MM-dd")}至{item.ServeValidLastDate?.ToString("yyyy-MM-dd")}";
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
            var queryGpsRenewalProveList = _context.GpsRenewalProve
                .Where(x => !x.IsDeleted && x.BatchInvalidatedId == apiFilters.BatchInvalidatedId)
                .ToList();

            if (queryGpsRenewalProveList.Any())
            {
                //获取到当前审核人id
                var currentInvalidatedAuditId = queryGpsRenewalProveList.FirstOrDefault().CurrentInvalidatedAuditId;

                //获取当前审核人id父组
                var tGroupDto = (from u in _context.Users
                                 join r in _context.UsersGroupRelation on u.Id equals r.UsersId
                                 join t in _context.TGroup on r.GroupId equals t.Id
                                 where !u.IsDeleted && !r.IsDeleted && !t.IsDeleted && u.Id == currentInvalidatedAuditId
                                 select new TGroupDto
                                 {
                                     Id = t.Id,
                                     ParentGroupId = t.ParentGroupId
                                 }).FirstOrDefault();

                //父组不为空说明还有上级部门
                //父组不为空并且父组不是超级管理员就将流程流转到父组组长
                if (tGroupDto != null && tGroupDto.ParentGroupId.IsNotBlank() && tGroupDto.ParentGroupId != "0425f36c2758498786300e4b9fe59443")
                {
                    var tGroup = _context.TGroup.FirstOrDefault(x => !x.IsDeleted && x.Id == tGroupDto.ParentGroupId);
                    if (tGroup != null)
                    {
                        //还有上级部门，需要将流程流转到上级审核
                        SendToSuperior(queryGpsRenewalProveList, tGroup);
                    }
                }
                else //父组为空结束流程
                {
                    //没有上级部门，申请作废流程结束
                    CompleteProcess(queryGpsRenewalProveList);
                }
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 还有上级部门，需要将流程流转到上级审核
        /// </summary>
        /// <param name="queryGpsRenewalProveList"></param>
        /// <param name="tGroup"></param>
        private static void SendToSuperior(List<GpsRenewalProveEntity> queryGpsRenewalProveList, TGroupEntity tGroup)
        {
            foreach (var item in queryGpsRenewalProveList)
            {
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks; ;

                //将当前审核员拼接到历史审核员上，用于后续的查询
                item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                //将上级的组长赋值给当前审核员，流程例为=》小组组长审核完->部门负责人审核
                item.CurrentInvalidatedAuditId = tGroup.TeamLeaderId;
                item.CurrentInvalidatedAuditName = tGroup.TeamLeader;
            }
        }

        /// <summary>
        /// 没有上级部门，流程结束
        /// </summary>
        /// <param name="queryGpsRenewalProveList"></param>
        /// <param name="tGroup"></param>
        private static void CompleteProcess(List<GpsRenewalProveEntity> queryGpsRenewalProveList)
        {
            foreach (var item in queryGpsRenewalProveList)
            {
                item.InvalidatedAuditRemarks = item.CurrentInvalidatedAuditName + "在" + DateTime.Now + "同意作废" + "\n" + item.InvalidatedAuditRemarks;

                //将当前审核员拼接到历史审核员上，用于后续的查询
                item.HistoryInvalidatedAuditId += item.CurrentInvalidatedAuditId + ",";
                item.HistoryInvalidatedAuditName += item.CurrentInvalidatedAuditName + ",";
                //流程结束将当前审核人赋值空
                item.CurrentInvalidatedAuditId = "";
                item.CurrentInvalidatedAuditName = "";

                item.IsInvalidated = true;
                item.InvalidatedState = "已处理";

                //原本证明需要处理货运，并且财务已处理货运，需要还原货运时间
                if (item.IsFreight && item.FreightHandleState == "已处理")
                {
                    item.RevertFreightHandleState = "待处理";
                }
            }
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
