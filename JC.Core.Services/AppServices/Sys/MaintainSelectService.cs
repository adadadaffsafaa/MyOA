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
using JC.Core.Infrastructure.Utilities;
using Microsoft.EntityFrameworkCore;
using System;

namespace JC.CoreServices.AppServices
{
    /// <summary>
    /// 维护数据
    /// </summary>
    public class MaintainSelectService : IMaintainSelectService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="pathCodeService"></param>
        public MaintainSelectService(MySQLContext context,
            IMapper mapper)
        {
            _mapper = mapper;
            _context = context;
        }


        /// <summary>
        /// 分页搜索
        /// </summary>
        /// <param name="filters">查询过滤参数</param>
        /// <returns></returns>
        public async Task<PagedResult<MaintainSelectDto>> SearchAsync(MaintainSelectFilters filters)
        {
            if (filters == null)
                return new PagedResult<MaintainSelectDto>();

            var dbSet = _context.XJUser;
            var query = dbSet.Where(item => !item.IsDeleted);

            //    if (filters.keywords.IsNotBlank())
            //         query = query.Where(item => item.AreaName.Contains(filters.keywords));

            return await query.OrderByDescending(item => item.CreateDateTime)
                .Select(item => new MaintainSelectDto
                {
                    Id = item.Id,
                    Area = "",
                    CostomerName = item.CostomerName,
                    CostomerType = "",
                    Remarks = item.Remarks,
                }).PagingAsync(filters.page, filters.rows);
        }
    }
}
