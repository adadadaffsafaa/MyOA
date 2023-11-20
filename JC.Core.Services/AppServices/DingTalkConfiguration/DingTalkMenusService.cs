using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Models.DingTalkConfiguration;
using JC.Core.Models.Filters.DingTalkConfiguration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices.DingTalkConfiguration
{
    /// <summary>
    /// 钉钉菜单接口实现
    /// </summary>
    public class DingTalkMenusService : IDingTalkMenusService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public DingTalkMenusService(MySQLContext context)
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
            var queryDingTalkMenus = _context.DingTalkMenus.Where(item => !item.IsDeleted);

            if (filters.TxtSearchKey.IsNotBlank())
            {
                queryDingTalkMenus = queryDingTalkMenus.Where(x => x.Name.Contains(filters.TxtSearchKey));
            }

            var queryDingTalkMenusList = await queryDingTalkMenus.ToListAsync();

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            var queryList = queryDingTalkMenus.Select(x => new DingTalkConfigurationDto
            {
                Id = x.Id,
                Name = x.Name,
                Url = x.Url,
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
        /// 判断该菜单是否已经存在数据库了
        /// </summary>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <returns></returns>
        public async Task<bool> IsExistNameAsync(string name, string url)
        {
            var isBool = true;

            var query = await _context.DingTalkMenus.FirstOrDefaultAsync(x => !x.IsDeleted && x.Name == name && x.Url == url);

            if(query != null)
            {
                isBool = false;
            }

            return isBool;
        }

        /// <summary>
        /// 添加菜单操作
        /// </summary>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task<bool> AddAsync(string name, string url, string userName)
        {
            DingTalkMenusEntity dingTalkMenusEntity = new();
            dingTalkMenusEntity.Init();
            dingTalkMenusEntity.Creator = userName;
            dingTalkMenusEntity.Name = name;
            dingTalkMenusEntity.Url = url;

            _context.DingTalkMenus.AddRange(dingTalkMenusEntity);

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 删除菜单操作
        /// </summary>
        /// <param name="id">主键id</param>
        /// <param name="userName">操作人名称</param>
        /// <returns></returns>
        public async Task<bool> Delete(string id, string userName)
        {
            var isBool = false;
            var query = await _context.DingTalkMenus.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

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
        /// 修改菜单名称页面数据
        /// </summary>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public async Task<DingTalkConfigurationDto> EditAsync(string id)
        {
            var query = await _context.DingTalkMenus.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);

            DingTalkConfigurationDto dingTalkConfigurationDto = new();
            if (query != null)
            {
                dingTalkConfigurationDto.Name = query.Name;
                dingTalkConfigurationDto.Url = query.Url;
                dingTalkConfigurationDto.Id = query.Id;
            }

            return dingTalkConfigurationDto;
        }

        /// <summary>
        /// 修改菜单名称操作
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="name">菜单名称</param>
        /// <param name="url">菜单地址</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> EditDateAsync(string id, string name, string url, string userName)
        {
            var isBool = false;

            var query = await _context.DingTalkMenus.FirstOrDefaultAsync(x => !x.IsDeleted && x.Id == id);
            if(query != null)
            {
                query.Name = name;
                query.Url = url;
                query.Updater = userName;
                query.UpdateTime = DateTime.Now;

                isBool = await _context.SaveChangesAsync() > 0;
            }

            return isBool;
        }
    }
}
