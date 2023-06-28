using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Models.DingTalkConfiguration;
using JC.Core.Models.Filters;
using JC.Core.Models.Filters.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉角色接口实现
    /// </summary>
    public class DingTalkRolesService : IDingTalkRoleService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public DingTalkRolesService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<DingTalkConfigurationDto>> SearchAsync(DingTalkConfigurationFilters filters)
        {
            var queryDingTalkRoles = _context.DingTalkRoles.Where(item => !item.IsDeleted);

            if (filters.TxtSearchKey.IsNotBlank())
            {
                queryDingTalkRoles = queryDingTalkRoles.Where(x => x.Name.Contains(filters.TxtSearchKey));
            }

            var queryDingTalkMenusList = await queryDingTalkRoles.ToListAsync();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryDingTalkRoles.Select(x => new DingTalkConfigurationDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Creator = x.Creator,
                Updater = x.Updater,
            }).Skip(skip).Take(filters.rows).ToList();

            return new PagedResult<DingTalkConfigurationDto>
            {
                rows = queryList.ToList(),
                records = queryDingTalkMenusList.Count,
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 判断该角色是否已经存在数据库了
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <returns></returns>
        public async Task<bool> IsExistNameAsync(string name)
        {
            var isBool = true;

            var query = await _context.DingTalkMenus.FirstOrDefaultAsync(x => !x.IsDeleted && x.Name == name);

            if(query != null)
            {
                isBool = false;
            }

            return isBool;
        }

        /// <summary>
        /// 添加角色操作
        /// </summary>
        /// <param name="name">角色名称</param>
        /// <param name="description">描述</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task<bool> AddAsync(string name, string description, string userName)
        {
            DingTalkRolesEntity dingTalkRolesEntity = new();
            dingTalkRolesEntity.Init();
            dingTalkRolesEntity.Creator = userName;
            dingTalkRolesEntity.Name = name;
            dingTalkRolesEntity.Description = description;

            _context.DingTalkRoles.AddRange(dingTalkRolesEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除角色操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task<bool> Delete(string id, string userName)
        {
            var isBool = false;
            var query = await _context.DingTalkRoles.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            if(query != null)
            {
                query.IsDeleted = true;
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;

                isBool = await _context.SaveChangesAsync() > 0;
            }
            return isBool;
        }

        /// <summary>
        /// 修改角色名称页面数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<DingTalkConfigurationDto> EditAsync(string id)
        {
            var query = await _context.DingTalkRoles.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            DingTalkConfigurationDto dingTalkConfigurationDto = new();
            if (query != null)
            {
                dingTalkConfigurationDto.Name = query.Name;
                dingTalkConfigurationDto.Description = query.Description;
                dingTalkConfigurationDto.Id = query.Id;
            }

            return dingTalkConfigurationDto;
        }

        /// <summary>
        /// 修改角色名称操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="name">角色名称</param>
        /// <param name="description">描述</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditDateAsync(string id, string name, string description, string userName)
        {
            var isBool = false;

            var query = await _context.DingTalkRoles.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(query != null)
            {
                query.Name = name;
                query.Description = description;
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;

                isBool = await _context.SaveChangesAsync() > 0;
            }

            return isBool;
        }

        /// <summary>
        /// 用户授权角色分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<DingTalkConfigurationDto>> UserRoleSearchAsync(RoleFilters filters)
        {
            if (filters == null)
                return new PagedResult<DingTalkConfigurationDto>(0, 0);

            var query = _context.DingTalkRoles.Where(item => !item.IsDeleted);

            if (filters.UserId.IsNotBlank())
            {
                var userRoles = _context.DingTalkUserRoles;
                var myRoleIds = userRoles.Where(item =>!item.IsDeleted && item.UserId == filters.UserId)
                                .Select(item => item.DingTalkRoleId)
                                .ToList();
                query = filters.ExcludeMyRoles
                    ? query.Where(item => !myRoleIds.Contains(item.Id))
                    : query.Where(item => myRoleIds.Contains(item.Id));
            }

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new DingTalkConfigurationDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description
                }).PagingAsync(filters.page, filters.rows);
        }
    }
}
