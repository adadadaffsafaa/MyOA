using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Enum;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using System;
using JctsSafe.Core.Infrastructure.Utilities;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 用户实现类
    /// </summary>
    public class TypeService : ITypeService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly ITypeGroupService _typeGroupService;
        //private readonly IPathCodeService _pathCodeService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public TypeService(MySQLContext context,
            IMapper mapper,
            IPathCodeService pathCodeService,
            ITypeGroupService typeGroupService)
        {
            _mapper = mapper;
            //_pathCodeService = pathCodeService;
            _context = context;
            _typeGroupService = typeGroupService;
        }

        /// <summary>
        /// 添加字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <returns></returns>

        public async Task<string> AddAsync(TypeDto Type)
        {
            try
            {
                var entity = _mapper.Map<TypeDto, TypeEntity>(Type);
                entity.Init();
                _context.Type.Add(entity);
                return  await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;

            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
                throw;
            }
      
        }

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(TypeDto dto, string updater)
        {
            var dbSet = _context.Type;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.TypeCode= dto.TypeCode;
            entity.TypeName = dto.TypeName;
            entity.Updater = updater;
            entity.UpdateTime = DateTime.Now;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<TypeDto> FindAsync(string id)
        {
            var entity = await _context.Type.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<TypeEntity, TypeDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <param name="updater">更新人</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids, string updater)
        {
            var dbSet = _context.Type;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var typeEntity in entities)
            {
                typeEntity.IsDeleted = true;
                typeEntity.Updater = updater;
                typeEntity.UpdateTime = DateTime.Now;
                //dbSet.Remove(TypeEntity);
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TypeDto>> SearchAsync(TypeFilters filters)
        {
            if (filters == null)
                return new PagedResult<TypeDto>(1, 0);

            var query = _context.Type.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.TypeCode.Contains(filters.keywords) || x.TypeName.Contains(filters.keywords));
            }

            if (filters.TypeGroupCode.IsNotBlank())
            {
                if (filters.TypeGroupName.IsNotBlank())
                {
                    query = query.Where(x => x.TypeGroup.TypeGroupCode.Equals(filters.TypeGroupCode) && x.TypeName.Contains(filters.TypeGroupName));
                }else if (filters.TypeName.IsNotBlank())
                {
                    query = query.Where(x => x.TypeGroup.TypeGroupCode.Equals(filters.TypeGroupCode) && x.TypeName.Contains(filters.TypeName));
                }
                else
                {
                    query = query.Where(x => x.TypeGroup.TypeGroupCode.Equals(filters.TypeGroupCode));
                }
                
            }
            if (!String.IsNullOrEmpty(filters.sidx))
            {
                return await query.OrderBy(x => x.TypeCode)
                    .Select(x => new TypeDto
                    {
                        Id = x.Id,
                        TypeCode = x.TypeCode,
                        CreateDateTime = x.CreateDateTime,
                        TypeName = x.TypeName
                    }).PagingAsync(filters.page, filters.rows);
            }
            else
            {
                return await query.OrderByDescending(x => x.CreateDateTime)
                    .Select(x => new TypeDto
                    {
                        Id = x.Id,
                        TypeCode = x.TypeCode,
                        CreateDateTime = x.CreateDateTime,
                        TypeName = x.TypeName
                    }).PagingAsync(filters.page, filters.rows);
            }
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TypeDto>> SearchEntryTypeAsync(TypeFilters filters)
        {
            if (filters == null)
                return new PagedResult<TypeDto>(1, 0);

            var query = from tg in _context.TypeGroup
                        join t in _context.Type on tg.Id equals t.TypeGroupId
                        where !tg.IsDeleted && !t.IsDeleted && tg.TypeGroupCode == "EntryType"
                        select t;

            return await query.OrderBy(x => x.TypeCode)
                     .Select(x => new TypeDto
                     {
                         Id = x.Id,
                         TypeCode = x.TypeCode,
                         CreateDateTime = x.CreateDateTime,
                         TypeName = x.TypeName,
                         TypeGroupId = x.TypeGroupId
                     }).PagingAsync(filters.page, filters.rows);
        }

        public async Task<PagedResult<TypeDto>> ViewSeaechAsync(string TypeGroupid, TypeFilters filters)
        {
            var dbSet = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            var view = query.Where(u => u.TypeGroupId .Contains(TypeGroupid));
            if (filters.keywords.IsNotBlank())
            {
                view = view.Where(x => x.TypeName.Contains(filters.keywords));
            }
            return await view.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeDto
                {
                    Id = x.Id,
                    TypeCode = x.TypeCode,
                    CreateDateTime = x.CreateDateTime,
                    TypeName = x.TypeName
                }).PagingAsync(filters.page,filters.rows);
        }

        public async Task<PagedResult<TypeDto>> Search(BaseFilter filters,string TypeGroupid)
        {
            if (filters == null)
                return new PagedResult<TypeDto>();

            var query = _context.Type.Where(item => !item.IsDeleted)
                    .WhereIf(filters.keywords.IsNotBlank(),
                        x => x.TypeName.Contains(filters.keywords) || x.TypeCode.Contains(filters.keywords));
            var typequery = query.Where(u => u.TypeGroupId.Contains(TypeGroupid));
            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeDto
                {
                    Id = x.Id,
                    TypeName = x.TypeName,
                    TypeCode = x.TypeCode,
                    CreateDateTime = x.CreateDateTime
                }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 根据字典编码获取单项类型
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public TypeEntity GetTypeFormTypeCode(string typeGroupCode)
        {
            TypeEntity typeEntity = new TypeEntity();

            var query = _context.Type.Where(item => !item.IsDeleted);


            if (typeGroupCode.IsNotBlank())
            {

                query = query.Where(x => x.TypeGroup.TypeGroupCode.Equals(typeGroupCode));

            }

            query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeDto
                {
                    Id = x.Id,
                    TypeCode = x.TypeCode,
                    CreateDateTime = x.CreateDateTime,
                    TypeName = x.TypeName
                });
            if (query.ToList().Count > 0)
            {
                typeEntity = query.ToList()[0];
            }
            return typeEntity;
        }

        /// <summary>
        /// 检查某字典项是否存在，不存在就新增
        /// </summary>
        /// <param name="typeGrouCode"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public async Task HaveType(string typeGroupCode, string typeName)
        {
            TypeFilters filters = new TypeFilters();
            filters.page = 1;
            filters.rows = 10;
            filters.TypeGroupCode = typeGroupCode;
            filters.TypeName = typeName;
            var result =await SearchAsync(filters);
            if (result.rows.Count == 0)
            {
                TypeDto typeDto = new TypeDto();
                TypeGroupFilters typeGroupFilters = new TypeGroupFilters();
                typeGroupFilters.page = 1;
                typeGroupFilters.rows = 10;
                typeGroupFilters.keywords = typeGroupCode;
                var typeGroup = _typeGroupService.SearchAsync(typeGroupFilters);
                if (typeGroup.Result.rows.Count > 0)
                {
                    typeDto.TypeGroupId = typeGroup.Result.rows[0].Id;
                }

                var typeDts = _context.Type.OrderByDescending(m => m.TypeCode).FirstOrDefault(m => m.TypeGroupId == typeDto.TypeGroupId);
                typeDto.TypeName = typeName;
                typeDto.TypeCode = (int.Parse(typeDts.TypeCode) + 1).ToString();
                await AddAsync(typeDto);
            }
        }

        /// <summary>
        /// 获取子字典值
        /// </summary>
        /// <param name="typeCode"></param>
        /// <param name="typeGroupCOde"></param>
        /// <returns></returns>
        public async Task<TypeDto> GetTypeFormCode(string typeCode, string typeGroupCode)
        {
            var entity = await _context.Type.FirstOrDefaultAsync(x => !x.IsDeleted && x.TypeName.Equals(typeCode) && x.TypeGroup.TypeGroupCode.Equals(typeGroupCode));
            var dto = _mapper.Map<TypeEntity, TypeDto>(entity);
            return dto;
        }
    }
}
