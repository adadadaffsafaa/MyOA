using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.CoreInterfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using JC.Core.Infrastructure.Extentions;
using Microsoft.EntityFrameworkCore;
using System;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 用户实现类
    /// </summary>
    public class TypeGroupService : ITypeGroupService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        //private readonly IPathCodeService _pathCodeService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public TypeGroupService(MySQLContext context,
            IMapper mapper,
            IPathCodeService pathCodeService)
        {
            _mapper = mapper;
            //_pathCodeService = pathCodeService;
            _context = context;
        }

        /// <summary>
        /// 添加字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <returns></returns>

        public async Task<string> AddAsync(TypeGroupDto TypeGroup)
        {
            var entity = _mapper.Map<TypeGroupDto, TypeGroupEntity>(TypeGroup);
            entity.Init();
            _context.TypeGroup.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="dto">字典模型</param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(TypeGroupDto dto)
        {
            var dbSet = _context.TypeGroup;

            var entity = await dbSet.FirstOrDefaultAsync(m => m.Id == dto.Id);
            entity.TypeGroupCode= dto.TypeGroupCode;
            entity.TypeGroupName = dto.TypeGroupName;
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public async Task<TypeGroupDto> FindAsync(string id)
        {
            var entity = await _context.TypeGroup.FirstOrDefaultAsync(u => u.Id == id);
            var dto = _mapper.Map<TypeGroupEntity, TypeGroupDto>(entity);
            return dto;
        }

        /// <summary>
        /// 批量逻辑删除
        /// </summary>
        /// <param name="ids">主键ID集合</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids)
        {
            var dbSet = _context.TypeGroup;
            var entities = await dbSet.Where(item => ids.Contains(item.Id)).ToListAsync();
            foreach (var TypeGroupEntity in entities)
            {
                TypeGroupEntity.IsDeleted = true;
            }
            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<TypeGroupDto>> SearchAsync(TypeGroupFilters filters)
        {
            if (filters == null)
                return new PagedResult<TypeGroupDto>(1, 0);

            var query = _context.TypeGroup.Where(item => !item.IsDeleted);

            if (filters.keywords.IsNotBlank())
            {
                query = query.Where(x => x.TypeGroupCode.Contains(filters.keywords) || x.TypeGroupName.Contains(filters.keywords));
            }

            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeGroupDto
                {
                    Id = x.Id,
                    TypeGroupCode = x.TypeGroupCode,     
                    CreateDateTime = x.CreateDateTime,
                    TypeGroupName = x.TypeGroupName
                }).PagingAsync(filters.page, filters.rows);
        }

        public async Task<PagedResult<TypeDto>> Search(BaseFilter filters, string typegroupname)
        {
            var dbSet = _context.TypeGroup;
            var type = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            var typegroup = query.Where(u => u.TypeGroupName == typegroupname);

            var typegroupid = await typegroup.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeGroupDto
                {
                    Id = x.Id,
                    TypeGroupCode = x.TypeGroupCode,
                    CreateDateTime = x.CreateDateTime,
                    TypeGroupName = x.TypeGroupName
                }).PagingAsync(filters.page, filters.rows);
            var asd = typegroupid.rows[0];
            var typeid = type.Where(x => !x.IsDeleted && x.TypeGroupId .Contains(asd.Id));

            return await typeid.OrderByDescending(x => x.CreateDateTime)
               .Select(x => new TypeDto
               {
                   Id = x.Id,
                   TypeGroupId = x.TypeGroupId,
                   TypeName = x.TypeName,
                   TypeCode = x.TypeCode
                    //DepartmentName = x.Department.FullName,

               }).PagingAsync(filters.page, filters.rows);
        }

        public async Task<PagedResult<DistributionAreaDto>> SearchDistributionArea(BaseFilter filters)
        {
            var dbSet = _context.DistributionArea;
            //var type = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            //var typegroup = query.Where(u => u.TypeGroupName == typegroupname);           

            return await query.OrderByDescending(x => x.CreateDateTime)
               .Select(x => new DistributionAreaDto
               {
                   Id = x.Id,
                   AreaName = x.AreaName
                   //DepartmentName = x.Department.FullName,

               }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<TreeDto>> Search_User(BaseFilter filters, string typegroupname)
        {
            var query = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职")
                //.WhereIf(typegroupname.IsNotBlank(), x => x.RealName == typegroupname);
                .WhereIf(typegroupname.IsNotBlank(), x => x.RealName.Contains(typegroupname));
            return await query.Select(x => new TreeDto
            {
                id = x.Id,
                name = x.RealName,
                isParent = _context.Departments.Any(c => c.ParentId == x.Id)
            }).ToListAsync();
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<TreeDto>> Search_UserExt(BaseFilter filters, bool flag, string[] businessIdArray, string typegroupname)
        {
            var query = _context.Users.Where(x => !x.IsDeleted && x.UserState == "在职")
                //.WhereIf(typegroupname.IsNotBlank(), x => x.RealName == typegroupname);
                .WhereIf(typegroupname.IsNotBlank(), x => x.RealName.Contains(typegroupname));

            if (!flag && null != businessIdArray && !businessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => businessIdArray.Contains(x.Id));
            }

            return await query.Select(x => new TreeDto
            {
                id = x.Id,
                name = x.RealName,
                isParent = _context.Departments.Any(c => c.ParentId == x.Id)
            }).ToListAsync();
        }


        /// <summary>
        /// 分页搜索,获取岗位为技服的用户
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<UserDto>> SearchAsync_UserJF(UserFilters filters)
        {
            if (filters == null)
                return new PagedResult<UserDto>(1, 0);

            var query = _context.Users.Where(item => !item.IsDeleted && (item.PostName == "技服组长" || item.PostName == "技服专员"));

            var ddr = query.ToList();

            if (filters.RealName.IsNotBlank())
            {
                query = query.Where(x => x.RealName.Contains(filters.RealName));
            }


            return await query.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new UserDto
                {
                    Id = x.Id,
                    RealName = x.RealName,
                    CreateDateTime = x.CreateDateTime,
                    PostName = x.PostName
                }).PagingAsync(filters.page, filters.rows);
        }


        /// <summary>
        /// 分页搜索,获取岗位为技服的用户
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<List<UserDto>> SearchAsync_UserJFCX(BaseFilter filters, string typegroupname)
        {

            var query = _context.Users.Where(item => !item.IsDeleted && item.PostName.Contains("技服"));
           
            return await query.Select(x => new UserDto
            {
                Id = x.Id,
                RealName = x.RealName,
            }).ToListAsync();
        }

        //APP-客户异常情况加载
        public async Task<PagedResult<TypeDto>> GetAbnormalSituation(BaseFilter filters, string typegroupname)
        {
            var dbSet = _context.TypeGroup;
            var type = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            var typegroup = query.Where(u => u.TypeGroupName == typegroupname);

            var typegroupid = await typegroup.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeGroupDto
                {
                    Id = x.Id,
                    TypeGroupCode = x.TypeGroupCode,
                    CreateDateTime = x.CreateDateTime,
                    TypeGroupName = x.TypeGroupName
                }).PagingAsync(filters.page, filters.rows);
            var asd = typegroupid.rows[0];
            var typeid = type.Where(x => !x.IsDeleted && x.TypeGroupId.Contains(asd.Id));

            return await typeid.OrderByDescending(x => x.CreateDateTime)
               .Select(x => new TypeDto
               {
                   Id = x.Id,
                   TypeGroupId = x.TypeGroupId,
                   TypeName = x.TypeName,
                   TypeCode = x.TypeCode
                   //DepartmentName = x.Department.FullName,

               }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<PagedResult<TypeDto>> Search_Customer(BaseFilter filters, string typegroupname, string search)
        {
            var dbSet = _context.TypeGroup;
            var type = _context.Type;
            var query = dbSet.Where(item => !item.IsDeleted);
            var typegroup = query.Where(u => u.TypeGroupName == search);

            var typegroupid = await typegroup.OrderByDescending(x => x.CreateDateTime)
                .Select(x => new TypeGroupDto
                {
                    Id = x.Id,
                    TypeGroupCode = x.TypeGroupCode,
                    CreateDateTime = x.CreateDateTime,
                    TypeGroupName = x.TypeGroupName
                }).PagingAsync(filters.page, filters.rows);

            var asd = typegroupid.rows[0];

            var typeid = type.Where(x => !x.IsDeleted && x.TypeGroupId.Contains(asd.Id));

            if (typegroupname.IsNotBlank())
            {
                typeid = typeid.Where(x => x.TypeName.Contains(typegroupname));
            }

            return await typeid.OrderByDescending(x => x.CreateDateTime)
               .Select(x => new TypeDto
               {
                   Id = x.Id,
                   TypeGroupId = x.TypeGroupId,
                   TypeName = x.TypeName,
                   TypeCode = x.TypeCode
               }).PagingAsync(filters.page, filters.rows);
        }

        /// <summary>
        /// 获取客户单位
        /// </summary>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<CustomerArchivesDto>> Search_CustomerUnit(string typegroupname)
        {
            var query = _context.CustomerArchives.Where(x => !x.IsDeleted)
                .WhereIf(typegroupname.IsNotBlank(), x => x.CustomerUnit.Contains(typegroupname));
            return await query.Select(x => new CustomerArchivesDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
                Principal = x.Principal + "/" + x.PrincipalDuty,
                PrincipalPhone = x.PrincipalPhone,
                CustomerType = x.CustomerType,
            }).ToListAsync();
        }

        /// <summary>
        /// 获取客户单位(行业客户)
        /// </summary>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<CustomerArchivesDto>> Search_IndustryCustomerUnit(string typegroupname)
        {
            var query = _context.CustomerArchives.Where(x => !x.IsDeleted && !x.IsIntention)
                .WhereIf(typegroupname.IsNotBlank(), x => x.CustomerUnit.Contains(typegroupname));
            return await query.Select(x => new CustomerArchivesDto
            {
                Id = x.Id,
                CustomerUnit = x.CustomerUnit,
                Principal = x.Principal + "/" + x.PrincipalDuty,
                PrincipalPhone = x.PrincipalPhone,
                CustomerType = x.CustomerType,
            }).ToListAsync();
        }

        /// <summary>
        /// 获取个人客户单位
        /// </summary>
        /// <param name="typegroupname"></param>
        /// <returns></returns>
        public async Task<List<CustomerArchivesDto>> Search_PersonalCustomerUnit(string typegroupname)
        {
            var queryBasicInformationList =await _context.BasicInformation.Where(x => !x.IsDeleted && x.CarType == "个人车辆")
                .WhereIf(typegroupname.IsNotBlank(), x => x.CostomerUnit.Contains(typegroupname)).ToListAsync();

            var query = queryBasicInformationList.GroupBy(x => x.CostomerUnit).Select(x => x.First());

            return query.Select(x => new CustomerArchivesDto
            {
                Id = x.Id,
                CustomerUnit = x.CostomerUnit,
            }).ToList();
        }

    }
}
