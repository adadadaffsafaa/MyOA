using AutoMapper;
using JC.Core.Models;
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

namespace JC.Core.Services.AppServices
{
    public class TGroupService : ITGroupService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public TGroupService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="Group"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(TGroupAddDto group)
        {
            group.DepartmentName = group.DepartmentNameExt;
            group.TeamLeader = group.TeamLeaderExt;
            var entity = _mapper.Map<TGroupAddDto, TGroupEntity>(group);
            entity.Init();

            _context.TGroup.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(TGroupUpdateDto dto)
        {
            var entity = _context.TGroup.FirstOrDefault(u => u.Id == dto.Id);
            entity.GroupName = dto.GroupName;
            entity.ParentGroupId = dto.ParentGroupId;
            entity.ParentGroupName = dto.ParentGroupName;
            entity.Description = dto.Description;
            entity.TeamLeader = dto.TeamLeaderExt;
            entity.TeamLeaderId = dto.TeamLeaderId;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;
            entity.DepartmentName = dto.DepartmentNameExt;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<TGroupDto> FindAsync(string id)
        {
            var entity = await _context.TGroup.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<TGroupEntity, TGroupDto>(entity);
            return dto;
        }

        /// <summary>
        /// 根据主键和组名查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="groupName">组名</param>
        /// <returns></returns>
        public async Task<bool> FindByGroupNameAsync(string id, string groupName)
        {
            TGroupEntity entity = null;
            if (string.IsNullOrEmpty(id))
                entity = await _context.TGroup.FirstOrDefaultAsync(u => !u.IsDeleted && u.GroupName == groupName);
            else
                entity = await _context.TGroup.FirstOrDefaultAsync(u => !u.IsDeleted && u.Id != id && u.GroupName == groupName);

            return entity != null;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.TGroup.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TGroupDto>> SearchAsync(TGroupFilters filters)
        {
            if (filters == null)
                return new PagedResult<TGroupDto>(1, 0);

            var query = _context.TGroup.Where(item => !item.IsDeleted);

            if (filters.groupId.IsNotBlank())
            {
                query = query.Where(item => item.Id != filters.groupId);
            }

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(item => item.GroupName.Contains(filters.keywords));
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TGroupDto
                {
                    GroupName = x.GroupName,
                    ParentGroupId = x.ParentGroupId,
                    ParentGroupName = x.ParentGroupName,
                    Description = x.Description,
                    DepartmentName = x.DepartmentName,
                    TeamLeader = x.TeamLeader,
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
                    .Select(x => new TGroupDto
                    {
                        GroupName = x.GroupName,
                        ParentGroupId = x.ParentGroupId,
                        ParentGroupName = x.ParentGroupName,
                        Description = x.Description,
                        DepartmentName = x.DepartmentName,
                        TeamLeader = x.TeamLeader,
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
                    .Select(x => new TGroupDto
                    {
                        GroupName = x.GroupName,
                        ParentGroupId = x.ParentGroupId,
                        ParentGroupName = x.ParentGroupName,
                        Description = x.Description,
                        DepartmentName = x.DepartmentName,
                        TeamLeader = x.TeamLeader,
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
        /// 获取子组ID
        /// </summary>
        /// <param name="groupId">组ID</param>
        /// <returns></returns>
        public async Task<string[]> FindGroupIdByParentGroupId(string[] groupId)
        {
            string[] groupIdArr;
            int i = 0;
            List<TGroupEntity> tgroupEntityList = new List<TGroupEntity>();
            if (null != groupId && !groupId.Any(x => string.IsNullOrEmpty(x)))
            {
                tgroupEntityList = await _context.TGroup.Where(item => !item.IsDeleted && groupId.Contains(item.ParentGroupId))
                    .Distinct()
                    .ToListAsync();
            }

            if (null != tgroupEntityList && tgroupEntityList.Count > 0)
            {
                groupIdArr = new string[tgroupEntityList.Count];

                foreach (var item in tgroupEntityList)
                {
                    groupIdArr[i] = item.Id;
                    i++;
                }

                return groupIdArr;
            }

            return null;
        }

        public async Task<string[]> GetAllGroupIdsAsync()
        {
            return await _context.TGroup
                .Where(x => !x.IsDeleted)
                .Select(x => x.Id)
                .ToArrayAsync();
        }
    }
}
