using AutoMapper;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JC.Core.Interfaces;
using JC.Core.Models.Filters;
using JC.Core.Models;
using log4net;
using JC.Core.Infrastructure.Utilities;

namespace JC.Core.Services.AppServices.Sys
{
    public class UsersGroupRelationService : IUsersGroupRelationService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private ILog log = LogManager.GetLogger(Constants.Log4net.RepositoryName, Constants.Log4net.LoggerName);

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public UsersGroupRelationService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="UsersGroupRelation"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(UsersGroupRelationAddDto usersgrouprelation)
        {
            var entity = _mapper.Map<UsersGroupRelationAddDto, UsersGroupRelationEntity>(usersgrouprelation);
            entity.Init();
            _context.UsersGroupRelation.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(UsersGroupRelationUpdateDto dto)
        {
            var entity = _context.UsersGroupRelation.FirstOrDefault(u => u.Id == dto.Id);
            entity.UsersId = dto.UsersId;
            entity.UsersName = dto.UsersName;
            entity.GroupId = dto.GroupId;
            entity.GroupName = dto.GroupName;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<UsersGroupRelationDto> FindAsync(string id)
        {
            var entity = await _context.UsersGroupRelation.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<UsersGroupRelationEntity, UsersGroupRelationDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.UsersGroupRelation.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<UsersGroupRelationDto>> SearchAsync(UsersGroupRelationFilters filters)
        {
            if (filters == null)
                return new PagedResult<UsersGroupRelationDto>(1, 0);

            var query = _context.UsersGroupRelation.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }

            if (filters.UsersId.IsNotBlank())
            {
                query = query.Where(x => x.UsersId == filters.UsersId);
            }

            if (filters.GroupId.IsNotBlank())
            {
                query = query.Where(x => x.GroupId == filters.GroupId);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new UsersGroupRelationDto
                {
                    UsersId = x.UsersId,
                    UsersName = x.UsersName,
                    GroupId = x.GroupId,
                    GroupName = x.GroupName,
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
                    .Select(x => new UsersGroupRelationDto
                    {
                        UsersId = x.UsersId,
                        UsersName = x.UsersName,
                        GroupId = x.GroupId,
                        GroupName = x.GroupName,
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
                    .Select(x => new UsersGroupRelationDto
                    {
                        UsersId = x.UsersId,
                        UsersName = x.UsersName,
                        GroupId = x.GroupId,
                        GroupName = x.GroupName,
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

        /// <summary>
        /// 用户分组
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="userName">用户名称</param>
        /// <param name="groupId">组Id</param>
        /// <param name="groupName">组名称</param>
        /// <param name="groupAlterTimeStr">小组变更时间字符串</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        public async Task<bool> EditUserGroup(string userId, string userName, string groupId, string groupName, string groupAlterTimeStr, string creator)
        {
            var flag = false;

            UserChangeContentEntity uccAdd = new();//存储新增的用户变更记录表
            UsersGroupRelationEntity ugrAdd = new();//存储新增的用户跟小组关系表

            using (Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var user = _context.Users.FirstOrDefault(x => !x.IsDeleted && x.Id == userId);
                    var usersGroupRelation = _context.UsersGroupRelation.FirstOrDefault(x => !x.IsDeleted && x.UsersId == userId);

                    if (user != null)
                    {
                        if (!string.IsNullOrEmpty(groupId))
                        {
                            if (usersGroupRelation == null) //为空说明该用户没有小组，需要新建用户跟小组的关系
                            {
                                ugrAdd.Init();
                                ugrAdd.Creator = creator;
                                ugrAdd.UsersId = userId;
                                ugrAdd.UsersName = userName;
                                ugrAdd.GroupId = groupId;
                                ugrAdd.GroupName = groupName;

                                if (user.IsParticipateStats)
                                {
                                    //小组为空时并且该用户需要参与统计，记录不为空就将上一条记录的小组id跟小组名称补充，为空就新建一条新的记录
                                    var isEdit = UpdateUserChangeContentGroup(user, groupId, groupName);
                                    if (!isEdit)
                                    {
                                        uccAdd = FillUserChangeContent(user, Convert.ToDateTime(groupAlterTimeStr), groupId, groupName, creator);
                                    }
                                }
                            }
                            else //不为空时就更新用户小组信息
                            {
                                usersGroupRelation.Updater = creator;
                                usersGroupRelation.UpdateTime = DateTime.Now;
                                usersGroupRelation.GroupId = groupId;
                                usersGroupRelation.GroupName = groupName;

                                if (user.IsParticipateStats)
                                {
                                    //当小组信息发生改变的时候，要将上一条用户变更的信息进行结束（填充结束时间），并生成一条新的变更记录（新的小组）
                                    UpdateUserChangeContentEndTime(user.Id, Convert.ToDateTime(groupAlterTimeStr));
                                    uccAdd = FillUserChangeContent(user, Convert.ToDateTime(groupAlterTimeStr), groupId, groupName, creator);
                                }
                            }
                        }
                        else
                        {
                            usersGroupRelation.IsDeleted = true;
                            usersGroupRelation.Updater = creator;
                            usersGroupRelation.UpdateTime = DateTime.Now;

                            if (user.IsParticipateStats) //针对用户变更记录的修改，是要用户是参与统计状态才会去修改
                            {
                                //小组为空的时候，找到该用户距离最近的变更记录，将结束时间变更为小组变更时间,并且新增一条用户变更记录数据
                                UpdateUserChangeContentEndTime(user.Id, Convert.ToDateTime(groupAlterTimeStr));
                                uccAdd = FillUserChangeContent(user, Convert.ToDateTime(groupAlterTimeStr), groupId, groupName, creator);
                            }
                        }
                    }

                    if (uccAdd != null && uccAdd.Id != null)
                    {
                        _context.UserChangeContent.Add(uccAdd);
                    }
                    if (ugrAdd != null && ugrAdd.Id != null)
                    {
                        _context.UsersGroupRelation.Add(ugrAdd);
                    }

                    flag = await _context.SaveChangesAsync() > 0;

                    transaction.Commit();

                }
                catch (Exception ex)
                {
                    var msg = ex.Message;
                    log.Error("UserService-Edit-Exception: " + ex);
                    return false;
                }
            }
            return flag;
        }

        /// <summary>
        /// 用户小组发生变化更新用户变更记录表结束时间数据
        /// </summary>
        /// <param name="entity">用户表数据</param>
        /// <param name="groupAlterTime">小组变更时间</param>
        /// <returns></returns>
        public void UpdateUserChangeContentEndTime(string userId, DateTime groupAlterTime)
        {
            var query = _context.UserChangeContent.OrderByDescending(x => x.StartTime).FirstOrDefault(x => x.UserId == userId);
            if (query != null && query.EndTime == null)//变更记录为空或者结束时间不为空说明该用户已经不参与统计
            {
                query.EndTime = groupAlterTime; //将最近的变更记录数据结束时间变更为小组变更时间
            }
        }

        /// <summary>
        /// 用户小组由没有小组到分配小组
        /// 1.该用户是新建的账号第一次分配小组
        /// 2.该用户之前没有小组，现在重新分配小组
        /// </summary>
        /// <param name="entity">用户表数据</param>
        /// <param name="groupId">小组id</param>
        /// <param name="groupName">小组名称</param>
        /// <returns></returns>
        public bool UpdateUserChangeContentGroup(UserEntity entity, string groupId, string groupName)
        {
            var query = _context.UserChangeContent.OrderByDescending(x => x.StartTime).FirstOrDefault(x => x.UserId == entity.Id);
            if (query != null)
            {
                query.GroupId = groupId; 
                query.GroupName = groupName;

                return true;
            }

            return false;
        }

        /// <summary>
        /// 用户小组发生变化新增用户变更记录表数据
        /// </summary>
        /// <param name="entity">用户表数据</param>
        /// <param name="dto">前端返回模型</param>
        /// <returns></returns>
        public UserChangeContentEntity FillUserChangeContent(UserEntity entity, DateTime groupAlterTime, string groupId, string groupName, string creator)
        {
            UserChangeContentEntity ucce = new();
            ucce.Id = Guid.NewGuid().ToString("N");
            ucce.CreateDateTime = DateTime.Now;
            ucce.StartTime = groupAlterTime; //新的用户变更记录数据从变更小组时间开始计算
            ucce.UserId = entity.Id;
            ucce.UserNane = entity.RealName;
            ucce.Creator = creator;
            ucce.UserState = entity.UserState;
            ucce.DepartmentId = entity.DepartmentId;
            var getDepartments = _context.Departments.FirstOrDefault(x => !x.IsDeleted && x.Id == entity.DepartmentId);
            if (getDepartments != null)
            {
                ucce.DepartmentName = getDepartments.Name;
            }
            ucce.GroupId = groupId;
            ucce.GroupName = groupName;

            return ucce;

        }

        /// <summary>
        /// 获取组ID
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<string[]> FindGroupIdByUserId(string userId)
        {
            string[] groupIdArr;
            int i = 0;
            var groupId = await (from ugr in _context.UsersGroupRelation
                                      where !ugr.IsDeleted && ugr.UsersId == userId
                                      select new
                                      {
                                          ugr.GroupId,
                                      })
                                      .Distinct()
                                      .ToListAsync();

            if (null != groupId && groupId.Count > 0)
            {
                groupIdArr = new string[groupId.Count];

                foreach (var item in groupId)
                {
                    groupIdArr[i] = item.GroupId;
                    i++;
                }

                return groupIdArr;
            }

            return null;
        }

        /// <summary>
        /// 获取用户ID
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        public async Task<string[]> FindUserIdByGroupId(string[] groupId)
        {
            string[] userIdArr;
            int i = 0;
            List<UsersGroupRelationEntity> usersGroupRelationList = new List<UsersGroupRelationEntity>();
            if (null != groupId && !groupId.Any(x => string.IsNullOrEmpty(x)))
            {
                usersGroupRelationList = await _context.UsersGroupRelation.Where(item => !item.IsDeleted && groupId.Contains(item.GroupId))
                    .Distinct()
                    .ToListAsync();
            }

            if (null != usersGroupRelationList && usersGroupRelationList.Count > 0)
            {
                userIdArr = new string[usersGroupRelationList.Count];
                foreach (var item in usersGroupRelationList)
                {
                    userIdArr[i] = item.UsersId;
                    i++;
                }

                return userIdArr;
            }

            return null;
        }

        /// <summary>
        /// 获取用户真实名称
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        public async Task<string[]> FindUsersNameByUserId(string[] groupId)
        {
            string[] usersNameArr;
            int i = 0;
            List<UsersGroupRelationEntity> usersGroupRelationList = new List<UsersGroupRelationEntity>();
            if (null != groupId && !groupId.Any(x => string.IsNullOrEmpty(x)))
            {
                usersGroupRelationList = await _context.UsersGroupRelation.Where(item => !item.IsDeleted && groupId.Contains(item.GroupId))
                    .Distinct()
                    .ToListAsync();
            }

            if (null != usersGroupRelationList && usersGroupRelationList.Count > 0)
            {
                usersNameArr = new string[usersGroupRelationList.Count];
                foreach (var item in usersGroupRelationList)
                {
                    usersNameArr[i] = item.UsersName;
                    i++;
                }

                return usersNameArr;
            }

            return null;
        }
    }
}
