using AutoMapper;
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
    public class IndustryCustomerService : IIndustryCustomerService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public IndustryCustomerService(MySQLContext context, IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }

        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<IndustryCustomerDto>> SearchAsync(IndustryCustomerFilters filters)
        {
            IQueryable<CustomerArchivesEntity> query = QueryCustomerArchives(filters);

            var basicInformation =  _context.BasicInformation.Where(x => !x.IsDeleted).OrderBy(a => a.NextTimePayDate);

            var querySelect = await query.Select(x => new IndustryCustomerDto
            {
                CustomerUnit = x.CustomerUnit,
                CustomerType = x.CustomerType,
                CarNum = basicInformation.Where(item => item.CostomerUnit == x.CustomerUnit).Count(),
                FirstExpireTime = basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit) == null ? null : basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate,
                MemberShipGroup = x.MemberShipGroup,
                FirstSigner = x.FirstSigner,
                FirstSigningTime = x.FirstSigningTime,
                BelongingBusiness = x.BelongingBusiness,
                Id = x.Id,
            }).PagingAsync(filters.page, filters.rows);

            foreach (var industryCustomer in querySelect.rows)
            {
                if (industryCustomer.CarNum == 0)
                {
                    industryCustomer.State = "";
                }
                else
                {
                    industryCustomer.State = (industryCustomer.FirstExpireTime < DateTime.Now || industryCustomer.FirstExpireTime == null) ? "已过期" : industryCustomer.FirstExpireTime > DateTime.Now.AddMonths(3) ? "未到期" : "近三月到期";
                }
            }

            return new PagedResult<IndustryCustomerDto>
            {
                rows =  querySelect.rows,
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
        private IQueryable<CustomerArchivesEntity> QueryCustomerArchives(IndustryCustomerFilters filters)
        {
            var query = _context.CustomerArchives.Where(x => !x.IsDeleted);
            var basicInformation = _context.BasicInformation.Where(x => !x.IsDeleted).OrderBy(a => a.NextTimePayDate);

            if (filters.CustomerUnit.IsNotBlank())
            {
                query = query.Where(x => x.CustomerUnit.Contains(filters.CustomerUnit));
            }
            if (filters.State != null || filters.StartFirstExpireTime != null || filters.EndFirstExpireTime != null)
            {
                query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit) != null);
                if (filters.State == "已到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate < DateTime.Now 
                    || basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate == null);
                }
                else if (filters.State == "近三月到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate < DateTime.Now.AddMonths(3)
                    && basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate > DateTime.Now);
                }
                else if (filters.State == "未到期")
                {
                    query = query.Where(x => basicInformation.FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate > DateTime.Now.AddMonths(3));
                }
                if (filters.StartFirstExpireTime != null)
                {
                    var bas = basicInformation.OrderBy(x => x.NextTimePayDate).FirstOrDefault(item => item.CostomerUnit == "常林汽车");
                    query = query.Where(x => basicInformation.OrderBy(x => x.NextTimePayDate).FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate.Value > filters.StartFirstExpireTime);
                }
                if (filters.EndFirstExpireTime != null)
                {
                    query = query.Where(x => basicInformation.OrderBy(x => x.NextTimePayDate).FirstOrDefault(item => item.CostomerUnit == x.CustomerUnit).NextTimePayDate.Value < filters.EndFirstExpireTime);
                }
            }
            return query;
        }
    }
}
