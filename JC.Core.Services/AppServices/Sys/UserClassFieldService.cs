using AutoMapper;
using JC.Core.Data.Entity;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JctsSafe.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using JC.Core.Data;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class UserClassFieldService : IUserClassFieldService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public UserClassFieldService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="UserField"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(UserClassFieldAddDto userfield)
        {
            var entity = _mapper.Map<UserClassFieldAddDto, UserClassFieldEntity>(userfield);
            entity.Init();
            _context.UserClassField.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(UserClassFieldUpdateDto dto)
        {
            var entity = _context.UserClassField.FirstOrDefault(u => u.Id == dto.Id);
            entity.UserId = dto.UserId;
            entity.ClassName = dto.ClassName;
            entity.EntityField = dto.EntityField;
            entity.EntityFieldDescribe = dto.EntityFieldDescribe;
            entity.CreateDateTime = dto.CreateDateTime;
            entity.Creator = dto.Creator;
            entity.Updater = dto.Updater;
            entity.UpdateTime = dto.UpdateTime;
            entity.IsDeleted = dto.IsDeleted;


            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 用户字段
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="creator">创建人</param>
        /// <param name="className">实体名称</param>
        /// <param name="entityFields">实体字段</param>
        /// <param name="entityFieldDescribes">实体字段描述</param>
        /// <returns></returns>
        public async Task<bool> EditUserField(string userId, string creator, string className, string entityFields, string entityFieldDescribes)
        {
            var flag = false;
            string[] entityField_Array = null;
            string[] entityFieldDescribe_Array = null;

            var entities = _context.UserClassField.Where(item => !item.IsDeleted && item.UserId == userId && item.ClassName == className).ToList();
            _context.UserClassField.RemoveRange(entities);
            if (await _context.SaveChangesAsync() > 0)
                flag = true;

            if (!string.IsNullOrEmpty(entityFields))
            {
                entityField_Array = entityFields.Split(',');
                entityFieldDescribe_Array = entityFieldDescribes.Split(',');

                for (int i = 0; i <= entityField_Array.Length - 1; i++)
                {
                    _context.UserClassField.Add(new UserClassFieldEntity
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        CreateDateTime = DateTime.Now,
                        Creator = creator,
                        IsDeleted = string.IsNullOrEmpty(entityField_Array[i]) ? true : false,
                        UserId = userId,
                        ClassName = className,
                        EntityField = entityField_Array[i],
                        EntityFieldDescribe = entityFieldDescribe_Array[i]
                    });
                }

                if (await _context.SaveChangesAsync() > 0)
                    flag = true;
            }
            return flag;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<UserClassFieldDto> FindAsync(string id)
        {
            var entity = await _context.UserClassField.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<UserClassFieldEntity, UserClassFieldDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.UserClassField.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<UserClassFieldDto>> SearchAsync(UserClassFieldFilters filters)
        {
            if (filters == null)
                return new PagedResult<UserClassFieldDto>(1, 0);

            var query = _context.UserClassField.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.UserId.IsNotBlank())
            {
                query = query.Where(x => x.UserId == filters.UserId);
            }
            if (filters.ClassName.IsNotBlank())
            {
                query = query.Where(x => x.ClassName == filters.ClassName);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new UserClassFieldDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    ClassName = x.ClassName,
                    EntityField = x.EntityField,
                    EntityFieldDescribe = x.EntityFieldDescribe,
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
                    .Select(x => new UserClassFieldDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        ClassName = x.ClassName,
                        EntityField = x.EntityField,
                        EntityFieldDescribe = x.EntityFieldDescribe,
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
                    .Select(x => new UserClassFieldDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        ClassName = x.ClassName,
                        EntityField = x.EntityField,
                        EntityFieldDescribe = x.EntityFieldDescribe,
                        CreateDateTime = x.CreateDateTime,
                        Creator = x.Creator,
                        Updater = x.Updater,
                        UpdateTime = x.UpdateTime,
                        IsDeleted = x.IsDeleted


                    }).PagingAsync(filters.page, filters.rows);
                }
            }
        }
    }
}
