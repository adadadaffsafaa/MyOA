using JC.Core.Data;
using JC.Core.Data.Entity;
using JC.Core.Infrastructure;
using JC.Core.Infrastructure.Extentions;
using JC.Core.Interfaces;
using JC.Core.Models;
using JC.Core.Models.Filters;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Services.AppServices
{
    public class IndustryCustomerAccountService : IIndustryCustomerAccountService
    {
        private readonly MySQLContext _context;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public IndustryCustomerAccountService(MySQLContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerAccountDto>> SearchAsync(IndustryCustomerAccountFilters filters)
        {
            IQueryable<IndustryCustomerAccountEntity> query = QueryCustomerArchives(filters);

            var querySelect = await query.Select(x => new IndustryCustomerAccountDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerType = x.CustomerType,
                CarCount = x.CarCount,
                MemberShipGroup = x.MemberShipGroup,
                Money = x.Money,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            }).PagingAsync(filters.page, filters.rows);

            return new PagedResult<IndustryCustomerAccountDto>
            {
                rows = querySelect.rows,
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 条件过滤
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        private IQueryable<IndustryCustomerAccountEntity> QueryCustomerArchives(IndustryCustomerAccountFilters filters)
        {
            var query = _context.IndustryCustomerAccount.Where(x => !x.IsDeleted);

            if (filters.CustomerUnitId.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnitId.Contains(filters.CustomerUnitId));
            }
            if (null != filters.BelongingBusinessIdArray && !filters.BelongingBusinessIdArray.Any(x => string.IsNullOrEmpty(x)))
            {
                query = query.Where(x => x.BelongingBusinessId != null && filters.BelongingBusinessIdArray.Contains(x.BelongingBusinessId));
            }
            
            return query;
        }
    }
}
