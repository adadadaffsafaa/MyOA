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
    public class PrivateTruckService : IPrivateTruckService
    {
        private readonly MySQLContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        public PrivateTruckService(MySQLContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <summary>
        /// 查看列表
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        public async Task<PagedResult<BasicInformationDto>> SearchAsync(PrivateTruckFilters filters)
        {
            IQueryable<BasicInformationEntity> query = QueryCustomerArchives(filters);

            //int maxLength = 10;

            var querySelect = query.Select(x => new BasicInformationDto
            {
                UseState = x.UseState,
                LastPayDate = x.LastPayDate,
                NextTimePayDate = x.NextTimePayDate,
                CostomerType = x.CostomerType,
                CostomerUnit = x.CostomerUnit,
                CarNum = x.CarNum,
                TerminalID = x.TerminalID,
                ContactMode = x.ContactMode,
                FollowState = x.FollowState,
                FollowRecord = x.FollowRecord,
                //FollowRecordEx = x.FollowRecord.Length > maxLength ? x.FollowRecord.Substring(0,maxLength) + "..." : x.FollowRecord,
                EndCertifyTime = x.EndCertifyTime,
                Id = x.Id,
            });

            var skip = Math.Max((filters.page - 1) * filters.rows, 0);

            querySelect = querySelect.Skip(skip).Take(filters.rows);

            return new PagedResult<BasicInformationDto>
            {
                rows = await querySelect.ToListAsync(),
                records = query.Count(),
                page = filters.page,
                pagesize = filters.rows
            };
        }

        /// <summary>
        /// 根据主键查询模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BasicInformationDto> FindAsync(string id)
        {
            var entity = await _context.BasicInformation.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
            var dto = _mapper.Map<BasicInformationEntity, BasicInformationDto>(entity);

            return dto;
        }

        /// <summary>
        /// 查询过滤
        /// </summary>
        /// <param name="filters">过滤类</param>
        /// <returns></returns>
        private IQueryable<BasicInformationEntity> QueryCustomerArchives(PrivateTruckFilters filters)
        {
            var query = _context.BasicInformation.Where(item => !item.IsDeleted);

            if (filters.CarNum.IsNotBlank())
            {
                query = query.Where(x => x.CarNum != null && x.CarNum.Contains(filters.CarNum));
            }
            if (filters.TerminalID.IsNotBlank())
            {
                query = query.Where(x => x.TerminalID == filters.TerminalID);
            }
            if (filters.ContactMode.IsNotBlank())
            {
                query = query.Where(x => x.ContactMode == filters.ContactMode);
            }
            if (filters.FollowState.IsNotBlank())
            {
                if(filters.FollowState == "超期")
                {
                    query = query.Where(x => x.FollowState == filters.FollowState);
                }
                else if(filters.FollowState == "未超期")
                {
                    query = query.Where(x => x.FollowState != "超期");
                }
            }

            if(filters.FollowState.IsBlank() && filters.ContactMode.IsBlank() && filters.TerminalID.IsBlank() && filters.CarNum.IsBlank())
            {
                query = query.Where(x => x.Id == null);
            }

            return query;
        }
    }
}