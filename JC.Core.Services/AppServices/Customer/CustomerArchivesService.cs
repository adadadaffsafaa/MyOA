using AutoMapper;
using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace JC.Core.Services.AppServices
{
    public class CustomerArchivesService : ICustomerArchivesService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;
        private readonly IDataCacheService _dataCacheService;
        private readonly ICommissionService _commissionService;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public CustomerArchivesService(MySQLContext context, IMapper mapper, IDataCacheService dataCacheService, ICommissionService commissionService)
        {
            _mapper = mapper;
            _context = context;
            _dataCacheService = dataCacheService;
            _commissionService = commissionService;
        }

        /// <summary>
        /// 分页列表
        /// </summary>
        /// <param name="filters">条件过滤</param>
        /// <returns></returns>
        public async Task<PagedResult<CustomerArchivesDto>> SearchAsync(CustomerArchivesFilters filters)
        {
            IQueryable<CustomerArchivesEntity> query =QueryBasicinformation (filters);

                var querySelect = query.Select(x => new CustomerArchivesDto
                {
                    CustomerUnit = x.CustomerUnit,
                    MemberShipGroup = x.MemberShipGroup,
                    CustomerType = x.CustomerType,
                    Principal = x.Principal,
                    PrincipalDuty = x.PrincipalDuty,
                    PrincipalPhone = x.PrincipalPhone,
                    FirstSignatory = x.FirstSignatory,
                    FirstSignTime = x.FirstSignTime,
                    BelongingBusiness = x.BelongingBusiness,
                    Id = x.Id,
                });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            querySelect = querySelect.Skip(skip).Take(filters.rows);

            return new PagedResult<CustomerArchivesDto>
            {
                rows = await querySelect.ToListAsync(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };

        }

        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="customerArchives">添加数据</param>
        /// <returns></returns>
        public async Task<string> AddAsync(CustomerArchivesAddDto customerArchives)
        {
            if (_context.CustomerArchives.Any(u => !u.IsDeleted && u.CustomerUnit == customerArchives.CustomerUnit))
            {
                return "contain";
            }
            var query = _context.Users.Where(x => !x.IsDeleted && x.Id == customerArchives.BelongingBusiness);
            var queries = _context.Users.Where(x => !x.IsDeleted && x.Id == customerArchives.FirstSignatory);
            query.ForEach(item =>
            {
                customerArchives.BelongingBusiness = item.RealName;
            });
            queries.ForEach(item =>
            {
                customerArchives.FirstSignatory = item.RealName;
            });
            var entity = _mapper.Map<CustomerArchivesAddDto, CustomerArchivesEntity>(customerArchives);
            _context.CustomerArchives.Add(entity);

            return await _context.SaveChangesAsync() > 0 ? entity.Id : string.Empty;
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="ids">id数组</param>
        /// <param name="updater">用户信息</param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(IEnumerable<string> ids, string updater)
        {
            var boolFlag = false;
            using (var transaction = _context.Database.BeginTransaction())
            {
                var cust = _context.CustomerArchives;
                var entities = await cust.Where(item => ids.Contains(item.Id)).ToListAsync();
                entities.ForEach(item =>
                {
                    item.IsDeleted = true;
                    item.Updater = updater;
                    item.UpdateTime = DateTime.Now;
                });
                boolFlag = await _context.SaveChangesAsync() > 0;
                transaction.Commit();
            }
            return boolFlag;
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<CustomerArchivesUpdateDto> FindAsync(string id)
        {
            var entity = await _context.CustomerArchives.FirstOrDefaultAsync(u => u.Id == id);
            var content = _context.CustomerContent.Where(x => id.Contains(x.CustomerArchivesId));
            var dto = _mapper.Map<CustomerArchivesEntity, CustomerArchivesUpdateDto>(entity);
            content.ForEach(item =>
            {
                dto.ModifiedContents += item.ModifiedContent;
            });
            return dto;
        }

        /// <summary>
        /// 编辑储存
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(CustomerArchivesUpdateDto dto)
        {
            var query = _context.Users.Where(x => !x.IsDeleted && x.Id == dto.BelongingBusiness);
            var queries = _context.Users.Where(x => !x.IsDeleted && x.Id == dto.FirstSignatory);
            query.ForEach(item =>
            {
                dto.BelongingBusiness = item.RealName;
            });
            queries.ForEach(item =>
            {
                dto.FirstSignatory = item.RealName;
            });
            var ent = _context.CustomerArchives.FirstOrDefault(x => x.Id == dto.Id);
            var ModifiedContents = Change(ent, dto);
            var entity = _context.CustomerArchives.FirstOrDefault(x => !x.IsDeleted && x.Id == dto.Id);
            entity.CustomerType = dto.CustomerType;
            entity.Principal = dto.Principal;
            entity.PrincipalPhone = dto.PrincipalPhone;
            entity.PrincipalDuty = dto.PrincipalDuty;
            entity.FirstSignatory = dto.FirstSignatory;
            entity.FirstSignTime = dto.FirstSignTime;
            entity.BelongingBusiness = dto.BelongingBusiness;

            return await _context.SaveChangesAsync() > 0;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<CustomerArchivesEntity> QueryBasicinformation(CustomerArchivesFilters filters)
        {
            var query = _context.CustomerArchives.Where(item => !item.IsDeleted);

            if (filters.CustomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnit == filters.CustomerUnit);
            }
            if (filters.MemberShipGroup.IsNotBlank())
            {
                query = query.Where(x => x.MemberShipGroup == filters.MemberShipGroup);
            }
            if (filters.CustomerType.IsNotBlank())
            {
                query = query.Where(x => x.CustomerType == filters.CustomerType);
            }
            if (filters.BelongingBusiness.IsNotBlank())
            {
                query = query.Where(x => x.BelongingBusiness == filters.BelongingBusiness);
            }
            if (filters.FirstSignatory.IsNotBlank())
            {
                query = query.Where(x => x.FirstSignatory == filters.FirstSignatory);
            }
            if (filters.StartFirstSignTime != null)
            {
                query = query.Where(x => x.FirstSignTime.Value >= filters.StartFirstSignTime);
            }
            if (filters.EndFirstSignTime != null)
            {
                query = query.Where(x => x.FirstSignTime.Value <= filters.EndFirstSignTime);
            }
            return query;
        }

        /// <summary>
        /// 检测是否存在客户名称
        /// </summary>
        /// <param name="CustomerUnit">客户单位</param>
        /// <returns></returns>
        public async Task<bool> CustomerUnitAsync(string CustomerUnit)
        {
            var query = _context.CustomerArchives.Where(u => !u.IsDeleted && u.CustomerUnit == CustomerUnit);
            return await query.AnyAsync();
        }

        /// <summary>
        /// 变更内容记录
        /// </summary>
        /// <param name="entity">实体类</param>
        /// <param name="dto">变更内容</param>
        /// <returns></returns>
        private async Task<bool> Change(CustomerArchivesEntity entity, CustomerArchivesUpdateDto dto) 
        {
            CustomerContentEntity customer = new CustomerContentEntity();
            customer.Id = Guid.NewGuid().ToString("N");
            customer.Creator = entity.Updater;
            customer.CreateDateTime = System.DateTime.Now;
            customer.CustomerArchivesId = entity.Id;

            if (dto.CustomerType != entity.CustomerType)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“客户类别” " + " ，由 “" + entity.CustomerType + "” 变更为 “" + dto.CustomerType + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
                
            }

            if (dto.MemberShipGroup != entity.MemberShipGroup)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“所属集团” " + " ，由 “" + entity.MemberShipGroup + "” 变更为 “" + dto.MemberShipGroup + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }

            if (dto.Principal != entity.Principal)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“负责人姓名” " + " ，由 “" + entity.Principal + "” 变更为 “" + dto.Principal + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }

            if (dto.PrincipalPhone != entity.PrincipalPhone)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“负责人联系方式” " + " ，由 “" + entity.PrincipalPhone + "” 变更为 “" + dto.PrincipalPhone + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }

            if (dto.PrincipalDuty != entity.PrincipalDuty)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“负责人职务” " + " ，由 “" + entity.PrincipalDuty + "” 变更为 “" + dto.PrincipalDuty + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }

            if (dto.FirstSignatory != entity.FirstSignatory)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“第一签约人” " + " ，由 “" + entity.FirstSignatory + "” 变更为 “" + dto.FirstSignatory + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }

            if (dto.BelongingBusiness != entity.BelongingBusiness)
            {
                customer.ModifiedContent += System.DateTime.Now + entity.Updater + " 变更“所属业务员” " + " ，由 “" + entity.BelongingBusiness + "” 变更为 “" + dto.BelongingBusiness + "”" + Environment.NewLine;
                _context.CustomerContent.Add(customer);
            }
            if (customer.ModifiedContent != null)
            {
                return await _context.SaveChangesAsync() > 0;
            }
            return false;
        } 

    }
}