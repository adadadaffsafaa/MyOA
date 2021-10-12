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
    public class ClassFieldService : IClassFieldService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public ClassFieldService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="Field"></param>
        /// <returns></returns>
        public async Task<string> AddAsync(ClassFieldAddDto field)
        {
            var entity = _mapper.Map<ClassFieldAddDto, ClassFieldEntity>(field);
            entity.Init();
            _context.ClassField.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="dto">模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ClassFieldUpdateDto dto)
        {
            var entity = _context.ClassField.FirstOrDefault(u => u.Id == dto.Id);
            entity.ClassName = dto.ClassName;
            entity.EntityName = dto.EntityName;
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
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<ClassFieldDto> FindAsync(string id)
        {
            var entity = await _context.ClassField.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<ClassFieldEntity, ClassFieldDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var entities = _context.ClassField.Where(item => ids.Contains(item.Id));
            entities.ForEach(item => item.IsDeleted = true);
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<ClassFieldDto>> SearchAsync(ClassFieldFilters filters)
        {
            if (filters == null)
                return new PagedResult<ClassFieldDto>(1, 1);

            var query = _context.ClassField.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.Id.Contains(filters.keywords));
            }
            if (filters.ClassName.IsNotBlank())
            {
                query = query.Where(x => x.ClassName == filters.ClassName);
            }

            if (String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new ClassFieldDto
                {
                    Id = x.Id,
                    ClassName = x.ClassName,
                    EntityName = x.EntityName,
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
                    .Select(x => new ClassFieldDto
                    {
                        Id = x.Id,
                        ClassName = x.ClassName,
                        EntityName = x.EntityName,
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
                    .Select(x => new ClassFieldDto
                    {
                        Id = x.Id,
                        ClassName = x.ClassName,
                        EntityName = x.EntityName,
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
