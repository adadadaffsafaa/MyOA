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

namespace JC.Core.Services.AppServices.Sys
{
    public class UsersGroupRelationService : IUsersGroupRelationService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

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
        /// <param name="groupIds">组Id</param>
        /// <param name="groupNames">组名称</param>
        /// <param name="creator">创建人</param>
        /// <returns></returns>
        public async Task<bool> EditUserGroup(string userId, string userName, string groupIds, string groupNames, string creator)
        {
            var flag = false;
            string[] groupId_Array = null;
            string[] groupName_Array = null;

            var entities = _context.UsersGroupRelation.Where(item => !item.IsDeleted && item.UsersId == userId);
            entities.ForEach(item => item.IsDeleted = true);
            if (await _context.SaveChangesAsync() > 0)
                flag = true;

            if (!string.IsNullOrEmpty(groupIds))
            {
                groupId_Array = groupIds.Split(',');
                groupName_Array = groupNames.Split(',');

                for (int i = 0; i <= groupId_Array.Length - 1; i++)
                {
                    _context.UsersGroupRelation.Add(new UsersGroupRelationEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = creator,
                        IsDeleted = string.IsNullOrEmpty(groupId_Array[i]) ? true : false,
                        UsersId = userId,
                        UsersName = userName,
                        GroupId = groupId_Array[i],
                        GroupName = groupName_Array[i]
                    });
                }

                if (await _context.SaveChangesAsync() > 0)
                    flag = true;
            }
            return flag;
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
