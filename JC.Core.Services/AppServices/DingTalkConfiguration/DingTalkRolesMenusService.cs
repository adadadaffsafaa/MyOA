using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Data.Entity.DingTalkConfiguration;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces.DingTalkConfiguration;
using JC.Core.Models;
using JC.Core.Models.DingTalkConfiguration;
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
    public class DingTalkRolesMenusService : IDingTalkRolesMenusService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public DingTalkRolesMenusService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 获取菜单树
        /// </summary>
        /// <returns></returns>
        public async Task<List<TreeDto>> GetDingTalkMenusAsync()
        {
            var list = await _context.DingTalkMenus.Where(m => !m.IsDeleted).ToListAsync();
            return _mapper.Map<List<DingTalkMenusEntity>, List<TreeDto>>(list);
        }

        /// <summary>
        /// 获取角色树
        /// </summary>
        /// <returns></returns>
        public async Task<List<TreeDto>> GetDingTalkRolesAsync()
        {
            var list = await _context.DingTalkRoles.Where(r => !r.IsDeleted).ToListAsync();
            return _mapper.Map<List<DingTalkRolesEntity>, List<TreeDto>>(list);
        }

        /// <summary>
        /// 获取菜单树
        /// </summary>
        /// <returns></returns>
        public async Task<List<DingTalkConfigurationDto>> GetMenusByRoleIdAsync(string roleId)
        {

            List<DingTalkConfigurationDto> dingTalkConfigurationDtoList = new();

            var queryDingTalkMenuIdArray = await _context.DingTalkRolesMenus.Where(x => !x.IsDeleted && x.DingTalkRoleId == roleId).Select(x=>x.DingTalkMenuId).ToListAsync();

            if(queryDingTalkMenuIdArray.Count > 0)
            {
                var queryDingTalkMenusList = await _context.DingTalkMenus.Where(x => !x.IsDeleted && queryDingTalkMenuIdArray.Contains(x.Id)).ToListAsync();

                foreach(var item in queryDingTalkMenusList)
                {
                    DingTalkConfigurationDto dingTalkConfigurationDto = new();
                    dingTalkConfigurationDto.Id = item.Id;
                    dingTalkConfigurationDto.Name = item.Name;

                    dingTalkConfigurationDtoList.Add(dingTalkConfigurationDto);
                }

            }

            return dingTalkConfigurationDtoList;
        }

        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <returns></returns>
        /// <param name="datas">授权的菜单跟角色id集合</param>
        /// <param name="userName">操作人姓名</param>
        public async Task<bool> SetRoleMenusAsync(List<RoleMenuDto> datas, string userName)
        {
            if (!datas.AnyOne()) return false;

            var roleId = datas.First().RoleId;
            var olds = await _context.DingTalkRolesMenus.Where(item =>!item.IsDeleted && item.DingTalkRoleId == roleId).ToListAsync();
            var oldIds = olds.Select(item => item.DingTalkMenuId);
            var newIds = datas.Select(item => item.MenuId);
            var adds = datas.Where(item => !oldIds.Contains(item.MenuId)).ToList();
            var removes = olds.Where(item => !newIds.Contains(item.DingTalkMenuId)).ToList();
            if (adds.AnyOne())
            {
                List<DingTalkRolesMenusEntity> addDingTalkRolesMenusEntityList = new();

                foreach(var item in adds)
                {
                    DingTalkRolesMenusEntity addDingTalkRolesMenusEntity = new();
                    addDingTalkRolesMenusEntity.Init();
                    addDingTalkRolesMenusEntity.DingTalkMenuId = item.MenuId;
                    addDingTalkRolesMenusEntity.DingTalkRoleId = item.RoleId;
                    addDingTalkRolesMenusEntity.Creator = userName;

                    addDingTalkRolesMenusEntityList.Add(addDingTalkRolesMenusEntity);
                }

                if (addDingTalkRolesMenusEntityList.Count > 0)
                {
                    await _context.DingTalkRolesMenus.AddRangeAsync(addDingTalkRolesMenusEntityList);
                }
            }
            if (removes.AnyOne())
            {

                foreach (var item in removes)
                {
                    item.IsDeleted = true;
                    item.Updater = userName;
                    item.UpdateTime = DateTime.Now;
                }
            }

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 清空该角色下的所有权限
        /// </summary>
        /// <param name="roleId">角色ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public async Task<bool> ClearRoleMenusAsync(string roleId, string userName)
        {
            if (roleId.IsBlank()) return false;

            var list = await _context.DingTalkRolesMenus.Where(item =>!item.IsDeleted && item.DingTalkRoleId == roleId).ToListAsync();

            foreach(var item in list)
            {
                item.IsDeleted = true;
                item.Updater = userName;
                item.UpdateTime = DateTime.Now;
            }

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
