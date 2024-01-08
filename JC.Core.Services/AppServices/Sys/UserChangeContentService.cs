using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Infrastructure.Utilities;
using JC.Core.Interfaces.Sys;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Models.Sys;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.Sys
{
    /// <summary>
    /// 用户变更记录
    /// </summary>
    public class UserChangeContentService : IUserChangeContentService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        public UserChangeContentService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<UserChangeContentDto>> SearchAsync(UserFilters filters)
        {
            if (filters == null)
                return new PagedResult<UserChangeContentDto>(1, 0);

            var query = _context.UserChangeContent.Where(item => !item.IsDeleted);

            if (filters.UserId.IsNotBlank())
            {
                query = query.Where(x => x.UserId == filters.UserId);
            }

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);
            if (String.IsNullOrEmpty(filters.sidx))
            {
                query = query.OrderByDescending(x => x.UserName).ThenBy(x => x.StartTime);
            }
            else
            {
                if (filters.sord.Equals("asc"))
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], false);
                }
                else
                {
                    query = QueryableExtensions.ApplySorting(query, filters.sidx.Substring(0, 1).ToUpper() + filters.sidx[1..], true);
                }
            }

            var querySelect =await query.Select(x => new UserChangeContentDto
            {
                Id = x.Id,
                CreateDateTime = x.CreateDateTime,
                Creator = x.Creator,
                Updater = x.Updater,
                UpdateTime = x.UpdateTime,
                UserName = x.UserName,
                UserId = x.UserId,
                DepartmentName = x.DepartmentName,
                DepartmentId = x.DepartmentId,
                GroupName = x.GroupName,
                GroupId = x.GroupId,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                UserState = x.UserState,
                Remarks = x.Remarks,
            }).Skip(skip).Take(filters.rows).ToListAsync();

            foreach (var item in querySelect)
            {
                if (item.Remarks != null)
                {
                    item.RemarksExt = item.Remarks.Length > 50 ? item.Remarks[..50] + "..." : item.Remarks;
                }
            }

            return new PagedResult<UserChangeContentDto>
            {
                rows = querySelect,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 删除操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(string id, string userName)
        {
            var query = _context.UserChangeContent.FirstOrDefault(x => !x.IsDeleted && id == x.Id);

            if (query != null)
            {
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;
                query.IsDeleted = true;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 返回用户变更记录
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<UserChangeContentDto> GetUserChangeContentAsync(string id)
        {
            var dto = await (from u in _context.UserChangeContent
                             where !u.IsDeleted && u.Id == id
                             select new UserChangeContentDto
                             {
                                 Id = u.Id,
                                 UserName = u.UserName,
                                 UserId = u.UserId,
                                 DepartmentId = u.DepartmentId,
                                 DepartmentName = u.DepartmentName,
                                 DepartmentNameExt = u.DepartmentName,
                                 GroupId = u.GroupId,
                                 GroupName = u.GroupName,
                                 GroupNameExt = u.GroupName,
                                 UserState = u.UserState,
                                 StartTime = u.StartTime,
                                 StartTimeStr = u.StartTime.ToString("yyyy-MM-dd"),
                                 EndTime = u.EndTime,
                                 EndTimeStr = u.EndTime != null ? u.EndTime.Value.ToString("yyyy-MM-dd") : ""
                             }).FirstOrDefaultAsync();

            return dto;
        }


        /// <summary>
        /// 编辑变更记录
        /// </summary>
        /// <param name="filters">查询参数</param>
        /// <returns></returns>
        public async Task<bool> EditAsync(UserFilters filters)
        {
            var query = _context.UserChangeContent.FirstOrDefault(x => !x.IsDeleted && x.Id == filters.Id);

            if(query != null)
            {
                //变更内容
                var str = "";
                if (filters.UserState != query.UserState)
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑" + "|原状态：" + query.UserState + "|新状态：" + filters.UserState + "】" + "\n";
                    query.UserState = filters.UserState;
                }
                if (filters.DepartmentId != query.DepartmentId)
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑" + "|原部门：" + query.DepartmentName + "|新部门：" + filters.DepartmentNameExt + "】" + "\n";
                    query.DepartmentId = filters.DepartmentId;
                    query.DepartmentName = filters.DepartmentNameExt;
                }
                if (filters.GroupId != query.GroupId)
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑" + "|原小组：" + query.GroupName + "|新小组：" + filters.GroupNameExt + "】" + "\n";
                    query.GroupId = filters.GroupId;
                    query.GroupName = filters.GroupNameExt;
                }
                if (filters.StartTime != query.StartTime)
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑" + "|原开始时间：" + query.StartTime + "|新开始时间：" + filters.StartTime + "】" + "\n";
                    query.StartTime = filters.StartTime;
                }
                if (filters.EndTime != query.EndTime)
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑" + "|原结束时间：" + query.EndTime + "|新结束时间：" + filters.EndTime + "】" + "\n";
                    query.EndTime = filters.EndTime;
                }
                if (filters.Remarks.IsNotBlank())
                {
                    str += " 【" + DateTime.Now + "|" + filters.UpdateName + "操作了编辑并备注了：" +filters.Remarks + "】" + "\n";
                }
                if (str != null)
                {
                    query.Remarks = str + query.Remarks;
                }

                query.Updater = filters.UpdateName;
                query.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 获取小组
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TGroupDto>> GetUsersGroupAsync(BaseFilter filters)
        {
            if (filters == null)
                return new PagedResult<TGroupDto>();

            var query = _context.TGroup.Where(item => !item.IsDeleted)
                    .WhereIf(filters.keywords.IsNotBlank(),
                        x => x.GroupName.Contains(filters.keywords));

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TGroupDto
                {
                    Id = x.Id,
                    GroupName = x.GroupName,
                }).PagingAsync(filters.page, filters.rows);
        }
    }
}
